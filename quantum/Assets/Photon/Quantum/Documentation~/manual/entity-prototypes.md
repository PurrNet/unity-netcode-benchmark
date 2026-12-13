---
title: Entity Prototypes
url: https://doc.photonengine.com/quantum/v3/manual/entity-prototypes
product: quantum
version: v3
language: en-us
description: "To facilitate data driven design, Quantum features entity prototypes. A Quantum Entity Prototype is a serialized version of an entity that includes:"
timestamp: 2026-06-11
---

# Entity Prototypes

## Introduction

To facilitate data driven design, Quantum features entity prototypes.

A Quantum Entity Prototype is a serialized version of an entity that includes:

- Composition (i.e. which components it is made of); and,
- Data (i.e. the components' properties and their initial value).

This allows for a clean separation of data and behaviour, while enabling designers to tweak the former without programmers having to constantly edit the latter.

## Setting up a Prototype

Entity prototypes can be set up in the Unity Editor.

### Basic

To create it, add the `QuantumEntityPrototype` component to any GameObject.

![Basic Entity Prototype (Empty GameObject + Entity Prototype Script).](https://doc.photonengine.com/docs/img/quantum/v3/manual/entityprototype-basic.png)

*Basic Entity Prototype (Empty GameObject + Entity Prototype Script).*

The `QuantumEntityPrototype` script allows to set up and define the parameters for the most commonly used components for both 2D and 3D.

- Transform (including Transform2DVertical for 2D);
- PhysicsCollider;
- PhysicsBody;
- NavMeshPathFinder;
- NavMeshSteeringAgent;
- NavMeshAvoidanceAgent.

The dependencies for the Physics and NavMesh related agents are respected.
For more information, please read their respective documentation.

### Custom Components

Additional components can be added to an entity prototypes via either:

- The **+** button in the `Entity Components` list; or,
- The regular Unity *Add Component* button by searching for the right `QPrototype` component.

#### Note on Collections

Dynamic collections in components are only automatically allocated __IF__ there is at least one item in the prototype. Otherwise, the collection will have to be allocated manually. For more information on the subject, refer to the [Dynamics Collection entry on the DSL page](quantum-ecs/dsl.md#dynamic_collections).

### Hierarchy

In ECS the concept of entity/GameObject hierarchy does not exist. As such entity prototypes do not support hierarchies or nesting.

Although child prototypes are not supported directly, you can:

1. Create separate prototypes in the scene and bake them;
2. Link them by keeping a reference in a component;
3. Update the position of the "child" manually.

_Note:_ Prototypes that are not baked in scene will have to follow a different workflow where the entities are created and linked in code.

It is possible to have hierarchies in game objects (View), however hierarchies in entities (Simulation) will have to be handled by you.

## Creating/Instantiating a Prototype

Once an entity prototype has been defined in Unity, there are various ways to include it in the simulation.

### Baked in the Scene/Map

If the entity prototype is created as part of a Unity Scene, it will be baked into the corresponding Map Asset. The baked entity prototype will be loaded when the Map is initialized with the values it was baked with.

**N.B.:** If a Scene's entity prototype is edited or has its values changed, the Map Data has to be re-baked (which depending on the project setup, it might be done automatically during some editor actions like saving the project).

### In Code

To create a new entity from a `QuantumEntityPrototype`, follow these steps:

1. Create a Unity Prefab of the GameObject which has the `QuantumEntityPrototype` component;
2. Place the Prefab in any folder included in the `QuantumEditorSettings` asset in `Asset Search Paths`, which by default includes all the `Assets` folder:

![Entity Prototype Prefab + Generated Entity Prototype Asset.](https://doc.photonengine.com/docs/img/quantum/v3/manual/entityprototype-asset.png)

*Entity Prototype Prefab + Generated Entity Prototype Asset.*

This automatically generates an `EntityPrototype` asset which is associated with the prefab itself, as shown on the screenshot above.

3. In the editor, it is possible to reference such `EntityPrototype` assets via fields of type `AssetRef<EntityPrototype>`. This is a way to reference the prototype of an entity to be created via the simulation code whilst having the referencing done similarly to the usual way it is done in Unity, performing a drag and drop or selecting from a list of assets.  
   Just to exemplify, the screenshot below has an example of referencing via a field already declared on the `RuntimePlayer` class:

![Referencing an Entity Prototype asset in the editor.](https://doc.photonengine.com/docs/img/quantum/v3/manual/assetref-entityprototype.png)

*Referencing an Entity Prototype asset in the editor.*

4. Use `frame.Create()` to create an entity from the prototype. It is most commonly done by passing a reference to the asset shown above, but it also has other overrides:

```csharp
void CreateExampleEntity(Frame frame) {
    // Using a reference to the entity prototype asset
    var exampleEntity = frame.Create(myPrototypeReference);
}
```

### Compound Prototypes

Added since Quantum 3.1, Compound Prototypes allow defining a composition of entity prototypes with a shared lifecycle. This is achieved by nesting entity prototypes within a root prototype. All nested entities depend on the root and share its lifetime: when the root is created or destroyed, all nested entities are created or destroyed accordingly.

This approach is particularly useful for organizing tightly coupled entities into a structured hierarchy.

When the entity group is created, two components are automatically added to the root entity and its corresponding view:

- Quantum component `EntityGroup`:
  Maintains a collection of EntityRef instances for all nested entities.  
  Use `frame.GetEntityGroupIterator()` to iterate over the group. The iterator returns a tuple containing the `EntityRef` and its original index within the group, and automatically skips destroyed entities.

- Unity component `QuantumEntityViewNestedSelfViews`:
  Tracks the associated `QuantumEntityView` MonoBehaviours.  
  Access the `NestedSelfViews` field to access the corresponding view components when needed.

To create an entity group:

1. Create a root Entity Prototype;
2. Add nested Entity Prototypes within it;
3. Save the root prototype as a Prefab.

When the entity is created on the simulation via `frame.Create()`, the components mentioned above are automatically added.

![Compound Prototypes example.](https://doc.photonengine.com/docs/img/quantum/v3/manual/entityprototype-compound.png)

*Compound Prototypes example.*

PS: entities in a group does not have any of their components synced. For clarity sake, this feature does not provide Transforms hierarchy, which should be done with game-specific code when necessary.

It is also possible to disable the Compound Prototypes feature completely by defining the symbol `QUANTUM_DISABLE_PROTOTYPE_GROUPS`.

### Note

Entity prototypes present in the Scene are baked into the **Map Asset**, while prefab-ed entity prototypes are individual **assets** that are part of the Quantum Asset DataBase.

## Renaming a Component/Prototype

When renaming a component generated entity prototypes Unity scripts will also change and could cause Unity prefabs to loose the connection to the prototype scripts because their script GUIDs changed.

The `FormerlyNamed` attribute can be used to safely rename components:

* add the `FormerlyNamed` attribute to start the renaming
  * and the prefix `QPrototype..` when using Quantum SDK older than 3.0.3: `FormerlyNamed("QPrototypeOldComponentName")`
* CodeGen will automatically migrate the script GUIDs

```qtn
[FormerlyNamed("OldComponentName")]
component NewComponentName {
} 
```

## Quantum Entity View

The `QuantumEntityView` corresponds to the visual representation of an entity.
In the spirit of data driven design, a Quantum Entity Prototype can either incorporate its `View` component or point to a separate `EntityView` Asset.

### Self

To set an entity prototype's view to itself, simply add the `QuantumEntityView` component to it.

![Entity Prototype with &quot;Self&quot; View.](https://doc.photonengine.com/docs/img/quantum/v3/manual/entityprototype-viewself.png)

*Entity Prototype with &quot;Self&quot; View.*

Once the component has been added, the entity prototype script will list **Self** as the value for the *View* parameter. This will also create a nested *Entity View* **asset** in the same prefab.

![Entity Prototype Asset and &quot;Self&quot; View Asset.](https://doc.photonengine.com/docs/img/quantum/v3/manual/entityprototype-viewselfasset.png)

*Entity Prototype Asset and &quot;Self&quot; View Asset.*

### Separate from Prototype

To set up and link a view separate from the *Entity Prototype* asset:

1. Add `QuantumEntityView` to the GameObject which should represent the view;
2. Create a Prefab of that GameObject;
3. This will create an *Entity View* **Asset** nested in the prefab.

![Entity Prototype Asset and separate Entity View Asset.](https://doc.photonengine.com/docs/img/quantum/v3/manual/entityprototype-viewseparate.png)

*Entity Prototype Asset and separate Entity View Asset.*

4. Link the *View* field from an *Entity Prototype* which does not have a `QuantumEntityView` associate with it. Reference the newly created *Entity View Asset*. This can be done via drag-and-drop or using the Unity context search menu.

![Linking an Entity Prototype with a separate Entity View Asset.](https://doc.photonengine.com/docs/img/quantum/v3/manual/entityprototype-viewseparateasset.png)

*Linking an Entity Prototype with a separate Entity View Asset.*

### Important

For an *Entity View* to be visible in Unity, the scene has to have a `QuantumEntityViewUpdater` script.
