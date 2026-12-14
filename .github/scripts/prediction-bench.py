#!/usr/bin/env python3
"""Independent prediction case matrix, barriers and strict final-state validation."""
import argparse
import ctypes
from contextlib import contextmanager
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import hashlib
import itertools
import json
import math
import os
import platform
from pathlib import Path
import signal
import subprocess
import shutil
import sys
import threading
import time
import uuid

SOLUTIONS = ('purrdiction', 'framework', 'framework-search', 'quantum', 'fishnet', 'fusion', 'purrdiction-owned', 'fishnet-owned', 'fusion-owned')


def scope(solution):
    """Predicting every object and predicting only a player's own are different results, never compared in one table."""
    return 'owned' if solution.endswith('-owned') else 'full'


# Photon's servers are reached over the internet, where no local link stands between a client and its server.
CLOUD = ('fusion', 'fusion-owned', 'quantum')
# Of those, the ones whose client can delay and drop its own datagrams, which it does up to the round trip asked for.
CLOUD_LINK = ('quantum',)
PORT = 17800
WORKLOAD = 'held-input-v3'
# prediction/Arena: objects are its actors, a player's each and bots. Scripted, every solution has to come to the same hash.
ARENA = 'arena-v1'
SCRIPTED_SECONDS = 15
WORK_COUNTER_NAMES = (
    'deltaFramesWrittenTotal', 'fullFramesSentTotal',
    'deltaSectionDeleteBitsTotal', 'deltaSectionHierarchyBitsTotal',
    'deltaSectionInputBitsTotal', 'deltaSectionStateBitsTotal',
    'deltaFrameBytesTotal', 'fullFrameBytesTotal',
    'inputSendsTotal', 'inputBytesSentTotal', 'inputTicksSentTotal',
    'framesReceivedTotal', 'fullFramesReceivedTotal',
    'leadJumpsTotal', 'leadPausesTotal', 'minLeadSnapsTotal', 'starvationJumpsTotal',
    'renderPhaseFrameAppliesTotal', 'tickPhaseFrameAppliesTotal',
)


def work_counter_delta(report):
    """Validate optional boundary snapshots; legacy/other adapters remain unavailable."""
    provenance = json.loads(report.get('provenanceJson') or '{}')
    if not isinstance(provenance, dict):
        raise ValueError('Invalid work counter provenance')
    expected = provenance.get('workCountersSchema')
    raw = report.get('workCountersJson')
    if expected is not None and (type(expected) is not int or expected != 1):
        raise ValueError('Unsupported work counter capability')
    if not raw:
        if expected is not None:
            raise ValueError('Missing promised work counters')
        return None
    window = json.loads(raw)
    if not isinstance(window, dict) or type(window.get('schemaVersion')) is not int or window['schemaVersion'] != 1:
        raise ValueError('Unsupported work counter window')
    for name in ('scope', 'sectionScope', 'byteScope'):
        if not isinstance(window.get(name), str) or not window[name]:
            raise ValueError('Missing work counter scope')
    for name in ('localTickStart', 'localTickEnd', 'maxAckLagTicksStart', 'maxAckLagTicksEnd'):
        value = window.get(name)
        if type(value) is not int or not 0 <= value <= 2**64 - 1:
            raise ValueError('Invalid work counter gauge')
    snapshots = [window.get(name) for name in ('start', 'end')]
    for snapshot in snapshots:
        if not isinstance(snapshot, dict) or set(snapshot) != set(WORK_COUNTER_NAMES):
            raise ValueError('Incomplete work counter snapshot')
        if any(type(value) is not int or not 0 <= value <= 2**64 - 1 for value in snapshot.values()):
            raise ValueError('Invalid work counter value')
    start, end = snapshots
    if any(end[name] < start[name] for name in WORK_COUNTER_NAMES):
        raise ValueError('Work counter reset during measurement')
    return {name: end[name] - start[name] for name in WORK_COUNTER_NAMES}


