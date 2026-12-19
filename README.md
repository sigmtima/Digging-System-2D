
# 2D Digging System

<p align="left">
  <img src="https://img.shields.io/badge/Unity-6000.3.7f1-black?logo=unity" />
  <img src="https://img.shields.io/badge/Language-C%23-blue" />
  <img src="https://img.shields.io/badge/DI-VContainer-purple" />
</p>

A Unity 2D prototype for mouse-based block targeting and hammer-driven digging.

## Gameplay Showcase

<p align="center">
  <img src="docs/demo.gif" alt="Gameplay Demo" width="100%" />
</p>

## Try the Project

**[Download the latest build](https://github.com/sigmtima/Digging-System-2D/releases/latest)** · [View all releases](https://github.com/sigmtima/Digging-System-2D/releases)

## Features

- Detect blocks under the mouse cursor.
- Validate targets against the hammer's reach.
- Highlight valid and out-of-range targets.
- Apply configurable damage and destroy blocks.
- Activate block drops when destroyed.
- Configure hammer and block data with ScriptableObjects.
- Manage dependencies with VContainer.

## Tech Stack

- **Engine:** Unity 6000.3.7f1
- **Language:** C#
- **Input:** Unity Input System
- **Dependency Injection:** VContainer
- **2D Physics:** Unity Physics 2D

## Architecture

The digging system is split into focused components:

- `HammerController` coordinates targeting and the digging action.
- `HammerTargetDetector` finds blocks and checks reach.
- `HammerTargetVisualizer` displays the current target state.
- `HammerTargetResult` stores the detected block and validation status.
- `Block` handles damage, destruction, and drop activation.
- `HammerData` and `BlockData` store ScriptableObject configuration.

```mermaid
flowchart LR
    A[InputManager] --> B[HammerController]
    B --> C[HammerTargetDetector]
    C --> B
    B --> D[HammerTargetVisualizer]
    B --> E[Block]
```

The player uses a generic state machine for movement and digging states. `PlayerController` provides the player's position and controls whether digging can start.

## Project Structure

```text
Scripts/
├── Core/             # State machine and DI setup
├── DiggingSystems/   # Block and hammer mechanics
├── Input/            # Input System handling
└── Player/           # Player states and camera

AnimationHashes.cs   # Animator parameter hashes
StateMachineT.cs     # Generic state machine
```

## Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/sigmtima/Digging-System-2D.git
   ```

2. Open the project with Unity 6000.3.7f1.
3. Install the Unity Input System and VContainer packages.
4. Open the main scene and assign the required Inspector references.
5. Configure the Input Actions asset and press **Play**.

## Configuration

Create the ScriptableObject assets from the Unity editor menus.

### Hammer Data

Create through `Configs/Digging/Hammer Data`.

| Field | Description |
|---|---|
| `BlockLayer` | Layers used for block detection. |
| `ReachRadius` | Maximum valid target distance. |
| `Power` | Damage dealt per hit. |

### Block Data

Create through `Configs/Digging/Block Data`.

| Field | Description |
|---|---|
| `HitsToBreak` | Hits required to destroy the block. |
| `Prefab` | Drop object activated on destruction. |

### Movement Data

Create through `Configs/Player/Movement Data` to configure walking and jumping.

## Controls

Input is handled through the Unity Input System. Set the desired bindings in the project's Input Actions asset.

## Roadmap / Future Improvements

- Implement object pooling for block drops.
- Switch point detection to `Physics2D.OverlapPoint`.
- Integrate `IDamageable` into the hammer's damage workflow.
- Add configurable drop validation and handling.