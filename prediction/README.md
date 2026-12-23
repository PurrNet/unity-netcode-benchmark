# Prediction benchmark

This is a separate suite from the repository's replication benchmarks. It compares **PurrNet
Framework, PurrDiction, Photon Quantum 3, FishNet prediction and Photon Fusion 2 Server mode**.

Solutions are measured in two groups, reported in tables of their own and never mixed:

- **Full prediction** (`framework`, `purrdiction`, `quantum`, `fishnet`, `fusion`): a client predicts
  and re-simulates every object, other players' included.
- **Owned objects only** (`purrdiction-owned`, `fishnet-owned`, `fusion-owned`): a client predicts its
  own objects, and shows the others as the server last confirmed them.

The second does less and shows something else, so its numbers say nothing about the first. A case
of a full solution is rejected unless its clients simulated each remote object at least 80% as often
as each owned one, rollbacks included (the Framework runs the world whole, so its counts follow from
its ticks). Framework and Quantum only predict the whole world here. `framework` plays the
arena with the grid over arrays every other solution has; `framework-search` is the same game written
the Framework's own way, by searches (`Match.FindAll`) spread over threads.

Dispatch **Prediction Benchmark** (`.github/workflows/prediction.yml`) or build and run locally. The
workflow builds isolated players, runs cases sequentially, and uploads
`prediction-benchmark-results` with raw peer JSON, logs, launch commands, a Markdown summary,
and a standalone HTML report. It does not replace `docs/latest.*`, the replication scorecard,
promotional charts, or the existing benchmark-history upload.

The first suite answers how much input/state prediction costs, how that changes with object
population and client count, and how much native replay work is performed. It is a diagnostic
baseline. It does not yet establish an overall winner or cover all prediction architectures.
Each accepted case must process at least one new input command on the server during sampling.
State changes from warmup and continuing simulation callbacks cannot validate a stalled input
stream; final convergence is checked separately. This rejects inactive work without adjusting
CPU scores or requiring interchangeable replay counts across adapters.
The [retained release baseline](results/README.md) includes CPU samples and frozen source/build
fingerprints from a completed comparison, independently of CI artifact retention.

New workflow builds default to release IL2CPP players (`profiling=false`). Enable
`profiling=true` when development-build allocation counters are needed; compare players with
matching build settings and check the effective modes recorded in their peer results.

New PurrDiction players also record `workCountersJson` with start/end snapshots of existing
world counters immediately outside CPU timing. This runs independently of detailed telemetry,
including release players with `diagnostics=off`; it adds no per-tick instrumentation. Reports
show counter differences per second without adjusting CPU scores. Raw snapshots retain input
transmissions, received frames, reconciliation batches, lead changes, and endpoint tick/ACK-lag
gauges. Input-window ticks include retransmissions, not unique commands; render/tick apply
counters count batches, not every received frame. Prepared frame/section counts include bodies
replaced before sending. Frame payload bytes precede RPC compression, headers and fragmentation
and are not wire bandwidth. The observed prepared section bits exclude full frames and trailing
event sections.

The additional harness code changes its provenance hash. Rebuild both revisions with this same
harness for new comparisons; do not compare a newly instrumented player against an older frozen
player as a code-only change. Legacy artifacts remain readable with work counters unavailable.
An A/A run can set `baseline_run` and `candidate_run` to the same frozen run to measure apparent
differences without a binary change. A/A variation is context, not a correction factor or a
universal noise threshold.
Set `revision_shared_directory=true` for an additional A/A diagnostic that launches both
slots from the same extracted player directory. It requires identical frozen run IDs and
defaults to false. This probes directory placement as a possible source of variation without
establishing a cause. Manifests record the directory mode, and reports keep modes separate.
Host snapshots retain raw frequency and scheduler observations; aggregation uses stable host
identity (including boot ID), rather than changing snapshot timestamps or counters.

For revision comparisons, dispatch **Prediction Benchmark** with `baseline_run` and
`candidate_run` set to two successful prediction run IDs. This optional mode downloads
their existing PurrDiction players and alternates baseline/candidate order on one runner.
Both revisions use identical sampling parameters and fresh processes. Separate reports retain
the original build provenance and runtime hashes. This helps distinguish code changes from
differences between hosted runners; the source artifacts expire after three days.