def host_snapshot(proc=Path('/proc'), sysfs=Path('/sys')):
    """Optional VM-wide context, collected outside player timing; never normalize scores."""
    def read(path):
        try:
            return path.read_text(errors='replace').strip()
        except OSError:
            return ''
    models, mhz = set(), []
    for line in read(proc / 'cpuinfo').splitlines():
        key, separator, value = line.partition(':')
        if not separator:
            continue
        key, value = key.strip().lower(), value.strip()
        if key in ('model name', 'hardware') and value:
            models.add(value)
        if key == 'cpu mhz':
            try:
                frequency = float(value)
                if math.isfinite(frequency) and frequency > 0:
                    mhz.append(frequency)
            except ValueError:
                pass
    ticks = None
    for line in read(proc / 'stat').splitlines():
        if line.startswith('cpu '):
            try:
                ticks = dict(zip(('user', 'nice', 'system', 'idle', 'iowait', 'irq',
                                  'softirq', 'steal', 'guest', 'guestNice'), map(int, line.split()[1:])))
            except ValueError:
                pass
            break
    try:
        tick_rate = os.sysconf('SC_CLK_TCK')
    except (AttributeError, OSError, ValueError):
        tick_rate = None
    return dict(capturedMonotonic=time.monotonic(), cpuModels=sorted(models), cpuMhz=mhz,
                schedulerCpuTicks=ticks, schedulerTicksPerSecond=tick_rate,
                bootId=read(proc / 'sys/kernel/random/boot_id') or None,
                clockSource=read(sysfs / 'devices/system/clocksource/clocksource0/current_clocksource') or None)


class BusyMachine(RuntimeError):
    pass


def machine_busy_seconds(proc=Path('/proc'), cpus=None):
    """Processor seconds everything on this machine, or on some of its CPUs, used since it started, or None where that can't be read."""
    if os.name == 'nt':
        idle, kernel, user = (ctypes.c_uint64() for _ in range(3))
        if not ctypes.windll.kernel32.GetSystemTimes(ctypes.byref(idle), ctypes.byref(kernel), ctypes.byref(user)):
            return None
        return (kernel.value + user.value - idle.value) / 1e7  # The kernel's time includes the idle time.
    try:
        lines = [line.split() for line in (proc / 'stat').read_text().splitlines() if line.startswith('cpu')]
        wanted = [line for line in lines if (line[0] == 'cpu' if cpus is None else line[0][3:].isdigit() and int(line[0][3:]) in cpus)]
        ticks = [sum(values) for values in zip(*([int(value) for value in line[1:9]] for line in wanted))]
        return (sum(ticks) - ticks[3] - ticks[4]) / os.sysconf('SC_CLK_TCK')
    except (OSError, ValueError, IndexError):
        return None


def other_cores(samples, start, end, players):
    """Cores that everything but the players used over a window, from (time, busy seconds) around it."""
    before = [sample for sample in samples if sample[0] <= start]
    after = [sample for sample in samples if sample[0] >= end]
    if not before or not after:
        raise ValueError('No machine load samples around the measured window')
    (first, busy), (last, busy_after) = before[-1], after[0]
    return max(0, (busy_after - busy) / (last - first) - players)


def wait_until_quiet(limit, patience, clock=time.monotonic, sleep=time.sleep, busy=machine_busy_seconds):
    """Wait for ten seconds in a row with at most limit cores in use."""
    deadline = clock() + patience
    quiet = 0
    while quiet < 5:
        at, used = clock(), busy()
        sleep(2)
        cores = (busy() - used) / (clock() - at)
        quiet = quiet + 1 if cores <= limit else 0
        if quiet < 5 and clock() > deadline:
            raise BusyMachine(f'Other programs still used {cores:.1f} cores after waiting {patience:.0f} seconds for at most {limit:g}')


def csv_ints(text, minimum, maximum):
    values = [int(value.strip()) for value in text.split(',')]
    if not values or len(values) != len(set(values)) or any(not minimum <= x <= maximum for x in values):
        raise ValueError(f'Expected unique integers in [{minimum}, {maximum}]: {text!r}')
    return values


def csv_numbers(text, maximum, what):
    values = [float(value) for value in text.split(',')]
    if len(values) != len(set(values)) or any(not math.isfinite(x) or not 0 <= x <= maximum for x in values):
        raise ValueError(f'{what}: expected unique numbers in [0, {maximum}]: {text!r}')
    return values


def workload_of(objects):
    """'arena:128,512' and 'arena-scripted:128' are actors in the arena, '1,10' objects of the held input."""
    name, separator, counts = objects.partition(':')
    if not separator:
        return dict(workload=WORKLOAD), objects
    if name.strip() not in ('arena', 'arena-scripted'):
        raise ValueError(f'Unknown workload {name!r}: write counts alone, or arena: or arena-scripted: before them')
    return dict(workload=ARENA, scripted=name.strip() == 'arena-scripted'), counts


