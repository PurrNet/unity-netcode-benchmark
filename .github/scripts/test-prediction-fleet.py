import importlib.util
import json
import os
from pathlib import Path
import tempfile
import threading
import unittest
from unittest import mock

spec = importlib.util.spec_from_file_location('prediction_fleet', Path(__file__).with_name('prediction-fleet.py'))
fleet = importlib.util.module_from_spec(spec)
spec.loader.exec_module(fleet)

ENV = dict(SOLUTIONS='framework,quantum,fusion', CLIENTS='4,16', OBJECTS_EACH='1,10', RTT='67', SECONDS_MEASURED='1',
           WARMUP='0', REPEATS='2', PER_MACHINE='6')


class Plan(unittest.TestCase):
    def test_purrdiction_override(self):
        env = dict(ENV, PURRDICTION_RUN='123', SOLUTIONS='framework,framework-search,purrdiction',
                   CLIENTS='8', OBJECTS_EACH='arena:1024', REPEATS='1', PER_MACHINE='1')
        plan = fleet.make_plan(env)
        self.assertEqual(len(plan['workers']), 8)
        self.assertEqual([case['solution'] for case in plan['cases']], env['SOLUTIONS'].split(','))
        for invalid in (dict(env, SOLUTIONS='framework'), dict(env, PURRDICTION_RUN='bad')):
            with self.assertRaisesRegex(ValueError, 'purrdiction_run'):
                fleet.make_plan(invalid)

    def test_cases_and_machines(self):
        plan = fleet.make_plan(ENV)
        self.assertEqual(len(plan['cases']), 3 * 2 * 2 * 2)
        self.assertEqual([case['id'] for case in plan['cases']], list(range(1, 25)))
        self.assertEqual(len(plan['workers']), 3)
        self.assertEqual([case['solution'] for case in plan['cases'][:6]], ['framework', 'quantum', 'fusion', 'quantum', 'fusion', 'framework'])
        self.assertEqual({case['objects'] for case in plan['cases'] if case['clients'] == 16}, {16, 160})
        for case in plan['cases']:
            self.assertEqual(case['link'] is None, case['solution'] in ('fusion', 'quantum'))
            self.assertEqual(case.get('cloudRoundTripMs'), 67 if case['link'] is None else None)
        self.assertFalse(any('cloudRoundTripMs' in case for case in fleet.make_plan(dict(ENV, RTT=''))['cases']))

    def test_the_arena_has_as_many_actors_whoever_plays(self):
        plan = fleet.make_plan(dict(ENV, OBJECTS_EACH='arena:256,1024'))
        self.assertEqual({(case['clients'], case['objects'], case['workload']) for case in plan['cases']},
                         {(clients, objects, 'arena-v1') for clients in (4, 16) for objects in (256, 1024)})

    def test_refuses_mixed_scopes_and_too_many_players(self):
        with self.assertRaisesRegex(ValueError, 'run them apart'):
            fleet.make_plan(dict(ENV, SOLUTIONS='fishnet,fishnet-owned'))
        with self.assertRaises(ValueError):
            fleet.make_plan(dict(ENV, CLIENTS='100'))

    def test_every_client_runs_once(self):
        plan = fleet.make_plan(ENV)
        for case in plan['cases']:
            numbers = [n for worker in plan['workers'] for n in fleet.share(plan, case, worker['id'])]
            self.assertEqual(numbers, list(range(1, case['clients'] + 1)))


