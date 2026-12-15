# Apocalypse Mod

Makes R.E.P.O. wilder: mutated enemies, apocalyptic events and rising pressure. Fun and chaotic, never punishing.

![Status](https://img.shields.io/badge/Status-Early%20development-red)
![Version](https://img.shields.io/badge/Version-0.4.0-blue)

## Features

- **Enemy mutations**: some enemies spawn mutated (Fast, Regenerating, Golden, Giant, Mini) and show it next to their name when grabbed
- **Apocalyptic events**: each level has a 75% chance of Blood Moon, Blackout, Earthquake, Meteor Shower or Wild Gravity, announced on screen
- Mutations and events are decided by the host and work without any setup
- Multiplayer: **the host must have the mod**; players with the mod also see the mutation in the grab UI, the new enemy size and the event visuals
- French translation of the mutation and event names
- Independent from RPGSkillsMod, and compatible with it

## Mutations

| Mutation | Effect |
|---|---|
| **Fast** | Moves twice as fast |
| **Regenerating** | Slowly heals itself |
| **Golden** | 50% more health, drops an extra valuable |
| **Giant** | Twice as big, twice the health |
| **Mini** | Half the size, faster, 25% less health |

## Events

| Event | Effect |
|---|---|
| **Blood Moon** | Red level, 3 extra enemies, valuables worth 50% more |
| **Blackout** | Lights flicker then go out in waves |
| **Earthquake** | Camera shake, valuables jump, brown-yellow fog |
| **Meteor Shower** | Meteors with a warning light and a small explosion |
| **Wild Gravity** | Floating objects, low gravity, blue-white fog |

Details are in the wiki: [Mutations](wiki/Mutations.md), [Events](wiki/Events.md). Upcoming features are tracked in [PLAN.md](PLAN.md).

## Installation

Install **ApocalypseMod** with your mod manager; BepInEx is installed automatically as a dependency.

## Configuration

`EnableMod` turns the mod off; `DebugMode` mutates every enemy and triggers an event on every level (restart required); `DebugEvent` forces a given event in debug mode.

The host's config decides what happens in the game: `EnableMutations` / `EnableEvents` turn all mutations / events off, and each mutation (`Fast`, `Regenerating`, `Golden`, `Giant`, `Mini`) and event (`BloodMoon`, `Blackout`, `Earthquake`, `MeteorShower`, `WildGravity`) has its own on/off entry. All are in the BepInEx config.

## Contact, Bugs & Ideas

Open an issue on the [GitHub repository](https://github.com/Spefire/ApocalypseMod_REPO).
