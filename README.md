<h1 align="center">PunchThrough</h1>

<p align="center">
  <strong>A fast reaction runner where punching the right walls builds speed, score and combo.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.2.12f1-000000?logo=unity&logoColor=white" alt="Unity 6000.2.12f1">
  <img src="https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/URP-17.2.0-5C3EE8" alt="Universal Render Pipeline">
  <img src="https://img.shields.io/badge/Status-Prototype-ad7fd7" alt="Prototype">
</p>

## Overview

PunchThrough is a Unity gameplay prototype built around a simple visual rule and an escalating pace:

- **Red walls** must be punched.
- **Blue walls** must be passed without punching.
- **Green walls** mark the end of the run.

Correct reactions increase score, combo and speed. Mistakes reset the combo and slow the player down, while the wall patterns become more demanding over time.

## Core Systems

- Automatic forward movement with speed recovery.
- Input System-driven punch timing and an active hitbox window.
- Simple and double-wall difficulty modes.
- Procedural wall patterns with shrinking spacing and increasing double-wall probability.
- Infinite ground chunks spawned and removed around the player.
- Combo-based scoring and a timed finish condition.
- Physics-driven wall fragments and impact feedback.

## Technical Highlights

| System | What it does |
|---|---|
| [PlayerController](Assets/Scripts/Player/PlayerController.cs) | Drives forward movement, punch timing, collision rules and speed changes. |
| [PunchHitbox](Assets/Scripts/Player/PunchHitbox.cs) | Validates wall hits only during the active punch window. |
| [WallSpawner](Assets/Scripts/Wall/WallSpawner.cs) | Generates increasingly difficult wall patterns and the final goal wall. |
| [MapGenerator](Assets/Scripts/Map/MapGenerator.cs) | Streams reusable ground chunks ahead of the player. |
| [Wall](Assets/Scripts/Wall/Wall.cs) | Creates colored physics fragments and continues the obstacle flow after a hit. |
| [GameManager](Assets/Scripts/GameManager.cs) | Stores score and combo state and connects gameplay to the HUD. |

## Tech Stack

- Unity 6000.2.12f1
- C#
- Unity Input System 1.14.2
- Universal Render Pipeline 17.2.0
- Rigidbody physics
- TextMesh Pro UI

## Open the Project

1. Clone the repository.
2. Add the project through Unity Hub.
3. Open it with Unity **6000.2.12f1**.
4. Open `Assets/Scenes/Menu.unity`.
5. Press Play, choose a difficulty and use the configured **Punch** action.

## Project Status

PunchThrough is an active gameplay prototype. Its mechanics and project structure are available in the repository, while presentation, balancing and showcase media are still being developed.

## Author

Designed and developed by **Léo-Paul Vray**.
