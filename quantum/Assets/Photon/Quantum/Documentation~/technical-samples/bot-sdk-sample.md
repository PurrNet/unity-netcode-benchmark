---
title: Bot SDK Sample
url: https://doc.photonengine.com/quantum/v3/technical-samples/bot-sdk-sample
product: quantum
version: v3
language: en-us
description: "Sample project using the Quantum Bot SDK: behavior trees, HFSM, and utility AI for deterministic multiplayer bots, with editor tooling included."
timestamp: 2026-07-21
---

# Bot SDK Sample

## Overview

This is a very simple showcase of Bot SDK features. Use it to decide if it fits your needs, or to get inspired on how to approach AI on your projects.

## Download Development

<table><thead><th>Version</th><th>Release Date</th><th>Download</th></thead><tbody><tr><td>3.0.5</td><td>Sep 29, 2025</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-botsdk-sample-development-3.0.5.zip?pre=sp">Quantum Bot SDK Sample Development 3.0.5</a></td></tr><tr><td>3.0.0</td><td>Oct 01, 2024</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-botsdk-sample-development-3.0.0.zip?pre=sp">Quantum Bot SDK Sample Development 3.0.0</a></td></tr></tbody></table>


## The Collectors Sample

![The bots' objective is to collect jewels and put it in the box.](https://doc.photonengine.com/docs/img/quantum/v2/addons/bot-sdk/little-guys.gif)

*The bots' objective is to collect jewels and put it in the box.*

The sample contains:

* Sample code and AI documents for:
* Hierarchical Finite State Machine (HFSM);
* Behaviour Tree (BT);
* Utility Theory (UT);

The quantum solution also comes with some samples on how to handle:

- Player Replacement: how to replace a player by a Bot if the player got disconnected during the match;
- Filling Room: how to fill the room with Bots if there are not enough players connected to the match;
- Bot Entities: creating entities which are **not** related to Players at all.

All of these configurable using the `RuntimeConfig.User.cs` file.

## The Spellcaster Sample

The sample contains:

* Sample code and an AI document for a Utility Theory agent (UT);

![The Spellcaster is the AI agent. It's objective is to protect it's castle from the enemies.](https://doc.photonengine.com/docs/img/quantum/v2/addons/bot-sdk/bot-sdk-spellcaster.gif)

*The Spellcaster is the AI agent. It's objective is to protect it's castle from the enemies.*

The sample HFSM provided:

![Sample HFSM](https://doc.photonengine.com/docs/img/quantum/v2/addons/bot-sdk/sample-hfsm.png)

*Sample HFSM*

The sample BT provided:

![Sample BT](https://doc.photonengine.com/docs/img/quantum/v2/addons/bot-sdk/sample-bt.png)

*Sample BT*

A small part of the sample Utility Theory provided:

![Sample UT](https://doc.photonengine.com/docs/img/quantum/v2/addons/bot-sdk/sample-ut.png)

*Sample UT*

## Third Party Assets

This sample includes third-party free and CC0 assets. The full packages can be acquired for your own projects at their respective site:

- [Sherbb's Particle Collection](https://assetstore.unity.com/packages/vfx/particles/sherbb-s-particle-collection-170798) by Sherbb
- [Nature Kit](https://www.kenney.nl/assets/nature-kit) by Kenney
- [Blocky Characters](https://www.kenney.nl/assets/blocky-characters) by Kenney
- [KayKit - Dungeon](https://kaylousberg.itch.io/kaykit-dungeon) by Kay Lousberg
