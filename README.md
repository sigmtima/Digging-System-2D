# 2D Digging System — Unity

A small Unity 2D project focused on a modular **block detection, targeting, and destruction system**. The main goal was to practice gameplay architecture: separating responsibilities, working with interfaces, configuring gameplay through `ScriptableObject` assets, and managing dependencies with VContainer.

> **Project focus:** the digging mechanic and the interaction between its components. Player movement and animation states are included to support the mechanic, but are not the primary focus of this project.

<p align="left">
  <img src="https://img.shields.io/badge/Unity-6000.x-black?logo=unity" alt="Unity" />
  <img src="https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white" alt="C Sharp" />
  <img src="https://img.shields.io/badge/DI-VContainer-blue" alt="VContainer" />
  <img src="https://img.shields.io/badge/Physics-Physics2D-orange" alt="Unity Physics2D" />
</p>

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Digging System Architecture](#digging-system-architecture)
  - [Component Responsibilities](#component-responsibilities)
  - [Interaction Flow](#interaction-flow)
  - [Target Detection Result](#target-detection-result)
  - [Block Destruction](#block-destruction)
- [Supporting Architecture](#supporting-architecture)
  - [Player State Machine](#player-state-machine)
  - [Dependency Injection](#dependency-injection)
  - [Interfaces](#interfaces)
- [Project Structure](#project-structure)
- [Technologies and Patterns](#technologies-and-patterns)
- [Setup](#setup)
- [Current Scope](#current-scope)

---

## Overview

The digging mechanic is built from separate components instead of placing mouse detection, target highlighting, player action handling, and block destruction into one script.

The main components are:

- `HammerController` — coordinates the digging action.
- `HammerTargetDetector` — detects a block under the mouse and checks interaction distance.
- `HammerTargetResult` — represents the result of target detection.
- `HammerTargetVisualizer` — displays the currently detected target.
- `Block` — receives damage and handles its destruction.
- `HammerData` and `BlockData` — store configurable gameplay parameters.

This separation makes the main gameplay flow easier to follow and allows individual parts of the system to be changed without putting all of their responsibilities into the same class.

## Features

- Mouse-based 2D block targeting.
- Layer-based block detection.
- Interaction range validation.
- Different visual feedback for reachable and out-of-reach blocks.
- Configurable hammer power and reach radius.
- Configurable block durability.
- Damage handling through an interface.
- Drop object pre-instantiation and activation on block destruction.
- Player digging state integration.
- Dependency registration through VContainer.

---

## Digging System Architecture

### Component Responsibilities

#### `HammerController`

The central coordinator of the digging mechanic. It implements `IPlayerAction` and connects input, target detection, target visualization, and the player controller.

Its responsibilities:

- Subscribes to the `InputManager.ShootPressed` event.
- Calls `HammerTargetDetector.Detect()` to obtain the current target.
- Compares the new `HammerTargetResult` with the previous result.
- Updates the visualizer only when the target result changes.
- Checks whether the player can dig and whether the current target is valid.
- Changes the player to the digging state and applies hammer damage to the block.

The controller coordinates the action; the actual target search and block durability logic live in other components.

#### `HammerTargetDetector`

Responsible for detecting the block currently under the mouse cursor and determining whether it is within the player's reach.

It uses:

- `Camera.ScreenToWorldPoint()` to convert the mouse position into world coordinates.
- `Physics2D` and the configured `BlockLayer` to detect a block.
- `IPlayerPositionProvider` to obtain the player's position without depending on the concrete player implementation for that purpose.
- `HammerData.ReachRadius` to validate the interaction distance.

The detector returns a `HammerTargetResult`. It does not apply damage, change player states, or display target visuals.

#### `HammerTargetResult` and `TargetStatus`

`HammerTargetResult` is a `readonly struct` that contains:

- `Block` — the detected block reference.
- `Status` — the result status represented by `TargetStatus`.

| Status | Meaning |
| --- | --- |
| `None` | No valid block was detected under the cursor. |
| `Valid` | A block was detected and is within interaction range. |
| `OutOfReach` | A block was detected, but it is outside interaction range. |

The struct implements `IEquatable<HammerTargetResult>` and overloads `==` and `!=`. This allows `HammerController` to compare detection results and avoid refreshing the target visual when the result has not changed.

#### `HammerTargetVisualizer`

Responsible only for the target selection visual.

It receives a `HammerTargetResult` and:

- Hides the selection frame when there is no target.
- Positions the frame at the detected block.
- Uses green for a reachable target.
- Uses red for a target outside interaction range.

The visualizer does not perform physics queries or decide whether a block can be damaged.

#### `HammerData`

A `ScriptableObject` that stores hammer settings:

| Property | Description |
| --- | --- |
| `BlockLayer` | Layer mask used for block detection. |
| `ReachRadius` | Maximum distance at which a block can be targeted for digging. |
| `Power` | Damage applied by one hammer hit. |

The values can be configured in the Unity Inspector. `OnValidate()` clamps reach radius to a non-negative value and power to at least `1`.

### Interaction Flow

```mermaid
flowchart TD
    A[InputManager: ShootPressed] --> B[HammerController]
    C[Mouse position] --> D[HammerTargetDetector]
    D --> E{Block detected?}
    E -- No --> F[TargetStatus.None]
    E -- Yes --> G{Within reach?}
    G -- Yes --> H[TargetStatus.Valid]
    G -- No --> I[TargetStatus.OutOfReach]
    F --> J[HammerTargetResult]
    H --> J
    I --> J
    J --> B
    B --> K[HammerTargetVisualizer]
    B --> L{Player can dig and target is valid?}
    L -- No --> M[Ignore action]
    L -- Yes --> N[Change to PlayerDiggingState]
    N --> O[Block.TakeDamage]
    O --> P{Durability depleted?}
    P -- No --> Q[Block remains active]
    P -- Yes --> R[Activate drop and deactivate block]
```

The detector is polled by `HammerController` during `Update()`. The input event triggers the actual digging action. The controller only applies damage when the player can dig and the current target has `TargetStatus.Valid` with a non-null block reference.

### Target Detection Result

The target result is represented as a value containing both the target reference and its status, rather than passing only a `Block` reference around.

This makes the distinction between **no target**, **reachable target**, and **detected but unreachable target** explicit. The same result can be consumed by the controller and visualizer without either component needing to repeat the detection checks.

### Block Destruction

#### `Block`

`Block` implements `IDamageable` and is responsible for its own durability and destruction.

Its current behavior:

1. Initializes its remaining hit count from `BlockData.HitsToBreak`.
2. Pre-instantiates the configured drop prefab and deactivates it.
3. Receives damage through `TakeDamage(int amount)`.
4. Activates the prepared drop when durability reaches zero.
5. Applies an impulse to the drop's `Rigidbody2D`.
6. Deactivates the block GameObject.

The `_isBroken` flag prevents the drop activation logic from running more than once.

#### `BlockData`

A `ScriptableObject` containing block-specific configuration:

| Property | Description |
| --- | --- |
| `HitsToBreak` | Initial durability expressed as the amount of damage required to destroy the block. |
| `Prefab` | Drop GameObject prepared by the block and activated on destruction. |

`OnValidate()` ensures that `HitsToBreak` is at least `1`.

---

## Supporting Architecture

### Player State Machine

The player uses a state machine to keep player behavior separated into individual states. The digging mechanic uses `PlayerDiggingState` to handle the player-side response to a digging action.

The generic state machine consists of:

- `StateMachine<T>` — stores the current state and manages transitions.
- `BaseState<T>` — defines the common state lifecycle methods: `Enter`, `Update`, `FixedUpdate`, `LateUpdate`, and `Exit`.
- `PlayerContext` — provides player-related references required by the states.

`PlayerDiggingState` stops the player's Rigidbody2D velocity, checks whether the player is grounded, plays the digging animation, and returns the player to the idle state when the animation finishes.

Player movement is included to support the gameplay interaction; it is not the central subject of this project.

### Dependency Injection

The project uses **VContainer**. `GameLifetimeScope` configures the dependencies used by the gameplay systems.

The current registrations include:

- `InputManager` and `HammerController` from the scene hierarchy.
- `HammerTargetDetector` and `HammerTargetVisualizer` as singleton registrations.
- `RuntimeMovementData` as a singleton registration.
- Scene references for the main camera and selection frame.
- `MovementData` and `HammerData` configuration instances.
- `PlayerController`, registered both as itself and as `IPlayerPositionProvider`.

This keeps dependency setup in the composition root (`GameLifetimeScope`) instead of constructing these dependencies inside the gameplay components.

### Interfaces

The code uses interfaces to define interactions between systems:

| Interface | Role in the project |
| --- | --- |
| `IDamageable` | Exposes the damage-taking contract implemented by `Block`. |
| `IPlayerAction` | Exposes an executable player action implemented by `HammerController`. |
| `IPlayerPositionProvider` | Provides player position to systems such as `HammerTargetDetector`. |

These abstractions help consumers depend on the required capability rather than the full implementation of another component.

---

## Project Structure

The following tree represents the scripts included in the project archive:

```text
_Project/Scripts/
├── Core/
│   └── IInteractable.cs
│
├── DiggingSystems/
│   ├── Blocks/
│   │   ├── Block.cs
│   │   └── BlockData.cs
│   ├── HammerController.cs
│   ├── HammerData.cs
│   ├── HammerTargetDetector.cs
│   ├── HammerTargetResult.cs
│   └── HammerTargetVisualizer.cs
│
├── Player/
│   ├── CameraFollow.cs
│   └── Movement/
│       ├── MovementData.cs
│       ├── PlayerContext.cs
│       ├── PlayerController.cs
│       ├── PlayerDiggingState.cs
│       ├── PlayerIdleState.cs
│       ├── PlayerJumpData.cs
│       ├── PlayerJumpState.cs
│       ├── PlayerMoveState.cs
│       └── RuntimeMovementData.cs
│
├── StateMachine/
│   ├── BaseStateT.cs
│   └── StateMachineT.cs
│
└── GameLifetimeScope.cs
```

> Note: the archive contains the scripts listed above. Other project assets, scenes, prefabs, and settings are not represented in this script tree.

---

## Technologies and Patterns

- **Unity / C#** — game engine and gameplay implementation.
- **Unity Physics2D** — mouse-based block detection.
- **ScriptableObjects** — editable hammer and block configuration.
- **VContainer** — dependency injection and dependency registration.
- **State Machine** — separation of player behavior into states.
- **Interfaces** — contracts for damage, player actions, and player position.

---

## Setup

1. Clone or download this repository.
2. Open the project with a compatible Unity Editor version.
3. Ensure the VContainer package is installed in the project.
4. Add the required scene objects and assign the serialized references in `GameLifetimeScope`.
5. Configure `HammerData` and `BlockData` assets in the Inspector.
6. Set up the block GameObjects with the required components and layers. The configured drop prefab must contain a `Rigidbody2D` because the block applies an impulse when the drop is activated.
7. Ensure the scene contains the required player and input components, and that the selection frame has a `SpriteRenderer` if its color feedback is required.

The archive provided for this README contains C# scripts only, so exact Unity Editor version, package versions, scene setup, and input bindings should be confirmed in the complete Unity project before publishing.

---

## Current Scope

This project is a focused implementation of a 2D digging and block destruction mechanic. It demonstrates separation between target detection, target result representation, visual feedback, action coordination, and block damage handling.

The current implementation is intentionally limited in scope. It does not claim to provide a complete inventory/drop collection pipeline, a generalized object pooling framework, or a fully data-driven tool system. Those features can be developed separately if they become necessary for the game.

---
