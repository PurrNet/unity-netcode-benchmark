#!/usr/bin/env python3
"""The prediction cases with many clients: the server on one machine, the clients spread over others of one Tailscale net.

  prediction-fleet.py plan     the cases and the machines they need, for the workflow's matrix
  prediction-fleet.py server   measures the cases one after another; every other machine follows it
  prediction-fleet.py worker   runs this machine's share of each case's clients

Players, links, barriers and validation are prediction-bench.py's. Each machine writes the files of its own peers into
the folder of the same case, so the machines' results laid over each other are one run for prediction-report.py.
"""
import argparse
import functools
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
import importlib.util
import json
import math
import os
import re
from pathlib import Path
import socket
import subprocess
import sys
import threading
import time
from urllib.error import HTTPError
from urllib.request import Request, urlopen


def load(name, file):
    spec = importlib.util.spec_from_file_location(name, Path(__file__).with_name(file))
    module = importlib.util.module_from_spec(spec)
    sys.path.insert(0, str(Path(__file__).parent))
    spec.loader.exec_module(module)
    return module


BENCH = load('prediction_bench', 'prediction-bench.py')
FLEET = load('bench_fleet', 'bench-fleet.py')
import bench_resources as RESOURCES  # Found where load() looks
CONTROL_PORT, BARRIER_PORT, FILES_PORT = 8788, 17799, 8789
# Below this much free memory Linux ends what it likes, GitHub's own runner included, and the machine is lost with its results.
LEAST_FREE_BYTES = 1 << 30
# A file of a case that a machine hands the server: its clients' own, never the server's.
CLIENT_FILE = re.compile(r'/(case-\d{4})/((?:client|distance|machine|link|failed)-\d+(?:\.[a-z]+)*)')
MOST_FILE_BYTES = 64 << 20
# Quantum's and the Framework's builds take 100 players, and a Photon App of 100 CCU has the server peer in it too.
MOST_CLIENTS = 99


def make_plan(env):
    """Cases from few clients to many, so that what a solution can't do is known before more of it is tried."""
    per_machine = FLEET.positive(env.get('PER_MACHINE', '6'), 'per_machine')
    rtt = env.get('RTT', '').strip()
    seconds, warmup, repeats = float(env['SECONDS_MEASURED']), float(env['WARMUP']), int(env['REPEATS'])
    solutions = [s.strip() for s in env['SOLUTIONS'].split(',')]
    override = env.get('PURRDICTION_RUN')
    if override and (not override.isdecimal() or not any(s.startswith('purrdiction') for s in solutions)):
        raise ValueError('purrdiction_run requires a numeric run ID and a selected PurrDiction adapter')
    workload, counts = BENCH.workload_of(env['OBJECTS_EACH'])
    arena = workload['workload'] == BENCH.ARENA  # Its counts are of all its actors, as its players are a part of them
    prefix = env['OBJECTS_EACH'].partition(':')[0] + ':' if arena else ''
    cases = []
    for clients in BENCH.csv_ints(env['CLIENTS'], 1, MOST_CLIENTS):
        for each in BENCH.csv_ints(counts, 1, 10000 if arena else 100):
            planned = {}
            objects = prefix + str(each if arena else clients * each)
            for solution in solutions:
                # The harness has no place for a link before Photon's, and the delay Photon's own client can add costs it
                # more processor time than the match does: the machine's network adds it (Delay).
                linked = rtt and solution not in BENCH.CLOUD
                for case in BENCH.make_plan(solution, str(clients), env.get('TICKS', '60'), objects, repeats, seconds,
                                            warmup, rtt if linked else None, most_clients=MOST_CLIENTS):
                    if rtt and not linked:
                        case['cloudRoundTripMs'] = float(rtt)
                    planned[solution, case['repeat']] = case
            for repeat in range(1, repeats + 1):
                offset = (repeat - 1) % len(solutions)
                cases += [planned[solution, repeat] for solution in solutions[offset:] + solutions[:offset]]
    for index, case in enumerate(cases, 1):
        case.update(id=index, diagnostics='off')
    if len({BENCH.scope(case['solution']) for case in cases}) != 1:
        raise ValueError('Full prediction and owned objects only are never measured in one comparison: run them apart')
    machines = math.ceil(max(case['clients'] for case in cases) / per_machine)
    return dict(cases=cases, perMachine=per_machine, workers=[dict(id=f'clients-{i}') for i in range(1, machines + 1)])


def share(plan, case, worker):
    """Numbers of the clients a machine runs in a case."""
    first = (int(worker.split('-')[1]) - 1) * plan['perMachine'] + 1
    return list(range(first, min(first + plan['perMachine'], case['clients'] + 1)))


