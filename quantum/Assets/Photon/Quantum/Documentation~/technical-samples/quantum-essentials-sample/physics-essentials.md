---
title: Physics Essentials
url: https://doc.photonengine.com/quantum/v3/technical-samples/quantum-essentials-sample/physics-essentials
product: quantum
version: v3
language: en-us
description: "This sample highlights the use of Quantum's Physics System in a basic playground with a rolling boll, controlled via physics forces, interacting with"
timestamp: 2026-07-21
---

# Physics Essentials

## Overview

This sample highlights the use of Quantum's Physics System in a basic playground with a rolling boll, controlled via physics forces, interacting with other entities and static geometry.

Find here the manual for [Quantum Physics](../../manual/physics/overview.md).

For a detailed overview of the sample, watch the following video tutorials which utilizes it.

[Photon Quantum Physics Basics #1 - Colliders, Physics Bodies & Layer Matrix](https://www.youtube.com/embed/MPGH-ndzLZk?si=1N7CkJImhmHjF6uJ)

[Photon Quantum Physics Basics #2 - Collisions, Triggers & Overlap Queries](https://www.youtube.com/embed/trRnhhIcwKA?si=yD3zsGJuPO6BZOhy)

## Project Structure

Find the main assets and scripts for this project in the folder `Assets/QuantumEssentials/PhysicsPlayground`.

The folders are organized as follows:

- **Simulation**: Systems for moving the player (a sphere) via adding forces to it and moving a Kinematic entity;
- **View**: Basic camera behaviour for following the player;
- **Scene**: Contains the main sample scene;
- **Resources**: Contains all prefabs and ScriptableObjects relevant to the sample, including the interactable physics objects in the scene;

## Testing the sample

To test the sample, simply play the scene contained within the `Scene` folder, use `WASD` to move around and `Space Bar` to jump.
