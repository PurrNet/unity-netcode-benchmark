# The arena

A top-down shooter that every solution plays by the same rules: characters that speed up, slide along walls and push
each other apart, bots that chase whoever is nearest, shots that fly, hit and kill, and lives that start again. It
measures what prediction costs when a game does something each tick. `held-input-v3` (../README.md) measures it when
the game does next to nothing.

- `ArenaRules.cs` has the rules in whole numbers, with no engine's mathematics or physics in them.
- `ArenaWorld.cs` runs a tick of them over arrays, for the solutions whose game code is plain C#.
- `../ArenaCheck` runs it alone and prints the state's hash after a number of ticks.

## What is equal

- **The rules**, to the bit. With `-arenaUntil <tick>` the players' buttons follow a script instead of the network, the
  match stops after that tick, and its hash has to be the one `ArenaWorld` alone comes to, or the case fails.
- **No order decides anything.** Every phase of a tick reads what the one before it left, and adds up or picks the
  lowest index. Solutions that run objects one by one, and those that run them on several threads, agree.
- **The population**: one actor for each player and bots for the rest, six tiles of floor an actor, so a crowd of any
  size is as dense. More bots are more work; nothing else changes.

## What is each solution's own

- How the state is kept, sent, rolled back and spread over threads, as its documentation has it done.
- How its code finds who is near: the Framework searches its entities by tile, the others look up the same tiles in
  arrays the arena's world fills each tick.
- What a shot is. In the Framework and Quantum it's an entity, spawned and destroyed. In PurrDiction, FishNet and Fusion
  it's one of three slots in its shooter's state: a networked object for each, which lives half a second, costs them far
  more.

| Solution | Where a tick is played |
|---|---|
| Framework | A `[Simulate]` method a phase, over each kind of component |
| Quantum | One `SystemMainThread`, over its components |
| PurrDiction | One `PredictedIdentity`'s `LateSimulate`, over the actors, as its documentation has shared changes made |
| FishNet | After every actor's `[Replicate]`, in `OnPostTick` and after each replayed tick. A bot's input is one `true`: FishNet stops sending the state of an object with no input |
| Fusion | One `NetworkBehaviour`'s `FixedUpdateNetwork`, run after the actors' |

## Running it

The workload is said where the objects are counted, in a workflow's `object_counts` or `--objects`:

- `arena:256,1024`: the arena with 256 and with 1,024 actors in all, players included, also where plain counts are for
  each client (`fleet`).
- `arena-scripted:256`: the check above, stopped at the tick a match of 15 seconds reaches.

The report has the arena in a table of its own, with the arena's ticks a second: below the tick rate, the server or a
client couldn't keep up.

## A tick

1. Commands: a player's newest is held until the next. Bots think every eighth tick.
2. Moves, each axis stopped by walls.
3. Pushes between those that overlap, worked out for all, then done.
4. Shots fly, end in walls, and hit the lowest index they touch.
5. Damage, deaths, kills, next lives, new shots, which fly from the next tick on.
