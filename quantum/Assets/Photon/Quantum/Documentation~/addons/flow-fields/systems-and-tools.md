---
title: Systems and Tools
url: https://doc.photonengine.com/quantum/v3/addons/flow-fields/systems-and-tools
product: quantum
version: v3
language: en-us
description: "The following systems are required to run FlowFields (listed in the same order as they are in SystemSetup) Tool which shows the A* graph used for navi"
timestamp: 2026-09-25
---

# Systems and Tools

## Systems

The following systems are required to run FlowFields (listed in the same order as they are in `SystemSetup`)

- `FlowFieldPathfinderSystem_Requests`: single thread system. Adds new destinations to `FlowFieldControllers` when requested by `FlowFieldPathfinder`.
- `FlowFieldMapSystem_UpdateMap`: multi threaded system. Recalculates dirty controllers. A controller is dirty when the cost or portal has changed and when new destinations were added by `FlowFieldPathfinderSystem_Requests`.
- `FlowFieldPathfinderSystem_RequestPath`: multi threaded system. Calculates the identifier (used for path caching) for a requested path (combination of start position and destination) and registers the request to `FlowFieldMap`. When two pathfinders requests paths with the same identifier, in the same frame, the position and destination of pathfinder with the lowest entity index is used for the first step of the navigation (A\*).
- `FlowFieldMapSystem_FindPaths`: multi threaded system. Calculates paths requested by `FlowFieldPathfinderSystem_RequestPath` and adds them to the path cache.
- `FlowFieldPathfinderSystem_CopyPaths`: single threaded system. Copies paths calculated by `FlowFieldMapSystem_FindPaths` to `FlowFieldPathfinder`.
- `FlowFieldPathfinderSystem_SmoothPath`: multi threaded system. Calculates the next smooth corner for each pathfinder who has new a destination or already arrived to its current smooth corner.
- `FlowFieldPathfinderSystem_Removes`: single threaded system. Removes the destination requests from `FlowFieldControllers` added by `FlowFieldPathfinderSystem_Requests`.
- `FlowFieldMapSystem_ClearCache`: single threaded system. Clears cached paths when their count gets too high. The cache can't get too big because late join/reconnect snapshots might get too big.
- `FlowFieldPathfinderSystem`: signals only system. Initializes and deinitializes `FlowFieldPathfinder*`.

## Tools

### FlowFieldMapDebug

Tool which shows the A\* graph used for navigation between controllers.

![Green spheres represents portal positions and blue lines represents edges between portals.](https://doc.photonengine.com/docs/img/quantum/v2/addons/flow-fields/ff-map-debug-1.png)

*Green spheres represents portal positions and blue lines represents edges between portals.*

### FlowFieldControllerDebug

Debug view of the `FlowFieldController`.
Can show the following data:

- **Cost Original** - cost of the tiles **without** dynamic modifiers;
- **Cost** - cost of the tiles **with** dynamic modifiers applied;
- **Integration** - tiles integration (only contains data of the last calculated flow, one array is used for the entire Controller);
- **Flow** - tiles directions towards the specified Destination or Portal;
- **Controller Location** - tile location within the Controller;
- **Map Location** - tile location within the Map;

![Cost field.](https://doc.photonengine.com/docs/img/quantum/v2/addons/flow-fields/ff-controller-debug-1.png)

*Cost field.*

![Flow towards portal.](https://doc.photonengine.com/docs/img/quantum/v2/addons/flow-fields/ff-controller-debug-2.png)

*Flow towards portal.*

![Tool inspector.](https://doc.photonengine.com/docs/img/quantum/v2/addons/flow-fields/ff-controller-debug-3.png)

*Tool inspector.*
