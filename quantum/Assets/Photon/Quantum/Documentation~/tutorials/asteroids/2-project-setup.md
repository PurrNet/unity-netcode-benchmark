---
title: 2 - Project Setup
url: https://doc.photonengine.com/quantum/v3/tutorials/asteroids/2-project-setup
product: quantum
version: v3
language: en-us
description: "Quantum 101 explains the initial steps required to setup a Quantum project. As a first step create a Photon account HERE if you don't have an account"
timestamp: 2026-07-21
---

# 2 - Project Setup

## Overview

Quantum 101 explains the initial steps required to setup a Quantum project.

## Step 0 - Create an Account

As a first step create a Photon account [HERE](https://id.photonengine.com/account/signup) if you don't have an account yet.

## Step 1 - Download SDK

To start using Quantum, download the latest SDK from the [SDK & Release Notes](../../getting-started/initial-setup.md) page.

The requirements to run the SDK are listed on the download page.

## Step 2 - Create an Empty Project

Create an empty project.

__N.B.:__ Quantum is agnostic to the Rendering Pipeline chosen; it works with any of them for the sake of this tutorial create an empty 2d project.

![Create an Empty Project.](https://doc.photonengine.com/docs/img/quantum/v3/tutorials/asteroids/2-create-project.png)

*Create an Empty Project.*

## Step 3 - Importing the Quantum SDK

The SDK is provided as a .unitypackage file and can be imported with the `Assets > Import Package > Custom Package` tool or by opening it in the file explorer. Simply navigate to the location where the SDK was downloaded and trigger the import.

## Step 4 - Quantum Hub

After importing the Quantum SDK, the Quantum Hub window opens. If the window does not open automatically it can be manually opened in the Unity menu under Quantum > Quantum Hub.

![Quantum Hub.](https://doc.photonengine.com/docs/img/quantum/v3/tutorials/asteroids/2-quantum-hub.png)

*Quantum Hub.*

On the first page press the `Install Quantum User Files` button. This generates default files for the configuration and settings files Quantum uses.

## Step 5 Create and Link a Quantum AppID

To be able to run your Quantum application online and not just for local offline development, you need to link it to an App running with a Quantum Plugin. For this you simply go to your [Dashboard](https://dashboard.photonengine.com/publiccloud) and hit the `Create a New App` button in the top right corner.

![Photon Dashboard](https://doc.photonengine.com/docs/img/quantum/v3/tutorials/asteroids/2-dashboard-create-app-id.png)

*Photon Dashboard*

In the creation menu, select `Quantum` in the drop-down menu called `Select Photon SDK`.

![Select Quantum](https://doc.photonengine.com/docs/img/quantum/v3/tutorials/asteroids/2-dashboard-chose-quantum-type.png)

*Select Quantum*

Select `Quantum 3` on the `Select SDK Version` dropdown that appeared and fill out the rest of the form and click on `Create`.

![Select Quantum 3](https://doc.photonengine.com/docs/img/quantum/v3/tutorials/asteroids/2-dashboard-chose-quantum-type2.png)

*Select Quantum 3*

The new Quantum App will now appear in your dashboard. In order to connect your application, you will need to copy the *App ID* of the App. Clicking on the field will reveal your unique *App ID* and allow you to copy it.

![](https://doc.photonengine.com/docs/img/quantum/v3/tutorials/asteroids/2-quantum-app-example.png)

![](https://doc.photonengine.com/docs/img/quantum/v3/tutorials/asteroids/2-quantum-app-id.png)

Return to the Quantum Hub and paste your *APP ID* into the App Id field. With that done, the project is now ready for development!

![The App Id field in the Quantum hub.](https://doc.photonengine.com/docs/img/quantum/v3/tutorials/asteroids/2-app-id.png)

*The App Id field in the Quantum hub.*

## Step 6 - Navigating the Quantum Project

Before starting the development let's have a quick look at the files we imported.

Quantum is a game engine and thus more intertwined that most SDKs. All files are imported into the `Photon` and `QuantumUser` folder and follow a strict folder structure. It is advised to not change the folder structure or move any Quantum files to a different place.

Find [HERE](../../manual/quantum-project.md) more information on the folders contains in the Quantum SDK.