def make_plan(solutions, clients, ticks, objects, repeats, seconds, warmup, rtts=None, losses='0', most_clients=16):
    selected = [s.strip() for s in solutions.split(',')]
    if not selected or len(selected) != len(set(selected)) or any(s not in SOLUTIONS for s in selected):
        raise ValueError('Solutions must be unique entries from ' + ','.join(SOLUTIONS))
    workload, objects = workload_of(objects)
    if workload['workload'] == ARENA and any(scope(s) != 'full' for s in selected):
        raise ValueError('The arena is played with full prediction: ' + ', '.join(s for s in selected if scope(s) != 'full') + ' would show other results')
    counts, rates, populations = csv_ints(clients, 1, most_clients), csv_ints(ticks, 1, 240), csv_ints(objects, 1, 10000)
    if min(populations) < max(counts):
        raise ValueError('Each object count must give every client at least one owned object')
    if not 1 <= repeats <= 20 or not math.isfinite(seconds) or not 0.1 <= seconds <= 600 or not math.isfinite(warmup) or not 0 <= warmup <= 60:
        raise ValueError('Invalid measurement duration, warmup or repeat count')
    links = [None]
    if rtts is not None:
        unlinked = [s for s in selected if s in CLOUD and s not in CLOUD_LINK]
        if unlinked:
            raise ValueError('--rtts needs a link in front of each client, which these have no place for: run ' + ', '.join(unlinked) + ' without it')
        links = [dict(rttMs=rtt, lossPercent=loss) for rtt, loss in itertools.product(csv_numbers(rtts, 2000, '--rtts'), csv_numbers(losses, 50, '--losses'))]
    elif losses != '0':
        raise ValueError('--losses needs --rtts, which puts a link between each client and the server')
    cases = []
    for n, t, o, link in itertools.product(counts, rates, populations, links):
        for r in range(1, repeats + 1):
            offset = (r - 1) % len(selected)
            for s in selected[offset:] + selected[:offset]:
                cases.append(dict(id=len(cases) + 1, solution=s, clients=n, tickRate=t,
                                  objects=o, repeat=r, seconds=seconds,
                                  warmupSeconds=warmup, link=link, **workload))
                if workload.get('scripted'):
                    cases[-1]['arenaUntil'] = SCRIPTED_SECONDS * t
    return cases


class Barrier:
    def __init__(self, peers, timeout):
        self.peers = set(peers)
        self.timeout = timeout
        self.condition = threading.Condition()
        self.arrivals = {phase: set() for phase in ('ready', 'stopped', 'done')}
        self.aborted = False
        self.released = {}  # When each phase let every peer go on
        self.ended = None  # The fight's end, as the server had it: the bytes it sent

    def arrive(self, phase, peer):
        with self.condition:
            if phase not in self.arrivals or peer not in self.peers:
                raise ValueError('Unknown phase or peer')
            previous = {'stopped': 'ready', 'done': 'stopped'}.get(phase)
            if previous and self.arrivals[previous] != self.peers:
                raise ValueError('Barrier reached out of order')
            if peer in self.arrivals[phase]:
                raise ValueError('Duplicate barrier arrival')
            self.arrivals[phase].add(peer)
            if self.arrivals[phase] == self.peers:
                self.released[phase] = time.monotonic()
            self.condition.notify_all()
            completed = self.condition.wait_for(lambda: self.aborted or self.arrivals[phase] == self.peers, self.timeout)
            if not completed or self.aborted:
                raise TimeoutError('Barrier aborted or timed out')

    def abort(self):
        with self.condition:
            self.aborted = True
            self.condition.notify_all()