To repeat an adapter comparison without rebuilding, set `reuse_run` to an existing prediction
run ID that contains every selected player. Sources, Unity version and build settings come
from those frozen artifacts; `purrdiction_ref` and `profiling` do not rebuild them in this mode.
Runtime sampling and diagnostics inputs still apply. Within each workload, repeats rotate
adapter order to distribute early and late positions. Use a repeat count divisible by the
number of adapters for balanced positions.

When only PurrDiction changes, keep `reuse_run` for the frozen comparison players and set
`purrdiction_run` to the run containing the new PurrDiction players. Both PurrDiction policies
use the override; FishNet and Fusion keep their original binaries. The override must contain
every selected PurrDiction policy. Missing players fail before measurement, and raw results
retain each selected binary's source provenance and runtime hash.

Hosted builds may run while another revision is being measured. Standard hosted loopback
comparisons and revision A/B jobs use independent VMs. Fusion comparisons and custom runners
share the replication scaling runner lock and queue without replacing one another.

## Workload and adapters

`held-input-v3` supplies a changing, 12-byte logical input (`sequence`, `x`, `z`) through
each solution's native client-input path. Eight integers form a 32-byte logical state: position,
last sequence, applied command count, a hash of the commands, the held direction and the ticks
moved. Each newer command counts once. Its direction is held in the state and moves the object on
every tick until the next one, at a speed of the object's own, so predicting another player's object changes what a client shows,
and every solution predicts a missing input the same way. Without speeds of their own, one player's
objects would be copies that compression sends for nothing. The retained results from before it used
`sequenced-state-v1`, where a repeated command did nothing. Histories, native framing,
compression and redundant input transmission are left to the solution. Logical payload size
does not imply identical wire bytes.

**The arena** ([Arena/README.md](Arena/README.md)) is the workload with a game in it: bots, shots, collisions and lives by
the same whole-number rules in every solution, chosen with `arena:256,1024` as the object counts. What follows is of
`held-input-v3`, which plain counts choose and which measures prediction with next to no game.

There are no rigidbodies, rendering, per-tick queries, or gameplay allocations. This isolates
prediction/state machinery from expensive physics. It is a command-accumulation microbenchmark,
not a character controller; physics and continuously integrated movement need their own workloads.
Every client owns at least one object. Objects are distributed round-robin over connected clients.
Object populations are fixed independently of connection count.

| Adapter | Native path | Prediction scope |
|---|---|---|
| PurrNet Framework | `SimulatedIdentity`, `[Simulate]`, `IInput.Sample`; native code | Every object: deterministic world rollback, inputs on the wire |
| Photon Quantum 3 | Qtn component and `input`, `SystemMainThreadFilter`, `CallbackPollInput`; its default rollback policy and no checksums, as its manual has a release build | Every object: deterministic world rollback, inputs on the wire |
| PurrDiction | `PredictedIdentity<INPUT, STATE>`, `GetFinalInput`, `Simulate`; `FullPrediction` | Every object participates in world prediction/replay |
| PurrDiction owned (optional `purrdiction-owned`) | Same API and source revision; existing `PredictedIfOwned` policy | Owned objects predict and replay; remote objects run verified `ServerRelay` ticks |
| FishNet | `TickNetworkBehaviour`, `[Replicate]`, `[Reconcile]`; prediction and state forwarding enabled | Owned objects and spectators process forwarded state/input |
| FishNet owned (`fishnet-owned`) | The same, state forwarding disabled; an unreliable `ObserversRpc` carries state every tick to those who don't own the object | Owned objects only |
| Fusion 2 | `INetworkInput`, `OnInput`, `[Networked]` state, `FixedUpdateNetwork`; dedicated `GameMode.Server`; a 128 MiB heap; `SetIsSimulated` on proxies | Every object |
| Fusion 2 owned (`fusion-owned`) | The same without `SetIsSimulated`, which is Fusion's default | Objects with input authority; proxies receive networked state |

