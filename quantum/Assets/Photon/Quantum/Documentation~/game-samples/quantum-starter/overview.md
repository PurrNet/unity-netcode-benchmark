---
title: Overview
url: https://doc.photonengine.com/quantum/v3/game-samples/quantum-starter/overview
product: quantum
version: v3
language: en-us
description: Quantum Starter is an entry-level game sample designed for testing and learning about Quantum, and enjoying multiplayer gameplay with friends and coll
timestamp: 2026-09-30
---

# Overview

![Quantum Starter](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/QuantumStarter.jpg)

- [**Download Package**](getting-started.md#download): Download the Quantum Starter sample Unity project
- [**Getting Started**](getting-started.md): Step-by-step guide to explore the sample gameplay and online modes


**Quantum Starter** is an entry-level game sample designed for testing and learning about Quantum, and enjoying multiplayer gameplay with friends and colleagues.

![Platformer Screenshot](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/Platformer.jpg)

The project consists of a series of small, independent examples. Each example has its own folder and namespace. Currently, there are three examples available:

- [Third Person Character](project-architecture.md#third-person-character)
- [Platformer](project-architecture.md#platformer)
- [Shooter](project-architecture.md#shooter)

Quantum Starter is designed with a simple approach and understandable code in mind. All scripts are thoroughly commented to aid understanding. It is therefore accessible for beginners while still respecting Quantum best practices. Test how everything stays butter-smooth even under poor networking conditions.

🕹️ Try Quantum Starter directly in your browser:

[Quantum Starter](https://itch.io/embed-upload/13540073?color=333333)

## Technical Highlights and Features

* Smooth networked character movement powered by our [Kinematic Character Controller (KCC)](../../addons/kcc/overview.md) addon
* Synchronized character animations across all clients
* Working with physics - triggers and rigid bodies (Platformer), raycasting (Shooter)
* Complete game loop with scoring and win conditions in Platformer example
* Simple connection menu for quick multiplayer start

## Photon Fusion Version Available

This Starter sample comes in three versions - this Quantum networking version and two Fusion networking versions (Host mode and Shared mode). To see the equivalent gameplay implemented with Fusion, visit the [Fusion Starter](https://doc.photonengine.com/fusion/v2/game-samples/fusion-starter/overview.md) sample. For help deciding between Quantum and Fusion for your project, check out [Photon Quadrant](https://doc.photonengine.com/fusion/v2/fusion-choose.md) or contact our support team.

## 3rd Party Assets

The Quantum Starter sample is built around several awesome third party assets:

- [Starter Kit 3D Platformer](https://github.com/KenneyNL/Starter-Kit-3D-Platformer) by [Kenney](https://www.kenney.nl/) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- [Starter Kit FPS](https://github.com/KenneyNL/Starter-Kit-FPS) by [Kenney](https://www.kenney.nl/) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- [Starter Assets: Character Controllers | URP](https://assetstore.unity.com/packages/essentials/starter-assets-character-controllers-urp-267961) by Unity under [Unity Companion License](https://unity.com/de/legal/licenses/unity-companion-license)

Please read the [UCL license terms](https://unity.com/de/legal/licenses/unity-companion-license) carefully before downloading and using the asset.
