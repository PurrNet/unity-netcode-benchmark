#!/usr/bin/env python3
"""Generate and build local prediction players, one command for each solution's own steps."""
import argparse
import importlib.util
import os
from pathlib import Path
import shutil
import subprocess
import sys

SPEC = importlib.util.spec_from_file_location('prediction_prepare', Path(__file__).with_name('prediction-prepare.py'))
PREPARE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(PREPARE)
BUILD = 'PredictionBench.Editor.PredictionBenchBuild.'


def steps(solution, output, backend, development=False):
    """Editor launches in order: (name, arguments)."""
    build = ['-executeMethod', BUILD + ('BuildWindows' if os.name == 'nt' else 'BuildLinux'),
             '-buildOutput', str(output), '-backend', backend] + (['-devBuild'] if development else [])
    if not solution.startswith('framework'):
        return [('build', build)]
    # The Framework bakes the saved scene into its native game, and the player build takes the C# that build wrote.
    return [('scene', ['-executeMethod', BUILD + 'PrepareScene']),
            ('game', ['-executeMethod', 'PurrNet.Simulation.Editor.PurrBuild.Batch']),
            ('build', build + ['-reuseScene'])]


def launch(editor, project, name, arguments, env, timeout):
    log = project / f'build-{name}.log'
    command = [str(editor), '-batchmode', '-nographics', '-quit', '-projectPath', str(project), '-logFile', str(log), *arguments]
    print(f'{project.name}: {name} ({log})', flush=True)
    try:
        code = subprocess.run(command, env=env, timeout=timeout).returncode
    except subprocess.TimeoutExpired:
        raise SystemExit(f'{project.name}: {name} took longer than {timeout} seconds; its log is {log}')
    if code:
        lines = log.read_text(encoding='utf-8', errors='replace').splitlines() if log.is_file() else []
        errors = list(dict.fromkeys(line for line in lines if 'error' in line.lower()))
        raise SystemExit(f'{project.name}: {name} failed with {code}; its log is {log}\n' + '\n'.join(errors[:30] or lines[-30:]))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('solution', choices=PREPARE.SOLUTIONS)
    parser.add_argument('--editor', type=Path, required=True, help='Unity executable')
    parser.add_argument('--backend', choices=('il2cpp', 'mono'), default='il2cpp')
    parser.add_argument('--projects', type=Path, default=Path('prediction-projects'))
    parser.add_argument('--players', type=Path, default=Path('prediction-players'))
    parser.add_argument('--prediction-source', type=Path)
    parser.add_argument('--framework-source', type=Path)
    parser.add_argument('--purrnet')
    parser.add_argument('--purr', type=Path, help='framework: an installed purr command built from --framework-source')
    parser.add_argument('--tick-rate', type=int, default=60)
    parser.add_argument('--development', action='store_true')
    parser.add_argument('--keep-project', action='store_true', help='Build the generated project that is there')
    parser.add_argument('--timeout', type=int, default=3600)
    args = parser.parse_args()
    if not args.editor.is_file():
        parser.error(f'no Unity executable at {args.editor}')
    if args.solution.startswith('framework') and (args.purr is None or not args.purr.is_file()):
        parser.error('framework needs --purr, an installed purr command')
    # The Framework's rate is in its build, so each rate other than 60 is a player of its own.
    name = args.solution + (f'@{args.tick_rate}' if args.solution.startswith('framework') and args.tick_rate != 60 else '')
    project = (args.projects / name).resolve()
    if not args.keep_project:
        PREPARE.prepare(args.solution, project, args.prediction_source, args.framework_source, args.editor, args.tick_rate, args.purrnet)
    player = (args.players / name).resolve()
    if player.exists():
        shutil.rmtree(player)
    env = dict(os.environ, CI='true', PURRNET_NO_TELEMETRY='1', PURR_HIDDEN='1', PURR_EXTERNAL_DIRS='')
    if args.purr:
        env['PURR_COMMAND'] = str(args.purr.resolve())
    output = player / ('PredictionBench.exe' if os.name == 'nt' else 'PredictionBench')
    for step, arguments in steps(args.solution, output, args.backend, args.development):
        launch(args.editor, project, step, arguments, env, args.timeout)
    if not output.is_file():
        raise SystemExit(f'{project.name}: Unity said the build succeeded, but there is no {output}')
    print(output)


if __name__ == '__main__':
    sys.exit(main())