Fusion's Shared Mode is deliberately excluded. It has a different authority model and does not
exercise this server-authoritative rollback/resimulation path. FishNet's state forwarding is
explicitly enabled in the generated prefab. These scopes are reported alongside results; a
solution doing less speculative world work cannot be described as performing the same service
just because its CPU number is smaller.

Quantum has no server that runs the game: Photon's relays inputs. The harness's server peer is a
client with no player that only watches the match, to give the reference state. It has no server
row, rather than a zero.

Input distribution also follows each native API. Fusion, Quantum and the Framework collect one 12-byte command per
player per tick in `OnInput`; all of that player's input-authority pawns consume that stream.
PurrDiction and FishNet collect a command separately for each owned pawn. Pawns use the same
command generator, but input record counts are not normalized across adapters. This workload
does not compare independently controlled objects or establish equal input-processing work.

Include `purrdiction-owned` in the `solutions` input to measure that existing policy separately.
It has its own player artifact, solution name, policy provenance and report rows, so its results
cannot be pooled with `purrdiction`. The default matrix keeps the full-world case. The owned
variant is closer to Fusion's input-authority scope, but still executes verified remote simulation;
it does not make the adapters identical or measure interactions between predicted objects.

Replay counters also have native meanings: PurrDiction `isReplaying` includes verified, gap,
and speculative passes; FishNet uses `ContainsReplayed`; Fusion uses `IsResimulation`;
the Framework counts predicted ticks run again after a wrong guess, without the confirmed tick each starts from.
Quantum counts a simulated tick whose number has already been reached, including verified ticks.
The client report averages each peer's replay calls divided by its forward calls. It shows the mean
unconfirmed lead and the final input delay separately. Missing counters stay unavailable.
PurrDiction additionally exports its existing pass telemetry, replay depth, batch sizes, and
timings. Restore deltas from FishNet are **not visual correction errors**: restoring an older
tick changes state even when prediction was correct. Unsupported metrics stay unavailable.

## Measurement and validation

Each case uses fresh dedicated-server and client processes. The launcher waits for the server
to listen before starting clients, including waiting for Fusion's cloud room to exist. All
peers must receive the complete object population before an HTTP readiness barrier releases
warmup. Control traffic is outside timing; there is no coordinator polling during measurement.

Every process collects its own wall-clock window after warmup (three seconds by default) and a full GC.
The workflow's `warmup_seconds` input can use 20 seconds to measure filled histories separately
from startup growth; compare all adapters with the same warmup and sampling duration.
The suite reuses the established load sampler for whole-process CPU (Linux process clock or
Windows `GetProcessTimes`, summing all threads), frame distributions,
managed heap, allocations/GC and Linux RSS. Harness and diagnostic overhead is included.
Development mode and scripting backend are recorded. The frame cap is 60 fps, so frame time
includes pacing; use process CPU and native work counters to investigate cost. Exact allocation
counters depend on Unity availability; the sampler marks heap-growth estimates explicitly.
Peak RSS and interface counters remain unavailable in Windows runs. Older Windows reports
without a CPU availability flag keep CPU marked unavailable.
FishNet's native server/client frame-rate settings are set to 60, and the common harness
reasserts the cap before warmup and timing. Changing that cap or losing the native connection
during measurement fails the case.

After sampling, clients stop creating new commands but keep supplying their final command to
the native input path. A second barrier ensures every peer has stopped, followed by five seconds
of settlement. In the arena a client that fell
behind has up to a minute more to come to the server's last tick and hash, and `settledSeconds` in its
report says how long it took. Every object's exact final state must equal server authority, indices must be
unique and complete, ownership must cover every object exactly once, all inputs must be active,
and every client must have exercised owned forward prediction during timing. Networking stays
alive until all peers have captured their snapshots. Failed processes, missing reports, incomplete
windows, wrong tick rates, and failed state convergence exclude the case from result tables.

Client metrics average peers within each run, then use the median across fresh-process repeats.
Different source hashes, hardware metadata, build modes or scripting backends are not pooled.
Raw data retains each peer and repeat, including source provenance and native diagnostics.