@contextmanager
def coordinator(peers, timeout, bind='127.0.0.1', port=0):
    barrier = Barrier(peers, timeout)

    class Handler(BaseHTTPRequestHandler):
        def log_message(self, *args):
            pass

        def do_GET(self):
            # Another machine of the same case learns here when its players were let go: /released/ready. And a client
            # what the fight ended as: /ended
            phase = self.path.rpartition('/')[2]
            there = (lambda: barrier.ended is not None) if phase == 'ended' else (lambda: phase in barrier.released)
            with barrier.condition:
                barrier.condition.wait_for(lambda: barrier.aborted or there(), timeout)
                status = 200 if there() else 410
                payload = barrier.ended if phase == 'ended' and barrier.ended else b''
            try:
                self.send_response(status)
                self.send_header('Content-Length', str(len(payload)))
                self.end_headers()
                self.wfile.write(payload)
            except (BrokenPipeError, ConnectionResetError):
                pass

        def do_POST(self):
            try:
                body = self.rfile.read(int(self.headers.get('Content-Length') or 0))
                if self.path == '/ended':
                    with barrier.condition:
                        barrier.ended = body
                        barrier.condition.notify_all()
                else:
                    phase, peer = self.path.strip('/').split('/')
                    barrier.arrive(phase, peer)
                status, payload = 200, b'{}'
            except (ValueError, TimeoutError) as error:
                status, payload = 400, str(error).encode()
            try:
                self.send_response(status)
                self.send_header('Content-Length', str(len(payload)))
                self.end_headers()
                self.wfile.write(payload)
            except (BrokenPipeError, ConnectionResetError):
                pass

    server = ThreadingHTTPServer((bind, port), Handler)
    server.daemon_threads = True
    thread = threading.Thread(target=server.serve_forever, daemon=True)
    thread.start()
    try:
        yield f'http://{bind}:{server.server_port}', barrier
    finally:
        barrier.abort()
        server.shutdown()
        server.server_close()
        thread.join(timeout=5)


def validate_scope(case, peer, report):
    """Full prediction simulates another player's object as often as one's own, rollbacks included."""
    owned, remote = report['ownedObjects'], report['observedObjects'] - report['ownedObjects']
    if not remote or scope(case['solution']) != 'full':
        return
    owned_calls = report['ownedForwardCalls'] + report.get('ownedReplayCalls', 0)
    remote_calls = report['forwardCalls'] + report['replayCalls'] - owned_calls
    if remote_calls / remote < .8 * owned_calls / owned:
        raise ValueError(f'{peer}: each remote object was simulated {remote_calls / remote:.0f} times and each owned one '
                         f'{owned_calls / owned:.0f}: this is not full prediction, which its solution name says it is')


