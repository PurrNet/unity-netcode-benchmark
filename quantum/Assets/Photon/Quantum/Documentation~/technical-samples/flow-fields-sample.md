---
title: Flow Fields Sample
url: https://doc.photonengine.com/quantum/v3/technical-samples/flow-fields-sample
product: quantum
version: v3
language: en-us
description: The simple example showcases only one moving unit in a static predefined map. The advanced example showcases multiple units with avoidance and final d
timestamp: 2026-06-11
---

# Flow Fields Sample

## Download

<table><thead><th>Version</th><th>Release Date</th><th>Download</th></thead><tbody><tr><td>3.1.0</td><td>Mar 10, 2026</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-flow-fields-sample-3.1.0.zip?pre=sp">Quantum Flow Fields Sample 3.1.0</a></td></tr></tbody></table>


## Basic Example

The simple example showcases only one moving unit in a static predefined map.

![Example Basic](https://doc.photonengine.com/docs/img/quantum/v2/addons/flow-fields/example-basic-1.png)

*Example Basic*

## Where to look?

- The example is implemented in the 'ExampleBasic' scene;
- Simulation scripts are located in "Assets/QuantumUser/Simulation/FlowFieldsExamples/ExampleBasic".
- View scripts are located in "Assets/QuantumUser/View/FlowFieldsExamples/ExampleBasic".

## Controls

- Right Mouse Button - sets unit's new destination

## Map Definition

- `FlowFieldMap` is created when simulation starts from static data (ExampleBasicSystem.cs)

## Advanced Example

The advanced example showcases multiple units with avoidance and final destination grouping.

![Example Advanced](https://doc.photonengine.com/docs/img/quantum/v2/addons/flow-fields/example-advanced-1.png)

*Example Advanced*

## Where to look?

- The example is implemented 'ExampleAdvanced' scene;
- Simulation scripts are located in "Assets/QuantumUser/Simulation/FlowFieldsExamples/ExampleAdvanced".
- View scripts are located in "Assets/QuantumUser/View/FlowFieldsExamples/ExampleAdvanced".

## Controls

- Left Mouse Button - click/drag to select single/multiple units;
- Right Mouse Button - set a new destination for selected unit;
- WASD/arrows - camera movement;
- scroll wheel - camera zoom;
- Q - spawn a new unit on the cursor position;
- E - change the cost of the tile on cursor position (between 1 a 255)

## Map Definition

- The Map parameters are defined in `TileMapSetup` (\Assets\Photon\FlowFields\ExampleAdvanced\Resources\DB\ExampleAdvancedTileMapSetup);
- The Map cost field is baked via `TileMapBaker` - based on Static Box and Circle colliders placed in scene;
- `FlowFieldMap` is created when the simulation starts (TileMapSystem.cs)

## Movement

Units are moved by setting their velocity based on data provided by `FlowFieldPathfinder`.

## Avoidance

Avoidance between units is done with physics. The `Physics Solver Iterations` are set to 0. To tweak the behaviour you can play with `Penetration Allowance` and `Penetration Correction` in `Simulation Config`.

- Penetration Allowance - Allow a certain degree of penetration to improve the stability of the physics simulation.
- Penetration Correction - How much of the exceeding penetration (above allowance) should be corrected in a single frame. 0 = no correction, 1 = full correction.

## UnitGroup

When multiple units are controlled at the same time they are put into a UnitGroup. Units still move on their own (they can choose different paths towards the destination) but their final destination is stored in the formation.

## Release Notes

Based on Quantum version 3.0 Stable 1523