## Current environment limits

The initial workflow runs the server and clients on **one runner**. Cases are sequential, but
processes within a case share hardware. This is useful for diagnosing a change under matched
conditions; client contention can influence results. Use the same fixed runner for comparisons.
The workflow shares the replication suite's concurrency lock to prevent concurrent measurements
on a dedicated runner.

PurrDiction and FishNet use loopback; Fusion uses Photon Cloud in the requested region, with the
existing project's Photon app settings and CCU limits. Without `--rtts` there is no artificial delay,
jitter or loss. Route differences influence replay volume, so do not turn these CPU
numbers into an unconditional ranking. Raw interface counters are host-wide loopback totals,
not per-process on-wire bandwidth, and do not include Fusion's cloud traffic.
The raw PurrDiction `rttMs` field is currently an unavailable zero placeholder; it is not an
RTT measurement and is not used in the comparison report.

Next useful extensions are isolated server/measured-client runners, comparable delay/jitter/loss
profiles, input latency and presentation-error instrumentation, colliding rigidbody workloads,
large/history-owning states, spawn churn and outage recovery. PurrDiction's existing full physics
benchmark is a separate diagnostic source; it must not be scored against this math-only workload.

PurrDiction also exports `memoryDiagnosticJson` after the measured window. It counts the
benchmark pawns' predicted, verified, and input history slots, live entries, and backing-array
payload bytes. This excludes array/object headers, owned payloads, framework statics, and
native memory; it is not a whole-heap census. An unavailable census reports its error instead
of treating missing reflection metadata or an empty population as zero memory.
The optional `hierarchy` section separately counts hierarchy history arrays and the unique
piece/deletion lists retained by those histories, including their list capacities. List slots
are reported separately from array payload bytes and are not a whole-heap estimate.

For a retained-heap investigation, add `--memory-snapshots` to a local launcher command.
It captures server and client-1 `.snap` files after measurement, input shutdown, and final
state capture, with a full collection first. Players keep networking alive until those
captures finish. Open the files in Unity's Memory Profiler; timing and heap figures in the
report were recorded before capture. The launcher rejects missing captures and older
players that ignore the request. Ordinary runs do not request snapshots.

## Results

Live prediction report (separate from the replication page): **https://purrnet.github.io/unity-netcode-benchmark/prediction/** (`docs/prediction/latest.json`, `docs/prediction/latest.md`).

The Framework's own repository is private. What its player is built from, its Unity package and its
Linux compiler, is a release of this repository for each version measured (`framework-v0.41.0`), which
the workflow's `framework_release` names. Every player of one comparison uses the same Unity version
and runs in the same job.

## Round trips, loss and traffic

`--rtts 0,67,133,267` puts a UDP link of the harness's own (`prediction-link.py`) between each client
and the server. It delays each way by half, drops `--losses` percent each way, and counts the
datagrams and bytes of the measured window. 67, 133 and 267 ms are 4, 8 and 16 ticks at 60 Hz.

Photon's cloud has no place for that link. Quantum's client measures how far its region is, adds what
is missing of the round trip with Photon's own network simulation, and counts its own traffic. A
region further away than the round trip asked for fails the case; at `0` nothing is added, and the
raw `matchWindowJson` has the distance as `naturalRttMs`. Photon's delaying takes about 16% of a core itself, with
100 objects as with 1,000, so the report shows Quantum's CPU only at `0`. Fusion runs without `--rtts` only.

## Many clients

**Prediction Scaling Benchmark** (`.github/workflows/prediction-scale.yml`) goes to 99 clients, which no one
machine can run: the server runs on `bench-server`, the AWS machine in Stockholm that the replication benchmark's
servers run on, and the clients are spread over GitHub's (`per_machine`), joined by Tailscale. It takes the players of a **Prediction Benchmark** run made with `build_only`.
That workflow starts it too, with the runner `fleet` or `fleet-1` (one client per machine).
For a quick comparison after a Framework change, set `reuse_run` to its new build and `purrdiction_run` to a
previous build with the same Unity version and workload. Both the server and clients take PurrDiction from
that build and run the selected players on the same machines. Use `arena:1024` for one size.

