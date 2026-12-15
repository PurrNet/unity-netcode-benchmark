#!/usr/bin/env python3
"""Render prediction diagnostics separately from the replication scorecard."""
import argparse
import hashlib
import html
import importlib.util
import json
from pathlib import Path
import statistics

SPEC = importlib.util.spec_from_file_location('prediction_bench', Path(__file__).with_name('prediction-bench.py'))
BENCH = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(BENCH)


def stable_machine(machine):
    """Keep host identity and capture modes; retain transient observations only in raw data."""
    result = dict(machine)
    snapshot = result.get('hostSnapshot')
    if isinstance(snapshot, dict):
        result['hostSnapshot'] = {key: snapshot[key] for key in
                                  ('cpuModels', 'bootId', 'clockSource') if key in snapshot}
    return result


SCOPES = (('full', 'Full prediction', 'A client predicts and re-simulates every object, other players\' included. The harness rejects a case whose remote objects were simulated less than owned ones.'),
          ('owned', 'Owned objects only', 'A client predicts its own objects. Other players\' are shown as the server last confirmed them, so the result on screen is not that of full prediction and the two tables are not comparable.'))


def cloud_traffic(reports):
    """What a cloud solution's own client counted, in the shape of link.json; None without it."""
    result = {}
    for peer, report in reports.items():
        window = json.loads(report.get('matchWindowJson') or '{}')
        if report['role'] != 'client':
            continue
        if 'sentDatagrams' not in window:
            return None
        result[peer] = dict(seconds=report['load']['wallSeconds'],
                            up=dict(bytes=window['sentBytes'], datagrams=window['sentDatagrams']),
                            down=dict(bytes=window['receivedBytes'], datagrams=window['receivedDatagrams']))
    return result


def link_traffic(folder):
    """The links' traffic, from one machine or, as link-<first client>.json, from each of several."""
    parts = [folder / 'link.json'] if (folder / 'link.json').is_file() else sorted(folder.glob('link-*.json'))
    if not parts:
        raise ValueError('No client link counters')
    return {peer: window for part in parts for peer, window in json.loads(part.read_text()).items()}


def distances(raw):
    """How far each case's machines were from its server's, where the links made that up to one round trip."""
    parts = [part for run in raw for part in run['distances']]
    if not parts:
        return None
    apart, total = [part['apartMs'] for part in parts], [part['apartMs'] + part['addedMs'] for part in parts]
    cloud = [part['apartMs'] for part in parts if part.get('cloud') and not part['direct']]
    text = (f'The clients\' machines were {min(apart):.0f} to {max(apart):.0f} ms from where their match was, there and back, and the harness '
            f'added what that left of the round trip, so RTT is the whole of it: {min(total):.0f} to {max(total):.0f} ms.')
    if cloud:
        text += f' To Photon\'s servers it was {min(cloud):.0f} to {max(cloud):.0f} ms, which Quantum\'s matches run on and Fusion\'s go through where a client can\'t reach its server.'
    far = sum(part['apartMs'] > part['askedMs'] + 1 for part in parts)
    return text + (f' **{far} of {len(parts)} machine shares were further away than the round trip asked for.**' if far else '')


def machine_use(folder, pattern):
    """The busiest machine's use of its processors in percent, or of the fuller part of them where the server has its own; None where nobody sampled it."""
    machines = [json.loads(path.read_text()) for path in folder.glob(pattern)]
    parts = [part for machine in machines for part in (machine, machine.get('besides')) if part]
    return max((100 * part['busyCores'] / part['cores'] for part in parts), default=None)


def players_error(folder):
    """What the case's first client that failed said of it: the server only knows that somebody is missing."""
    for path in sorted(folder.glob('client-*.json')):
        try:
            error = json.loads(path.read_text(encoding='utf-8-sig')).get('error')
        except (ValueError, AttributeError):
            continue
        if error:
            return f' ({path.stem}: {error.splitlines()[0][:200]})'
    return ''


