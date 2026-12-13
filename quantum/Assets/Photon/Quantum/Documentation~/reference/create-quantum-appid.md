---
title: Create A Photon Quantum AppId
url: https://doc.photonengine.com/quantum/v3/reference/create-quantum-appid
product: quantum
version: v3
language: en-us
description: Create a Quantum 3 AppId in the Photon dashboard step by step and paste it into the Quantum Hub or the PhotonServerSettings asset in the Unity Editor.
timestamp: 2025-08-04
---

# Create A Photon Quantum AppId

Go to the [Photon Engine Dashboard](https://dashboard.photonengine.com/) and log in or create an account.

On the dashboard select `YOUR > APPS > Development` and press `CREATE A NEW APP`.

![](https://doc.photonengine.com/docs/img/quantum/v3/reference/dashboard.png)

* Select **Quantum** as Photon SDK
* Select **Quantum 3** as SDK Version
* Give the Application a name
* Press `CREATE`

![](https://doc.photonengine.com/docs/img/quantum/v3/reference/dashboard-create-new-appid.png)

Copy the AppId from the newly created Quantum app.

![](https://doc.photonengine.com/docs/img/quantum/v3/reference/dashboard-appid.png)

In the Unity Editor paste the AppId into the Quantum Hub text field or into the `PhotonServerSettings.asset` directly.

A) Paste into the Quantum Hub mask

![](https://doc.photonengine.com/docs/img/quantum/v3/reference/hub-appid.png)

B) Select the `PhotonServerSettings` asset and paste as `AppSettings > App Id Quantum`

![](https://doc.photonengine.com/docs/img/quantum/v3/reference/quantum-menu-photonserversettings.png)

![](https://doc.photonengine.com/docs/img/quantum/v3/reference/quantum-photonserversettings.png)
