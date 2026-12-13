---
title: Getting Started
url: https://doc.photonengine.com/quantum/v3/game-samples/mini-golf/getting-started
product: quantum
version: v3
language: en-us
description: The Mini Golf Sample is a 2 player turn-based mini-golf game and implements several turn-based features. To run the sample in online multiplayer mode,
timestamp: 2026-09-25
---

# Getting Started

> **Info**
>
> This page is a work in progress and could be pending updates.

## Introduction

![Golf Banner](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/golf/golf-banner.png)

*Golf Banner*

The **Mini Golf Sample** is a 2 player turn-based mini-golf game and implements several turn-based features.

![Golf Gampelay](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/golf/golf-gameplay.png)

*Golf Gampelay*

## Before You Start

To run the sample in online multiplayer mode, first create a Quantum AppId in the [PhotonEngine Dashboard](https://dashboard.photonengine.com/) and paste it into the `AppId` field in `PhotonServerSettings` asset.
Then load the `Menu` scene in the Scenes menu and press `Play`.

## Download

<table><thead><th>Version</th><th>Release Date</th><th>Download</th></thead><tbody><tr><td>3.0.14</td><td>Nov 06, 2026</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-mini-golf-3.0.14.unitypackage?pre=sp">Quantum Mini Golf 3.0.14</a></td></tr></tbody></table>


## Technical Info

- Unity: 6000.0.64f1
- Platforms: PC (Windows 10 / Mac) and Mobile (Android) and Web (WebGL)

## Highlights

### Technical Features

- Accurate turn control system (down to tick precision);
- Low bandwidth play/skip commands;
- Fair timer pattern that takes each client's connection quality into account; and,
- Signals and events to keep the simulation and view aware of the turn state;

These features are game agnostic and can easily be re-used for other games using turn-control related logic

### Gameplay

The gameplay implementation exemplifies best practices regarding the use of the turn based features mentioned above.

![Golf Header](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/golf/golf-header.png)

*Golf Header*

![Golf Gampelay](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/golf/golf-gameplay-demo.gif)

*Golf Gampelay*

### Migration

This sample was migrated from Quantum 2. The following are changes made between the Quantum 2 and Quantum 3 versions:

- Changed some timers to now use [`FrameTimers`](../../concepts-and-patterns/frame-timer.md)
- Only one ball prefab that changes color based on the player controlling it.
- Utilizes the new Quantum Start UI.
- Added two scripts, `FadingController` and `FadingObject` which are used to "hide" objects that may be obscuring the golf balls during play.
- Utilizes Unity's InputSystem

## 3rd Party Assets

The Mini Golf Sample includes several assets provided courtesy of their respective creators. The full packages can be acquired for your own projects at their respective site:

- [Fonts Kit](https://kenney.nl/assets/kenney-fonts) by Kenney
- [Minigolf Kit](https://www.kenney.nl/assets/minigolf-kit) by Kenney
- [Nature Kit](https://kenney.nl/assets/nature-kit) by Kenney
- [UI Pack](https://kenney.nl/assets/ui-pack) by Kenney
- [Impact Sounds](https://www.kenney.nl/assets/impact-sounds) by Kenney
- [Ambience Natural Sound](https://freesound.org/people/Nox_Sound/sounds/570492/) by Nox_Sound