def render(source, output):
    output.mkdir(parents=True, exist_ok=True)
    groups, failures, raw = {}, [], []
    manifests = list(source.rglob('manifest.json'))
    if not manifests:
        raise ValueError('No prediction run manifests found')
    for path in manifests:
        manifest = json.loads(path.read_text())
        if manifest.get('suite') != 'prediction' or manifest.get('schemaVersion') != 1:
            raise ValueError(f'Unsupported manifest: {path}')
        for case in manifest['cases']:
            folder = path.parent / f'case-{case["id"]:04d}'
            try:
                recorded = {item['id']: item['error'] for item in json.loads((path.parent / 'failures.json').read_text())}
                # A case that failed stays failed, whatever reports its players wrote before.
                if case['id'] in recorded:
                    raise ValueError(recorded[case['id']] + players_error(folder))
                if not (folder / 'server.json').is_file():
                    raise ValueError('Not run: the run ended, or its server\'s machine was lost, before this case finished')
                reports = {peer: json.loads((folder / f'{peer}.json').read_text(encoding='utf-8-sig'))
                           for peer in ['server', *(f'client-{i}' for i in range(1, case['clients'] + 1))]}
                BENCH.validate_case(case, reports)
                traffic = link_traffic(folder) if case.get('link') and case['solution'] not in BENCH.CLOUD else cloud_traffic(reports)
            except (OSError, ValueError, KeyError) as error:
                failures.append({'case': case, 'error': str(error)})
                continue
            # Validated, every peer's final state is the server's: kept once, as a hundred peers' would be gigabytes.
            for peer, report in reports.items():
                if peer != 'server':
                    report['finalState'] = 'the same as the server\'s'
            raw.append({'case': case, 'reports': reports, 'manifest': manifest, 'link': traffic,
                        'distances': [json.loads(part.read_text()) for part in sorted(folder.glob('distance-*.json'))]})
            for role in ('server', 'client'):
                peers = [report for report in reports.values() if report['role'] == role]
                if any(peer.get('serverIsObserver') for peer in peers) and role == 'server':
                    continue  # It watched a match no server of this solution simulates: there is no server cost to show.
                # Never silently pool different binaries, build modes, or hardware.
                build_inputs = [peers[0].get('provenanceJson'), manifest.get('players', {}).get(case['solution'] if not case['solution'].startswith('framework') or case['tickRate'] == 60 else f'{case["solution"]}@{case["tickRate"]}', {}).get('runtimeSha256'),
                                peers[0].get('detailedDiagnostics')]
                build = hashlib.sha256(json.dumps(build_inputs, sort_keys=True).encode()).hexdigest()[:12]
                environment = json.dumps([stable_machine(manifest['machine']), peers[0].get('unityVersion'), peers[0].get('scriptingBackend'), peers[0].get('developmentBuild')], sort_keys=True)
                hardware = hashlib.sha256(environment.encode()).hexdigest()[:12]
                link = case.get('link') or dict(rttMs=case.get('cloudRoundTripMs', -1))
                key = (case['solution'], case['clients'], case['tickRate'], case['objects'], link.get('rttMs', -1), link.get('lossPercent', -1), role, build, hardware, case.get('workload', BENCH.WORKLOAD) + (' scripted' if case.get('scripted') else ''))
                item = groups.setdefault(key, {'samples': [], 'predictionScope': peers[0]['predictionScope'],
                                              'replayDefinition': peers[0]['replayDefinition'],
                                              'detailedDiagnostics': peers[0].get('detailedDiagnostics'),
                                              'workSamples': []})
                # One datapoint per repeat; clients on the same case are averaged before
                # taking the median across independent runs.
                sample = {}
                for metric in ('cpuPercent', 'p95FrameMs', 'p99FrameMs', 'managedHeapBytes', 'peakRssBytes'):
                    values = [peer['load'][metric] for peer in peers]
                    if metric == 'cpuPercent':
                        available = all(peer.get('cpuMetricsAvailable', peer.get('linuxMetricsAvailable')) for peer in peers)
                        # Photon's client delays its datagrams on a thread that takes about 16% of a core, whatever is played.
                        available = available and not (case['solution'] in BENCH.CLOUD_LINK and case.get('link') and
                                                       (case['link']['rttMs'] > 0 or case['link']['lossPercent'] > 0))
                    elif metric == 'peakRssBytes':
                        available = all(peer.get('linuxMetricsAvailable') for peer in peers)
                    else:
                        available = True
                    sample[metric] = statistics.mean(values) if available and all(v >= 0 for v in values) else None
                sample['callbacksPerSecond'] = statistics.mean(
                    (peer['forwardCalls'] + peer['replayCalls']) / peer['load']['wallSeconds'] for peer in peers)
                counted = not any(peer['replayDefinition'].startswith('unavailable') for peer in peers)
                sample['replayCallbacksPerSecond'] = statistics.mean(peer['replayCalls'] / peer['load']['wallSeconds'] for peer in peers) if counted else None
                windows = [json.loads(peer.get('matchWindowJson') or '{}') for peer in peers]
                depths = [window.get('meanUnconfirmedTicks') for window in windows]
                sample['unconfirmedTicks'] = statistics.mean(depths) if all(depth is not None for depth in depths) else None
                sample['replaysPerForward'] = (statistics.mean(peer['replayCalls'] / peer['forwardCalls'] for peer in peers)
                    if role == 'client' and counted and all(peer['forwardCalls'] > 0 for peer in peers) else None)
                sample['endDelayTicks'] = (statistics.mean(window['delayTicks'] for window in windows)
                    if role == 'client' and all(window.get('delayTicks') is not None for window in windows) else None)
                resps = [peer.get('responsiveness') or {} for peer in peers]
                has_input = role == 'client' and all((r.get('inputSamples') or 0) > 0 for r in resps)
                has_remote = role == 'client' and all((r.get('remoteUpdateSamples') or 0) > 0 for r in resps)
                sample['inputToScreenAvgMs'] = statistics.mean(r['inputToScreenAvgMs'] for r in resps) if has_input else None
                sample['inputToScreenP50Ms'] = statistics.mean(r['inputToScreenP50Ms'] for r in resps) if has_input else None
                sample['inputToScreenP95Ms'] = statistics.mean(r['inputToScreenP95Ms'] for r in resps) if has_input else None
                sample['remoteUpdateHz'] = statistics.mean(r['remoteUpdateHz'] for r in resps) if has_remote else None
                sample['remoteUpdateGapAvgMs'] = statistics.mean(r['remoteUpdateGapAvgMs'] for r in resps) if has_remote else None
                sample['remoteUpdateGapP50Ms'] = statistics.mean(r['remoteUpdateGapP50Ms'] for r in resps) if has_remote else None
                sample['remoteUpdateGapP95Ms'] = statistics.mean(r['remoteUpdateGapP95Ms'] for r in resps) if has_remote else None
                sample['remoteTicksPerUpdate'] = statistics.mean(r['remoteTicksPerUpdate'] for r in resps) if has_remote else None
                sample['gcBytesPerSecond'] = statistics.mean(peer['load']['gcAllocBytes'] / peer['load']['wallSeconds'] for peer in peers)
                sample['machinePercent'] = machine_use(folder, 'machine-server.json' if role == 'server' else 'machine-[0-9]*.json')
                arenas = [peer['arena']['ticksPerSecond'] for peer in peers] if case.get('workload') == BENCH.ARENA else []
                sample['arenaTicksPerSecond'] = statistics.mean(arenas) if arenas else None
                sample['gcEstimated'] = any(peer['load']['gcAllocEstimated'] for peer in peers)
                # On the wire, UDP and IPv4 headers included. The server's is every client's together.
                for metric, way in (('uploadBytesPerSecond', 'up' if role == 'client' else 'down'),
                                    ('downloadBytesPerSecond', 'down' if role == 'client' else 'up')):
                    rates = [(one[way]['bytes'] + 28 * one[way]['datagrams']) / one['seconds'] for one in traffic.values()] if traffic else []
                    sample[metric] = None if not rates else statistics.mean(rates) if role == 'client' else sum(rates)
                item['samples'].append(sample)
                counters = [BENCH.work_counter_delta(peer) for peer in peers]
                item['workSamples'].append({name: statistics.mean(
                    count[name] / peer['load']['wallSeconds'] for count, peer in zip(counters, peers))
                    for name in BENCH.WORK_COUNTER_NAMES} if all(count is not None for count in counters) else None)
    aggregates = []
    for key, group in sorted(groups.items()):
        row = dict(zip(('solution', 'clients', 'tickRate', 'objects', 'rttMs', 'lossPercent', 'role', 'buildFingerprint', 'environmentFingerprint', 'workload'), key))
        row['rttMs'], row['lossPercent'] = (None if row[name] < 0 else row[name] for name in ('rttMs', 'lossPercent'))
        row['scope'] = BENCH.scope(row['solution'])
        row.update(predictionScope=group['predictionScope'], replayDefinition=group['replayDefinition'],
                   detailedDiagnostics=group['detailedDiagnostics'], repeats=len(group['samples']))
        for metric in group['samples'][0]:
            values = [sample[metric] for sample in group['samples']]
            row[metric] = any(values) if metric == 'gcEstimated' else statistics.median(values) if all(v is not None for v in values) else None
        row['workCountersPerSecond'] = {name: statistics.median(sample[name] for sample in group['workSamples'])
                                       for name in BENCH.WORK_COUNTER_NAMES} if all(
                                           sample is not None for sample in group['workSamples']) else None
        aggregates.append(row)
    data = {'schemaVersion': 1, 'suite': 'prediction', 'complete': not failures and bool(raw),
            'groups': aggregates, 'failures': failures, 'raw': raw}
    (output / 'latest.json').write_text(json.dumps(data, indent=2) + '\n')
    lines = ['# Prediction benchmark', '',
        'Separate from the replication benchmark; no physics or graphics. Workloads: '
        '**held-input-v3**, a 12-byte input and 32-byte integer state, where the last command goes on moving its object every tick; '
        '**arena-v1**, a top-down shooter by the same whole-number rules in every solution (prediction/Arena), where objects are its actors, a player\'s each and bots. '
        'Arena ticks/s is how fast its match ran: under the tick rate, the solution could not keep up.', '',
        '' + '; '.join(sorted({run['manifest']['execution'] for run in raw if run['manifest'].get('execution')}) or ['Cases run sequentially']) + '. This is a diagnostic baseline, not a ranking. Fusion and Quantum use Photon Cloud; the others use loopback or, between machines, Tailscale. Quantum has no server that runs the game: the harness\'s server peer only watches its match, so it has no server rows. Cases with an RTT went through a link of the harness\'s own that delays, drops and counts each client\'s datagrams; `direct` ones had none. Quantum\'s client adds what Photon\'s own distance leaves of that round trip, and counts its own traffic; that delaying costs more processor time than its match, so its CPU is shown only without it. Traffic includes UDP and IPv4 headers.', '',
        *([distances(raw), ''] if distances(raw) else []),
        'Client figures average peers within a run, then take the median across repeats. CPU is whole-process, all threads, as a percentage of one core. Frame time includes the 60 fps cap. RSS is the process-lifetime high-water mark. Machine is how much of all its processors the peer\'s machine used, the busiest one\'s for clients: near 100% the machine held its players back, and the figures are its limit and not the solution\'s. Estimated GC allocation is marked with `~`.', '',
        '**Native replay counts have different definitions and prediction scopes.** They explain work within an adapter; they are not interchangeable amounts of service.', '',
        'Input distribution is native: Fusion, Quantum and the Framework collect one 12-byte command per player per tick, shared by that player\'s pawns; PurrDiction/FishNet collect commands per owned pawn. Input record counts are not normalized. This workload does not compare independently controlled objects.', '',
        'Detailed telemetry is optional: development players enable it by default; release players disable it. On, off and unrecorded legacy modes are never pooled.', '',
        f'Validated cases: {len(raw)} / {len(raw) + len(failures)}.', '']
    header = ['| Solution | Clients | Hz | Objects | RTT ms | Loss % | Role | Details | Repeats | CPU % | Machine % | Frame p95 ms | Heap MiB | Peak RSS MiB | GC bytes/s | Calls/s | Native replay calls/s | Unconfirmed ticks | Up KiB/s | Down KiB/s | Arena ticks/s |',
        '|---|---:|---:|---:|---:|---:|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|']
    def number(value, divisor=1):
        return 'unavailable' if value is None or value < 0 else f'{value / divisor:.2f}'
    previous = None
    for row in sorted(aggregates, key=lambda row: ([scope[0] for scope in SCOPES].index(row['scope']), row['workload'])):
        if (row['scope'], row['workload']) != previous:
            previous = row['scope'], row['workload']
            title, meaning = next(scope[1:] for scope in SCOPES if scope[0] == row['scope'])
            lines += ['', f'## {title}' + (f': {row["workload"]}' if len({other['workload'] for other in aggregates}) > 1 else ''), '', meaning, '', *header]
        details = 'legacy' if row['detailedDiagnostics'] is None else 'on' if row['detailedDiagnostics'] else 'off'
        lines.append('| ' + ' | '.join([row['solution'], str(row['clients']), str(row['tickRate']), str(row['objects']), 'direct' if row['rttMs'] is None else f"{row['rttMs']:g}",
            '-' if row['lossPercent'] is None else f"{row['lossPercent']:g}", row['role'], details, str(row['repeats']),
            number(row['cpuPercent']), '-' if row['machinePercent'] is None else number(row['machinePercent']), number(row['p95FrameMs']), number(row['managedHeapBytes'], 1048576), number(row['peakRssBytes'], 1048576),
            ('~' if row['gcEstimated'] else '') + number(row['gcBytesPerSecond']), number(row['callbacksPerSecond']), number(row['replayCallbacksPerSecond']), number(row['unconfirmedTicks']), number(row['uploadBytesPerSecond'], 1024), number(row['downloadBytesPerSecond'], 1024), '-' if row['arenaTicksPerSecond'] is None else number(row['arenaTicksPerSecond'])]) + ' |')
    clients = [row for row in aggregates if row['role'] == 'client']
    for scope, title, _ in SCOPES:
        rows = [row for row in clients if row['scope'] == scope]
        if not rows:
            continue
        lines += ['', f'## Client prediction ({title})', '',
                  'Each adapter counts replays differently. The ratio averages replay calls divided by forward calls per client. Unconfirmed ticks measure the average prediction lead. Input delay is sampled at the end of the window. Input → screen p50 measures client wall-clock ms from input poll until the local actor reflects it in LateUpdate; remote gap/Hz measure how often each remote player receives a fresh authoritative update in LateUpdate. A changing sequence number makes even held buttons a new input.', '',
                  '| Adapter | Workload | Clients | Hz | Objects | RTT ms | Loss % | Replays per forward call | Unconfirmed ticks | End input delay (ticks) | Input → screen p50 (ms) | Remote gap avg (ms) | Remote update Hz |',
                  '|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|']
        for row in rows:
            lines.append('| ' + ' | '.join([row['solution'], row['workload'], str(row['clients']), str(row['tickRate']),
                str(row['objects']), 'direct' if row['rttMs'] is None else number(row['rttMs']),
                '-' if row['lossPercent'] is None else number(row['lossPercent']), number(row['replaysPerForward']),
                number(row['unconfirmedTicks']), number(row['endDelayTicks']),
                number(row.get('inputToScreenP50Ms')), number(row.get('remoteUpdateGapAvgMs')), number(row.get('remoteUpdateHz'))]) + ' |')
    lines += ['', '## Adapter semantics', '']
    for solution in sorted({row['solution'] for row in aggregates}):
        row = next(row for row in aggregates if row['solution'] == solution)
        lines.append(f'- **{solution}**: {row["predictionScope"]}. Replay classification: {row["replayDefinition"]}.')
    work_rows = [row for row in aggregates if row['workCountersPerSecond'] is not None]
    if work_rows:
        lines += ['', '## PurrDiction work counters', '',
                  'Existing per-world counters are read outside CPU timing, including release runs with detailed diagnostics off. Client peers are averaged before repeat medians. These describe work; CPU scores are not normalized.', '',
                  'Prepared delta frames/section bits include bodies replaced before sending. State/input sections exclude full frames and trailing event sections. Frame body bytes are before RPC compression, headers and fragmentation; they are not wire bandwidth. Start/end snapshots and lead-adjustment counters remain in raw JSON.', '',
                  '| Policy | Clients | Hz | Objects | Role | Prepared deltas/s | Prepared state kbit/s | Prepared input kbit/s | Frame body KiB/s | Received frames/s | Input sends/s |',
                  '|---|---:|---:|---:|---|---:|---:|---:|---:|---:|---:|']
        for row in work_rows:
            work = row['workCountersPerSecond']
            lines.append('| ' + ' | '.join([row['solution'], str(row['clients']), str(row['tickRate']), str(row['objects']), row['role'],
                number(work['deltaFramesWrittenTotal']), number(work['deltaSectionStateBitsTotal'], 1000),
                number(work['deltaSectionInputBitsTotal'], 1000),
                number(work['deltaFrameBytesTotal'] + work['fullFrameBytesTotal'], 1024),
                number(work['framesReceivedTotal']), number(work['inputSendsTotal'])]) + ' |')
    if failures:
        lines += ['', '## Incomplete cases', '']
        lines += [f'- {item["case"]["solution"]}, {item["case"]["clients"]} clients, {item["case"]["objects"]} objects, case {item["case"]["id"]}: {item["error"]}' for item in failures]
    lines += ['', 'Raw JSON contains per-peer counters, exact final state, responsiveness timings, native PurrDiction pass telemetry and build/source provenance. Validation happens after timing and requires every final state to equal server authority. This does not measure visual correction quality, physics interactions, or history growth under long latency.', '']
    (output / 'latest.md').write_text('\n'.join(lines))
    # Standalone artifact: no external dependencies, script tags or injected report HTML.
    def table(scope):
        return ''.join('<tr>' + ''.join(f'<td>{html.escape(str(row.get(key, "")))}</td>' for key in
        ('workload', 'solution', 'clients', 'tickRate', 'objects', 'rttMs', 'lossPercent', 'role', 'repeats', 'cpuPercent', 'p95FrameMs', 'uploadBytesPerSecond', 'downloadBytesPerSecond')) + '</tr>' for row in aggregates if row['scope'] == scope)
    report = '<!doctype html><meta charset="utf-8"><title>Prediction benchmark</title><style>body{font:16px system-ui;margin:32px;line-height:1.5}table{border-collapse:collapse}td,th{padding:8px;border:1px solid #ccc}pre{white-space:pre-wrap}</style>'
    report += '<h1>Prediction benchmark</h1><p>Diagnostic baseline; shared hardware and native prediction scopes differ. <a href="latest.json">Raw data</a></p>'
    for scope, title, meaning in SCOPES:
        if any(row['scope'] == scope for row in aggregates):
            report += f'<h2>{title}</h2><p>{html.escape(meaning)}</p><table><tr>' + ''.join(f'<th>{label}</th>' for label in ('Workload', 'Solution', 'Clients', 'Hz', 'Objects', 'RTT ms', 'Loss %', 'Role', 'Repeats', 'CPU %', 'Frame p95 ms', 'Up bytes/s', 'Down bytes/s')) + '</tr>' + table(scope) + '</table>'
    report += '<pre>' + html.escape('\n'.join(lines)) + '</pre>'
    (output / 'index.html').write_text(report)
    return data


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('source', type=Path)
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    result = render(args.source, args.output)
    print(f'{len(result["groups"])} result groups; {len(result["failures"])} incomplete cases')
