---
title: WebGL
url: https://doc.photonengine.com/quantum/v3/manual/webgl
product: quantum
version: v3
language: en-us
description: "Build Quantum 3 games for WebGL: performance tips, Release and IL2CPP builds, the LTO crash fix with sharp-zip-lib compression and WebSocket transport limits."
timestamp: 2026-11-06
---

# WebGL

Quantum supports multiple platforms, including WebGL, which comes with its unique challenges that developers must be aware of when working with it. This page provides a comprehensive list of these considerations.

## WebGL Performance

WebGL is a unique environment that presents certain limitations. In general, performance is expected to be lower compared to other platforms. Hence, it is crucial to test the performance of your application in WebGL builds and not just within the editor to ensure optimal performance.

When the `runInBackground` option is disabled in the Player Settings, the application will stop running when the player switches to another tab. If the tab remains inactive for an extended period, the client will disconnect and will require reestablishing the connection once the tab is brought back into focus.

Given the low performance of WebGL, it is recommended to use the **Quantum release libraries**.
Select the release libraries with `Tools > Quantum > Toggle Debug Dlls > Release`, see [Release And Debug Builds](quantum-project.md#release-and-debug-builds).
The Quantum debug libraries can be extremely slow on WebGL.

Older versions of Unity only support single-threading in WebGL builds, where the simulation is confined to the main thread and the ThreadCount setting in the SimulationConfig is ignored. Starting with Unity 6, multithreading was introduced as an experimental feature and can be enabled through PlayerSettings.

![WebGL Multithreading Setting](https://doc.photonengine.com/docs/img/quantum/v3/manual/webgl-muiltithread.png)

*WebGL Multithreading Setting*

> **Warning: Link Time Optimizations (LTO)**
> 
> There is a [known code-stripping issue](https://discussions.unity.com/t/trying-to-extract-a-gzipstream-in-webgl-release-build-crashes-the-webgl-player/924563) in the native LLVM build chain when building a WebGL project with LTO that can cause `RuntimeError: unreachable` errors in runtime when Quantum does compression.
> To avoid this issue, make sure your Quantum SDK is upgraded to the latest 3.0 or 3.1 release and include the [com.unity.sharp-zip-lib](https://docs.unity3d.com/Packages/com.unity.sharp-zip-lib@1.4/manual/index.html) package in your project.
> In Quantum 3.1 the package automatically defines `QUANTUM_ENABLE_SHARPZIPLIB` and Quantum compresses with `CompressionSharpZipLib` (see `Quantum.Compression`), add the define `QUANTUM_DISABLE_SHARPZIPLIB` to opt out.

### Stack Traces

To enhance WebGL performance in release builds you can turn off the stack trace of logs in Unity. Go to `Edit > Project Settings > Player > Other Settings` and scroll all the way down to `Stack Trace*` Set the stack trace of `Warning` and `Log` to `None`.

![Stack Trace Setting in Unity](https://doc.photonengine.com/docs/img/quantum/v3/manual/webgl-stacktrace.png)

*Stack Trace Setting in Unity*

## Async LUT Loading (Quantum 3.0)

> **Info**
> 
> Only applies to Quantum 3.0. Quantum 3.1 has no lookup table files, there is nothing to load.

Build size is a critical concern when working with WebGL. A significant portion of the Quantum package size comes from the lookup table [LUT](quantum-ecs/fixed-point.md) files, which can be loaded as Addressable assets to reduce the final build size. Follow the steps below to configure the LUT files as Addressables:

### Install Addressables

* Open `Window` > `Package Manager`.
* Locate `Addressables` and install it.

### Initialize Addressables

* Open `Window` > `Asset Management` > `Addressables` > `Groups`.
* Click on `Create AddressablesSettings`.

### Mark LUT Files as Addressables

* Move all files from `Assets/Photon/Quantum/Resources/LUT` to a folder outside of `Resources.`

![LUT Files](https://doc.photonengine.com/docs/img/quantum/v3/manual/webgl-lut-files.png)

*LUT Files*

* In the inspector, enable the `Addressable` checkbox.
* Repeat the same procedure for the `QuantumLookupTables` located at `Assets/QuantumUser/Resources`: move it outside of `Resources` and enable the `Addressable` checkbox in the inspector.

![LUT Files](https://doc.photonengine.com/docs/img/quantum/v3/manual/webgl-quantum-lookup-tables.png)

*LUT Files*

### Scripting Define Symbol

* Open `Edit` > `ProjectSettings` > `Player`.
* Make sure the correct platform tab is selected, `WebGL settings` in this case.
* Add the define `QUANTUM_ENABLE_ASYNC_LUT_LOADING` on `ScriptDefineSymbols` list.

![LUT Files](https://doc.photonengine.com/docs/img/quantum/v3/manual/webgl-compilation-symbols.png)

*LUT Files*

### Build Addressables Content

* Build the Addressables content with `Window` > `Asset Management` > `Addressables` > `Groups` > `Build` > `New Build` > `Default Build Script` before every player build, or enable `Build Addressables on Player Build` in the Addressables settings.
* Without a content build the player cannot load the LUT files at runtime.

## WebSockets

Browsers cannot establish direct UDP connections, so WebSockets over TCP are utilized instead. However, TCP's reliable and sequenced transfer protocol can negatively impact gameplay for players with poor network connections. To provide the best player experience, it is recommended to also offer the game as a download.

A warning that the application is switching to WebSockets may appear in the browser, but this can be safely ignored.

## Interactive Showcase

Below is a demonstration of a Quantum WebGL build which you can try right now on your web browser.

[Open](https://itch.io/embed-upload/13225748?color=333333)

Many more WebGL demos can be found in our [Itch.io page](https://photonengine.itch.io/).
