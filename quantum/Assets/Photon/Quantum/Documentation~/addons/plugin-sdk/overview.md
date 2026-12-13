---
title: Overview
url: https://doc.photonengine.com/quantum/v3/addons/plugin-sdk/overview
product: quantum
version: v3
language: en-us
description: The Custom Plugin SDK enables developers to create a custom Quantum server, test it locally and upload to an Photon Enterprise Cloud.
timestamp: 2026-11-05
---

# Overview

## Overview

The Custom Plugin SDK enables developers to create a custom Quantum server, test it locally and upload to an Photon Enterprise Cloud.

Creating a Photon Enterprise Cloud involves additional costs. Please contact us for more information and for the Plugin SDK download permissions.

Common features of a custom Quantum plugin include:

- Running the simulation on the Photon server cloud for trusted game results
- Sending server snapshots to late-joining or reconnecting clients

> **Info**
> 
> Starting a local Photon Server is only supported on Windows.

## Download

### 3.1

To upgrade an existing 3.0 plugin see [Plugin SDK Migration To 3.1](migration.md).

<table><thead><th>Version</th><th>Release Date</th><th colspan="2">Download</th></thead><tbody><tr><td>3.1.0</td><td>Nov 05, 2026</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-plugin-sdk-3.1.0.zip?pre=sp">Quantum Plugin SDK 3.1.0</a></td><td><a href="/quantum/current/addons/plugin-sdk/overview#changelog">Release Notes</a></td></tr></tbody></table>


### 3.0

<table><thead><th>Version</th><th>Release Date</th><th colspan="2">Download</th></thead><tbody><tr><td>3.0.13</td><td>Aug 05, 2026</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-plugin-sdk-3.0.13.zip?pre=sp">Quantum Plugin SDK 3.0.13</a></td><td><a href="/quantum/current/addons/plugin-sdk/overview#changelog">Release Notes</a></td></tr><tr><td>3.0.10</td><td>Feb 10, 2026</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-plugin-sdk-3.0.10.zip?pre=sp">Quantum Plugin SDK 3.0.10</a></td><td><a href="/quantum/current/addons/plugin-sdk/overview#changelog">Release Notes</a></td></tr><tr><td>3.0.9</td><td>Dec 17, 2025</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-plugin-sdk-3.0.9.zip?pre=sp">Quantum Plugin SDK 3.0.9</a></td><td><a href="/quantum/current/addons/plugin-sdk/overview#changelog">Release Notes</a></td></tr><tr><td>3.0.3</td><td>Apr 28, 2025</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-plugin-sdk-3.0.3.zip?pre=sp">Quantum Plugin SDK 3.0.3</a></td><td><a href="/quantum/v3/addons/plugin-sdk/overview#build-55-apr-28-2025">Release Notes</a></td></tr><tr><td>3.0.2</td><td>Mar 04, 2025</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-plugin-sdk-3.0.2.zip?pre=sp">Quantum Plugin SDK 3.0.2</a></td><td><a href="/quantum/v3/addons/plugin-sdk/overview#build-50-mar-03-2025">Release Notes</a></td></tr><tr><td>3.0.1</td><td>Dec 13, 2024</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-plugin-sdk-3.0.1.zip?pre=sp">Quantum Plugin SDK 3.0.1</a></td><td><a href="/quantum/v3/addons/plugin-sdk/overview#build-49-dec-13-2024">Release Notes</a></td></tr><tr><td>3.0.0</td><td>Dec 09, 2024</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-plugin-sdk-3.0.0-44.zip?pre=sp">Quantum Plugin SDK 3.0.0</a></td><td><a href="/quantum/v3/addons/plugin-sdk/overview#build-44-dec-09-2024">Release Notes</a></td></tr></tbody></table>


## Changelog

### 3.1.0

#### Build 93 (Nov 05, 2026)

- Adding missing `plugin.config` to the package
- Fixing `Upgrade-Server.ps1` to work with new package folder structure
- Fixed solution compilation for sample projects

#### Build 92 (Oct 30, 2026)

- Removing the hive DLLs from the Lib folder packaging specs, reference them from `Photon.Server/LoadBalancing/Master/bin` instead
- Reorganized the `Quantum.Plugin.Shared.csproj.include`
- Removing the extra folder `deploy_win` in the Photon Server path, delete the folder manually after migrating
- Upgrading Photon Server SDK to `6.0.19.36800`
- Quantum custom server projects now run with `net10.0`

#### Build 88 (Oct 15, 2026)

