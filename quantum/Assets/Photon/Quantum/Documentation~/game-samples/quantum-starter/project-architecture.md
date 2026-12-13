---
title: Project Architecture
url: https://doc.photonengine.com/quantum/v3/game-samples/quantum-starter/project-architecture
product: quantum
version: v3
language: en-us
description: "The project consists of three independent examples, organized in the following folder structure: Each example folder and the Common folder contains a"
timestamp: 2026-07-21
---

# Project Architecture

## Project Organization

The project consists of three independent examples, organized in the following folder structure:

<table class="table">
    <tr>
        <td>/00_MainMenu</td>
        <td>Contains the main menu scene</td>
    </tr>
    <tr>
        <td>/01_ThirdPersonCharacter</td>
        <td>Third Person Character example</td>
    </tr>
    <tr>
        <td>/02_Platformer</td>
        <td>Platformer example</td>
    </tr>
    <tr>
        <td>/03_Shooter</td>
        <td>Shooter example</td>
    </tr>
    <tr>
        <td>/Common</td>
        <td>Shared resources (prefabs, scripts, and graphics) used across all examples</td>
    </tr>
</table>


Each example folder and the *Common* folder contains a *Simulation* folder with Quantum simulation-related scripts. For convenience in the Starter sample, simulation code is placed next to its related assets. While the default simulation folder is *QuantumUser/Simulation*, you can choose different folders for simulation code as long as the `Quantum.Simulation.asmref` file is present.

The *Common/Simulation* folder contains shared simulation code (like input and movement system) that all examples use. Make sure to check this folder when looking for common functionality.

Each example has its own *SystemConfig* asset that enables only the Quantum systems needed for that specific example. For reference, you can check the */02_Platformer/Configs/SystemsConfig-Platformer.asset* file to see how systems are configured for the Platformer example.

![System Config](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/SystemConfig.jpg)

The game launches from the `UIGameMenu` component, which is located on the *UIGameMenu* GameObject in each example scene (for example, the *UI/UIGameMenu* GameObject in the *02_Platformer* scene). This component contains the specific setup required for each example (e.g. the system config).

## 1 - Third Person Character

![Third Person Character](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/ThirdPersonCharacter.jpg)

The **Third Person Character** sample is a conversion of Unity's [Starter Assets - Third Person](https://assetstore.unity.com/packages/essentials/starter-assets-thirdperson-updates-in-new-charactercontroller-pa-196526) into a multiplayer environment. Players can spawn as third-person characters, walk, and run around in a prototype environment. Instead of using the default `CharacterController` component, this example uses the [KCC addon](../../addons/kcc/overview.md) to drive player movement. The KCC addon is our kinematic character controller solution specifically tailored for Quantum. It provides smooth movement and rotation even under the most challenging networking conditions while being highly optimized to handle dozens or even hundreds of characters.

### Where to go next

To learn more about character movement, check out the [KCC Sample Project](../../addons/kcc/overview.md). For more advanced character animation, explore the [Simple FPS](../quantum-simple-fps/overview.md) project. If you're making a fighting or sports game where animations need precise synchronization, look into our [Quantum Animator](../../addons/animator/overview.md) addon.

## 2 - Platformer

![Platformer](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/PlatformerJumping.jpg)

The **Platformer** example builds on a similar foundation as the *Third Person Character* example and adds interaction with game objects (e.g., coins, falling platforms), use of RuntimePlayer data (player nicknames), and a simple game loop where players race to collect 10 coins and reach the top flag. After each round, all players return to the starting point.

### Where to go next

The [Platform Shooter 2D](../platform-shooter-2d/overview.md) sample provides a fast and action-packed platformer experience. Physics interactions are where Quantum truly shines. See how players interact with each other and with a ball in [Sports Arena Brawler](../sports-arena-brawler.md).

## 3 - Shooter

![Shooter](https://doc.photonengine.com/docs/img/quantum/v3/game-samples/starter/Shooter.jpg)

The **Shooter** example showcases a simple first-person shooter. Players compete to be the best hunter by shooting flying chickens. The chicken counter resets when a player dies, either by falling from a platform or being killed by another player. This example demonstrates simple raycast logic and the use of custom assets (`ChickenConfig`).

### Where to go next

Since shooters are the most popular multiplayer genre, we provide plenty of resources to jumpstart your shooter game development journey. [Simple FPS](../quantum-simple-fps/overview.md) is a natural evolution of this example — it provides a complete game loop, ammo handling, various weapons, pickups, player statistics and leaderboards, and integration with the Quantum Menu. [Platform Shooter 2D](../platform-shooter-2d/overview.md) provides a comprehensive platformer shooter experience in 2D. Finally, our top-down sample [Twin Stick Shooter](../twin-stick-shooter.md) will teach you how to build a game similar to Brawl Stars and includes full implementation of player AI using the [BotSDK addon](../../addons/bot-sdk/overview.md).

> **Info**
> 
> [Quantum Simple FPS](../quantum-simple-fps/overview.md) also provides an example implementation of lag compensation and snapshot interpolation, but keep in mind that [Fusion](https://doc.photonengine.com/fusion/v2/fusion-choose.md) might be a better choice for shooters, especially when creating a competitive game or targeting PC and consoles.

## More Quantum Samples

Visit our [Samples](https://www.photonengine.com/samples) page to discover more example projects.
