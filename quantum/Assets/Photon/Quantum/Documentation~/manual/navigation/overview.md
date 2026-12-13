---
title: Overview
url: https://doc.photonengine.com/quantum/v3/manual/navigation/overview
product: quantum
version: v3
language: en-us
description: "Overview of the deterministic Quantum 3 navigation: navmesh import, pathfinding agents, avoidance, regions, off-mesh links and runtime navmesh baking."
timestamp: 2026-11-06
---

# Overview

![Navigation Intro](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/navigation-intro.png)

*Navigation Intro*

The Quantum navigation system provides a deterministic **Navigation Mesh** and a set of **Navigation Agent** components to navigate and steer entities through the game worlds.

* [Importing A Unity Navmesh](workflow-navmesh)
* [Creating Navmesh Agents](workflow-agents)
* [Agent Avoidance](avoidance)
* [Using Navmesh Regions](regions)
* [Using Navmesh Off Mesh Links](links)
* [Custom Navmesh Generation](customized-navmesh)

## Features

* Multi-threaded A* path-finding, tunable with `PathQuality` and `HeuristicWeight` (Quantum 3.1)
* Autonomous agents navigate to target destination through the navmesh
* Parts of the navmesh can be toggled on and off during run-time (regions)
* HRVO agent avoidance
* Dynamic avoidance obstacles (not navmesh carving, see the Navigation SDK below for runtime carving)
* Off-mesh links, imported from Unity NavMesh Links and auto-generated Unity links (Quantum 3.1)
* Seam repair when importing Unity navmeshes (Quantum 3.1)
* Runtime navmesh baking from `NavMeshBakeData`
* 3D Navigation

## Other Navigation Solutions

The Quantum Navigation SDK addon is a Recast-based deterministic navigation for Quantum 3.1 with runtime navmesh carving by dynamic obstacles, crowd agents and navigation areas. It is currently available as a development snapshot.

[Flow Fields](../../addons/flow-fields/overview.md) are suitable for large amounts of units with a shared destination on grid based games, for example RTS or Tower Defense.
