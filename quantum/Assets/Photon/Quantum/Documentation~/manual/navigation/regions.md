---
title: Using Navmesh Regions
url: https://doc.photonengine.com/quantum/v3/manual/navigation/regions
product: quantum
version: v3
language: en-us
description: Quantum navmesh regions are pre-defined (edit time) areas of the navmesh that can be turned on/off or filtered per agent during runtime with very litt
timestamp: 2026-11-06
---

# Using Navmesh Regions

Quantum navmesh regions are pre-defined (edit time) areas of the navmesh that can be turned on/off or filtered per agent during runtime with very little performance overhead. Regions are a compromise to Unity dynamic navmesh carving based on performance considerations for deterministic roll-backs.

Two region generation modes are available.

|  | Simple | Advanced |
| --- | --- | --- |
| Maximum region count | 29 | 512 |
| Tooling | Directly uses Unity navigation area ids | Requires setting up extra region scripts inside the level geometry |


Select the `QuantumMapNavMeshUnity` script to change the mode.

The `Walkable` area is always converted to region `0` and is called `MainArea`.

All regions for a map are accessible in this list `Map.Regions`. A region id is an integer and refers to the index of a region inside that map which can be retrieved using the `Map.RegionMap` lookup.

![Region Import Modes](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-modes.png)

*Region Import Modes*

## Importing Navmesh Regions - Simple Mode

Select a scene object, add the `NavMesh Modifier` script to it, enable `Override Area` and set the desired area type. Define more Unity navigation areas types in the Unity Navigation Window.

![NavMesh Modifier](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-simple-modifier.png)

*NavMesh Modifier*

Select the `QuantumMapNavMeshUnity` script and enable the `Simple` region import mode. Then toggle the Unity Areas that should be converted to Quantum regions.

![Simple region import](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-simple-import.png)

*Simple region import*

Bake the Quantum navmesh and verify the imported region using the NavMesh gizmos. Regions are rendered in magenta.

![Baked simple region](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-baked.png)

*Baked simple region*

Select the map asset to see the imported region names (`Map.Regions`).

![NavMesh map](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-simple-map.png)

*NavMesh map*

## Importing Navmesh Regions - Advanced Mode

Instead of using the Unity navigation area ids directly (because their number is limited) parts of the Unity navmesh are "marked" with a navigation area during baking using the `QuantumNavMeshRegion` script. The marked navmesh triangles are expanded into islands and then matched back to their origin `QuantumNavMeshRegion` bounding box to finally receive the correct region id.

![Unity navmesh](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-unity-navmesh.png)

*Unity navmesh*

Step 1: Open the Unity Navigation window (`Window > AI > Navigation`) and add a new navigation area named `QuantumRegion` for example.

![Unity Navigation window](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-advanced-unity-areas.png)

*Unity Navigation window*

Step 2: Select the `QuantumMapNavMeshUnity` script, set the region import mode to `Advanced` and enable the Unity navigation area `QuantumRegion`.

Because navmesh triangles are not generated 100% exact, `RegionDetectionMargin` defines a margin during the fitting. The value can be increased when regions fail to be imported. But when it becomes too large there may be problems detecting neighboring regions.

![Add Region Area](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-advanced-add-areas.png)

*Add Region Area*

Step 3: Create region caster scripts.

Select or create a GameObject with a `MeshRenderer` and attach the `QuantumNavMeshRegion` script.

![Region Setup](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-advanced-setup.png)

*Region Setup*

Unity uses a `MeshRenderer` to project areas onto the navmesh. Create a GameObject with a `MeshRenderer` and attach the `QuantumNavMeshRegion`. The assumption is that the Navmesh surface is configured to collect Render Meshes.

The `MeshRenderer` and region script only have to be active during the baking.

![Region Setup](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-advanced-script.png)

*Region Setup*

The region `Id` marks the region with a name. Multiple `QuantumNavMeshRegion` scripts can use the same name and contribute to that region. The `Id` will be registered in the map under `Map.RegionMap`. A region index refers to the position of the region inside the `Map.Regions` array.

Set `CastRegion` to `CastRegion`.

The region `Cost` is applied to the heuristics of the path finding. It is taken from the Unity area cost, toggle `OverwriteCost` to set a custom value.

Add a `NavMesh Modifier` script to the GameObject, enable `Override Area` and set `QuantumRegion` as area type. The region script inspector shows the area set by the `NavMesh Modifier` and reports an error if no modifier is found.

![Region Setup](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-advanced-modifier.png)

*Region Setup*

When regions are close to each other, choose a different area type for each region. Region `A` uses `QuantumRegion` and `B` uses `QuantumRegion2`.

![Region Setup](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-advanced-multiple.png)

*Region Setup*

Step 4: Bake the map and navmesh

![Baked region](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-baked.png)

*Baked region*

### Region API

Get the region `Foo` and disable it globally.

```csharp
var regionId = frame.Map.RegionMap["Foo"];
frame.NavMeshRegionMask->ToggleRegion(regionId, false);
```

The `NavMeshPathfinder` component also has a RegionMask that can be used to toggle off regions for individual agents.

```csharp
var regionId = frame.Map.RegionMap["Foo"];
var agent = frame.Unsafe.GetPointer<NavMeshPathfinder>(entity);
agent->RegionMask.ToggleRegion(regionId, false);
```

The runtime gizmos show enabled and disabled regions.

|  |  |
| --- | --- |
| ![Inactive Regions](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-active.png) | ![Inactive Regions](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/region-inactive.png) |


When changing the map, the region state can be reset by running `FrameBase.ClearAllNavMeshRegions()` during the `ISignalOnMapChanged` signal.

```csharp
public class ResetRegionsSystem : SystemSignalsOnly, ISignalOnMapChanged {
    public void OnMapChanged(Frame frame, AssetRef<Map> previousMap) {
        frame.ClearAllNavMeshRegions();
    }
}
```

The `NavMeshRegionMask` object controls what regions are enabled using an internal bitset.
A newly constructed `NavMeshRegionMask` has all regions toggled off, use `Default` to create a mask with all regions toggled on.

| Member | Description |
| --- | ------ |
| `Default` | Creates a region mask with all regions enabled. |
| `MainArea` | Creates a region mask that includes only the main area. |
| `Empty` | Creates a region mask that has no enabled regions. |
| `HasValidRegions` | Returns `true` if the mask has at least one valid region set including the main area. |
| `HasValidNoneMainRegion` | Returns `true` if the mask includes a region other than the main area. |
| `IsMainArea` | Checks if the mask only contains the main area. |
| `Create(int region)` | Creates a mask with one region enabled. |
| `Create(int[] regionList)`, `Create(List<int> regionList)` | Creates a mask using a list of region ids. |
| `Combine(a, b)` | Creates a mask where a region is only enabled if it is enabled in both masks. |
| `ToggleRegion(int region, bool enabled)` | Toggles a region on or off using the region id. |
| `Add(int region)`, `Remove(int region)` | Enables or disables a region. |
| `IsRegionEnabled(int region)` | Tests if a region is enabled. |
| `IsSubset(mask)`, `IsSuperset(mask)`, `Overlaps(mask)` | Compares the enabled regions with another mask. |
| `Clear()` | Resets the mask and sets all regions to enabled. |