class Run(unittest.TestCase):
    def folder(self, directory):
        # Machines of their own: the server's results in one folder, the workers' in another
        return lambda env: Path(directory) / ('copy' if 'WORKER_ID' in env else 'prediction-results/fleet-local')

    def play(self, fails):
        """The server's and the workers' loops, over real sockets, with players that only say how they ended."""
        plan = fleet.make_plan(dict(ENV, SOLUTIONS='framework,quantum', OBJECTS_EACH='1'))
        played, errors = [], []

        def run_server(case, folder, address, session, region, ready):
            folder.mkdir(parents=True)
            (folder / 'server.json').write_text(str(case['id']))
            ready()

        def run_clients(case, folder, numbers, address, session, region):
            played.append((case['id'], tuple(numbers)))
            folder.mkdir(parents=True, exist_ok=True)
            (folder / f'client-{numbers[0]}.json').write_text(str(case['id']))
            failed = fails(case, numbers)
            if isinstance(failed, str):
                raise RuntimeError(failed)
            return not failed

        here = os.getcwd()
        with tempfile.TemporaryDirectory() as directory:
            os.chdir(directory)
            try:
                env = dict(CONTROL_BIND='127.0.0.1', SERVER_IP='127.0.0.1')
                with mock.patch.object(fleet, 'binary', lambda case: Path(directory) / 'none/PredictionBench'), \
                        mock.patch.object(fleet, 'results', self.folder(directory)), mock.patch('builtins.print'):
                    def follow(worker):
                        try:
                            fleet.worker(json.loads(json.dumps(plan)), dict(env, WORKER_ID=worker), run_clients)
                        except Exception as error:
                            errors.append(error)
                    threads = [threading.Thread(target=follow, args=(w['id'],), daemon=True) for w in plan['workers']]
                    for thread in threads:
                        thread.start()
                    fleet.server(json.loads(json.dumps(plan)), env, run_server)
                    for thread in threads:
                        thread.join(10)
                failures = json.loads((Path(directory) / 'prediction-results/fleet-local/failures.json').read_text())
                copy = Path(directory) / 'copy'
                self.assertEqual(json.loads((copy / 'failures.json').read_text()), failures)
                self.assertTrue((copy / 'manifest.json').is_file())
                handed = Path(directory) / 'prediction-results/fleet-local'
                self.handed = {(int(path.read_text()), int(path.stem.split('-')[1])) for path in handed.glob('case-*/client-*.json')}
                self.kept = {int(path.read_text()) for path in copy.glob('case-*/server.json')}
            finally:
                os.chdir(here)
        self.assertEqual(errors, [])
        return plan, played, failures

    def test_all_cases_run_in_order(self):
        plan, played, failures = self.play(lambda case, numbers: False)
        self.assertEqual(failures, [])
        self.assertEqual(self.kept, {case['id'] for case in plan['cases']})
        self.assertEqual([i for i, _ in played], sorted(i for i, _ in played))
        self.assertEqual(sum(len(numbers) for _, numbers in played), sum(case['clients'] for case in plan['cases']))

    def test_the_server_has_every_machines_files(self):
        _, played, _ = self.play(lambda case, numbers: False)
        self.assertEqual(self.handed, {(case, numbers[0]) for case, numbers in played})

    def test_a_machine_says_why_it_stopped_its_clients(self):
        _, _, failures = self.play(lambda case, numbers: 'Out of memory' if case['id'] == 2 and numbers[0] == 1 else False)
        self.assertEqual(failures, [dict(id=2, error='Out of memory')])

    def test_the_server_takes_no_file_but_a_clients(self):
        for name in ('/case-0001/server.json', '/manifest.json', '/case-0001/../client-1.json', '/case-0001/client-1.json/x'):
            self.assertIsNone(fleet.CLIENT_FILE.fullmatch(name), name)
        for name in ('/case-0001/client-1.json', '/case-0001/client-12.link.jsonl', '/case-0001/client-1.stdout.log', '/case-0001/distance-7.json'):
            self.assertIsNotNone(fleet.CLIENT_FILE.fullmatch(name), name)

    def test_more_clients_are_not_tried_after_every_repeat_failed(self):
        plan, played, failures = self.play(lambda case, numbers: case['solution'] == 'quantum')
        errors = {failure['id']: failure['error'] for failure in failures}
        for case in plan['cases']:
            if case['solution'] == 'framework':
                self.assertNotIn(case['id'], errors)
            else:
                self.assertIn('Not run' if case['clients'] == 16 else 'Clients failed on clients-1', errors[case['id']])
                self.assertEqual(case['id'] in {i for i, _ in played}, case['clients'] == 4)

    def test_a_run_that_measured_nothing_fails(self):
        with self.assertRaisesRegex(RuntimeError, 'No case finished'):
            self.play(lambda case, numbers: True)

    def test_one_failed_repeat_does_not_stop_more_clients(self):
        _, _, failures = self.play(lambda case, numbers: case['solution'] == 'quantum' and case['clients'] == 4 and case['repeat'] == 1)
        self.assertEqual(len(failures), 1)