- The server's player has four CPUs and 8 GiB of memory there, as the replication benchmark's, so its CPU is comparable
  between runs. The clients' is not: GitHub gives whichever machines it has, and one is two or three times another's speed.
  Compare clients by a case's average, and only within a run. `server_runner` puts the server on another machine.
- Objects grow with the players: `objects_each` is how many each client owns.
- Cases run one after another, from few clients to many. A solution none of whose repeats finished with fewer
  clients isn't tried with more, and the report says so: that is its ceiling here.
- `Machine %` in the report is the busiest machine's use of its processors. Near 100% the machine held its
  players back, so run fewer clients on each. On `bench-server` it's the fuller of the player's four CPUs and the
  others, which carry its network.
- `rtt` is the whole round trip: GitHub's machines are far from the server, so before each case a machine measures how far
  the server's is and its clients' links add only the rest. The report says how far they were, and raw `distances`
  has each machine's. Runs before 2026-12-14 added all of `rtt` to that distance.
- Fusion and Quantum have no link: before each of their cases the players say how far they are from where they meet
  (Photon's servers in `region`, or Fusion's server where a client reaches it directly), and Linux' `netem` delays what
  the machine sends by the rest of `rtt`. That is in no player's processor time. An empty `rtt` adds nothing anywhere.
- Choose an `rtt` every machine is nearer than: GitHub's were 99 to 164 ms from `bench-server` (2026-12-14), so 170.
  The report says when some were further.
- Quantum's server peer counts as one of the Photon App's players online.
- A server that uses more than its memory, or leaves its machine less than 1 GiB, ends its case, which the report says. One machine of
  clients keeps a copy of the server's results, so a lost server costs only the case it was in and those after it.
- The raw data keeps the final state of the server only, once every client's was found equal to it.

`prediction-fleet.py` does it, and `test-prediction-fleet.py` tests its loops.

## Local runs

`prediction-build.py` prepares and builds one solution. The Framework also needs its source, the
PurrNet it rides on and a `purr` built from that source; its tick rate is part of its build.

```powershell
$unity = 'C:/Program Files/Unity/Hub/Editor/6000.3.29f1/Editor/Unity.exe'
python .github/scripts/prediction-build.py quantum --editor $unity
python .github/scripts/prediction-build.py fishnet --editor $unity
python .github/scripts/prediction-build.py purrdiction --editor $unity --prediction-source C:/path/to/PurrDiction
python .github/scripts/prediction-build.py framework --editor $unity --framework-source C:/path/to/framework --purrnet "https://github.com/PurrNet/PurrNet.git?path=/Assets/PurrNet#v1.27.0-beta.1" --purr C:/path/to/purr.exe
$env:PREDICTION_QUANTUM_APP_ID = '<App ID of a Quantum 3 app>'
python .github/scripts/prediction-bench.py --solutions framework,purrdiction,quantum,fishnet --clients 4 --ticks 60 --objects 100,1000 --rtts 0,67,133 --seconds 30 --warmup 20
```

On Windows 11 a process with no window has its timers slowed, to about 34 frames a second. The players
turn that off for themselves (`WindowsTimers.cs`), as a server's frames would otherwise be fewer than
its ticks.

For numbers to keep, add `--max-other-cores 1.5`. Each case then waits for ten quiet seconds, and is
measured again (up to five times) when everything but its players used more than that during its
window. Every case records what the rest of the machine used in `machine.json`, limit or not.

The steps apart:

Generate projects without modifying the replication projects. PurrDiction needs a source checkout;
its runtime, editor and codegen are copied with existing Unity GUIDs and its declared PurrNet
dependency. FishNet and Fusion use the vendored implementations. Git package dependencies are
pinned to the existing lockfile commits; generated projects never follow an unrelated mutable
dependency while resolving packages. All generated folders are ignored by git.