- Changed default plugin location to `Photon.Server/deploy_win/Plugins/QuantumPlugin3.1/`
- Custom plugins that use the session context or run the server simulation must override `DeterministicPluginFactory.CreateSessionFactory()` (e.g. return `new ServerSessionFactory(new QuantumJsonSerializer(), runServerSimulation: true)`), requires the latest Quantum SDK
- The asset database and LUT files are loaded once per plugin factory instead of once per room, the will unload correctly with new Photon server coming out shortly
- The `DeterministicServer` constructors that take a session context or runner are obsolete, use the parameter-less constructor
- `DeterministicServer.Setup(IHost, IEventSender, IWebhookHost, Dictionary<string, string>)` is no longer virtual, override `Setup(..., object sessionFactory)` instead
- The obsolete `DeterministicPluginFactory.CreateDeterministicPlugin()` overload with an `IPluginLogger` parameter is no longer virtual, override the overload without logger
- `DeterministicServer.PluginLocation` is now static
- Fixed `ServerSimulationPercent` enabling the server simulation for the inverse percentage of rooms
- Fixed an issue that caused GameResults from different platforms to be detected as different results even if the decompressed JSON is identical
- Fixed an vulnerability that could cause the game results not be dispatched to the webhook
- Added `ForceSnapshotsForAllJoiners` mode (configurable via dashboard) to make all subsequent clients use snapshots even when arriving early

#### Build 85 (Aug 04, 2026)

- Added `ForceSnapshotsForAllJoiners` mode (configurable via dashboard) to make all subsequent clients use snapshots even when arriving early

#### Build 84 (Jul 16, 2026)

- Added support for Quantum server protocol version `3.1.0.0`
- Added game result response callback
- Fixed an issue in `RecvProtocolMessage_Command()` that could throw a null ref exception
- Change logging pattern to include the general topic `Quantum: `, all logs are emit through `Quantum.Log` now, the Photon `IPluginLogger` can still be used, but it's marked as deprecated
- Fixed an issue that caused the GameResult webhook to not include client AuthCookies
- Adding `ActorNr` and `AuthCookie` to the game result webhook client information

#### Build 81 (Feb 10, 2026)

- Enhancing `Error #53` error message
- Added dashboard variable to configure buddy snapshot timings: `SnapshotUploadTimeoutInSec`, `SnapshotDownloadTimeoutInSec` and `SnapshotCacheDurationInSec`
- Uploaded snapshots are cached longer now, effectively measuring the cache timeout against the time the upload completed instead of the actual tick, this will result in less snapshot upload request but slightly older snapshots

#### Build 77 (Feb 10, 2026)

- Added `plugin.config` to solution items which are copied when building any sample project to make it simpler to change the config
- The `DeterministicPlugin` can now change the `InputFlushMode` during runtime
- The `DeterministicPlugin` now has an `UpdateRateMs` property to dynamically override the server update rate per room
- Adding `InputFlushMode` dashboard property to configure the explicit message flush behaviour for input send to the client in order to optimize bandwidth by reducing UDP header sizes: valid options are `Default`, `Never`, 'Last' and 'Always'. Use 'Never' for lowest bandwidth, use 'Always' for highest fidelity

#### Build 66 (Dec 15, 2025)

- Added new command API `OnDeterministicCommand(DeterministicPluginClient client, DeterministicCommand command)` and `SendDeterministicCommand(DeterministicCommand command)`
- Fixed an issue that caused `Error #53` to have an obfuscated error description
- Updating server settings related to downloading snapshots in `PhotonServer.config` to better compare to the settings of the Photon public cloud

#### Build 63 (Oct 16, 2025)

- Added the `Quantum.Engine.dll` to the package lib folder

#### Build 62 (Oct 14, 2025)

- Upgrading Photon Server SDK to version: '6.0.19.34543`
  - Before upgrading, backup `plugin.config` and `*.license` then delete the `Photon.Server` folder
  - After unzipping, copy `PhotonHivePlugin.dll` and `Photon.Plugins.Common.dll` from the `Photon.Server\deploy_win\LoadBalancing\GameServer\bin` folder into the `Lib\` folder
  - Alternatively use the `Upgrade-Server.ps1` Powershell script inside the plugin folder with `-ZipPath C:\Users\Username\Downloads\Quantum-Plugin-SDK-3.1.0.zip`
- Fixed an issue that caused the game result webhook to be send for games that never started a game session
- Added the property `FailedOnCreate` to the `LeaveGameRequest` webhook to indicate that this client failed to create the room
- Replay streaming will be disabled after the ReplayChunk webhook returns an error
- Input or command flooding clients will be disconnected with `Error #22`


### 3.0.13

#### Build 86 (Aug 05, 2026)

- Added `ForceSnapshotsForAllJoiners` mode (configurable via dashboard) to make all subsequent clients use snapshots even when arriving early

### 3.0.10

#### Build 79 (Feb 10, 2026)

