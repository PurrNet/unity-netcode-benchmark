---
title: Profiling
url: https://doc.photonengine.com/quantum/v3/manual/profiling
product: quantum
version: v3
language: en-us
description: Profiling is generally a good tool for finding the relative performance between parts of code, and allowing developers to drill down to hot spots. But
timestamp: 2026-11-06
---

# Profiling

## Introduction

Profiling is generally a good tool for finding the **relative** performance between parts of code, and allowing developers to drill down to hot spots. But it's not useful for finding absolute performance measures, because profiling tools, especially Unity's, affect performance with their overhead.

The recommended performance analysis path is:

1. Measure simulation times, rendering times, etc. using a Quantum **Release** build (in `Tools/Quantum/Toggle Debug Dlls/Release`) and an **IL2CPP** Unity build with the **Quantum Graph Profilers** added to the game scene, to give overall numbers over time;
2. Make sure to set the `SessionConfig` `Checksum Interval` (`DeterministicSessionConfig.ChecksumInterval`) to zero, since running checksums have impact on performance. After measurements, feel free to increase the interval again if desired;
3. Then, with a rough idea of where to look (is it the simulation, is it rendering, etc.), follow up with a profiling session using the Unity Profiler or Quantum Task Profiler.

> **Info**
> 
> Keep in mind that a Quantum debug build can be 5x slower than a release build.
> As well as that a debug+mono build can be 10x slower that a release+il2cpp build.

## Unity Profiler

**Quantum 3.1**

Quantum performance stats are always integrated into the Unity Profiler, no initialization is required.

It is possible to add custom sections in the Quantum simulation code which will show up in the Unity profiler.
Create a `HostProfilerMarker` once and use its scope:

```csharp
static readonly HostProfilerMarker FooMarker = HostProfiler.CreateMarker("Foo");
static readonly HostProfilerMarker BarMarker = HostProfiler.CreateMarker("Bar");

using (FooMarker.Start()) {
  using (BarMarker.Start()) {
    // do work
  }
}
```

`HostProfiler.Start()` and `HostProfiler.End()` are obsolete and do nothing.

### Profiler Counters

Quantum adds the profiler category `Quantum` with the counters `Simulation Time`, `Frames Predicted`, `Frames Verified`, `Ping`, `Entities Created` and `Entities Destroyed`.
Add them to a custom profiler module in the Unity Profiler window to track them over time.

Create custom counters with `HostProfiler.CreateCounter<T>()`:

```csharp
static readonly HostProfilerCounter<int> SpawnCounter = HostProfiler.CreateCounter<int>("Spawned", HostProfilerDataUnit.Count, autoReset: true);

SpawnCounter.Add(1);
```

**Quantum 3.0**

Quantum performance stats are integrated into the Unity Profiler and are started by default inside the QuantumRunner script.

```csharp
Quantum.Profiling.HostProfiler.Init(..)
```

It is possible to add custom sections in the Quantum simulation code which will show up in the Unity profiler:

```csharp
HostProfiler.Start("Foo");
{
  HostProfiler.Start("Bar1");
  // do work
  HostProfiler.End();

  HostProfiler.Start("Bar2");
  // do work
  HostProfiler.End();
}
HostProfiler.End();
```



## Quantum Task Profiler

The Quantum Task Profiler is a custom and standalone graphical performance profiler for Unity similar to the Unity Timeline profiler.

It can run with debug and release Quantum dlls.

* Start the game
* Open `Tools > Quantum > Window > Task Profiler`
* Toggle the `Record` button

