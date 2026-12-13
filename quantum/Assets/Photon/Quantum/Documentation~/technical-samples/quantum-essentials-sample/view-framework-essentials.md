---
title: View Framework Essentials
url: https://doc.photonengine.com/quantum/v3/technical-samples/quantum-essentials-sample/view-framework-essentials
product: quantum
version: v3
language: en-us
description: "This sample highlights the use of Quantum's View Framework, which makes the integration between Quantum simulation and Unity view easy and flexible."
timestamp: 2026-07-21
---

# View Framework Essentials

## Overview

![View Framework Example](https://doc.photonengine.com/docs/img/quantum/v3/technical-samples/quantum-essentials/view-framework-essentials.png)

*View Framework Example*

This sample highlights the use of Quantum's View Framework, which makes the integration between Quantum simulation and Unity view easy and flexible.

Find here the manual for the [View Framework](../../manual/entity-view-component.md).

For a detailed overview of the sample, watch the following video tutorial which utilizes it.

[Watch video](https://www.youtube.com/embed/HRcbBwX5HGU?si=9yyLionityATd0xO)

## Project Structure

Find the main assets and scripts for this project in the folder `Assets/QuantumEssentials/EntityViewFramework`.

The folders are organized as follows:

- **View**: The main folder for this example, showcasing the core classes and APIs of the View Framework (includes examples of QuantumEntityViewComponent, QuantumSceneViewComponent, IQuantumViewContext, and more);
- **Simulation**: Contains a very basic game implementation featuring an entity that moves using a 2D KCC and collects coins. The View Framework reads data from the simulation;
- **Scene**: Contains the main sample scene;
- **Resources**: Contains all prefabs and ScriptableObjects relevant to the sample.

## Testing the sample

To test the sample, simply play the scene contained within the `Scene` folder, use `WASD` to move around and `Space Bar` to jump and collect coins.
