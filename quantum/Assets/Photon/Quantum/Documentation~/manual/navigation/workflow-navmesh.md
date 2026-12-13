---
title: Importing A Unity Navmesh
url: https://doc.photonengine.com/quantum/v3/manual/navigation/workflow-navmesh
product: quantum
version: v3
language: en-us
description: "Import a Unity navmesh into Quantum 3: bake setup with QuantumMapNavMeshUnity, import settings, serialize types, the navmesh grid and baking callbacks."
timestamp: 2026-11-06
---

# Importing A Unity Navmesh

The Quantum navmesh generation is built on top of the Unity navmesh pipeline. A Unity navmesh triangulation is imported and baked into Quantum navmesh binary format.

The baking writes world positions into the Quantum navmesh because only navmeshes located in the origin are supported. Similar to Quantum physics it is encouraged that gameplay takes place near the origin to prevent fixed point precision issues.

## Importing A Unity Navmesh

* Add the AI Navigation package `com.unity.ai.navigation` to the Unity project using the `Unity Package Manager > Unity Registry`.

![AI Navigation package](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-package.png)

*AI Navigation package*

* Create and set up a Unity navmesh surface.

![Create a surface](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-create-surface.png)

*Create a surface*

* Create a new GameObject under the map `QuantumMapData` and add a `QuantumMapNavMeshUnity` script.

![Create script](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-createscript.png)

*Create script*

* Add the surface GameObject to the `Nav Mesh Surfaces` list.

![Add a Surface](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-add-surface.png)

*Add a Surface*

* Select the map object and enable `Everything` on the `Bake All Mode` options. Then press **Bake All**. A navmesh imported message will be logged on the console.
  
  ```plain
  Imported Unity NavMesh 'Navmesh', cleaned up 7 vertices, found 1 region(s), found 0 link(s)
  ```

* The Quantum navmesh asset is baked into two asset files. The navmesh asset and a second binary data asset (`_data` suffix), which are placed next to the map asset.

![Navmesh assets](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-navmesh-asset.png)

*Navmesh assets*

* After baking the navmesh asset is referenced on the map asset under `Nav Mesh Assets` (Quantum 3.0: `Nav Mesh Links`).

![Map navmesh references](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-map-navmesh-ref.png)

*Map navmesh references*

* Select the map object to show the Quantum navmesh gizmos. Open the Quantum Gizmo Overlay Menu to toggle different types of gizmo drawing (right-click on the scene tab > Overlay Menu > Quantum Gizmos).

![Show Quantum navmesh gizmos](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-gizmos.png)

*Show Quantum navmesh gizmos*

* Optionally toggle navmesh building on different auto build mode triggers in `QuantumEditorSettings`.

![Auto build modes](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-auto-build-mode.png)

*Auto build modes*

* Add the `Quantum.Core.NavigationSystem` to the `SystemsConfig` that is set on the `RuntimeConfig` when starting the game. The default config has the system correctly added and enabled.

![Navigation system in the SystemsConfig](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-navigation-system.png)

*Navigation system in the SystemsConfig*

## Import Settings

The conversion from a Unity navmesh to a Quantum navmesh uses import settings that can be customized using the `QuantumMapNavMeshUnity` script.

| Setting | Description |
| --- | ------ |
| `WeldIdenticalVertices` | The Unity NavMesh is a collection of non-connected triangles. This option is very important and combines shared vertices. |
| `WeldVertexEpsilon` | Don't make the epsilon too small, vertices required to fuse can be missed, also don't make the value too big as it will deform your navmesh. |
| `DelaunayTriangulation` | This option will post process the imported Unity navmesh with a Delaunay triangulation to produce more evenly distributed triangles (it reorders long triangles). |
| `DelaunayTriangulationRestrictToPlanes` | On 3D navmeshes the Delaunay triangulation can deform the navmesh on slopes while rearranging the triangles. This behavior is also noticeable on Unity's navmesh and can affect a game when the navmesh height is used for gameplay (e.g. walking on the navmesh). Check this option to restrict the triangulation to triangles that lie in the same plane. |
| `FixTrianglesOnEdges` | Imported vertices are sometimes lying on other triangle edges, which leads to unwanted border detection. With this option such triangles are split. |
| `FixTrianglesOnEdgesEpsilon` | Large navmeshes may require to increase this value (e.g. to 0.001) when false-positive borders are detected. Min = `float.Epsilon`. |
| `RepairSeams` | Automatically closes hairline seams that cause false borders, by welding nearly identical open vertices and by splitting open edges at T-junction vertices (Quantum 3.1). |
| `SeamRepairSettings` | The seam detection settings used by `RepairSeams` (Quantum 3.1). |
| `FixTrianglesOnEdgesHeightEpsilon` | Make the height offset considerably larger than `FixTrianglesOnEdgesEpsilon` to better detect degenerate triangles. If the navmesh becomes deformed choose a smaller epsilon. Min = `float.Epsilon`. Default is 0.05. |
| `LinkErrorCorrection` | Automatically correct navmesh link position to the closest triangle by searching this distance (default is 0). |
| `ClosestTriangleCalculation` | Areas in the map grid without a navmesh will need to detect nearest neighbors. This computation is very slow. The `SpiralOut` option will be much faster but fallback triangles can be null. |
| `ClosestTriangleCalculationDepth` | Number of cells to search triangles into each direction when using `SpiralOut`. |
| `EnableQuantum_XY` | Only visible when the `QUANTUM_XY` define is set. Toggle this on and the navmesh baking will flip Y and Z to support navmeshes generated in the XY plane. |
| `MinAgentRadius` | The minimum agent radius supported by the navmesh. This value is the margin between the navmesh and a visual border. The value is overwritten by retrieving it from Unity navmesh bake settings (or the surface settings) when baking in the Editor. |
| `ImportRegionMode` | Disable or change the import region mode. See [Navmesh Regions](regions) for more details. Default is `Simple`. |
| `ImportAutoGeneratedLinks` | Imports navmesh links that were auto generated by Unity. Only works in Unity 2022 and above (Quantum 3.1). |
| `RegionDetectionMargin` | The artificial margin is necessary because a navmesh triangulation does not fit the source size very well. The value is added to the navmesh area and checked against all Quantum Region scripts to select the correct region id. |
| `RegionAreaIds` | The Unity area ids that will be converted to Quantum regions. Either using the area name (`Simple`) or an explicit region name (`Advanced`). |