def results(env):
    return Path('prediction-results').resolve() / f"fleet-{env.get('GITHUB_RUN_ID', 'local')}"


def binary(case):
    path = Path('prediction-players').resolve() / case['solution'] / 'PredictionBench'
    if not path.is_file():
        raise ValueError(f'Player missing: {path}')
    return path


class Machine:
    """How busy this machine was, sampled through a case, for saying whether it held its players back.

    Where the server has CPUs of its own, they and the rest, which carry its network, are told apart: either can be full.
    """

    def __init__(self, own=None):
        rest = set(range(os.cpu_count())) - (own or set())
        self.parts = [own, rest] if own and rest else [None]
        self.samples, self.ended = [], threading.Event()
        self.thread = threading.Thread(target=self.run, daemon=True)
        self.thread.start()

    def run(self):
        while not self.ended.wait(.2):
            self.samples.append((time.monotonic(), [BENCH.machine_busy_seconds(cpus=part) for part in self.parts]))

    def write(self, path, start, seconds):
        self.ended.set()
        self.thread.join()
        uses = [dict(busyCores=BENCH.other_cores([(at, busy[i]) for at, busy in self.samples], start, start + seconds, 0),
                     cores=len(part) if part else os.cpu_count()) for i, part in enumerate(self.parts)]
        path.write_text(json.dumps(dict(uses[0], **({'besides': uses[1]} if len(uses) > 1 else {}), cpuModels=BENCH.host_snapshot()['cpuModels'],
            scope="Cores everything used over the measured window: on the server's own CPUs, besides on the others, where it has its own"), indent=2))


def free_memory():
    for line in Path('/proc/meminfo').read_text().splitlines():
        if line.startswith('MemAvailable:'):
            return int(line.split()[1]) * 1024
    raise ValueError('/proc/meminfo does not say what memory is available')


class Files(SimpleHTTPRequestHandler):
    def log_message(self, *_):
        pass

    def do_PUT(self):
        """A file of a machine's clients (hand_over)."""
        found, length = CLIENT_FILE.fullmatch(self.path), int(self.headers.get('Content-Length', '-1'))
        if not found or not 0 <= length <= MOST_FILE_BYTES:
            self.send_error(400)
            return
        folder = Path(self.directory) / found[1]
        folder.mkdir(parents=True, exist_ok=True)
        (folder / found[2]).write_bytes(self.rfile.read(length))
        self.send_response(204)
        self.end_headers()


def serve_files(folder, address, port=FILES_PORT):
    """The server's results for another machine to keep a copy of (keep_copy)."""
    files = ThreadingHTTPServer((address, port), functools.partial(Files, directory=str(folder)))
    files.daemon_threads = True
    threading.Thread(target=files.serve_forever, daemon=True).start()
    return files


def keep_copy(address, folder, case, port=FILES_PORT):
    """What the server has of a case that ended, so that losing its machine loses no more than the case it was in."""
    for name in ('manifest.json', 'failures.json', *(f'case-{case:04d}/{file}' for file in ('server.json', 'machine-server.json'))):
        try:
            with urlopen(f'http://{address}:{port}/{name}', timeout=60) as answer:
                content = answer.read()
        except HTTPError as error:
            if error.code != 404:
                raise
            continue  # The case failed before the server wrote it
        path = folder / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(content)


def hand_over(address, folder, port=FILES_PORT):
    """This machine's files of a case that ended, to the server: a machine lost later takes none of them with it."""
    for path in sorted(folder.glob('*')):
        name = f'/{folder.name}/{path.name}'
        if CLIENT_FILE.fullmatch(name) and path.stat().st_size <= MOST_FILE_BYTES:
            with urlopen(Request(f'http://{address}:{port}{name}', path.read_bytes(), method='PUT'), timeout=60):
                pass


def distance(address, port=CONTROL_PORT, tries=15):
    """Round trip to the server's machine in milliseconds: the quickest of several connections, each of which takes one."""
    taken = []
    for _ in range(tries):
        start = time.perf_counter()
        with socket.create_connection((address, port), timeout=10):
            taken.append(1000 * (time.perf_counter() - start))
        time.sleep(.02)
    return min(taken)


def topped_up(case, apart):
    """The case as this machine's links carry it: they add what the machines' own distance leaves of its round trip."""
    return dict(case, link=dict(case['link'], rttMs=max(0, case['link']['rttMs'] - apart)))