def validate_case(case, reports):
    expected = {'server', *(f'client-{i}' for i in range(1, case['clients'] + 1))}
    if set(reports) != expected:
        raise ValueError('Missing or unexpected peer reports')
    snapshots = {}
    owners = []
    arena = case.get('workload') == ARENA
    modes = [report.get('detailedDiagnostics') for report in reports.values()]
    if any(mode is not None and type(mode) is not bool for mode in modes) or len(set(modes)) != 1:
        raise ValueError('Mismatched detailed diagnostics modes')
    requested = case.get('diagnostics', 'auto')
    if requested not in ('auto', 'on', 'off'):
        raise ValueError('Invalid detailed diagnostics mode')
    if requested in ('on', 'off') and modes[0] is not (requested == 'on'):
        raise ValueError('Player did not honor the requested detailed diagnostics mode')
    for peer, report in reports.items():
        if not report.get('success') or report.get('schemaVersion') != 1 or report.get('suite') != 'prediction':
            raise ValueError(f'{peer}: failed or unsupported report: {report.get("error")}')
        if report.get('solution') != case['solution'] or report.get('workload') != case.get('workload', WORKLOAD) or report.get('peer') != peer:
            raise ValueError(f'{peer}: wrong solution, workload or peer')
        work_counter_delta(report)
        config = report.get('config', {})
        for key in ('clients', 'objects', 'tickRate', 'seconds', 'warmupSeconds'):
            if config.get(key) != case[key]:
                raise ValueError(f'{peer}: mismatched {key}')
        role = 'server' if peer == 'server' else 'client'
        if report.get('role') != role or report.get('actualTickRate') != case['tickRate']:
            raise ValueError(f'{peer}: wrong role or actual tick rate')
        if report.get('requestedFrameCap') != 60 or report.get('actualFrameCap') != 60:
            raise ValueError(f'{peer}: wrong measurement frame cap')
        if report.get('observedObjects') != case['objects'] or (role == 'client' and report.get('ownedObjects', 0) < 1):
            raise ValueError(f'{peer}: incomplete population or no owned objects')
        load = report.get('load', {})
        if not math.isfinite(load.get('wallSeconds', 0)) or load.get('wallSeconds', 0) < case['seconds'] * .8 or load.get('frameCount', 0) < 1:
            raise ValueError(f'{peer}: incomplete measurement window')
        if report.get('forwardCalls', 0) + report.get('replayCalls', 0) < 1:
            raise ValueError(f'{peer}: no native prediction callbacks')
        if role == 'server' and (type(report.get('appliedInputs')) is not int or report['appliedInputs'] < 1):
            raise ValueError(f'{peer}: no new input commands during sampling')
        if role == 'client' and report.get('ownedForwardCalls', 0) < 1:
            raise ValueError(f'{peer}: no owned forward prediction callbacks')
        entries = report.get('finalState', [])
        indexed = {p['index']: p['state'] for p in entries}
        if len(entries) != case['objects'] or set(indexed) != set(range(case['objects'])):
            raise ValueError(f'{peer}: duplicate or missing final objects')
        played = [indexed[i] for i in range(case['clients'])] if arena else indexed.values()
        fields = {'x', 'z', 'lastSequence', 'appliedInputs', 'hash', 'heldX', 'heldZ', 'movedTicks'}
        if any(set(s) != fields or any(type(value) is not int for value in s.values()) for s in indexed.values()):
            raise ValueError(f'{peer}: invalid final state schema')
        if any((not arena and s.get('appliedInputs', 0) < 1) or s.get('lastSequence', 0) < 1 for s in played):
            raise ValueError(f'{peer}: inactive inputs')
        if role == 'client':
            validate_scope(case, peer, report)
            owned = [p['index'] for p in entries if p.get('owned')]
            if len(owned) != report['ownedObjects']:
                raise ValueError(f'{peer}: owned-object count changed')
            owners.extend(owned)
        snapshots[peer] = indexed
    reference = snapshots['server']
    if sorted(owners) != list(range(case['clients'] if arena else case['objects'])):
        raise ValueError('Final ownership does not assign exactly one owner to every ' + ('player\'s actor, and none to a bot' if arena else 'object'))
    if arena:
        validate_arena(case, reports)
    for peer, state in snapshots.items():
        if state != reference:
            raise ValueError(f'{peer}: final predicted state differs from authority')
    return True


def validate_arena(case, reports):
    """Every peer ended in the same fight and, scripted, in the one the rules alone come to."""
    authority = reports['server']['arena']
    for peer, report in reports.items():
        mine = report['arena']
        if (mine['tick'], mine['hash']) != (authority['tick'], authority['hash']):
            raise ValueError(f"{peer}: its arena ended at tick {mine['tick']} with hash {mine['hash']}, the server's at tick {authority['tick']} with {authority['hash']}")
        if case.get('scripted') and (mine['tick'], mine['hash']) != (case['arenaUntil'], mine['expectedHash']):
            raise ValueError(f"{peer}: tick {mine['tick']} came to hash {mine['hash']}; the rules alone come to {mine['expectedHash']} at tick {case['arenaUntil']}")
    if authority['shots'] < 1 or authority['deaths'] < 1:
        raise ValueError('Nobody was shot in the arena')


def link_window(lines, start, end):
    """A link's traffic between two times, from the running totals nearest outside of them."""
    samples = [json.loads(line) for line in lines if line.endswith('}')]
    before = [s for s in samples if s['at'] <= start]
    after = [s for s in samples if s['at'] >= end]
    if not before or not after:
        raise ValueError('A client link has no counters around the measured window')
    first, last = before[-1], after[0]
    result = dict(seconds=last['at'] - first['at'])
    for way in ('up', 'down'):
        result[way] = {key: last[way][key] - first[way][key] for key in ('datagrams', 'bytes', 'dropped')}
        result[way]['latestMs'] = last[way]['latestMs']
        if result[way]['datagrams'] < 1:
            raise ValueError(f'A client link carried nothing {way} during the measured window')
    return result