![](https://doc.photonengine.com/docs/img/quantum/v2/manual/profiler-taskprofiler.png)

### Remote Profiling

Similar to the Unity Profiler an app running on a remote device connects to the Unity Editor via UDP inside the **same** local network.

Make sure to configure the firewall of the machine running the Unity Editor to unblock UDP port 30000 and to disable rules that block every connection for a specific Unity Editor installation.

To enable it select the `QuantumEditorSettings` asset and toggle on `Enable Remote Task Profiler (current platform only)`. It will add the scripting define `QUANTUM_ENABLE_REMOTE_PROFILER` to the **current** selected build platform. The define has to exist for the build platform used to create a build that is profiled.

![](https://doc.photonengine.com/docs/img/quantum/v3/manual/profiling/profiler-remote-enable.png)

## Quantum Graph Profiler

The Quantum Graph profiler is a tool that can be integrated into a game scene to display game performance and network state graphs. This profiler is part of the Quantum SDK and can be found in `Assets\Photon\Quantum\Runtime\GraphProfilers`.

To install: Drag the prefab `QuantumGraphPrefabProfilers` into the scene or use the menu `Tools > Quantum > Profilers > Add Graph Profilers Prefab`.

To remove all graph profiler code, for example to reduce the build size, add the scripting define `QUANTUM_DISABLE_GRAPHPROFILER`.

### Real-Time Profiling

These runtime graphs help tracking the overall performance of the game and the Quantum simulation under various network conditions. The graphs and their values are based on the Unity update rate where each value equals the accumulated time/count/etc... in a single Unity frame.

**Quantum 3.1**

The `QuantumGraphPrefabProfilers` prefab shows these graphs, several of them combine multiple values in one graph:

- `Engine Delta Time`: equals `Time.unscaledDeltaTime` between Unity frames. Sometimes `Engine Delta Time` may not reflect the target FPS, to fix this set `QualitySettings.vSyncCount = 0`;
- `Update Time`: the Unity frame time split into update, simulation, render and user scripts time;
- `Simulation Time`: equals `QuantumRunner.Default.Game.Session.Stats.UpdateTime`, split into simulation, verified and predicted time;
- `Simulated Frames`: the verified and predicted Quantum frames simulated in a Unity frame;
- `Prediction`: how far the simulation is predicting ahead of the verified frame;
- `Network Activity`: the time since the last data transmission from the server;
- `Ping`: network peer round trip time (RTT);
- `Bandwidth`: the incoming and outgoing bandwidth in bytes per second;
- `Markers`: up to 8 custom boolean can track values using markers. Each marker is represented by unique color; by default `Red = input replaced by server` and `Orange = checksum calculated`.

Below the graphs a statistics panel shows the entity count and memory, the total and GFX memory, render statistics (batches, draw calls, triangles, set pass calls), the FPS and the simulated network conditions.

The folder also contains separate prefabs for single graphs, for example `Frame Time`, `Render Time`, `User Scripts Time`, `Predicted Frames`, `Verified Frames` and `GC`.

![Quantum Graph Profiler](https://doc.photonengine.com/docs/img/quantum/v3/manual/profiling/profiler-graph-profiler.png)

**Quantum 3.0**

The profiler offers graphs for:

- `Engine Delta Time`: equals `Time.unscaledDeltaTime` between Unity frames. Sometimes `Engine Delta Time` may not reflect the target FPS, to fix this set `QualitySettings.vSyncCount = 0`;
- `Frame Time`: all scripts logic including Unity internal and rendering, but excluding the wait for end of frame;
- `User Scripts Time`: the time to run `FixedUpdate()` + `Update()` + `LateUpdate()`;
- `Render Time`: equals time from last `LateUpdate()` until the end of render;
- `Simulation Time`: equals `QuantumRunner.Default.Game.Session.Stats.UpdateTime`;
- `Predicted Frames`: the amount of predicted Quantum frames simulated in a Unity frame equals `QuantumRunner.Default.Game.Session.PredictedFrames`;
- `Verified Frames`: the amount of verified Quantum frames simulated in a Unity frame;
- `Network Activity`: the time since the last data transmission from the server;
- `Ping`: network peer round trip time (RTT);
- `Markers`: up to 8 custom boolean can track values using markers. Each marker is represented by unique color; by default `Red = input replaced by server` and `Orange = checksum calculated`.

![Quantum Graph Profiler](https://doc.photonengine.com/docs/img/quantum/v2/manual/profiler-graph-profiler.png)



#### A Note on Markers

For better legibility, the markers graph is running 2x faster than the others. This can be adjusted via the `Samples` property on the Profilers prefab.

Multiple instances of `QuantumGraphProfilerMarkers` are supported:

1. Get an instance by name `var profiler = QuantumGraphProfilerMarkers.Get(GAMEOBJECT_NAME)`;
2. Call `profiler.SetMarker(INDEX)`;

#### Other tools

The real-time profiling tool also contains other (more basic) tools for:

- changing target FPS (`Application.targetFrameRate`); and,
- to simulate network conditions (lag, jitter, loss).

These are useful to quickly simulate different rendering speeds and bad networks. The effects can be seen immediately in graphs (predicted frames, simulation time, ...).

__N.B.:__ When simulating network loss, set values carefully. Use 1-3% to simulate loss on network and higher values to simulate local loss (e.g. bad connection to router behind 3 walls).