class Delay:
    """Delays everything this machine sends, for a solution whose players a cloud brings together.

    The system's network does it, outside the players, so it is in none of their processor time.
    """

    def __init__(self, run=subprocess.run):
        self.run, self.added = run, False
        route = run(['ip', '-j', 'route', 'get', '1.1.1.1'], check=True, capture_output=True, text=True).stdout
        self.interface = json.loads(route)[0]['dev']

    def add(self, ms):
        self.added = True
        self.run(['sudo', '-n', 'tc', 'qdisc', 'replace', 'dev', self.interface, 'root', 'netem', 'delay', f'{ms:.3f}ms', 'limit', '100000'], check=True)

    def remove(self):
        if self.added:
            self.run(['sudo', '-n', 'tc', 'qdisc', 'del', 'dev', self.interface, 'root'], check=True)
            self.added = False


def cloud_distance(reports, address, measure=distance):
    """How far this machine's players are from where they meet, as the players measured it.

    A player that reaches the server itself is as far from it as the machine is, which is measured closer than a
    player can: its round trips end at the next frame.
    """
    relayed = [report['apartMs'] for report in reports if not report['direct']]
    return min(relayed) if relayed else measure(address)


def own_cpus(env):
    """The CPUs bench-server keeps for the server's player (infra/bench-server-setup.sh); None elsewhere."""
    if not env.get('BENCH_CPUS'):
        return None
    ranges = [part.split('-') for part in env['BENCH_CPUS'].split(',')]
    return {cpu for ends in ranges for cpu in range(int(ends[0]), int(ends[-1]) + 1)}


def launch(command, stream, display, around=()):
    # xvfb-run -a looks for a free display and can give two players started together the same one.
    return subprocess.Popen([*around, 'xvfb-run', f'--server-num={100 + display}', *command], stdout=stream, stderr=subprocess.STDOUT, start_new_session=True)


def limit(case):
    return case['seconds'] + case['warmupSeconds'] + 200


def run_server(case, folder, address, session, region, ready):
    """The case's server and barriers. ready() lets the other machines start their clients."""
    folder.mkdir(parents=True, exist_ok=True)
    deadline = time.monotonic() + limit(case)
    peers = ['server', *(f'client-{i}' for i in range(1, case['clients'] + 1))]
    cpus = own_cpus(os.environ)
    machine = Machine(cpus)
    process = group = None
    with (folder / 'server.stdout.log').open('wb') as stream, BENCH.coordinator(peers, limit(case), address, BARRIER_PORT) as (url, barrier):
        try:
            command = BENCH.player_command(case, 'server', binary(case), folder, url, session, region)
            around = []
            if cpus:
                # As Benchmark's servers run there: these CPUs, and a group whose memory ends only the player
                command = ['taskset', '-c', os.environ['BENCH_CPUS'], *command]
                group, around = RESOURCES.guarded_command([], RESOURCES.SERVER_MEMORY_BYTES)
            process = launch(command, stream, 0, around)
            BENCH.wait_listening(process, folder / 'server.log', time.monotonic() + 120)
            ready()
            while process.poll() is None:
                if time.monotonic() > deadline:
                    raise RuntimeError('Case timeout')
                if free_memory() < LEAST_FREE_BYTES:
                    raise RuntimeError('The server ran its machine out of memory')
                time.sleep(.2)
            if process.returncode:
                if group and RESOURCES.process_record(process.returncode, 0, RESOURCES.SERVER_MEMORY_BYTES, RESOURCES.counters(group)).get('reason') == 'memory':
                    raise RuntimeError(f'The server used more than its {RESOURCES.SERVER_MEMORY_BYTES >> 30} GiB of memory')
                raise RuntimeError(f'The server ended with {process.returncode}: {error_of(folder / "server.json")}')
            machine.write(folder / 'machine-server.json', barrier.released['ready'] + case['warmupSeconds'], case['seconds'])
        finally:
            barrier.abort()
            if process:
                BENCH.stop_process(process)
            if group:
                RESOURCES.privileged('cleanup', group)


def error_of(path):
    try:
        return json.loads(path.read_text(encoding='utf-8-sig')).get('error')
    except (OSError, ValueError):
        return 'it left no report'