## Navmesh Settings on the Map

The `QuantumMapData` script has two relevant navmesh settings: the serialization type and the navmesh grid and world size. Both settings get applied and copied to the navmesh asset during baking.

### NavMesh Serialize Type

The setting controls how much of the navmesh asset is serialized with the asset and how much is generated at load time. It can be used to reduce the asset size, which could be interesting when the asset is created and sent to clients at runtime (see [Custom Navmesh Generation](customized-navmesh)).

![NavMesh Serialize Type](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-mapdata-serialization.png)

*NavMesh Serialize Type*

| Type | Description | Asset Size |
| --- | ------ | --- |
| `Full` | Serializes the full data but computes metadata after loading. Default value. | Medium |
| `FullWithMetaData` | Serializes the full data and meta data (e.g. normals). | Largest |
| `BakeDataOnly` | Serializes only the `NavMeshBakeData` and bakes the NavMesh at runtime. | Smallest |


### NavMesh Area and Grid

Gizmos for `NavMesh Area` and `NavMesh Grid` are rendered to the scene when toggled on in the Quantum Navmesh Overlay Menu.

![Navmesh Area Gizmos](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-mapdata-navmesh-area-gizmos.png)

*Navmesh Area Gizmos*

The grid is configured by selecting the `QuantumMapData` script under the `NavMesh Settings` headline. The number of grid cells in `X` and `Y/Z` direction and the grid node size (cell dimension in Unity units per cell) result in the overall grid size.

![Navmesh Area Map Data](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-mapdata-navmesh-area-mapdata.png)

*Navmesh Area Map Data*

The navmesh grid area needs to encompass the complete navmesh (blue box on the left screenshot).

The grid cells (yellow square on the right screenshots) require a reasonable size to not include too many individual navmesh triangles. It's a trade-off between navmesh data size and performance. The smaller the cells the larger the data structure but fewer triangles need to be touched during pathfinding.

|  |  |
| --- | --- |
| ![Navmesh Area](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-mapdata-navmesh-area.png) | ![Navmesh Area Grid](https://doc.photonengine.com/docs/img/quantum/v3/manual/navigation/workflow-mapdata-navmesh-area-grid.png) |


Even if the navmesh world position is not near the origin it still has to be inside the grid area.

## Custom Navmesh Baking Callback

The navmesh baking process can be extended by callbacks extending the `MapDataBakerCallback` class.

Add the following script into `QuantumUser/Editor`.

The `QuantumMapBakeAssembly` attribute is required for the baking process to find the callbacks.

The same callback class also offers callbacks for the general map baking, see [Map Baking](../maps/map-baking.md).

```csharp
[assembly: Quantum.QuantumMapBakeAssembly]

namespace Quantum.Editor
{
  using System.Collections.Generic;
  using UnityEngine;

  public class NavmeshBakeCallback : MapDataBakerCallback
  {
    public override void OnBeforeBakeNavMesh(QuantumMapData data)
    {
      // Before any navmesh baking takes place.
    }

    public override void OnCollectNavMeshBakeData(QuantumMapData data, List<NavMeshBakeData> navMeshBakeData)
    {
      // Unity navmesh surfaces have been imported and bake data is already filled out.
      Debug.Log($"Found {navMeshBakeData.Count} navmesh bake data");
    }


    public override void OnCollectNavMeshes(QuantumMapData data, List<NavMesh> navmeshes)
    {
      // Quantum navmesh have been baked.
    }

    public override void OnBakeNavMesh(QuantumMapData data) { 
      // Quantum navmeshes have been saved to assets.
    }

    // abstract methods have to be implemented but not needed here
    public override void OnBake(QuantumMapData data) { }
    public override void OnBeforeBake(QuantumMapData data) { }
  }
}
```
