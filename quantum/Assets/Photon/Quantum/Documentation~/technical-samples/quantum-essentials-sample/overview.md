---
title: Overview
url: https://doc.photonengine.com/quantum/v3/technical-samples/quantum-essentials-sample/overview
product: quantum
version: v3
language: en-us
description: The Quantum Essentials technical sample showcases many of the entry-level capabilities of Photon Quantum. It is split into multiple folders, each cont
timestamp: 2026-07-21
---

# Overview

The **Quantum Essentials** technical sample showcases many of the entry-level capabilities of Photon Quantum.
It is split into multiple folders, each containing a self-contained example of a specific feature or set of features that are core to Quantum. The projects can be explored individually and have no dependencies on one another.

The main purposes of this sample are to:

- Help developers understand the fundamentals described in the Manual.
- Serve as a reference project for video tutorials that use this sample as their foundation.

> **Info: Preview**
> 
> This is an ongoing sample in which more objects will be added alongside with new video tutorials for Photon Quantum. For now, this project only contains one project for Quantum's View Framework a video tutorial showcasing it can be found on its page.

## Download

<table><thead><th>Version</th><th>Release Date</th><th>Download</th></thead><tbody><tr><td>3.1.0</td><td>Jun 08, 2026</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-essentials-3.1.0.zip?pre=sp">Quantum Essentials 3.1.0</a></td></tr><tr><td>3.0.9</td><td>Feb 05, 2026</td><td><a href="https://downloads.photonengine.com/download/quantum/quantum-essentials-3.0.9.zip?pre=sp">Quantum Essentials 3.0.9</a></td></tr></tbody></table>


## Requirements

- Unity 6000.3 or higher.
- Quantum 3 AppId created in the [Photon Engine Dashboard](https://dashboard.photonengine.com).

## Supported Platforms

The <b>Quantum Essentials Sample</b> is built for PC.

## Project Setup

### Creating a Photon Quantum AppId

1. Go to the [Photon Engine Dashboard](https://dashboard.photonengine.com/) and log in or create an account.
2. On the dashboard open `Applications > Public Cloud` and select a Quantum 3 app or create a new app selecting Quantum 3 as Photon SDK.

![Quantum Hub](https://doc.photonengine.com/docs/img/quantum/v3/_shared/dashboard-menu.png)

*Quantum Hub*

3. Copy and paste the Quantum 3 AppId into the `App Id Quantum` field of the `PhotonServerSettings` asset in the Unity project:
   - A) Use the Quantum Hub

![Quantum Hub](https://doc.photonengine.com/docs/img/quantum/v3/_shared/hub.png)

*Quantum Hub*

    - B) Or find the asset directly using `Tools > Quantum > Find Config > Photon Server Settings`

![PhotonServerSettings](https://doc.photonengine.com/docs/img/quantum/v3/_shared/menu.png)

*PhotonServerSettings*

![PhotonServerSettings](https://doc.photonengine.com/docs/img/quantum/v3/_shared/asset.png)

*PhotonServerSettings*


## Video Tutorials

[Photon Quantum Tutorial | View Framework & Entity Views Explained](https://www.youtube.com/embed/HRcbBwX5HGU?si=PYxubhEqo50s8CDs)

[Photon Quantum Physics Basics #1 - Colliders, Physics Bodies & Layer Matrix](https://www.youtube.com/embed/MPGH-ndzLZk?si=xZytnC_46g0ZI396)

[Photon Quantum Physics Basics #2 - Collisions, Triggers & Overlap Queries](https://www.youtube.com/embed/trRnhhIcwKA?si=yD3zsGJuPO6BZOhy)

[Photon Quantum Assets Explained - Deterministic Data, AssetRefs & Unity Integration](https://www.youtube.com/embed/hCuvBbDvfTw?si=whHSaX1myaknBmKq)

[Photon Quantum Explained: Inputs vs Commands (Deterministic Multiplayer Guide)](https://www.youtube.com/embed/mr0H37pwEqU?si=1WWNfU_9VH2N7qFu)

[Photon Quantum RNGSession Explained: Deterministic Randomness Without Desyncs](https://www.youtube.com/embed/j87ltWTylaA?si=P2B8zYu566UL1NO7)