def run_clients(case, folder, numbers, address, session, region):
    """This machine's clients of a case. Returns whether all of them finished."""
    folder.mkdir(parents=True, exist_ok=True)
    deadline = time.monotonic() + limit(case)
    url = f'http://{address}:{BARRIER_PORT}'
    linked = case.get('link') and case['solution'] not in BENCH.CLOUD
    processes, links, streams = {}, {}, []
    released = []
    asked, delay, waiting = case.get('cloudRoundTripMs'), None, {}

    def follow():
        try:
            with urlopen(url + '/released/ready', timeout=limit(case)):
                released.append(time.monotonic())
        except OSError:
            pass  # The case failed before it was measured, which the server's own report says.

    linked_case = None
    if linked:
        apart = distance(address)
        linked_case = topped_up(case, apart)
        (folder / f'distance-{numbers[0]}.json').write_text(json.dumps(dict(
            apartMs=apart, addedMs=linked_case['link']['rttMs'], askedMs=case['link']['rttMs'])))
    if asked is not None:
        delay = Delay()
    machine = Machine()
    threading.Thread(target=follow, daemon=True).start()
    try:
        for place, number in enumerate(numbers, 1):
            peer = f'client-{number}'
            if linked:
                stream = (folder / f'{peer}.link.jsonl').open('wb')
                streams.append(stream)
                links[peer] = BENCH.start_link(linked_case, place, stream, address)
            command = BENCH.player_command(case, peer, binary(case), folder, url, session, region,
                                           '127.0.0.1' if linked else address, BENCH.PORT + place if linked else BENCH.PORT)
            if delay:
                waiting[peer] = folder / f'{peer}.distance'
                command += ['-distance', str(waiting[peer])]
            stream = (folder / f'{peer}.stdout.log').open('wb')
            streams.append(stream)
            # Out of memory, Linux ends a player before the runner this machine's results are sent by
            processes[peer] = launch(command, stream, place, ('choom', '-n', '1000', '--'))
        while any(process.poll() is None for process in processes.values()):
            # One client's end ends the case, which the others' barriers would only find out minutes later.
            if any(process.poll() for process in processes.values()) or time.monotonic() > deadline:
                break
            if free_memory() < LEAST_FREE_BYTES:
                raise RuntimeError('The clients ran their machine out of memory')
            if waiting and all(path.is_file() for path in waiting.values()):
                reports = [json.loads(path.read_text(encoding='utf-8-sig')) for path in waiting.values()]
                apart = cloud_distance(reports, address)
                added = max(0, asked - apart)
                if added:
                    delay.add(added)
                (folder / f'distance-{numbers[0]}.json').write_text(json.dumps(dict(apartMs=apart, addedMs=added, askedMs=asked,
                    cloud=True, direct=all(report['direct'] for report in reports), playersMs=[report['apartMs'] for report in reports])))
                for path in waiting.values():
                    path.with_name(path.name + '.set').touch()
                waiting = {}
            time.sleep(.2)
        ok = all(process.poll() == 0 for process in processes.values())
        if ok and released:
            start = released[0] + case['warmupSeconds']
            machine.write(folder / f'machine-{numbers[0]}.json', start, case['seconds'])
            if links:
                (folder / f'link-{numbers[0]}.json').write_text(json.dumps({peer: BENCH.link_window(
                    (folder / f'{peer}.link.jsonl').read_text().splitlines(), start, start + case['seconds']) for peer in links}, indent=2))
        return ok
    finally:
        for process in processes.values():
            BENCH.stop_process(process)
        if delay:
            delay.remove()
        for link in links.values():
            link.kill()
            link.wait(timeout=10)
        for stream in streams:
            stream.close()


