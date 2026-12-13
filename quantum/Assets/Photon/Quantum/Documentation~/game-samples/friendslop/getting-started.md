---
title: Getting Started
url: https://doc.photonengine.com/quantum/v3/game-samples/friendslop/getting-started
product: quantum
version: v3
language: en-us
description: Set up Quantum Friendslop with a Quantum and a Voice AppId, run the Game scene in the Unity Editor, learn the controls and test with several clients.
timestamp: 2026-10-06
---

# Getting Started

## Project Setup

1. Unzip the downloaded package and open it with Unity 6000.3.13f1 or later.
2. Create a Quantum 3 AppId following [Creating a Quantum 3 AppId](../../reference/create-quantum-appid.md).
3. Create a Photon Voice AppId following [Voice App Id](https://doc.photonengine.com/voice/v2/getting-started/voice-for-quantum.md#voice-app-id).
4. Open `Tools > Quantum > Find Config > Photon Server Settings` and paste the AppIds into the `App Id Quantum` and `App Id Voice` fields. The voice connection copies its settings from this asset, so the Voice AppId does not go into the `VoiceAppSettings` asset.

## Running the game

**To run the game in the editor:**

1. Open the `Game` scene at `Assets/Scenes/Game/Game.unity`.
2. Enter Play Mode. The connection menu of the [Start UI](../../manual/game-session/start-ui.md) opens.
3. Enter a player name and select a region. Enter a room name to create or join that room, or leave it empty to use random matchmaking.
4. Press the start button. The client connects, the menu closes and the player spawns in the dungeon.
5. If needed, press `Esc` to open the menu and press `Esc` again to return to the game.

**To run the game in a build:**

1. Make sure the `Game` scene is included in the Build Profile's scene list.
2. Create a game build and play.

The objective is mainly to explore the environment and to throw or kick the enemy off the map. The match keeps running after the objective is met.

![Connection menu](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/friendslop/friendslop-menu.png)

*Connection menu*

## Controls

**Keyboard and Mouse**

- `W` `A` `S` `D` or `Arrow Keys` - Move
- `Mouse` - Look
- `Space` - Jump, press repeatedly while knocked down to get up sooner
- `Shift` - Sprint
- `Left Mouse Button` - Kick
- `Right Mouse Button` - Grab and drop
- `M` - Mute and unmute the microphone
- `Esc` - Open and close the menu

**Gamepad**

- `Left Stick` - Move
- `Right Stick` - Look
- `South Button` - Jump, press repeatedly while knocked down to get up sooner
- `Right Trigger`, `Left Trigger` or `Left Stick Press` - Sprint
- `Right Shoulder` - Kick
- `Left Shoulder` - Grab and drop
- `D-Pad Up` - Mute and unmute the microphone
- `Start` - Open and close the menu