class Distance(unittest.TestCase):
    def test_links_add_only_what_the_distance_leaves(self):
        case = dict(link=dict(rttMs=67.0, lossPercent=2.0))
        self.assertEqual(fleet.topped_up(case, 47)['link'], dict(rttMs=20, lossPercent=2.0))
        self.assertEqual(fleet.topped_up(case, 80)['link']['rttMs'], 0)
        self.assertEqual(case['link']['rttMs'], 67.0)  # The case itself stays what was asked, which groups its repeats

    def test_distance_is_measured_to_a_server_that_only_listens(self):
        with fleet.socket.create_server(('127.0.0.1', 0)) as listening:
            apart = fleet.distance('127.0.0.1', listening.getsockname()[1], 5)
        self.assertGreaterEqual(apart, 0)
        self.assertLess(apart, 50)


class CloudDelay(unittest.TestCase):
    def test_the_machine_delays_what_it_sends_until_the_case_ends(self):
        ran = []
        def run(command, **_):
            ran.append(command)
            return mock.Mock(stdout='[{"dev": "eth0"}]')
        delay = fleet.Delay(run)
        delay.remove()
        self.assertEqual(len(ran), 1)  # Nothing was added to take away
        delay.add(52.5)
        delay.remove()
        self.assertEqual(ran[1][-6:], ['root', 'netem', 'delay', '52.500ms', 'limit', '100000'])
        self.assertEqual(ran[2][-5:], ['qdisc', 'del', 'dev', 'eth0', 'root'])

    def test_distance_is_the_machines_own_where_players_reach_the_server(self):
        direct, relayed = dict(apartMs=149, direct=True), dict(apartMs=115, direct=False)
        self.assertEqual(fleet.cloud_distance([direct, direct], 'server', lambda _: 130), 130)
        self.assertEqual(fleet.cloud_distance([relayed, dict(relayed, apartMs=117)], 'server', lambda _: 130), 115)


class ServerCpus(unittest.TestCase):
    def test_the_server_keeps_to_the_cpus_the_machine_has_for_it(self):
        self.assertEqual(fleet.own_cpus(dict(BENCH_CPUS='2-5')), {2, 3, 4, 5})
        self.assertEqual(fleet.own_cpus(dict(BENCH_CPUS='1,3-4')), {1, 3, 4})
        self.assertIsNone(fleet.own_cpus({}))

    def test_busy_seconds_of_some_cpus(self):
        with tempfile.TemporaryDirectory() as directory, mock.patch.object(fleet.BENCH.os, 'sysconf', lambda _: 100, create=True):
            (Path(directory) / 'stat').write_text('cpu  60 0 0 900 0 0 0 0 0 0\n' + 'cpu0 10 0 0 300 0 0 0 0 0 0\n'
                'cpu1 20 0 0 300 0 0 0 0 0 0\n' + 'cpu12 30 0 0 300 0 0 0 0 0 0\nintr 5\n')
            busy = lambda cpus: fleet.BENCH.machine_busy_seconds(Path(directory), cpus)
            if os.name != 'nt':
                self.assertEqual([busy(None), busy({0, 12}), busy({1})], [.6, .4, .2])

    def test_the_fuller_part_of_the_machine_is_reported(self):
        report = fleet.load('prediction_report', 'prediction-report.py')
        with tempfile.TemporaryDirectory() as directory:
            (Path(directory) / 'machine-server.json').write_text(json.dumps(dict(busyCores=1, cores=4, besides=dict(busyCores=1.5, cores=2))))
            self.assertEqual(report.machine_use(Path(directory), 'machine-server.json'), 75)


class Barriers(unittest.TestCase):
    def test_other_machines_learn_when_players_were_let_go(self):
        with fleet.BENCH.coordinator(['server'], 10) as (url, barrier):
            threading.Timer(.2, barrier.arrive, ('ready', 'server')).start()
            with fleet.urlopen(url + '/released/ready', timeout=5) as answer:
                self.assertEqual(answer.status, 200)
            barrier.abort()
            with self.assertRaises(OSError):
                fleet.urlopen(url + '/released/done', timeout=5)


if __name__ == '__main__':
    unittest.main()