def server(plan, env, run=run_server):
    folder = results(env)
    folder.mkdir(parents=True, exist_ok=True)
    region, address = env.get('REGION', 'us'), env['CONTROL_BIND']
    manifest = dict(schemaVersion=1, suite='prediction', cases=plan['cases'], dryRun=False,
        execution=f"Sequential cases; the server alone on one machine, the clients {plan['perMachine']} to a machine on others",
        network='Between machines over Tailscale, through a counting link for each client that adds what their distance leaves of the round trip; Photon Cloud for Fusion and Quantum, where the machine adds it to all it sends',
        comparison='Diagnostic baseline, not an overall ranking. Prediction scopes and transport routes differ.',
        machine=dict(logicalProcessors=os.cpu_count(), serverCpus=env.get('BENCH_CPUS'), hostSnapshot=BENCH.host_snapshot()), workflowRun=env.get('GITHUB_RUN_ID'),
        benchmarkCommit=env.get('GITHUB_SHA'), region=region,
        players={solution: dict(runtimeSha256=BENCH.inventory(binary(dict(solution=solution)).parent)) for solution in {c['solution'] for c in plan['cases']}})
    (folder / 'manifest.json').write_text(json.dumps(manifest, indent=2))
    state = FLEET.Coordinator(plan)
    control = FLEET.control_server(state, address, CONTROL_PORT)
    files = serve_files(folder, address)
    failures, tried = [], {}
    try:
        state.wait_for(lambda: state.ready == state.workers, 900, 'all machines')
        for case in plan['cases']:
            print(f'Case {case["id"]}/{len(plan["cases"])}: {case}', flush=True)
            kind = case['solution'], case['objects'] if case['workload'] == BENCH.ARENA else case['objects'] // case['clients']
            # A solution that held at no repeat of fewer clients isn't tried with more: each failure costs minutes.
            before = [ok for (solution, each, clients), oks in tried.items() if (solution, each) == kind and clients < case['clients'] for ok in [any(oks)]]
            error, published = None, []

            def ready():
                state.publish(case['id'])
                published.append(True)

            if before and not before[-1]:
                error = 'Not run: it did not finish with fewer clients'
                case['skip'] = True
                ready()
            else:
                try:
                    run(case, folder / f'case-{case["id"]:04d}', address, f"csp-{env.get('GITHUB_RUN_ID', 'local')}-{case['id']}", region, ready)
                except Exception as problem:
                    error = str(problem)
                if not published:
                    case['skip'] = True
                    ready()
            state.wait_for(lambda: state.acks[case['id']] == state.workers, limit(case) + 60, f'the machines to end case {case["id"]}')
            failed = sorted(worker for worker, index in state.failed if index == case['id'])
            if error is None and failed:
                error = 'Clients failed on ' + ', '.join(failed)
            # Why a machine stopped its clients is the cause: the server only sees them gone
            said = sorted((folder / f'case-{case["id"]:04d}').glob('failed-*.txt'))
            if error and said:
                error = said[0].read_text()
            tried.setdefault((*kind, case['clients']), []).append(error is None)
            if error:
                failures.append(dict(id=case['id'], error=error))
                print(f'Failed: {error}', flush=True)
            (folder / 'failures.json').write_text(json.dumps(failures, indent=2))
        state.publish(len(plan['cases']) + 1)
        state.wait_for(lambda: state.finished == state.workers, 120, 'every machine to finish')
        if len(failures) == len(plan['cases']):
            raise RuntimeError(f'No case finished. The first: {failures[0]["error"]}')
    finally:
        state.abort('The server stopped')
        control.shutdown()
        control.server_close()
        files.shutdown()
        files.server_close()


def worker(plan, env, run=run_clients, ask=FLEET.request):
    name, address = env['WORKER_ID'], env['SERVER_IP']
    url = f'http://{address}:{CONTROL_PORT}'
    completed, ok = 0, True
    while True:
        # Held open by the server until its next case is ready for clients.
        message = ask(url, '/next', dict(worker=name, completed=completed, ok=ok, has_results=True))
        if message['kind'] == 'abort':
            raise RuntimeError(message['reason'])
        if completed and name == plan['workers'][0]['id']:
            keep_copy(address, results(env), completed)
        if message['kind'] == 'done':
            ask(url, '/finished', dict(worker=name), retry_seconds=120)
            return
        case = message['case']
        numbers = [] if case.get('skip') else share(plan, case, name)
        ok = True
        if numbers:
            folder = results(env) / f'case-{case["id"]:04d}'
            try:
                ok = run(case, folder, numbers, address, f"csp-{env.get('GITHUB_RUN_ID', 'local')}-{case['id']}", env.get('REGION', 'us'))
            except Exception as problem:
                print(f'Case {case["id"]} failed here: {problem}', flush=True)
                ok = False
                folder.mkdir(parents=True, exist_ok=True)
                (folder / f'failed-{numbers[0]}.txt').write_text(str(problem))
            try:
                hand_over(address, folder)
            except OSError as problem:  # They are on this machine still, which sends them itself when the run ends
                print(f'Case {case["id"]}: the server did not get its files: {problem}', flush=True)
        completed = case['id']
        print(f'Case {completed}: clients {numbers} ' + ('ended well' if ok else 'failed'), flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('operation', choices=('plan', 'server', 'worker'))
    operation = parser.parse_args().operation
    if operation == 'plan':
        plan = make_plan(os.environ)
        print(json.dumps(plan, indent=2))
        if os.environ.get('GITHUB_OUTPUT'):
            with open(os.environ['GITHUB_OUTPUT'], 'a') as output:
                output.write('plan=' + json.dumps(plan, separators=(',', ':')) + '\n')
                output.write('workers=' + json.dumps(dict(include=plan['workers']), separators=(',', ':')) + '\n')
        return
    plan = json.loads(os.environ['PLAN'])
    (server if operation == 'server' else worker)(plan, os.environ)


if __name__ == '__main__':
    main()