```powershell
python .github/scripts/prediction-prepare.py purrdiction --output prediction-projects/purrdiction --prediction-source C:/path/to/PurrDiction
python .github/scripts/prediction-prepare.py fishnet --output prediction-projects/fishnet
python .github/scripts/prediction-prepare.py fusion --output prediction-projects/fusion
```

Build each generated project with Unity in batch mode, using
`-executeMethod PredictionBench.Editor.PredictionBenchBuild.BuildWindows` and
`-buildOutput <repo>/prediction-players/<solution>/PredictionBench.exe` (`-devBuild` enables
development mode). Linux uses `BuildLinux` and an extensionless `PredictionBench` player with
IL2CPP. The generated scene and prediction prefab are authored by the editor build method.
Project generation refuses to overwrite an existing generated project.

```powershell
python .github/scripts/prediction-bench.py --dry-run
python .github/scripts/prediction-bench.py --solutions purrdiction,fishnet,fusion --clients 1,2 --ticks 20,60 --objects 32 --seconds 10 --repeats 3
python .github/scripts/prediction-report.py prediction-results prediction-report
python .github/scripts/test-prediction-bench.py
```

For a quick functional smoke run use one client, eight objects, one repeat and a two-second
window. That verifies integration and convergence, not comparative performance. Each invocation
gets a unique results folder and preserves earlier runs. The default workflow runs 108 cases.

Detailed native pass telemetry defaults to on in development players and off in release
players when launched with `auto`. The workflow defaults to `off` for comparisons.
Use `--diagnostics on|off|auto` (or the workflow's `diagnostics` input) to override
it. The player records the effective mode; explicit requests fail validation if an older
player ignores them. Reports keep on, off, and unrecorded legacy modes in separate groups.
Gameplay counters and final-state validation remain active in every mode. Use diagnostics
off for cross-adapter CPU/memory comparisons, and on for investigating PurrDiction passes.

Counter initialization is outside the CPU/wall measurement window. Raw `load.setupWallSeconds`
records that setup duration separately. Builds made before this change include setup in
their sampled clocks, so compare revisions built with the same harness version.
Warmup, the sample deadline, and CPU denominator use one monotonic
clock (`CLOCK_MONOTONIC` on Linux, Stopwatch on Windows). Raw `load.wallClock` identifies it;
`load.unityWallSeconds` and `load.stopwatchWallSeconds` separately record those elapsed times
to expose clock disagreement.
Frame intervals are Unity's unscaled frame-start deltas, so work placement within a frame does
not register as frame time.

Each case also saves `host.json` before launching players and after they exit: available CPU
model names, reported MHz, Linux scheduler counters (including steal), VM boot ID and clock
source. The manifest includes an initial host snapshot. These optional diagnostics cover the
whole case, including startup and warmup; they do not represent the player timing window and
are never used to normalize scores. Missing host counters remain unavailable.

For native CPU investigation, dispatch the same workflow with `profile_run` set to an existing
player-build run, one `solutions` adapter, one client/tick/object count, `seconds=50`, and
`warmup_seconds=20`. It samples the server and first client's main threads after warmup.
Set `profile_all_threads=true` to sample every thread in each process instead. The capture
also reports per-thread CPU time over the sampling interval, identifies newly observed and
exited threads, and excludes exited threads from CPU deltas when their final counters are
unavailable. Per-thread sample counts are reported separately: compare their coverage with
CPU counters before interpreting aggregate stack percentages as CPU-time shares.
It checks matching ELF symbol build IDs and uploads `prediction-native-profile` with raw stacks,
workload validation, and a summary of Unity frame-wait samples. Missing frame-wait symbols
produce an unavailable percentage. These sampled runs carry a diagnostic marker and have
their own artifact; they do not produce a comparative performance report.

Primary references: [PurrDiction](https://purrnet.gitbook.io/docs/client-side-prediction),
[FishNet prediction](https://fish-networking.gitbook.io/docs/guides/features/prediction),
[Fusion client-server input](https://doc.photonengine.com/fusion/v2/manual/input/player-input),
and [Fusion Shared Mode input](https://doc.photonengine.com/fusion/v2/manual/input/shared-mode-input).