- Enhancing `Error #53` error message
- Added dashboard variable to configure buddy snapshot timings: `SnapshotUploadTimeoutInSec`, `SnapshotDownloadTimeoutInSec` and `SnapshotCacheDurationInSec`
- Uploaded snapshots are cached longer now, effectively measuring the cache timeout against the time the upload completed instead of the actual tick, this will result in less snapshot upload request but slightly older snapshots

### 3.0.9

#### Build 70 (Dec 17, 2025)

- The `DeterministicPlugin` can now change the `InputFlushMode` during runtime
- The `DeterministicPlugin` now has an `UpdateRateMs` property to dynamically override the server update rate per room
- Adding `InputFlushMode` dashboard property to configure the explicit message flush behaviour for input send to the client in order to optimize bandwidth by reducing UDP header sizes: valid options are `Default`, `Never`, 'Last' and 'Always'. Use 'Never' for lowest bandwidth, use 'Always' for highest fidelity
- Fixed an issue that caused the game result webhook to be send for games that never started a game session
- Added the property `FailedOnCreate` to the `LeaveGameRequest` webhook to indicate that this client failed to create the room
- Replay streaming will be disabled after the ReplayChunk webhook returns an error
- Input or command flooding clients will be disconnected with `Error #22`

### 3.0.3

#### Build 54 (Apr 25, 2025)

- Added a Powershell script to upgrade the plugin SDK
- Added `WebHookBaseUrlAllowList` dashboard and `RoomProperties.WebHookBaseUrl` to support user selected webhook urls using a key-value allow list on the server
- Added custom webhook timeout parameters and a customizable default webhook timeout using dashboard key `WebHookDefaultTimeout` (in miliseconds)
- Upgrading local Photon Server to version `6.0.14.33515`

### 3.0.2

#### Build 50 (Mar 03, 2025)

- Input deserialization errors caused by clients are now ignored, set `ClientInputExceptionTolerance` (default is 2) to define how many are ignored before disconnecting the client
- Custom plugins running on the cloud are using a more efficient native memory allocator
- Replaced the scheduled plugin fiber timer with an incremental timer, started at the end of an update which contributes to server stability
- Fixed an issue that prevented `MaxPlayerSlots` to be set correctly when selecting `-1` (unlimited) by webhooks
- The lobby restrictions are now less strict, max count from `3` to `20` and max string length from `64` to`128`, violations now fail the game creation instead of silently removing the properties
- Added a mapping from `PlayerRef` to client object using `DeterministicServer.GetClientForPlayer(PlayerRef)`

### 3.0.1

#### Build 49 (Dec 13, 2024)

- Fixed an issue that could cause the disconnect signal to be missing when replacing disconnected clients on the plugin
- Fixed an issue that would disconnect fast reconnecting clients before the session has started
- Removing `ActorNr` property from `Create` and `Join` webhooks because the ids are not know at this point

#### Build 39 (Dec 02, 2024)

- Added `ActorNr` and `AuthCookie` properties for all player related webhooks
- Added `UserData` to the `CreateGameResponse` webhook
- Added `IsInactive` to the `LeaveGameRequest` webhook
- Added a getter for `DeterministicPluginClient` objects on the `DeterministicServer` class
- Added the `RunServerSimulation` flag to the CreateGame webhook response to control running server simulation for particular games
- Added a new demo project that shows how to intercept and rewrite commands
- Changed the server simulation wrapper `DotNetSessionRunner` and moved responsibility to another interface implemented by `DotNetSessionContext` which is responsible to make the resource manager or command serialized accessible by custom plugins that do not run the simulation
- Renamed `DeterministicServer.ServerSimulation` to `SessionRunner`
- Deprecated the `DeterministicServer.ClientCount` property
- Fixed an issue that caused the game to stall after reconnecting into a single client online game using a RoomTTL
- Fixed an issue with server snapshots that caused disconnects with `Error #13: Snapshot request failed to start`

### 3.0.0

#### Build 44 (Dec 09, 2024)

- Fixed an issue that could cause the disconnect signal to be missing when replacing disconnected clients on the plugin

#### Build 38 (Oct 16, 2024)

- Fixed an issue that caused server commands to flip the player connected flag for disconnected players resulting in unwanted PlayerConnected signals

#### Build 37 (Oct 01, 2024)

- Fixed an issue that caused the GZipped replay chunks to be larger than necessary

#### Build 28 (Jul 16, 2024)

- Fixed an issue with missing dependencies

#### Build 26 (Jun 19, 2024)

- Remove starting Windows performance counter, will be replaced by something new

#### Build 24 (Jun 11, 2024)

- Added `DeterministicServer.OnDeterministicSessionCanStart` callback to stall the session start on the plugin

#### Build 21 (Jun 04, 2024)

- Initial release
