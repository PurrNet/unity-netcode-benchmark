---
title: Overview
url: https://doc.photonengine.com/quantum/v3/game-samples/friendslop/overview
product: quantum
version: v3
language: en-us
description: "Quantum Friendslop is a Quantum 3 co-op physics sample with deterministic ragdolls in sync on all clients: grab, kick and throw friends and an enemy."
timestamp: 2026-10-06
---

# Overview

![](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/friendslop/friendslop-banner.png)

- [**Download Page**](download.md): Download the Quantum Friendslop Unity project
- [**Getting Started**](getting-started.md): Step-by-step guide to run the sample in the editor and online
- [**Architecture**](architecture.md): Project structure and a code walkthrough of the key game systems


**Quantum Friendslop** is a co-op physics heavy game for up to 6 players, played in first person. Players can grab, carry and kick anything: from props, to other characters. Anyone hit hard enough falls down as a ragdoll that others can drag around. The objective is to knock the enemy off the map. The sample is for developers who want to build a physics driven game, with highlight to Quantum Ragdolls, physics joints, many interactable physics bodies, proximity chat with Photon Voice and a basic enemy implementation.

The ragdolls are the core of the sample. Every ragdoll is built with a set of Quantum entities with physics bodies held together by [physics joints](../../manual/physics/joints.md), simulated on all clients. Every limb takes part in the gameplay. Players can grab a body by any limb, drag it and interact with any other entity on the game.

![Gameplay](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/friendslop/friendslop-overview.webp)

*Gameplay*

## Features

- First person physics movement with sprint and stamina
- Deterministic ragdolls simulated in Quantum and in sync on all clients, with limbs that drive the gameplay
- A multitude of props featuring physics joints: door (hinge joint), bridge (spring joint), wrecking ball (character joint)
- Interactable physics objects such as boxes, bricks, chairs, barrels and so on
- Grab, carry and throw props and knocked down characters
- Kick with a forward lunge that costs stamina
- Enemy with a chase, knock down and throw state machine
- One simple game objective: throw the enemy off the map
- Stacked physics objects
- Proximity voice chat with wall occlusion using [Photon Voice](https://doc.photonengine.com/voice/v2/getting-started/voice-for-quantum.md)

## Third Party Assets

The **Quantum Friendslop** sample uses these third party assets, located in `Assets/3rdParty`:

- 100 CC0 SFX by [rubberduck](https://opengameart.org/content/100-cc0-sfx) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- Cursor Pack by [Kenney](https://www.kenney.nl) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- Fantasy Weapons and Apparel SFX Library by [Vehicle (Jan Schupke)](https://opengameart.org/node/48439) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- [Fat Hyper-Casual Stickman](https://sketchfab.com/3d-models/fat-hyper-casual-stickman-7f0bc55814ad4967963ad9815905d689) by [Deterome](https://sketchfab.com/Deterome) under [CC BY 4.0 license](https://creativecommons.org/licenses/by/4.0/), modified for this sample
- Foley Sounds by [Kenney](https://www.kenney.nl) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- Free Modular Low Poly Dungeon by [Raphael Gonçalves (Rgsdev)](https://www.patreon.com/rgsdev) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- Input Prompts gamepad glyphs by [Kenney](https://www.kenney.nl) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/), repacked into the keybind sprite sheet
- KayKit Character Animations by [Kay Lousberg](https://www.kaylousberg.com) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- KayKit Dungeon Asset Pack by [Kay Lousberg](https://www.kaylousberg.com) under [CC0 license](https://creativecommons.org/publicdomain/zero/1.0/)
- Standard Assets Characters animations by [Unity Technologies](https://github.com/Unity-Technologies/Standard-Assets-Characters) under [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license)
