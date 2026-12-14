#!/usr/bin/env python3
"""Generate isolated prediction projects; existing replication projects stay untouched."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess

ROOT = Path(__file__).resolve().parents[2]
# Predicting every object or only a player's own is not the same result: '-owned' names the second.
# 'framework-search' is the Framework with its arena written its own way, by searches, where 'framework' runs ArenaWorld's code.
SOLUTIONS = ('purrdiction', 'framework', 'framework-search', 'quantum', 'fishnet', 'fusion', 'purrdiction-owned', 'fishnet-owned', 'fusion-owned')


def git(path, *args):
    return subprocess.check_output(['git', '-C', str(path), *args], text=True).strip()


def fit_editor(manifest, editor):
    """Use an editor other than the project's: its own built-in packages, and none it doesn't have."""
    folder = editor.parent / 'Data/Resources/PackageManager/BuiltInPackages'
    if not folder.is_dir():
        raise ValueError(f'No built-in packages at {folder}: --editor names the Unity executable of an installed editor')
    builtin = {p.parent.name: json.loads(p.read_text(encoding='utf-8-sig'))['version'] for p in folder.glob('*/package.json')}
    dependencies = manifest['dependencies']
    for name in list(dependencies):
        if name in builtin:
            dependencies[name] = builtin[name]
        elif name.startswith('com.unity.modules.'):
            del dependencies[name]
    # Editor conveniences a player has nothing of, pinned for the project's own editor.
    for name in ('com.unity.feature.development', 'com.unity.ide.visualstudio', 'com.unity.multiplayer.center',
                 'com.unity.multiplayer.playmode', 'com.unity.ai.navigation', 'com.tayx.graphy', 'com.veriorpies.parrelsync'):
        dependencies.pop(name, None)
    if 'com.unity.collections' not in builtin:
        dependencies.pop('com.unity.collections', None)  # PurrNet's package brings the one it needs


def copy_arena(target):
    shutil.copytree(ROOT / 'prediction/Arena', target, ignore=shutil.ignore_patterns('*.md'))


def framework_replay_counter(package, adapter):
    """The released v0.14.1 status has no replay counter. Select at build time, outside the measured player."""
    native = (package / 'Runtime/PurrNative.cs').read_text(encoding='utf-8-sig')
    if 'public uint againTicks;' in native:
        adapter.write_text('#define PREDICTION_AGAIN_TICKS\n' + adapter.read_text(encoding='utf-8-sig'), encoding='utf-8')


def prepare(solution, output, prediction_source=None, framework_source=None, editor=None, tick_rate=60, purrnet=None):
    if solution not in SOLUTIONS:
        raise ValueError(f'Unknown prediction solution: {solution}')
    if output.exists():
        raise ValueError(f'Refusing to overwrite generated project: {output}')
    is_prediction = solution in ('purrdiction', 'purrdiction-owned')
    if is_prediction and (prediction_source is None or not (prediction_source / 'Assets/PurrDiction/package.json').is_file()):
        raise ValueError('PurrDiction requires --prediction-source pointing to a source checkout')
    is_framework = solution in ('framework', 'framework-search')
    if is_framework and (framework_source is None or not (framework_source / 'unity/dev.purrnet.simulation/package.json').is_file()):
        raise ValueError('framework requires --framework-source pointing to a PurrNet Framework source checkout')
    if is_framework and not purrnet:
        raise ValueError('framework requires --purrnet, the package URL or file: path of the PurrNet it rides on')
    if not 1 <= tick_rate <= 240:
        raise ValueError('--tick-rate must be from 1 to 240')
    adapter_name = solution.removesuffix('-owned').removesuffix('-search')
    base = ROOT / ('purrnet' if is_prediction or is_framework else adapter_name)
    for name in ('Assets', 'Packages', 'ProjectSettings'):
        def ignore(path, names):
            if Path(path) == base / 'Assets/_Benchmark':
                return [entry for entry in names if entry not in ('Prefab', 'Prefab.meta', 'Prefabs', 'Prefabs.meta')]
            if Path(path) in (base / 'Assets/_Benchmark/Prefab', base / 'Assets/_Benchmark/Prefabs'):
                return [entry for entry in names if entry not in ('NetworkManager.prefab', 'NetworkManager.prefab.meta')]
            return []
        shutil.copytree(base / name, output / name, ignore=ignore)
    manifest_path = output / 'Packages/manifest.json'
    manifest = json.loads(manifest_path.read_text(encoding='utf-8-sig'))
    manifest['dependencies'].pop('com.purrnet.netbench', None)
    locked = json.loads((base / 'Packages/packages-lock.json').read_text())['dependencies']
    for key, value in manifest['dependencies'].items():
        if value.startswith('file:'):
            source = (base / 'Packages' / value[5:]).resolve()
            relative = os.path.relpath(source, output / 'Packages').replace('\\', '/')
            manifest['dependencies'][key] = 'file:' + relative
        elif locked.get(key, {}).get('source') == 'git':
            manifest['dependencies'][key] = value.split('#')[0] + '#' + locked[key]['hash']
    provenance = {'suite': 'prediction', 'solution': solution, 'benchmarkCommit': git(ROOT, 'rev-parse', 'HEAD'),
                  'benchmarkDirty': bool(git(ROOT, 'status', '--porcelain')), 'sourceUnity': (base / 'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0]}
    if is_prediction:
        package = prediction_source / 'Assets/PurrDiction'
        destination = output / 'Assets/PurrDiction'
        destination.mkdir()
        for name in ('Runtime', 'Codegen', 'Editor'):
            shutil.copytree(package / name, destination / name)
            shutil.copy2(package / (name + '.meta'), destination / (name + '.meta'))
        source_manifest = json.loads((prediction_source / 'Packages/manifest.json').read_text())
        # Build PurrDiction against its declared PurrNet revision rather than silently using dev.
        manifest['dependencies']['dev.purrnet.purrnet'] = source_manifest['dependencies']['dev.purrnet.purrnet']
        source_lock_path = prediction_source / 'Packages/packages-lock.json'
        if source_lock_path.is_file():
            source_lock = json.loads(source_lock_path.read_text())['dependencies'].get('dev.purrnet.purrnet', {})
            if source_lock.get('source') == 'git' and source_lock.get('version') == manifest['dependencies']['dev.purrnet.purrnet']:
                manifest['dependencies']['dev.purrnet.purrnet'] = source_lock['version'].split('#')[0] + '#' + source_lock['hash']
        provenance.update(predictionCommit=git(prediction_source, 'rev-parse', 'HEAD'),
                          predictionDirty=bool(git(prediction_source, 'status', '--porcelain')),
                          predictionVersion=json.loads((package / 'package.json').read_text())['version'],
                          purrnetDependency=manifest['dependencies']['dev.purrnet.purrnet'])
        provenance['predictionPolicy'] = 'PredictedIfOwned' if solution == 'purrdiction-owned' else 'FullPrediction'
        provenance['workCountersSchema'] = 1
    elif is_framework:
        package = framework_source / 'unity/dev.purrnet.simulation'
        # A copy inside the project: Unity writes into a package it is pointed at.
        shutil.copytree(package, output / 'Packages/dev.purrnet.simulation', ignore=shutil.ignore_patterns('Samples~', 'Release~'))
        manifest['dependencies']['dev.purrnet.purrnet'] = purrnet
        (output / 'ProjectSettings/PurrNetSettings.asset').write_text('{}\n', encoding='utf-8')
        released = framework_source / 'framework-release.json'
        if released.is_file():
            # The files of a release, which are no checkout and say themselves what they were made from.
            release = json.loads(released.read_text(encoding='utf-8'))
            provenance.update(frameworkRelease=release['release'], frameworkCommit=release['commit'], frameworkDirty=False)
        else:
            provenance.update(frameworkCommit=git(framework_source, 'rev-parse', 'HEAD'),
                              frameworkDirty=bool(git(framework_source, 'status', '--porcelain')))
        provenance.update(purrnetDependency=purrnet, tickRate=tick_rate)
    else:
        provenance['vendoredSourceCommit'] = provenance['benchmarkCommit']
    if solution == 'quantum':
        # Its game code is part of its own project, where its code generation runs.
        simulation = output / 'Assets/QuantumUser/Simulation'
        # An assembly of its own, which the rest of the project sees and not the other way round.
        copy_arena(simulation / 'PredictionArena')
        provenance['simulationSha256'] = {p.relative_to(simulation).as_posix(): hashlib.sha256(p.read_bytes()).hexdigest()
                                          for p in sorted(simulation.rglob('*')) if p.suffix in ('.cs', '.qtn')}
    provenance['predictionScope'] = 'owned' if solution.endswith('-owned') else 'full'
    if editor is not None:
        fit_editor(manifest, editor)
        version = next((part for part in editor.parts if part[:1].isdigit() and part.count('.') == 2), None)
        if version is None:
            raise ValueError(f'No Unity version in the path of --editor {editor}')
        (output / 'ProjectSettings/ProjectVersion.txt').write_text(f'm_EditorVersion: {version}\n', encoding='utf-8')
        provenance['preparedForUnity'] = version
    manifest_path.write_text(json.dumps(manifest, indent=2) + '\n', encoding='utf-8')
    # This generated manifest can differ from the source; let Unity resolve it afresh.
    (output / 'Packages/packages-lock.json').unlink(missing_ok=True)
    target = output / 'Assets/PredictionBench'
    shutil.copytree(ROOT / 'prediction/Shared', target)
    if solution != 'quantum':
        copy_arena(target / 'Arena')
    shutil.copytree(ROOT / 'prediction/Adapters' / adapter_name, target / 'Adapter')
    if is_framework:
        shutil.rmtree(target / 'Adapter' / ('Arena' if solution == 'framework-search' else 'ArenaSearch'))
        framework_replay_counter(package, target / 'Adapter/FrameworkPredictionAdapter.cs')
    if solution.endswith('-owned'):
        for source in (target / 'Adapter').rglob('*.cs'):
            source.write_text('#define PREDICTION_OWNED_ONLY\n' + source.read_text(encoding='utf-8-sig'), encoding='utf-8')
    if is_framework:
        pawn = target / 'Adapter/FrameworkPredictionPawn.cs'
        text = pawn.read_text(encoding='utf-8-sig')
        if text.count('tickRate = 60') != 1:
            raise ValueError('FrameworkPredictionPawn.cs no longer sets tickRate = 60 once')
        pawn.write_text(text.replace('tickRate = 60', f'tickRate = {tick_rate}'), encoding='utf-8')
        # The option is the assembly's, whose folder is Assets.
        shutil.move(target / 'Adapter/csc.rsp', output / 'Assets/csc.rsp')
    # Reuse the established load counter implementation, without activating BenchRunner.
    shutil.copy2(ROOT / 'Shared/com.purrnet.netbench/Runtime/LoadSampler.cs', target / 'LoadSampler.cs')
    sampler = target / 'LoadSampler.cs'
    sampler.write_text(sampler.read_text().replace('    public struct ', '    [Serializable]\n    public struct '), encoding='utf-8')
    resources = target / 'Resources'
    resources.mkdir()
    provenance['adapterSha256'] = {p.relative_to(target).as_posix(): hashlib.sha256(p.read_bytes()).hexdigest()
                                   for p in sorted(target.rglob('*.cs'))}
    (resources / 'PredictionProvenance.json').write_text(json.dumps(provenance, indent=2) + '\n')
    (output / 'prediction-provenance.json').write_text(json.dumps(provenance, indent=2) + '\n')
    return provenance


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('solution', choices=SOLUTIONS)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--prediction-source', type=Path)
    parser.add_argument('--framework-source', type=Path)
    parser.add_argument('--purrnet', help='framework: the PurrNet dependency (Git URL with a revision, or file: path)')
    parser.add_argument('--tick-rate', type=int, default=60, help='framework: the rate its match is built for')
    parser.add_argument('--editor', type=Path, help="Build with this Unity executable instead of the project's version")
    args = parser.parse_args()
    prepare(args.solution, args.output.resolve(), args.prediction_source, args.framework_source, args.editor, args.tick_rate, args.purrnet)
    print(f'Prepared {args.solution} at {args.output}')