def stop_process(process):
    if os.name == 'nt':
        if process.poll() is not None:
            return
        subprocess.run(['taskkill', '/PID', str(process.pid), '/T', '/F'], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    else:
        # An exited xvfb wrapper can still have descendants in its process group.
        try:
            os.killpg(process.pid, signal.SIGTERM)
        except ProcessLookupError:
            pass
        try:
            process.wait(timeout=5)
        except subprocess.TimeoutExpired:
            pass
        finally:
            # Clean descendants even if the wrapper/parent already exited.
            try:
                os.killpg(process.pid, signal.SIGKILL)
            except ProcessLookupError:
                pass
    process.wait(timeout=10)


def validate_memory_snapshots(reports, directory):
    for peer in ('server', 'client-1'):
        report = reports[peer]
        expected = directory / (peer + '.snap')
        if not report.get('memorySnapshotRequested') or not report.get('memorySnapshotSucceeded'):
            raise ValueError(f'{peer}: memory snapshot was not captured')
        if Path(report.get('memorySnapshotPath', '')).resolve() != expected.resolve() or not expected.is_file() or expected.stat().st_size == 0:
            raise ValueError(f'{peer}: missing or mismatched memory snapshot artifact')


def player_command(case, peer, binary, directory, url, session, region, host='127.0.0.1', port=PORT):
    command = [str(binary), '-batchmode', '-nographics', '-predictionRole', 'server' if peer == 'server' else 'client',
        '-predictionPeer', peer, '-predictionCoordinator', url,
        '-count', str(case['clients']), '-benchObjects', str(case['objects']), '-tickRate', str(case['tickRate']),
        '-benchSeconds', str(case['seconds']), '-warmupSeconds', str(case['warmupSeconds']),
        '-serverHost', host, '-port', str(port), '-session', session, '-region', region,
        '-predictionResults', str(directory / (peer + '.json')), '-logFile', str(directory / (peer + '.log')),
        '-job-worker-count', '2']
    if case.get('link') and case['solution'] in CLOUD_LINK:
        command += ['-cloudRtt', str(case['link']['rttMs']), '-cloudLoss', str(case['link']['lossPercent'])]
    if case.get('workload', WORKLOAD) != WORKLOAD:
        command += ['-workload', case['workload'], '-arenaUntil', str(case.get('arenaUntil', 0))]
    if case.get('diagnostics', 'auto') != 'auto':
        command += ['-predictionDiagnostics', str(case['diagnostics'] == 'on').lower()]
    return command


def start_link(case, index, stream, host='127.0.0.1'):
    return subprocess.Popen([sys.executable, str(Path(__file__).with_name('prediction-link.py')),
        '--listen', str(PORT + index), '--server', str(PORT), '--server-host', host, '--rtt', str(case['link']['rttMs']),
        '--loss', str(case['link']['lossPercent']), '--seed', str(index)], stdout=stream, stderr=subprocess.STDOUT,
        creationflags=subprocess.CREATE_NO_WINDOW if os.name == 'nt' else 0)


def wait_listening(process, log, deadline):
    """Photon rooms don't exist until the server has connected: clients started before can fail to join."""
    while not log.is_file() or '[PredictionBench] Server listening' not in log.read_text(encoding='utf-8', errors='replace'):
        if process.poll() is not None or time.monotonic() > deadline:
            raise RuntimeError('Server did not become ready before clients started')
        time.sleep(.1)


def run_case(case, binary, directory, timeout, region, memory_snapshots=False, max_other_cores=None):
    directory.mkdir()
    host_before = host_snapshot()
    deadline = time.monotonic() + timeout
    peers = ['server', *(f'client-{i}' for i in range(1, case['clients'] + 1))]
    commands, processes, streams, links = {}, {}, [], {}
    session = 'csp-' + uuid.uuid4().hex
    try:
        with coordinator(peers, timeout) as (url, barrier):
            if case.get('link') and case['solution'] not in CLOUD:
                for index, peer in enumerate(peers[1:], 1):
                    stream = (directory / (peer + '.link.jsonl')).open('wb')
                    streams.append(stream)
                    links[peer] = start_link(case, index, stream)
            for index, peer in enumerate(peers):
                commands[peer] = player_command(case, peer, binary, directory, url, session, region, port=PORT + index if links else PORT)
                if memory_snapshots and peer in ('server', 'client-1'):
                    commands[peer] += ['-predictionMemorySnapshot', str(directory / (peer + '.snap'))]
                stream = (directory / (peer + '.stdout.log')).open('wb')
                streams.append(stream)
                command = commands[peer]
                if os.name != 'nt' and shutil.which('xvfb-run'):
                    command = ['xvfb-run', '-a', *command]
                processes[peer] = subprocess.Popen(command, stdout=stream, stderr=subprocess.STDOUT,
                    start_new_session=os.name != 'nt', creationflags=subprocess.CREATE_NO_WINDOW if os.name == 'nt' else 0)
                if peer == 'server':
                    wait_listening(processes[peer], directory / 'server.log', min(deadline, time.monotonic() + 120))
            (directory / 'commands.json').write_text(json.dumps(commands, indent=2))
            machine = []
            while any(p.poll() is None for p in processes.values()):
                machine.append((time.monotonic(), machine_busy_seconds()))
                if any(link.poll() is not None for link in links.values()):
                    barrier.abort()
                    raise RuntimeError('A client link ended before its match: see the .link.jsonl files')
                failed = [name for name, p in processes.items() if p.poll() not in (None, 0)]
                if failed or time.monotonic() > deadline:
                    barrier.abort()
                    raise RuntimeError('Failed processes: ' + ','.join(failed) if failed else 'Case timeout')
                time.sleep(.2)
            reports = {peer: json.loads((directory / (peer + '.json')).read_text(encoding='utf-8-sig')) for peer in peers}
            validate_case(case, reports)
            start = barrier.released['ready'] + case['warmupSeconds']
            if machine[0][1] is not None:
                players = sum(max(0, report['load']['cpuPercent']) for report in reports.values()) / 100
                others = other_cores(machine, start, start + case['seconds'], players)
                (directory / 'machine.json').write_text(json.dumps(dict(otherCores=others, playerCores=players, limit=max_other_cores,
                    scope='Cores in use over the measured window; others include the links, the harness and the system'), indent=2))
                if max_other_cores is not None and others > max_other_cores:
                    raise BusyMachine(f'Other programs used {others:.1f} cores while this case was measured, over the limit of {max_other_cores:g}')
            if links:
                (directory / 'link.json').write_text(json.dumps({peer: link_window(
                    (directory / (peer + '.link.jsonl')).read_text().splitlines(), start, start + case['seconds']) for peer in links}, indent=2))
            if memory_snapshots:
                validate_memory_snapshots(reports, directory)
            return reports
    finally:
        for process in processes.values():
            stop_process(process)
        for link in links.values():
            link.kill()
            link.wait(timeout=10)
        for stream in streams:
            stream.close()
        host_after = host_snapshot()
        (directory / 'host.json').write_text(json.dumps(dict(before=host_before, after=host_after,
            intervalSeconds=host_after['capturedMonotonic'] - host_before['capturedMonotonic'],
            scope='VM-wide whole-case context including startup, warmup and shutdown; not the player measurement window. Not used to normalize scores.'), indent=2))


def inventory(root):
    hashes = {}
    for path in sorted(root.rglob('*')):
        if path.is_file() and not any('ButDontShipItWithYourGame' in part or 'BurstDebugInformation_DoNotShip' in part for part in path.parts):
            with path.open('rb') as stream:
                hashes[path.relative_to(root).as_posix()] = hashlib.file_digest(stream, 'sha256').hexdigest()
    return hashes


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--solutions', default='purrdiction,fishnet,fusion')
    parser.add_argument('--clients', default='1,2,4')
    parser.add_argument('--ticks', default='20,60')
    parser.add_argument('--objects', default='32,128', help='Objects in all. arena:32,128 plays the arena with so many actors; arena-scripted: checks its rules')
    parser.add_argument('--repeats', type=int, default=3)
    parser.add_argument('--seconds', type=float, default=10)
    parser.add_argument('--warmup', type=float, default=3)
    parser.add_argument('--timeout', type=float, default=240)
    parser.add_argument('--players', type=Path, default=Path('prediction-players'))
    parser.add_argument('--output', type=Path, default=Path('prediction-results'))
    parser.add_argument('--region', default='eu')
    parser.add_argument('--dry-run', action='store_true')
    parser.add_argument('--diagnostics', choices=('auto', 'on', 'off'), default='auto',
                        help='Detailed native pass telemetry: auto enables it only in development players')
    parser.add_argument('--memory-snapshots', action='store_true',
                        help='Capture server/client-1 retained heaps after sampling and final state capture')
    parser.add_argument('--rtts', help='Round trips in milliseconds, like 0,67,133: puts a delaying, counting link before each client')
    parser.add_argument('--losses', default='0', help='With --rtts: percent of datagrams dropped each way, like 0,2')
    parser.add_argument('--max-other-cores', type=float, help='Wait until other programs use at most this many cores, and measure a case again when they used more during it')
    parser.add_argument('--quiet-wait', type=float, default=3600, help='With --max-other-cores: seconds to wait for a quiet machine before each case')
    args = parser.parse_args()
    if args.max_other_cores is not None and machine_busy_seconds() is None:
        parser.error('--max-other-cores: this system does not say how busy its processors are')
    plan = make_plan(args.solutions, args.clients, args.ticks, args.objects, args.repeats, args.seconds, args.warmup, args.rtts, args.losses)
    for case in plan:
        case['diagnostics'] = args.diagnostics
    if not math.isfinite(args.timeout) or args.timeout < args.seconds + args.warmup + 15:
        parser.error('--timeout must leave at least 15 seconds outside sampling and warmup')
    run = args.output.resolve() / (time.strftime('%Y%m%d-%H%M%S') + '-' + uuid.uuid4().hex[:8])
    run.mkdir(parents=True)
    manifest = {'schemaVersion': 1, 'suite': 'prediction', 'cases': plan, 'dryRun': args.dry_run,
        'execution': 'Sequential cases; one dedicated server plus N clients sharing one machine',
        'network': 'Loopback through a delaying, counting link for each client; Quantum over Photon Cloud with its client delaying up to the same round trip' if args.rtts is not None else
                   'Direct loopback for PurrDiction/Framework/FishNet; Photon Cloud for Fusion and Quantum; no artificial delay/loss',
        'comparison': 'Diagnostic baseline, not an overall ranking. Prediction scopes and transport routes differ.',
        'machine': {'platform': platform.platform(), 'processor': platform.processor(), 'logicalProcessors': os.cpu_count(),
                    'hostSnapshot': host_snapshot(),
                    'executionDirectoryMode': os.environ.get('PREDICTION_EXECUTION_DIRECTORY_MODE', 'adapter-default')},
        'workflowRun': os.environ.get('GITHUB_RUN_ID'), 'benchmarkCommit': os.environ.get('GITHUB_SHA'), 'region': args.region, 'maxOtherCores': args.max_other_cores, 'players': {}}
    def player(case):
        # The Framework's tick rate is part of its build: prediction-build.py names the player of another rate for it.
        rate = '' if not case['solution'].startswith('framework') or case['tickRate'] == 60 else f'@{case["tickRate"]}'
        return case['solution'] + rate

    for solution in {player(case) for case in plan}:
        binary = args.players.resolve() / solution / ('PredictionBench.exe' if os.name == 'nt' else 'PredictionBench')
        if not args.dry_run and not binary.is_file():
            parser.error(f'Player missing: {binary}')
        manifest['players'][solution] = {'path': str(binary), 'runtimeSha256': inventory(binary.parent) if binary.is_file() else {}}
    (run / 'manifest.json').write_text(json.dumps(manifest, indent=2))
    print(run, flush=True)
    if args.dry_run:
        return
    failures = []
    for case in plan:
        print(f'Case {case["id"]}/{len(plan)}: {case}', flush=True)
        try:
            folder = run / f'case-{case["id"]:04d}'
            for attempt in range(1, 6):
                if args.max_other_cores is not None:
                    wait_until_quiet(args.max_other_cores, args.quiet_wait)
                try:
                    run_case(case, Path(manifest['players'][player(case)]['path']), folder, args.timeout, args.region, args.memory_snapshots, args.max_other_cores)
                    break
                except BusyMachine as error:
                    if attempt == 5:
                        raise
                    print(f'Measuring again: {error}', flush=True)
                    folder.rename(run / f'busy-{case["id"]:04d}-{attempt}')
        except Exception as error:
            failures.append({'id': case['id'], 'error': str(error)})
            print(f'Failed: {error}', flush=True)
    (run / 'failures.json').write_text(json.dumps(failures, indent=2))
    if failures:
        sys.exit(1)


if __name__ == '__main__':
    def terminate(signum, frame):
        raise SystemExit(128 + signum)
    signal.signal(signal.SIGTERM, terminate)
    main()
