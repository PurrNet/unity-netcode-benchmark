---
title: Commands
url: https://doc.photonengine.com/quantum/v3/manual/commands
product: quantum
version: v3
language: en-us
description: "Send data to the Quantum 3 simulation outside the per-tick input flow with Commands: fire one-off player actions like purchases or spawns, fully deterministic."
timestamp: 2026-11-06
---

# Commands

## Introduction

Quantum Commands are an alternative to sending data to the Quantum simulation other than using Inputs. Commands are similar to Quantum Inputs but **are not** required to be sent every tick and can be triggered in specific situations instead.

Here is a video that elaborates on this topic within an example project:

[Photon Quantum Explained: Inputs vs Commands (Deterministic Multiplayer Guide)](https://www.youtube.com/embed/mr0H37pwEqU?si=1WWNfU_9VH2N7qFu)

Quantum Commands are fully reliable. By default, the server will *always* accept them and confirm it, regardless of the time at which they are sent. A command is locally included in predicted frames and will be quickly executed on the local machine. But for remote clients there is a trade-off; remote clients cannot predict the tick in which the command is received by the simulation, so there is a delay until the Command is received.

Commands are implemented as regular C# classes that inherit from `Photon.Deterministic.DeterministicCommand`. They can contain any serializable data.

```csharp
namespace Quantum
{
  using Photon.Deterministic;

  public class CommandSpawnEnemy : DeterministicCommand
  {
    public AssetRef<EntityPrototype> EnemyPrototype;

    public override void Serialize(BitStream stream)
    {
      stream.Serialize(ref EnemyPrototype);
    }

    public void Execute(Frame frame)
    {
      frame.Create(EnemyPrototype);
    }
  }
}
```

## Commands Setup in the Simulation

With the Command class defined, it now needs to be registered into the `DeterministicCommandSetup`'s factories. Navigate to `Assets/QuantumUser/Simulation` and open the script `CommandSetup.User.cs`. Add, the desired commands to the factory as follows:

```csharp
// CommandSetup.User.cs

namespace Quantum {
  using System.Collections.Generic;
  using Photon.Deterministic;

  public static partial class DeterministicCommandSetup {
    static partial void AddCommandFactoriesUser(ICollection<IDeterministicCommandFactory> factories, RuntimeConfig gameConfig, SimulationConfig simulationConfig) {
      // user commands go here
      // new instances will be created when a FooCommand is received (de-serialized)
      factories.Add(new FooCommand());

      // BazCommand instances will be acquired from/disposed back to a pool automatically
      factories.Add(new DeterministicCommandPool<BazCommand>());
    }
  }
}
```

## Sending Commands From The View

Commands can be sent from anywhere inside Unity.

```csharp
namespace Quantum
{
  using UnityEngine;

  public class EnemySpawnerUI : MonoBehaviour
  {
    [SerializeField] private AssetRef<EntityPrototype> _enemyPrototype;

    public void SpawnEnemy()
    {
      CommandSpawnEnemy command = new CommandSpawnEnemy()
      {
        EnemyPrototype = _enemyPrototype,
      };

      QuantumRunner.Default.Game.AddCommand(command);
    }
  }
}
```

**Quantum 3.1**

`AddCommand()` queues the command.
All commands queued during a frame are packed together and sent once per frame by `QuantumGame.SendBufferedCommands()`, so commands added in the same frame normally arrive on the same tick.
If the queued commands exceed the capacity of one command message, the rest is sent in an additional message.

**Quantum 3.0**

In Quantum 3.0 use `SendCommand()` instead of `AddCommand()`.
Only one command per player and tick is included in the input stream, multiple commands sent at once arrive on consecutive ticks, see the Compound Command Example below.

```csharp
QuantumRunner.Default.Game.SendCommand(command);
```



### Overloads

`AddCommand()` (Quantum 3.0: `SendCommand()`) has two overloads.

**Quantum 3.1**

```csharp
DeterministicCommandSendResult AddCommand(DeterministicCommand command);
DeterministicCommandSendResult AddCommand(Int32 playerSlot, DeterministicCommand command);
```

`SendCommand()` still exists but is obsolete and forwards to `AddCommand()`.

**Quantum 3.0**

```csharp
DeterministicCommandSendResult SendCommand(DeterministicCommand command);
DeterministicCommandSendResult SendCommand(Int32 playerSlot, DeterministicCommand command);
```



Specify the player slot if multiple players are controlled from the same machine. Games with only one local player can ignore the player slot field.

The returned `DeterministicCommandSendResult` tells if the command was accepted:

| Result | Description |
| --- | --- |
| `Success` | The command was accepted. |
| `FailedIsSpectating` | Commands can't be sent in spectating mode. |
| `FailedTooBig` | The serialized command is too big. |
| `FailedSimulationNotRunning` | The simulation is not running. |


## Polling Commands From The Simulation

**Quantum 3.1**

Since Quantum SDK 3.1 multiple commands per frame can be send without requiring additional `Compound Command` handling.

To process commands in the simulation they need to be iterated for each player and each type. It's possible that there are multiple commands on the same type per frame (3.1).

```csharp
public override void Update(Frame frame) {
  for (int player = 0; player < frame.MaxPlayerCount; player++) {
    foreach (var command in frame.GetPlayerCommands<CommandSpawnEnemy>(player)) { 
      command.Execute(frame);
    }
  }
}
```

Or get the overall number of commands for a player and this frame and cast them individually.

```csharp
public override void Update(Frame frame) {
  for (int player = 0; player < frame.MaxPlayerCount; player++) {
    for (int i = 0; i < frame.GetPlayerCommandCount(player); i++) {
      var command = frame.GetPlayerCommand(player, i) as CommandSpawnEnemy;
      command?.Execute(frame);
    }
  }
}
```

**Quantum 3.0**

To receive and handle Commands in a Quantum system `Update()` method poll the frame for a specific player:

```csharp
public override void Update(Frame frame) {
  for (int player = 0; player < frame.MaxPlayerCount; player++) {
    var command = frame.GetPlayerCommand(player) as CommandSpawnEnemy;
    command?.Execute(frame);
  }
}
```

Or use the overload to try to cast the command right away.

```csharp
public override void Update(Frame frame) {
  for (int player = 0; player < frame.MaxPlayerCount; player++) {
    if (frame.TryGetPlayerCommand<CommandSpawnEnemy>(player, out var command)) { 
      command.Execute(frame);
    }
  }
}
```



### Note

The API does neither enforce, nor implement, a specific callback mechanism or design pattern for Commands. It is up to the developer to chose how to consume, interpret and execute Commands; for example by encoding them into signals, using a Chain of Responsibility, or implementing the command execution as a method in them.

## Examples for Collections

### List

```csharp
namespace Quantum
{
    using System.Collections.Generic;
    using Photon.Deterministic;
    
    public class ExampleCommand : DeterministicCommand
    {
        public List<EntityRef> Entities = new List<EntityRef>();
        
        public override void Serialize(BitStream stream)
        {
            var count = Entities.Count;
            stream.Serialize(ref count);
            if (stream.Writing)
            {
                foreach (var e in Entities)
                {
                    var copy = e;
                    stream.Serialize(ref copy.Index);
                    stream.Serialize(ref copy.Version);
                }
            }
            else
            {
                Entities.Clear();
                for (int i = 0; i < count; i++)
                {
                    EntityRef readEntity = default;
                    stream.Serialize(ref readEntity.Index);
                    stream.Serialize(ref readEntity.Version);
                    Entities.Add(readEntity);
                }   
            }
        }
    }
}
```

### Array

```csharp
namespace Quantum
{
    using Photon.Deterministic;
    
    public class ExampleCommand : DeterministicCommand
    {
        public EntityRef[] Entities;
        
        public override void Serialize(BitStream stream)
        {
            stream.SerializeArrayLength(ref Entities);
            for (int i = 0; i < Entities.Length; i++)
            {
                EntityRef e = Entities[i];
                stream.Serialize(ref e.Index);
                stream.Serialize(ref e.Version);
                Entities[i] = e;
            }
        }
    }
}
```

## Compound Command Example (only 3.0)

> **Info**
> 
> In Quantum 3.1 `CompoundCommand` is obsolete, send multiple commands with `AddCommand()` instead.
> To keep handling grouped commands explicitly, derive from `DeterministicCommandWrapper`.

Only one command can be attached to an input stream per tick. Even though a client can send multiple Deterministic Commands per tick, the commands will not reach the simulation at the same tick, rather they will arrive separately on consecutive ticks. To go around this limitation, is it possible to pack multiple Deterministic Commands into a single `CompoundCommand`, which is provided by the SDK.

Instantiating and sending compound commands from the View:

```csharp
    var compound = new Quantum.Core.CompoundCommand();
    compound.Commands.Add(new FooCommand());
    compound.Commands.Add(new BazCommand());

    QuantumRunner.Default.Game.SendCommand(compound);
```

Intercepting compound commands:

```csharp
public override void Update(Frame frame) {
  for (var i = 0; i < frame.MaxPlayerCount; i++) {
      var compoundCommand = frame.GetPlayerCommand(i) as CompoundCommand;
      if (compoundCommand != null) {
        foreach (var cmd in compoundCommand.Commands) {
          // execute individual commands logic
        }
      }
  }
}
```
