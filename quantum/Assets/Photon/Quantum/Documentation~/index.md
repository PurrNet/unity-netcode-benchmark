---
title: QUANTUM (UNITY) Quantum 3 Documentation Package
source: https://doc.photonengine.com/quantum/v3/
product: quantum
version: v3
current: true
language: en-us
generated: 2026-11-16T15:26:42Z
pages: 188
---

# QUANTUM (UNITY) Quantum 3 — Documentation Package

## Read This First

This is the offline Markdown copy of the Photon Quantum 3 manual. Quantum is a deterministic predict/rollback ECS engine for online multiplayer Unity games.
Inside a Quantum SDK project, read `Assets/Photon/Quantum/AGENTS.md` first: it has the project rules, where code goes and the top gotchas.

Each page mirrors the online manual: `<path>.md` here is `https://doc.photonengine.com/quantum/current/<path>` online.
`version.txt` records when this copy was exported.
The pages describe Quantum 3.0. For the 3.1 SDK, also read [What's New in 3.1](getting-started/whats-new/whats-new-3.1.md) and the [3.1 Migration Guide](getting-started/migration-guide/migration-guide-3.1.md).

### The model in five lines

- Game state is declared in `.qtn` files (components, structs, input, signals, events); CodeGen turns them into C# that is accessed through the `Frame`.
- Logic lives in stateless systems that receive the `Frame`; all state lives in the `Frame`, because any frame can be rolled back and re-simulated.
- Simulation code uses `FP`, `FPVector2`, `FPVector3` and `FPMath`. `float`, `Vector3` and `UnityEngine` APIs are not allowed there.
- Input is sent every tick, Commands carry occasional actions, and Events go from the simulation to the Unity view, never the other way.
- Unity only renders the simulation (entity views) and polls input; it never owns game state.

### Core pages

Read the relevant page before you implement a feature.

- [Quantum Intro](quantum-intro.md): what Quantum is and how predict/rollback works
- [Quantum Project](manual/quantum-project.md): the simulation assembly, the view layer, the CodeGen folders
- [DSL](manual/quantum-ecs/dsl.md): the `.qtn` language for components, structs, input, signals, events
- [Systems](manual/quantum-ecs/systems.md): system types, filters, the update loop
- [Components](manual/quantum-ecs/components.md): add, get and set components, singletons, component iterators
- [Fixed Point](manual/quantum-ecs/fixed-point.md): `FP` math and its precision limits
- [Frames](manual/frames.md): the Frame API, verified vs predicted frames, globals
- [Entity Prototypes](manual/entity-prototypes.md): data-driven entity templates
- [Input](manual/input.md): the input struct, polling it in Unity, bandwidth
- [Commands](manual/commands.md): occasional or data-heavy player actions
- [Player](manual/player/player.md): `PlayerRef`, `RuntimePlayer`, adding players
- [Events & Callbacks](manual/quantum-ecs/game-events.md): synced and non-synced events, subscribing from Unity
- [Assets in Simulation](manual/assets/assets-simulation.md) and [Assets in Unity](manual/assets/assets-unity.md): `AssetObject`, `AssetRef`, QuantumUnityDB
- [Entity View](manual/entityview.md): linking entities to Unity prefabs
- [Configuration Files](manual/config-files.md): RuntimeConfig, SimulationConfig, SystemsConfig, DeterministicConfig
- [Online Session](manual/game-session/starting-session.md): connecting, starting the runner, adding players
- [FAQ](getting-started/faq.md): desyncs, start delays, timeouts, latency simulation

### Subsystems

Read these when the task touches them.

- [Physics](manual/physics/overview.md), [Physics Callbacks](manual/physics/callbacks.md) and [Queries](manual/physics/queries.md): deterministic 2D/3D physics, collision signals, raycasts and overlaps
- [Navigation](manual/navigation/overview.md): navmesh agents and pathfinding
- [Maps](manual/maps/overview.md) and [Map Baking](manual/maps/map-baking.md): static colliders, map assets, when to re-bake
- [RNG Session](manual/rngsession.md): deterministic random numbers
- [Prediction Culling](manual/prediction-culling.md): skip far-away entities on predicted frames
- [Multithreading](manual/multithreading.md): task-based systems
- [Replays](manual/replay.md): recording and replaying sessions, the standard way to reproduce desyncs
- [Profiling](manual/profiling.md): task profiler, graph profilers, latency simulation
- [Testing](manual/testing.md): unit tests with the FrameEmulator, runner tests, replays as regression tests, desync debugging
- [Events vs Polling](concepts-and-patterns/events-vs-polling.md) and [Mispredictions and Entity Views](concepts-and-patterns/mispredictions-and-entity-views.md): view-side patterns
- [Optimizations](concepts-and-patterns/optimizations.md): reducing simulation cost

New to Quantum: follow the [Asteroids Tutorial](tutorials/asteroids/1-overview.md) once; it walks through the whole workflow.
Addons such as Bot SDK, KCC, Animator and Game Tags are separate downloads and are listed under Addons below.
Pages with a "not upgraded to Quantum 3.0 yet" notice still describe Quantum 2 details.

## The Complete Index

## Package Contents

> Markdown export of the QUANTUM (UNITY) Quantum 3 documentation from https://doc.photonengine.com/quantum/v3/ (en-us). This is the current version of QUANTUM (UNITY). The list below mirrors the documentation navigation, one line per page with its description; links point at the Markdown files in this package. Links to pages outside this package are absolute URLs into the online documentation.

- [Quantum Intro](quantum-intro.md): Quantum 3 documentation. Build lag-free competitive multiplayer in Unity with deterministic predict/rollback netcode, ECS architecture, and server authority.
- **Getting Started**
  - [SDK & Download](getting-started/initial-setup.md): Download the Photon Quantum 3 SDK and set up your first deterministic multiplayer project in Unity: install the package, add your App ID, and open the demo.
  - **What's New**
    - [Whats New 3.0](getting-started/whats-new/whats-new-3.0.md): Everything new in Quantum 3 vs Quantum 2: workflow changes, new APIs, Unity integration improvements, and how to migrate an existing project.
    - [What's New 3.1](getting-started/whats-new/whats-new-3.1.md): What's new in Quantum 3.1: exponential decay interpolation, table components, compound commands, a new PGS physics solver, LUT-less math, heap and simulator callback updates.
  - **Release Notes**
    - [Release Notes 3.0](getting-started/release-notes/release-notes-3.0.md): Every Quantum 3.0 release: new features, fixes, breaking changes, and upgrade notes, newest first. Includes SDK and Unity version requirements.
    - [Release Notes 3.1](getting-started/release-notes/release-notes-3.1.md): Every Quantum 3.1 release: new features, fixes, breaking changes, and upgrade notes, newest first. Includes SDK and Unity version requirements.
  - **Migration Guides**
    - [Migration Guide 3.0](getting-started/migration-guide/migration-guide-3.0.md): The migration package includes the latest 3.0 SDK and tools to upgrade a Quantum 2.1 project. The complete guide to migrate Quantum 2.1 projects to Qu
    - [Migration Guide 3.1](getting-started/migration-guide/migration-guide-3.1.md): The table lists the breaking changes from the 3.1 changelog and whether they require action when migrating.
  - [Frequently Asked Questions](getting-started/faq.md): Quantum 3 FAQ: answers on AppId setup, start delays, connection timeouts, debugging freezes, latency simulation, desync causes, FP math, and room reuse.
  - [Get Help](getting-started/get-help.md): Where to get help with Photon: troubleshooting docs, the community Discord server, and creating support tickets to reach the Photon team directly.
- **Tutorials**
  - **Asteroids**
    - [1 - Overview](tutorials/asteroids/1-overview.md): Welcome to the Quantum Asteroids Tutorial. In this step-by-step tutorial you will learn how to use Quantum to create a simple multiplayer game.
    - [2 - Project Setup](tutorials/asteroids/2-project-setup.md): Quantum 101 explains the initial steps required to setup a Quantum project. As a first step create a Photon account HERE if you don't have an account
    - [3 - Setting up a Scene](tutorials/asteroids/3-setting-up-a-scene.md): In part 3 of the tutorial, how to set up a basic scene and create entities with Quantum is introduced. The Quantum SDK comes with files to help you ge
    - [4 - Player Entity](tutorials/asteroids/4-player.md): In this part a player entity is created. It also provides instructions for writing gameplay code in Quantum. Create a new entity in the scene (Quantum
    - [5 - Player Spawning](tutorials/asteroids/5-player-spawning.md): With the player character entity created the next steps are spawning a player character for each player that joins the game and linking up the input o
    - [6 - Asteroids](tutorials/asteroids/6-asteroids.md): With the ship player entity ready the next step is to spawn in asteroids. Asteroids are spawned in waves each wave containing more asteroids. An asset
    - [7 - Boundaries](tutorials/asteroids/7-boundaries.md): At the moment, the ship and asteroids can move without bounds and leave the camera view. In the asteroids game when a ship or asteroid leaves the scre
    - [8 - Multiplayer](tutorials/asteroids/8-multiplayer.md): At this point the game is playable in single player mode by entering play mode in the AsteroidsGameplay scene. Turning gameplay like this into a high
    - [9 - Shooting](tutorials/asteroids/9-shooting.md): Currently, values like the acceleration and turn speed of the ship are hard coded into the AsteroidsShipSystem. A much better pattern is to put these
    - [10 - Collision Detection](tutorials/asteroids/10-collision-detection.md): Quantum is ECS based, so collision events are not per entity based but instead global signals that systems can listen to. A common pattern for perform
    - [11 - Where to go next](tutorials/asteroids/11-where-to-go-next.md): This tutorial established a foundation for creating a game in Quantum. However, there is much more to learn about it. This section recommends the next
  - [Video Tutorial](tutorials/video-tutorial.md): For a video tutorial for Quantum check out the Complete Course to Quantum 3 Stream:
- **Game Samples**
  - **Quantum Starter**
    - [Overview](game-samples/quantum-starter/overview.md): Quantum Starter is an entry-level game sample designed for testing and learning about Quantum, and enjoying multiplayer gameplay with friends and coll
    - [Getting Started](game-samples/quantum-starter/getting-started.md): Get started with the Quantum 3 Starter sample: requirements, download, running examples in the Unity Editor, Local Mode, controls, and desktop or web builds.
    - [Project Architecture](game-samples/quantum-starter/project-architecture.md): The project consists of three independent examples, organized in the following folder structure: Each example folder and the Common folder contains a
  - **Quantum Simple FPS**
    - [Overview](game-samples/quantum-simple-fps/overview.md): The Quantum Simple FPS game is a first-person shooter designed to provide an entry-level game sample with a straightforward code structure. Its primar
    - [Download](game-samples/quantum-simple-fps/download.md): The Quantum Simple FPS is built for PC and WebGL with Keyboard and Mouse input. To run the game, follow instructions in Starting The Game section.
    - [Starting The Game](game-samples/quantum-simple-fps/starting-the-game.md): The Quantum Simple FPS game can be started either through the startup scene with menu (Scenes/Startup) where players can navigate to various options i
    - [Architecture](game-samples/quantum-simple-fps/architecture.md): The main system responsible for controlling state of the game, player spawn, calculation of statistics and checking win conditions.
  - **Friendslop**
    - [Overview](game-samples/friendslop/overview.md): Quantum Friendslop is a Quantum 3 co-op physics sample with deterministic ragdolls in sync on all clients: grab, kick and throw friends and an enemy.
    - [Download](game-samples/friendslop/download.md): Download the Quantum Friendslop Unity project for Quantum 3.
    - [Getting Started](game-samples/friendslop/getting-started.md): Set up Quantum Friendslop with a Quantum and a Voice AppId, run the Game scene in the Unity Editor, learn the controls and test with several clients.
    - [Architecture](game-samples/friendslop/architecture.md): Quantum Friendslop project structure and code walkthrough: player movement, grab and kick, ragdolls, the enemy, level props and proximity voice chat.
  - **Platform Shooter 2D**
    - [Overview](game-samples/platform-shooter-2d/overview.md): The Platform Shooter 2D sample is provided with full source code and demonstrates how Quantum 3 can be used to create a fast and action-packed online
    - [Getting Started](game-samples/platform-shooter-2d/getting-started.md): Get started with the Quantum 3 Platform Shooter 2D sample: download, enable Quantum XY mode, play offline, set up an AppId and play online or with Unity MPM.
    - [Further Steps](game-samples/platform-shooter-2d/further-steps.md): This sample Unity project and source code can be used to dive into how a simple 2D multiplayer game is constructed with the Quantum SDK. This page wil
  - **Mini Golf**
    - [Getting Started](game-samples/mini-golf/getting-started.md): The Mini Golf Sample is a 2 player turn-based mini-golf game and implements several turn-based features. To run the sample in online multiplayer mode,
    - [Input](game-samples/mini-golf/input.md): To optimize bandwidth usage in turn base games, it is recommended to use Commands. A Command is only sent on request, whereas regular inputs at sent e
    - [Systems (game logic)](game-samples/mini-golf/systems.md): The systems in the Mini Golf Sample are split into two categories: Gameplay systems handle all game logic specific to the Mini Golf Sample.
    - [Assets](game-samples/mini-golf/assets.md): Quantum Assets are a feature for defining data-driven containers that end up as immutable instances inside an indexed database. The ConfigAssets asset
    - [Unity Integrations](game-samples/mini-golf/unity-integrations.md): The Mini Golf Sample also provides a number a scripts to facilitate smooth gameplay interaction and viewing in Unity. The CameraController handles the
  - [Karts](game-samples/karts.md): Quantum Karts demonstrates how to build an arcade racing game with a full race loop, AI opponents, powerups and more. The sample supports up to 12 kar
  - [Motor Dome](game-samples/motor-dome.md): The Quantum Motor Dome sample demonstrates an approach on how to build a free-for-all Snake-like sports game for up to 6 players, featuring hands-off
  - [Sports Arena Brawler](game-samples/sports-arena-brawler.md): The Quantum Sport Arena Brawler sample is a top-down 3v3 sports arena brawler. Pass the ball, punch opponents off of the arena, and score against the
  - [Twin Stick Shooter](game-samples/twin-stick-shooter.md): This sample is provided with full source code and demonstrates how Quantum can be used to create a top-down twin stick shooter game.
  - [Racer 2.5D](game-samples/racer-25d.md): This sample is provided with full source code and demonstrates how Quantum can be used to create an online retro racer 2.5D with capacity for 99 playe
- **Technical Samples**
  - **Quantum Essentials Sample**
    - [Overview](technical-samples/quantum-essentials-sample/overview.md): The Quantum Essentials technical sample showcases many of the entry-level capabilities of Photon Quantum. It is split into multiple folders, each cont
    - [View Framework Essentials](technical-samples/quantum-essentials-sample/view-framework-essentials.md): This sample highlights the use of Quantum's View Framework, which makes the integration between Quantum simulation and Unity view easy and flexible.
    - [Physics Essentials](technical-samples/quantum-essentials-sample/physics-essentials.md): This sample highlights the use of Quantum's Physics System in a basic playground with a rolling boll, controlled via physics forces, interacting with
    - [Quantum Assets Essentials](technical-samples/quantum-essentials-sample/quantum-assets-essentials.md): This sample explains the basic aspects of Quantum assets, which work similarly to Unity's Scriptable Objects, used to provide a data-driven pipeline t
    - [Inputs And Commands Essentials](technical-samples/quantum-essentials-sample/inputs-and-commands-essentials.md): This sample exemplifies the basic uses of Quantum's Inputs and Commands. Find here the manuals for Input and Commands For a detailed overview of the s
    - [Rng Session Essentials](technical-samples/quantum-essentials-sample/rng-session-essentials.md): This sample highlights the use of Quantum's RNG Session, which can be used to deterministically generate random numbers within the Quantum simulation.
  - [Bot SDK Sample](technical-samples/bot-sdk-sample.md): Sample project using the Quantum Bot SDK: behavior trees, HFSM, and utility AI for deterministic multiplayer bots, with editor tooling included.
  - [Quantum XR](technical-samples/quantum-xr.md): The Quantum XR sample shows how to build multiplayer VR with Quantum 3 on Meta Quest: rig position sync, hand prediction, physics grabbing and teleportation.
  - [Flow Fields Sample](technical-samples/flow-fields-sample.md): The simple example showcases only one moving unit in a static predefined map. The advanced example showcases multiple units with avoidance and final d
  - [Tilemap Pathfinder](technical-samples/tilemap-pathfinder.md): This sample demonstrates an implementation of a generic pathfinder system based on tiles which is simpler and cheaper than navigating on navmeshes and
  - [Brick Builder Sample](technical-samples/brick-builder.md): By default, a Quantum Map is created during edit or build time and, because it is a static asset, does not allow changes during run-time. Having the m
  - [Quantum Crazy Starter WebGL](technical-samples/webgl-asteroids.md): WebGL Asteroids sample for Quantum 3 built for the Crazy Games platform: CrazySDK integration, Unity Addressables to shrink build size, and multiplayer play.
  - [Waiting Room](technical-samples/waiting-room.md): In some games, players wait in a starting room before an actual gameplay session starts. Some users call this a lobby, but this differs from Photon's
  - [Boat Water Physics](technical-samples/boat-water-physics.md): Dynamic waves and buoyancy are a challenging feature to implement, specially because they involve matching both gameplay physics and visuals. This sam
  - [Voice Chat](technical-samples/voice.md): Quantum Voice Sample is a demo project that implements an integration with basic features from Photon Voice 2 and a Quantum basic game.
  - **Quantum Animator Sample**
    - [Overview](technical-samples/quantum-animator-sample/overview.md): This project demonstrates how Quantum can be used together with the Animator Addon to implement a game that explores deterministic animations. The cor
    - [Project Architecture](technical-samples/quantum-animator-sample/project-architecture.md): This page provides an overview of the project's overall structure. The game is designed around the idea that animation-driven motion is the central el
  - **Quantum Addressables**
    - [Overview](technical-samples/quantum-addressables/overview.md): This sample demonstrates how to ship a Quantum project's content through Unity Addressables instead of the default Resources/ folder. Quantum prototyp
    - [Tutorial](technical-samples/quantum-addressables/tutorial.md): In this tutorial you will reproduce the Quantum Addressables sample from a fresh Quantum project. The end result is a small multiplayer game with two
- **Addons**
  - **Bot SDK**
    - [Overview](addons/bot-sdk/overview.md): Bot SDK for Quantum 3 adds deterministic AI to your game with a visual editor in Unity: HFSM, Behaviour Tree and Utility Theory bots that fill or refill rooms.
    - [Hierarchical Finite State Machine](addons/bot-sdk/hfsm.md): Build AI agents in Quantum 3 with the Bot SDK Hierarchical Finite State Machine: states, transitions, decisions, events, hierarchy, HFSMAgent code and debugger.
    - [Behaviour Tree](addons/bot-sdk/bt.md): Behaviour Tree(BT) algorithms are popular in the games development field for building AI agents. Bot SDK's version of it is composed of:
    - [Utility Theory (Beta)](addons/bot-sdk/utility-theory.md): Utility Theory AI works by providing an architecture for decision making which is strongly based on mathematical modelling. When creating Utility Theo
    - [Shared Concepts](addons/bot-sdk/shared-concepts.md): Find here some concepts are the same for more than one Bot SDK AI model. On the HFSM editor, every State has a sub-graph inside of it. On the UT edito
    - [Blackboard](addons/bot-sdk/blackboard.md): The Blackboard is a very useful tool built as part of the Bot SDK core. It is a Quantum component which has the purpose of serving as a data storage w
    - [Snippets](addons/bot-sdk/snippets.md): Find here useful code snippets that can be used with Bot SDK. Sometimes it might be useful to have more than one AI agent component operating in the s
  - **Animator**
    - [Overview](addons/animator/overview.md): Quantum’s deterministic animator works by baking information from Unity’s Mecanim Controller. It imports many configurations such as the States, the T
    - [Installation](addons/animator/installation.md): Import the .unitypackage in the Unity project; Go to root EntityPrototype Game Object and add the script AnimatorMecanim: The basic API is similarly t
    - [Manual](addons/animator/manual.md): The QuantumEntityViewUpdater script is responsible for triggering the Animate callback on each entity with an AnimatorComponent attached. The entity m
  - **Game Tags**
    - [Overview](addons/game-tags/overview.md): Game Tags adds hierarchical, designer-friendly gameplay tags to Quantum entities: deterministic, rollback-safe and free of allocations while the game runs.
    - [Download](addons/game-tags/download.md): Download the Game Tags addon for Photon Quantum 3, check its Unity and Quantum requirements and follow its release notes from one version to the next.
    - [User Guide](addons/game-tags/user-guide.md): Set up Game Tags in Quantum 3, tag entities, query and change their tags, react to tag signals and use the editor tools to manage the project's tag database.
    - [Sample Project](addons/game-tags/sample-project.md): The Game Tags Playground is a top-down room where equipment, zones, effects and reactions grant, block and clear tags, with every entity's tags shown in play.
  - **Kinematic Character Controller (KCC)**
    - [Overview](addons/kcc/overview.md): The KCC is a 3D kinematic character controller addon with strong focus on player movement and interactions with the game world. It utilizes state-of-t
    - [Download](addons/kcc/download.md): Here you can download sample project which includes step-by-step explanations and several gameplay oriented examples. Download addon if you are updati
    - [Sample Project](addons/kcc/sample-project.md): The KCC comes with a full Unity project with examples, testing playground and handy code snippets to better understand how KCC works and to speed up o
    - [Getting Started](addons/kcc/getting-started.md): The easiest way to create custom character is to create a prefab variant from default KCC prefab: The KCC addon contains some pre-configured assets.
    - [Movement](addons/kcc/movement.md): Following equation is used to calculate desired position delta for single move step: Dynamic Velocity Kinematic Velocity External Delta
    - [Processors](addons/kcc/processors.md): KCC processors play a major role when interacting with KCC. KCC supports two interaction types: The KCCProcessor declares two important methods:
    - [Input](addons/kcc/input.md): To get perfectly smooth movement and camera, it is mandatory to apply input signal correctly. Following sections focus on camera look rotation based o
  - **Plugin SDK**
    - [Overview](addons/plugin-sdk/overview.md): The Custom Plugin SDK enables developers to create a custom Quantum server, test it locally and upload to an Photon Enterprise Cloud.
    - [Migration](addons/plugin-sdk/migration.md): The Quantum Plugin SDK 3.1 has to be used together with the Quantum SDK 3.1, a 3.0 plugin does not work with 3.1 clients. Upgrade the Unity project fi
    - [Setup](addons/plugin-sdk/setup.md): The Lib folder includes the Quantum dependencies required to compile and run the Quantum Photon Server plugin. Quantum.Deterministic.Plugin.dll, Quant
    - [Quantum Server API](addons/plugin-sdk/quantum-server-api.md): The plugin factory is used by the Photon Server to instantiate the plugin code for individual rooms. The base Photon Server class IPluginFactory2 is d
  - **Flow Fields**
    - [Overview](addons/flow-fields/overview.md): Flow Fields is a navigation technique suitable for large amounts of units with a shared destination on grid based games (for example RTS, Tower Defens
    - [Flow Fields Map](addons/flow-fields/flow-field-map.md): The FlowFieldMap is subdivided into smaller chunks named FlowFieldController. Each controller is subdivided into tiles. It is possible to setup more t
    - [Navigation](addons/flow-fields/navigation.md): Path calculations are split in two main steps: Every portal on the map is a node on the A* graph. Possible paths between two portals are represented a
    - [Systems and Tools](addons/flow-fields/systems-and-tools.md): The following systems are required to run FlowFields (listed in the same order as they are in SystemSetup) Tool which shows the A* graph used for navi
  - **Vehicle Physics**
    - [Overview](addons/vehicle-physics/overview.md): The Quantum Vehicle Physics Addon provides the foundational components necessary for developing stable and robust vehicle simulations within the Quant
- **Manual**
  - **Quantum ECS**
    - [DSL (game state)](manual/quantum-ecs/dsl.md): How to declare components, structs, and game state in Quantum's domain-specific language: qtn syntax, code generation, and integration with C# systems.
    - [Systems (game logic)](manual/quantum-ecs/systems.md): Writing gameplay systems in Quantum's ECS: system types, entity filters, the deterministic update loop, and system scheduling with code examples.
    - [Components](manual/quantum-ecs/components.md): Quantum 3 ECS components: define them in the DSL, add, get and set via Frame, use singletons, filters, FilterStruct and component iterators efficiently.
    - [Events & Callbacks](manual/quantum-ecs/game-events.md): Frame Events and Callbacks in Quantum 3: define events in the DSL, synced, nothashed, local and remote keywords, QuantumEvent subscriptions and core callbacks.
    - [Fixed Point](manual/quantum-ecs/fixed-point.md): Why Quantum replaces floats with FP fixed-point math to guarantee determinism across devices — FP types, operators, precision limits, and conversion.
  - [Animation](manual/animation.md): Two ways to animate in Quantum 3: poll game state and events from Unity into an Animator, or use the deterministic Quantum Animator addon for tick-precise sync.
  - **Assets**
    - [Assets in Simulation](manual/assets/assets-simulation.md): Define Quantum 3 data assets as AssetObject classes, reference them with asset_ref, use asset inheritance and polymorphism, and add dynamic assets at runtime.
    - [Assets in Unity](manual/assets/assets-unity.md): How Quantum 3 assets work in Unity: QuantumUnityDB, deterministic AssetGuids, AssetRef soft references, Addressables and Resources loading, runtime updates.
    - [Extending Assets for Unity](manual/assets/extending-assets.md): Quantum assets can be extended with Unity types that are not relevant for the Simulation like data for the UI (colors, texts, icons...).
  - [Cheat Protection](manual/cheat-protection.md): How Quantum's deterministic, server-authoritative model prevents common multiplayer cheats — and which attack vectors still need game-side handling.
  - [Commands](manual/commands.md): Send data to the Quantum 3 simulation outside the per-tick input flow with Commands: fire one-off player actions like purchases or spawns, fully deterministic.
  - [Configuration Files](manual/config-files.md): All Quantum configuration assets explained: SimulationConfig, DeterministicConfig, session and runtime configs — what each setting controls and safe defaults.
  - [Entity Prototypes](manual/entity-prototypes.md): To facilitate data driven design, Quantum features entity prototypes. A Quantum Entity Prototype is a serialized version of an entity that includes:
  - [Entity View](manual/entityview.md): Render Quantum 3 entities in Unity with QuantumEntityView: link each simulation entity to a GameObject prefab and keep visuals synced with the game state.
  - [Entity View Component](manual/entity-view-component.md): Bind Quantum entities to Unity view scripts with QuantumEntityViewComponent: lifetime callbacks, frame access, view contexts and scene view components.
  - [Frames](manual/frames.md): Verified and predicted frames in Quantum 3: how they relate to server-confirmed input, the frame API in simulation and view and custom Frame.User data.
  - **Game Session**
    - [Online Session](manual/game-session/starting-session.md): Start an online Quantum 3 session: connect with MatchmakingArguments and ConnectToRoomAsync, run SessionRunner.StartAsync, add players, handle plugin errors.
    - [Start UI](manual/game-session/start-ui.md): Quantum 3 StartUI: a prefab and scripts that add a simple connection menu to any scene, with QuantumStartUI, QuantumStartUIConnection and region dropdown.
    - [Async Extensions](manual/game-session/async-extensions.md): Use async/await with the Photon Realtime API: awaitable connect, matchmaking and operation calls built on C# Tasks - cleaner than callbacks, in SDKs v5 and up.
    - [Dashboard Configuration](manual/game-session/dashboard-configuration.md): Quantum 3 dashboard properties: block room and player properties, lobby property limits, room hide and close timers, snapshot timeouts and a security checklist.
    - [Reconnecting](manual/game-session/reconnecting.md): Reconnect to a running Quantum 3 game: detect disconnects, rejoin the room with PlayerTTL and the same UserId, then restart the QuantumRunner from a snapshot.
    - [Starting From Snapshot](manual/game-session/starting-from-snapshot.md): Quantum supports promoting a local simulation to an online simulation (SDK 3.0.5+). Local games, that are later promoted to online games, have to be s
  - [Input](manual/input.md): Define the Quantum 3 input struct in the DSL, poll it in Unity with CallbackPollInput, and optimize bandwidth with button types and encoded direction vectors.
  - [Materialization](manual/materialization.md): The process of creating an entity or component instance from a Component Prototype or Entity Prototype is called Materialization .
  - **Maps**
    - [Overview](manual/maps/overview.md): Quantum 3 maps are assets baked from Unity scenes that hold entity prototypes, static colliders and navmesh assets; learn the Map API, map entities and settings.
    - [Map Baking](manual/maps/map-baking.md): In Quantum, a map consists of two parts: the Unity Scene and the QuantumMapData. The Unity Scene is loaded when the map is loaded and contains the vis
    - [Dynamic Map](manual/maps/dynamic-map.md): Quantum 3 comes with a new map type called Dynamic Map in order to make the customization process of maps at runtime easier.
  - [Multithreading](manual/multithreading.md): Quantum's Task systems allows for both data parallelism (process a big batch of SAME TYPE OF data) and task parallelism (two different pieces of logic
  - [Multiplayer Play Mode](manual/mppm.md): Unity's new Multiplayer Play Mode can be easily used with Quantum 3. The Quantum sample menu provides communication between the master and virtual pla
  - **Navigation**
    - [Overview](manual/navigation/overview.md): Overview of the deterministic Quantum 3 navigation: navmesh import, pathfinding agents, avoidance, regions, off-mesh links and runtime navmesh baking.
    - [Building a Navmesh](manual/navigation/workflow-navmesh.md): Import a Unity navmesh into Quantum 3: bake setup with QuantumMapNavMeshUnity, import settings, serialize types, the navmesh grid and baking callbacks.
    - [Using Navmesh Agents](manual/navigation/workflow-agents.md): Create navmesh agents in Quantum 3 with NavMeshPathfinder, NavMeshSteeringAgent and NavMeshAvoidanceAgent: prototype and code setup, config and callbacks.
    - [Agent Avoidance](manual/navigation/avoidance.md): Quantum implements a variation of the collision avoidance technique called Hybrid Reciprocal Velocity Obstacles (HRVO). The NavMeshAvoidanceAgent comp
    - [Using Navmesh Off Mesh Links](manual/navigation/links.md): Bake Unity NavMesh Links into the Quantum 3 navmesh as off-mesh links, toggle them at runtime with regions, and customize agent traversal via signals.
    - [Regions](manual/navigation/regions.md): Quantum navmesh regions are pre-defined (edit time) areas of the navmesh that can be turned on/off or filtered per agent during runtime with very litt
    - [Custom Navmesh Generation](manual/navigation/customized-navmesh.md): Generate Quantum 3 navmeshes at runtime: share a baked navmesh between clients or bake deterministic NavMeshBakeData locally with the NavMeshBaker.
  - **Physics**
    - [Overview](manual/physics/overview.md): The Quantum physics engine is cross-platform, deterministic and fully supports Quantum's predict rollback model. This section covers 2D, 3D and 2.5D P
    - [Callbacks](manual/physics/callbacks.md): Handle physics collision and trigger callbacks in Quantum 3: enable callback types on your entities and implement the matching system signals to react.
    - [Collider and Body Components](manual/physics/collider-body.md): Add physics to Quantum 3 entities: PhysicsCollider makes dynamic obstacles and triggers, PhysicsBody lets the deterministic solver drive 2D or 3D movement.
    - [Continuous Collision Detection (CCD)](manual/physics/ccd.md): Continuous Collision Detection is used to make fast moving physics entities collide with other physics colliders instead of tunnelling through them.
    - [Kinematic Character Controller (KCC)](manual/physics/kcc.md): Move characters with Quantum's deterministic Kinematic Character Controller (KCC): prebuilt 2D and 3D controllers for steps, slopes, and platforms in Unity.
    - [Materials](manual/physics/material.md): Every PhysicsBody requires a PhysicsMaterial (a quantum data-asset). The PhysicsMaterial holds properties necessary for the physics engine to resolve
    - [Physics Performance & Optimization](manual/physics/physics-performance.md): Optimize Quantum 3 physics performance: profile the deterministic physics engine, cut collision and query costs, and keep the simulation smooth at scale.
    - [2.5D Physics](manual/physics/physics-25d.md): When using 2.5D Physics it is possible to add Height (or thickness) while still benefiting from most performance advantages available in the 2D physic
    - [Queries](manual/physics/queries.md): Deterministic physics queries in Quantum 3: linecasts, raycasts, shape overlaps and casts, QueryOptions filters, sorting, broadphase queries and CCD emulation.
    - [Physics Joints](manual/physics/joints.md): A physics joint is a connection between physics bodies that restricts movement. They are valuable in games as they allow for realistic movement, inter
    - [Shape Config](manual/physics/shape-config.md): The shape config holds information on a shape. It can be used to easily expose configuration options in the editor and streamline shape initialization
    - [Settings](manual/physics/settings.md): The Physics settings can be edited in the Map Asset associated with a Scene in its Quantum Map Data script, and in the Simulation Config Asset linked
    - [Static Colliders](manual/physics/statics.md): Adding static colliders to a Scene takes three simple steps: The Quantum static collider can also mirror the properties from a Unity collider. To do t
  - **Player**
    - [Player](manual/player/player.md): How players work in Quantum 3: player index vs PlayerRef, player slots and local players, adding and removing players with RuntimePlayer, and game start.
    - [Input & Connection Flags](manual/player/input-flags.md): The DeterministicInputFlags are used by Quantum to: It is possible to automate the checks by implementing PlayerConnectedSystem, for more information
    - [Replacement Bots](manual/player/player-replacement.md): It is often useful to let AI get the control over players' characters in one of two situations: In Quantum, the AI logic for such a feature is execute
    - [Local Player View](manual/player/local-player-view.md): It is often useful to get, in Unity scripts, a reference to the game object which represents the view of the local player (or players, as there can be
  - [Prediction Culling](manual/prediction-culling.md): Prediction Culling saves CPU time during quantum prediction and rollback phases by limiting which entities the predictor simulates. When enabled, only
  - [Profiling](manual/profiling.md): Profiling is generally a good tool for finding the relative performance between parts of code, and allowing developers to drill down to hot spots. But
  - [Quantum Project](manual/quantum-project.md): How a Quantum project is organized: the deterministic simulation assembly, the Unity view layer, code generation folders, and where your gameplay code lives.
  - [Replays](manual/replay.md): Save and play back deterministic Quantum 3 replays: set RecordingFlags, export replay files, run them with QuantumRunnerLocalReplay or the .Net runner.
  - [RNG Session](manual/rngsession.md): In a deterministic setting, the output will always be the same given the same input. However, there are some situations where one would want to introd
  - **Sample Menu**
    - [Sample Menu Customization](manual/sample-menu/sample-menu-customization.md): The sample menu comes bundled with the SDK and can be used as a starting point for creating customized menus. It gets replaced whenever an upgrade is
  - [Testing](manual/testing.md): Test Quantum simulation code with the FrameEmulator, run complete games with runners, use replays as regression tests and test multiplayer in the Unity Editor.
  - [Webhooks](manual/webhooks.md): Use Photon Quantum 3 webhooks to connect your game to a backend: server-side validation, saving match state, and anti-cheat through HTTP callbacks.
  - [WebGL](manual/webgl.md): Build Quantum 3 games for WebGL: performance tips, Release and IL2CPP builds, the LTO crash fix with sharp-zip-lib compression and WebSocket transport limits.
- **Concepts And Patterns**
  - [Baking Unity Animation Curves](concepts-and-patterns/animation-curves-baking.md): Even though Quantum's FPAnimationCurve already does a conversion between Unity's non deterministic type under the hood through the curves editor, some
  - [Change Worker Thread Count](concepts-and-patterns/change-worker-thread-count.md): By default, the simulation will attempt to use a total number of threads equal to the SimulationConfig.ThreadCount setting, including the main-thread.
  - [Frame Timer](concepts-and-patterns/frame-timer.md): Use the Quantum 3 FrameTimer and GameTimer structs for skill cooldowns, respawns, and periodic checks: start timers from frames, ticks or seconds, query running state and time left.
  - [Frustum Prediction Culling](concepts-and-patterns/frustum-prediction-culling.md): The snippet shows how to apply simple frustum culling to Quantum entities. Culled entities in Quantum will not be updated when simulating predicted fr
  - [EntityRef Hijacking](concepts-and-patterns/entityref-hijacking.md): EntityRef Hijacking is the term used for a known side-effect the predict-rollback model can have in the view. There are several moving pieces playing
  - [Events vs Polling](concepts-and-patterns/events-vs-polling.md): Reading information from the Frame when writing view code on Unity, to display relevant data to the user, is a common practice in Quantum games.
  - [Mispredictions and Entity Views](concepts-and-patterns/mispredictions-and-entity-views.md): Photon Quantum is a predict-rollback engine, which means that players' last inputs are usually repeated during Predicted frames, so that the local sim
  - [Optimizations](concepts-and-patterns/optimizations.md): Quantum, by default runs a full prediction and rollback loop for the entire game state. This means multiple simulation updates are simulated for each
  - [Pausing](concepts-and-patterns/pausing.md): Pausing is rarely utilized in online games due to it disrupting the experience for other players; however, in many games that offer local gameplay, th
  - [Multi-Client Runner](concepts-and-patterns/multiclient.md): Quantum's Multi-Client Runner is a powerful tool that allows multiple local players to play together in the same Quantum room. This tool is especially
- **Consoles**
  - [Overview](consoles/overview.md): How to develop with Photon on gaming consoles: credentials verification for PlayStation, Xbox and Nintendo Switch, plus access to SDK downloads and docs.
- **Gaming Circle**
  - [Samples Overview](https://www.photonengine.com/samples)
  - [Photon Circle Discord](gaming-circle/circle-discord.md): The Photon Circle Discord is the exclusive hub for Circle members: direct help from Photon engineers, announcements, and private team channels.
- **Reference**
  - [Create A Photon Quantum AppId](reference/create-quantum-appid.md): Create a Quantum 3 AppId in the Photon dashboard step by step and paste it into the Quantum Hub or the PhotonServerSettings asset in the Unity Editor.
  - [Glossary](reference/glossary.md): Plain-language definitions of every Photon term: room, lobby, CCU, master client, actor number, interest groups, regions, and more.
  - [Open Source Software at Photon](reference/open-source-software.md): Open source and third-party software used across Photon SDKs, Photon Server and the Photon Cloud backend, with license lists for each product.
  - [Photon Application Analytics](reference/counter-analytics.md): Track your Photon application with built-in analytics counters: CCU and more per region and timespan, with zoomable graphs in the Photon Dashboard.
  - [Regions](reference/regions-quantum3.md): The Photon Cloud provides low latency gaming globally by hosting servers in various regions. Clients get the list of regions from our Photon Name Serv
  - [API Reference](https://doc-api.photonengine.com/en/quantum/v3/index.html)
- **Video Tutorials**
  - [Beginner Guide](video-tutorials/beginner-guide.md): This page accompanies the Photon Quantum Tutorial: Beginner Guide to Deterministic Multiplayer in Unity video and explains how to install Quantum, set
  - [Data Driven Polymorphism](video-tutorials/data-driven-polymorphism.md): This page accompanies the Implement Different Weapons in a Multiplayer Game | Photon Quantum (Data-Driven Polymorphism) video and explains how to impl
  - [View Framework](video-tutorials/view-framework.md): This page accompanies the Photon Quantum Tutorial | View Framework & Entity Views Explained video and explains how Quantum entity views, entity view c
  - [Physics Colliders](video-tutorials/physics-colliders.md): This page accompanies the Photon Quantum Physics Basics #1 - Colliders, Physics Bodies & Layer Matrix video and explains the basic building blocks of
  - [Physics Collisions](video-tutorials/physics-collisions.md): This page accompanies the Photon Quantum Physics Basics #2 - Collisions, Triggers & Overlap Queries video and explains how to detect trigger interacti
  - [Quantum Assets](video-tutorials/quantum-assets.md): This page accompanies the Photon Quantum Assets Explained – Deterministic Data, AssetRefs & Unity Integration video and explains how Quantum assets ar
  - [Inputs Vs Commands](video-tutorials/inputs-vs-commands.md): This page accompanies the Photon Quantum Explained: Inputs vs Commands (Deterministic Multiplayer Guide) video and explains how player intentions are
  - [Rng Sessions](video-tutorials/rng-sessions.md): This page accompanies the Photon Quantum RNGSession Explained: Deterministic Randomness Without Desyncs video and explains how to generate random valu
  - [Prediction Culling](video-tutorials/prediction-culling.md): This page accompanies the Photon Quantum Prediction Culling Explained: Optimize Predict/Rollback Performance video and explains how to reduce the cost
  - [Profiling](video-tutorials/profiling.md): This page accompanies the Photon Quantum Profiler Explained: Find Real Performance Bottlenecks video and explains how to measure Quantum performance c
  - **Simple Brawler**
    - [Part 1](video-tutorials/simple-brawler/part-1.md): This page accompanies the Build a Multiplayer Brawler From Scratch (Part 1) - Photon Quantum 3.1 Simple Brawler Tutorial video and explains how to go
    - [Part 2](video-tutorials/simple-brawler/part-2.md): This page accompanies the Camera Follow, Animation & Data Assets - Photon Quantum 3.1 Simple Brawler Tutorial (Part 2) video and explains how to add a
    - [Part 3](video-tutorials/simple-brawler/part-3.md): This page accompanies the Ground Detection, Respawning & Spawn Points - Photon Quantum 3.1 Simple Brawler Tutorial (Part 3) video and explains how to
    - [Part 4](video-tutorials/simple-brawler/part-4.md): This page accompanies the Charged Dash Attack & Prop Spawning - Photon Quantum 3.1 Simple Brawler Tutorial (Part 4) video and explains how to spawn ph
