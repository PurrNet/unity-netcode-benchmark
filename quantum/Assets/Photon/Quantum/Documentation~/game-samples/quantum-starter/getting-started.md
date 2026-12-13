---
title: Getting Started
url: https://doc.photonengine.com/quantum/v3/game-samples/quantum-starter/getting-started
product: quantum
version: v3
language: en-us
description: "Get started with the Quantum 3 Starter sample: requirements, download, running examples in the Unity Editor, Local Mode, controls, and desktop or web builds."
timestamp: 2026-07-21
---

# Getting Started

## Requirements

* Unity: 6000.0.44f1 or later
* Quantum 3 AppId, which can be created in the [Photon Engine Dashboard](https://dashboard.photonengine.com). For detailed instructions, see [How to create a Quantum 3 AppId](../../reference/create-quantum-appid.md).

Before diving into this sample, we recommend having a basic understanding of Quantum (see [Quantum 3 Intro](../../quantum-intro.md)) and completing the [Asteroids Tutorial](../../tutorials/asteroids/1-overview.md) first.

## Download

<table><thead><th>Version</th><th>Release Date</th><th>Download</th></thead><tbody><tr><td>3.0.5</td><td>Aug 07, 2025</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-starter-3.0.5.zip?pre=sp">Quantum Starter 3.0.5</a></td></tr><tr><td>3.0.2</td><td>May 05, 2025</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-starter-3.0.3.zip?pre=sp">Quantum Starter 3.0.2</a></td></tr></tbody></table>


## Running in Editor

To run the sample, set your *AppId* in the *Quantum Hub* window (menu *Window/Quantum/Quantum Hub*).

Each example within **Quantum Starter** is accessible via its own scene file, which can be opened and played directly. Alternatively, all examples can be launched from the **MainMenu** scene located at `/00_MainMenu/00_MainMenu`.

![Main Menu Scene](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/MainMenu.jpg)

Upon starting the game, a small game menu appears where players can enter a nickname or a session name (also known as a room name). Clicking the *Start Game* button will initiate a new game session, or connect the player to an already existing game.

![Game Menu](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/ThirdPersonCharacterMenu.jpg)

To play the game offline in *Local Mode*, enable the *ForceLocalMode* flag on the *UIGameMenu* GameObject in your chosen scene (for example, on the *UI/UIGameMenu* object in the *03_Shooter* scene).

![Local Mode](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/LocalMode.jpg)

## Gameplay Controls

- Use the `W`, `S`, `A`, `D` keys for movement.
- Use the `Shift` key for sprint and the `Space` key for jump.
- Use the mouse for looking around.
- Use `Left mouse button` for weapon fire *(only in the Shooter example)*
- Press the `Esc` key to open the game menu during play.

## Making a Build

The sample can be built for all desktop platforms (Windows, Mac, Linux) and web platforms. While it is possible to create a mobile version of the sample, please note that touch controls are not currently implemented.
