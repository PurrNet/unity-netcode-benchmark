---
title: Quantum Animator Sample
url: https://doc.photonengine.com/quantum/v3/technical-samples/quantum-animator-sample/overview
product: quantum
version: v3
language: en-us
description: This project demonstrates how Quantum can be used together with the Animator Addon to implement a game that explores deterministic animations. The cor
timestamp: 2026-03-25
---

# Quantum Animator Sample

> **Info**
>
> This page is a work in progress and could be pending updates.

## Overview

This project demonstrates how Quantum can be used together with the Animator Addon to implement a game that explores deterministic animations.
The core gameplay loop revolves around a sword-fighting system where attack and defense animations can be used with high precision to determine the outcome of each encounter.

> **Info**
> 
> This project makes extensive use of the Animator Addon, it is important to read the [Animator documentation](../../addons/animator/overview.md) prior to exploring this sample source.

The project also includes an example of modifications to the Animator Addon’s bake process. These extensions extract additional data from animation clips, enabling the system to track the motion of specific character bones, which are later used in the simulation for hurtboxes, hitboxes, and similar collision-driven logic.

![](https://doc.photonengine.com/docs/img/quantum/v3/technical-samples/animator-sample/special-attack.gif)

## Download Table

<table><thead><th>Version</th><th>Release Date</th><th>Download</th></thead><tbody><tr><td>3.0.14</td><td>Oct 13, 2026</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-animator-sample-3.0.14.zip?pre=sp">Quantum Animator Sample 3.0.14</a></td></tr></tbody></table>


## Requirements

* Unity Editor 2022.3.54
* Supported Platforms: PC (Windows/Mac), WebGL
* Quantum 3 AppId created in the [Photon Engine Dashboard](https://dashboard.photonengine.com) (for more info, check [How to create a Quantum 3 AppId](../../reference/create-quantum-appid.md)).

## Highlights

### Technical

* Animator Addon showcase;
* 3D Root Motion usage example;
* 3D Root Motion movement cancelation;
* Animator driven by FadeTo technique;
* Custom Animator baker for extracting bones motion;

### Gameplay

* Sword and shield battle with animation precision.
* Stamina logic with UI;
