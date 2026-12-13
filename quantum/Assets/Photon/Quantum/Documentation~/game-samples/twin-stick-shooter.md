---
title: Twin Stick Shooter
url: https://doc.photonengine.com/quantum/v3/game-samples/twin-stick-shooter
product: quantum
version: v3
language: en-us
description: This sample is provided with full source code and demonstrates how Quantum can be used to create a top-down twin stick shooter game.
timestamp: 2026-09-25
---

# Twin Stick Shooter

## Overview

This sample is provided with full source code and demonstrates how Quantum can be used to create a top-down twin stick shooter game.

It showcases AI systems present in Bot SDK in conjunction to other auxiliary implementations such as an AI Director to provide team strategy, data-driven AI Sensors and Habilities architecture and much more.

## Download

<table><thead><th>Version</th><th>Release Date</th><th>Download</th></thead><tbody><tr><td>3.0.9</td><td>Dec 23, 2025</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-twinstickshooter-3.0.9.zip?pre=sp">Quantum Twin Stick Shooter 3.0.9</a></td></tr></tbody></table>


## Technical Info

* Unity: 2021.3.30f1;
* Platforms: PC (Windows / Mac), and Mobile (Android);

## Play Now

This game can be exported for web platforms. Test it directly in your browser:

[Quantum Twin Stick Shooter](https://itch.io/embed-upload/12293559?color=333333)

## Highlights

### AI

* Bot SDK sample usage;
* Hierarchical Finite State Machine (HFSM) used as the "Brain" for characters controlled by AI;
* Filling a game match with Bots and picking random names from a text file;
* Replacement of disconnected players by Bots;
* Data driven architecture for AI Sensors;
* Tactical sensors, used by the Bots to judge what tactics they want to perform;
* Re-usable Input struct for both Players and Bots: both uses the same data and systems;
* AI Director which polls team relevant data and defines the team Strategies;
* AIMemory: store data and only make it available after an interval, and "forget" the data after an interval;

### General

* Usage of the HFSM to create the Game Manager, which dictates the flow of the game mode;
* Data driven architecture for Habilities;
* Usage of a Top-Down KCC;
* Union-based strategy for character Attributes (such as Health, Speed, etc);
* Custom baking of Level Design markers, used by the Bots as data on their decision making;
* Context Steering: consider many "movement desire" vectors to result in a single one, used to movement the Bots;
* Usage of the Callbacks version of the navigation system;

### Game/Level Design

* Usage of entity prototypes (prefabs and scene prototypes);
* 3 unique characters with 2 abilities each;
* Coin Grab game mode: collect the coins in the map. The team who keeps 10+ coins for 15 seconds wins the match;

## Stream Videos

### Photon Insiders - Fireside Chat - Twin Stick Shooter (04 mar 2022)

- Gameplay session with 4 players and 2 Bots;
- Quick view on the Unity project;
- Overall analysis of the game architecture and some of it's main features;
- Q & A, mostly focused on Bot SDK and AI coding;

[Watch video](https://www.youtube.com/embed/hS96LPOWD4M)

Game Start - Players and Bots joining

![Game Start](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/Game-Start-Player-and-Bot-joining.jpg)

*Game Start*

Input Polling - Includes player replacement

![Input Polling](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/Polling-Input.jpg)

*Input Polling*

Applying the Input to characters

![Applying the Input to characters](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/Applying-the-Input.jpg)

*Applying the Input to characters*

AI Building Blocks

![AI Building Blocks](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/The-AI-building-blocks.jpg)

*AI Building Blocks*

AI Strategy and Tactics

![AI Strategy and Tactics](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/Strategy-and-Tactics.jpg)

*AI Strategy and Tactics*

The Game Manager

![The Game Manager](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/Game-Management.jpg)

*The Game Manager*

## Screenshots

![](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/gameplay.png)

![](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/gameplay.gif)

![](https://doc.photonengine.com/docs/img/quantum/v2/game-samples/twin-stick-shooter/hfsm-debug.gif)

## Third Party Assets

This sample includes third-party free and CC0 assets. The full packages can be acquired for your own projects at their respective site:

- [Carton FX Remaster Free](https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-free-109565) by Jean Moreno
- [Kay Loysberg - Dungeon assets](https://kaylousberg.com/game-assets) by Kay Lousberg
- [100-cc0-fx](https://opengameart.org/content/100-cc0-sfx) by rubberduck
