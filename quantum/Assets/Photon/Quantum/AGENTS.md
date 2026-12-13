# Photon Quantum — Guide for AI Agents

Photon Quantum is a deterministic predict/rollback engine for online multiplayer Unity
games. The simulation is a pure function of player input and config assets: it runs on
fixed-point math (`FP`) inside a state container called Quantum `Frame`, and any frame may be
re-simulated at any time during rollback. Unity never *is* the game — it only *renders*
the simulation and feeds input into it.

## Installation

After the SDK is imported, the Quantum Hub installs the Quantum user files: the `Assets/QuantumUser`
folder (user scripts and asmrefs, see "Where code goes"), the default configs (`PhotonServerSettings`,
`SessionConfig`, `SimulationConfig`, `SystemsConfig`, ...), the Qtn codegen output, a game scene
with a map and the documentation. The Hub only runs in an interactive editor. If `Assets/QuantumUser`
is missing, install the user files before following any other step of this guide:

- Editor closed: `unity run <project> -- -executeMethod Quantum.Editor.QuantumEditorHubWindow.InstallAllUserFiles`
  (`unity run` starts the project's editor version in batch mode, which fails while the project is open in an editor).
- Human in the loop: Quantum Hub (`Tools > Quantum > Quantum Hub`), button Install.

Existing user files are not overwritten, the install can be repeated safely.

## Documentation

The Quantum manual is installed as markdown into `Documentation~` together with the Quantum
user files. If the folder is missing or outdated, install or update it:

- Editor open: `unity command script eval 'Quantum.Editor.QuantumDocumentation.Install();' --project-path <project>`
  (needs the `com.unity.pipeline` package, alternatively run the C# via another editor bridge / MCP tool).
- Editor closed: `unity run <project> -- -executeMethod Quantum.Editor.QuantumDocumentation.Install`.
- Human in the loop: Quantum Hub (`Tools > Quantum > Quantum Hub`).

When the SDK is a registry or git UPM package, it is `PackagesDocumentation/<package name>/Documentation~` 
in the project folder, next to a copy of this guide.

Manual docs: [Full manual index](Documentation~/index.md) · [CHANGELOG.md](CHANGELOG.md)

## Where to look up an API

The SDK ships as C# source code and three assemblies: Engine, Log and CodeGen.Qtn. 

For example `Quantum.Frame`, defined in the `Quantum.Simulation` derives from `FrameBase` 
in the `Quantum.Engine.dll`.

All of the SDK asmdefs and dlls have xml code doc located at their respective dlls: 
  [Quantum Engine](Assemblies/Quantum.Engine.xml) . [Quantum Log](Assemblies/Quantum.Log.xml) .
  [Quantum CodeGen](Editor/Assemblies/Quantum.CodeGen.Qtn.xml) . 
  [Quantum Simulation (user)](Editor/EditorResources/Quantum.Simulation.xml) .
  [Quantum Unity (user)](Editor/EditorResources/Quantum.Unity.xml) . 
  [Quantum Unity Editor](Editor/EditorResources/Quantum.Unity.Editor.xml) .
  [Quantum Unity Editor Codegen](Editor/EditorResources/Quantum.Unity.Editor.CodeGen.xml)

## Where code goes

| Path | Assembly | Purpose |
|---|---|---|
| `Assets/Photon/Quantum/**` | SDK | Overwritten on SDK upgrade. Don't edit. |
| `Assets/QuantumUser/**` | User and generated code | Is preserved across SDK upgrades. |
| `Assets/QuantumUser/Simulation` | `Quantum.Simulation` (asmref) |  Deterministic gameplay code. **All simulation code goes here.** |
| `Assets/QuantumUser/Simulation/Generated` | `Quantum.Simulation` (asmref) |  Codegen output. Never edit. |
| `Assets/QuantumUser/Simulation/User` | `Quantum.Simulation` (asmref) |  Partial class stubs to extend Quantum config and classes like `RuntimeConfig` for example |
| `Assets/QuantumUser/View` | `Quantum.Unity` (asmref) |  Unity-side code: views, scripts, UI. **Not required to be used.** |
| `Assets/QuantumUser/View/Generated` | `Quantum.Unity` (asmref) |  Codegen output. Never edit. |
| `Assets/QuantumUser/Editor` | `Quantum.Unity.Editor` (asmref) |  Additional editor-only settings. |
| `Assets/QuantumUser/Editor/Generated` | `Quantum.Unity.Editor` (asmref) |  Codegen output. Never edit. |
| `Assets/QuantumUser/Resources` | - | Default location for configs and assets. |

## The codegen workflow

Components, input, signals, events, globals and flags are declared in `.qtn` files (Quantum
DSL), anywhere under the whole project. Edit the `.qtn`, never the generated C#.

```qtn
component Health {
  FP Current;
  FP Max;
}
signal OnDamage(EntityRef target, FP amount);
event HealthChanged { EntityRef Entity; FP Current; }
```

Unity runs the codegen when it imports a `.qtn` file, but it only notices file changes when
the editor window gets focus. After editing `.qtn` files from outside the editor, trigger it
explicitly:

- Editor open: `unity command script eval 'UnityEditor.AssetDatabase.Refresh();' --project-path <project>` (or via another editor bridge / MCP tool). 
  This imports the changed `.qtn` files and runs the codegen; the scripts then recompile.
- Editor closed: `unity run <project> -- -executeMethod Quantum.Editor.QuantumCodeGenQtn.Run`
- Human in the loop: `Tools > Quantum > CodeGen > Run Qtn CodeGen`.

Check the console/log for codegen errors before assuming the generated types exist.

## Baking a Quantum map

The Quantum map is the equivalent to a Unity scene. During runtime only one map can be loaded
  at the same time, the map to start with is configured on the `RuntimeConfig`

The map consists of static colliders, navmeshes and Quantum entity prototypes, 
  changes to the scene or prefabs require to re-bake via `Tools > Quantum > Bake`.

## Determinism rules (hard requirements in `Quantum.Simulation`)

- Use `FP`, `FPVector2/3`, `FPMath` — never `float`, `double`, `Mathf`, `Vector3`.
  Floating point differs across platforms; one stray `float` desyncs clients.
- No `UnityEngine` runtime APIs (`Time`, `Physics`, `Input`, `Transform`, coroutines).
  Unity attributes for inspector purposes are allowed.
- Randomness only via `frame.RNG->Next()` — never `System.Random`, `Guid.NewGuid()`,
  `DateTime`. These produce different values on each client and on re-simulation.
- No mutable static fields and no caching state across frames. Rollback re-executes frames; 
  anything not stored in `Frame` (components, globals) silently desyncs.
- No iteration with unspecified order (e.g. `Dictionary`) when the order affects state.
- Use `QList`, `QDictionary`, `QHashSet` (allocated on the frame heap) instead of 
  managed collections on components.
- Views read simulation state via `Frame`/events and never write it. Input and commands
  are the only channels from Unity into the simulation.
- Never write to Quantum `AssetObjects` at runtime, they are considered immutable.
- Custom threading is restricted, systems support the Quantum task system

## Logging

Log with `Quantum.Log.Info()` (`Debug(), Warn(), Error(), Exception()`) class, 
not Debug.Log, inside simulation.

Quantum log levels and trace channels are defined by scripting defines: 
`QUANTUM_LOGLEVEL_DEBUG`. `_INFO`, `_WARN` and `_ERROR`, `QUANTUM_TRACE_*`.

Quantum debug dlls can be toggled by `Tools > Quantum > Toggle Debug Dlls` or `QuantumEditorMenuDllToggle.SetToDebug()`, dependencies will 
be extracted from `Assets/Photon/Quantum/Assemblies/Quantum.Debug.zip`.

## Config objects (which knob lives where)

- `PhotonServerSettings` — App ID and connection settings (online games only).
- `RuntimeConfig` — per-session settings (map, game mode), passed by every player when starting a game.
- `RuntimePlayer` — per-player data (character selection), passed on `AddPlayer`.
- `SessionConfig` — configures the deterministic simulation and online behaviour.
- `SimulationConfig` — asset: physics, thread count, entity limits.
- `SystemsConfig` — the ordered list of systems that run.

## Common tasks

- **Entity**: `f.Create(prototypeAssetRef)` / `f.Destroy(entity)`; visuals bind via
  `QuantumEntityView` under a `QuantumEntityViewUpdater`.
- **Component**: declare in `.qtn` → `f.Add(entity, component)`, `f.Unsafe.GetPointer<T>(entity)`.
- **System**: class in `Quantum.Simulation`, e.g. `SystemMainThreadFilter<Filter>`, 
  then **register it in the `SystemsConfig` asset** — unregistered systems
  silently never run. Signals are interfaces (`ISignalOnDamage`) implemented by systems.
- **Input**: declare in an `input {}` block; Unity fills it in a `CallbackPollInput`
  subscriber via `callback.SetInput(input, DeterministicInputFlags.Repeatable)`;
  systems read it with `f.GetPlayerInput(player)`.
- **Command**: subclass `DeterministicCommand`, register it to `Assets/QuantumUser/Simulation/CommandSetup.User.cs`,
  send from Unity with `game.AddCommand(command)`, consume in a system via `f.GetPlayerCommands<T>(player)`.
- **Event**: declare in `.qtn`, raise with `f.Events.HealthChanged(...)`, subscribe Unity-side
  with `QuantumEvent.Subscribe<EventHealthChanged>(...)`. Regular events may be rolled
  back and cancelled; use `synced` events when a view effect must never fire twice.
- **Asset**: subclass `AssetObject`, reference via `AssetRef<T>` (in `.qtn` and C#), resolve
  with `f.FindAsset(ref)` (dictionary lookup). Create the Unity asset via the create menu; 
  it registers in the `QuantumUnityDB`.
- **Views** script should inherit from `QuantumEntityViewComponent` the base class for 
  per-entity view scripts or `QuantumSceneViewComponent`.
- **Views** should read from the predicted frame for visuals and from the verified frame for 
  anything that must not roll back.

## Simulation tests

`Quantum.Testing.FrameEmulator` steps a single verified frame without a `QuantumGame`, session
or runner, running only the systems passed to it. Use it for NUnit tests of simulation code.

- `SetInput()` (kept for all following steps), `AddCommand()`, `AddPlayer()` / `RemovePlayer()`,
  then `Step(ticks)`. Raised events are in `Events` until the next step.
- Assets via `Args.Assets` / `CreateAndAddAsset()`, or the project's assets with
  `Args.ResourceManager = QuantumUnityDB.Global`.
- Simulation exceptions are not caught, they are thrown from `Step()` and fail the test.
- Not covered: prediction/rollback, input prediction, checksums, snapshots, event
  confirmation, `RuntimePlayer` serialization, views. Test those with a real session.

```csharp
[Test]
public void Ship_MovesUp() {
  using var emulator = FrameEmulator.Create(new MovementSystem());
  var f = emulator.Frame;
  var ship = f.Create();
  f.Add(ship, Transform2D.Create());
  emulator.SetInput(0, new Input { Up = true });
  emulator.Step(10);
  Assert.That(f.Get<Transform2D>(ship).Position.Y > 0);
}
```

Samples: `Assets/Photon/Quantum/Tests/Runtime/Quantum.Simulation.Tests` and
`Assets/Photon/QuantumAsteroids/Tests/Runtime/Asteroids.Unity.Tests` (Edit Mode tests).
The `Quantum.Simulation.Tests` sources are part of the dotnet export
(`Quantum.Simulation.Dotnet.Tests` project) and run outside Unity with `dotnet test`.

## Verifying your changes

1. **Compile**: simulation errors surface in the `Quantum.Simulation` assembly. 
   The menu `Tools > Quantum > Export > Dotnet Quantum.Simulation - Generate Project` produces a 
   standalone `.csproj` for the simulation assembly that can be compiled with dotnet:
   `../Quantum.Dotnet/Quantum.Simulation.Dotnet/Quantum.Simulation.Dotnet.csproj`
2. **Unit test**: run edit and play mode unity tests available in the user project, 
   or the exported `Quantum.Simulation.Dotnet.Tests` with `dotnet test` (see "Simulation tests")
3. **Local play mode**: using a `QuantumRunnerLocalDebug` and entering Play mode — 
  full simulation, no App ID or connection needed.
4. **Multiple clients**: build a standalone client and test an online session together 
   with Editor.
5. **Determinism check**: a checksum error in the log (`checksum mismatch`/desync detection) 
   during multiplayer means a determinism rule was broken. 
6. Replays are additional regression tests: the same replay must produce the same checksums. 

## Top gotchas

- **Change compiles but nothing happens** → the system is not registered in `SystemsConfig`, 
  if `.qtn` changes don't show up, trigger the codegen explicitly (see "The codegen workflow").
- **Checksum desync** → grep your simulation code for `float`, statics, `UnityEngine`
  calls, non-`frame.RNG` randomness, or a view writing to the frame/asset.
- **Event fires twice / not at all** → prediction rollback; decide between regular
  (cancellable) and `synced` events deliberately.
- **Physics ignores edited scene geometry** → the map was not re-baked.
- **Component pointer invalid / crash after `f.Add`/`f.Remove`** → structural changes
  invalidate component pointers; re-fetch them, never hold across structural changes.