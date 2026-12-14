# The arena

A top-down shooter that every solution plays by the same rules: characters that speed up, slide along walls and push
each other apart, bots that chase whoever is nearest, shots that fly, hit and kill, and lives that start again. It
measures what prediction costs when a game does something each tick. `held-input-v3` (../README.md) measures it when
the game does next to nothing.

- `ArenaRules.cs` has the rules in whole numbers, with no engine's mathematics or physics in them.
- `ArenaWorld.cs` runs a tick of them over arrays, for the solutions whose game code is plain C#.
- `../ArenaCheck` runs it alone and prints the state's hash after a number of ticks.

## What is equal

- **The rules**, to the bit. With `-arenaScripted` a player's pilots follow a script instead of the network, the match
  stops after a number of ticks, and its hash has to be `ArenaCheck`'s.
- **No order decides anything.** Every phase of a tick reads what the one before it left, and adds up or picks the
  lowest index. Solutions that run objects one by one, and those that run them on several threads, agree.
- **The population**: one actor for each player and bots for the rest, six tiles of floor an actor, so a crowd of any
  size is as dense. More bots are more work; nothing else changes.

## What is each solution's own

- How the state is kept, sent, rolled back and spread over threads, as its documentation has it done.
- Whether a shot is an object of its own or a slot of the one who fired it.

## A tick

1. Commands: a player's newest is held until the next. Bots think every eighth tick.
2. Moves, each axis stopped by walls.
3. Pushes between those that overlap, worked out for all, then done.
4. Shots fly, end in walls, and hit the lowest index they touch.
5. Damage, deaths, kills, next lives, new shots, which fly from the next tick on.
