# Board Game

A 3D single-player board game built with Unity 6 and C# for the Joker Games case study. Players roll dice, move along an infinite looping board, and collect fruit items into their inventory.

---

### Gameplay
[![Board Game Gameplay](https://img.youtube.com/vi/oY1NnmgITvM/0.jpg)](https://www.youtube.com/watch?v=oY1NnmgITvM)

---

## Features

### Inventory System
- Three item types: **Apple**, **Pear**, **Strawberry**
- Quantities persist between sessions via `SaveManager` (JSON)
- Real-time UI in the top-right corner with punch animations and coin fly effects when items are collected

### 3D Map Generation
- Board data loaded from `Resources/board_data.json`
- 20-tile linear board that loops infinitely — absolute index never wraps, data index uses modulo
- Sliding window of 7 visible `TileView` objects; tiles recycle left-to-right as the player advances
- Each tile displays its index number and reward (icon + amount)
- 10 randomized `TileModel` 3D meshes assigned from a pool on board creation

### Dice Mechanics
- Physics-based dice with Rigidbody throw and corrective torque (`SteerToFace`) that nudges each die toward the correct face as it slows
- Final snap alignment via smooth rotation coroutine
- Each die has a text input field (1–6). If left empty, a random value is used; if filled, that value is used. The resolved value is always shown in the field before the roll. Fields clear after each roll
- Dice count selector (1–6) with animated panel and persistent selection
- Roll button blocked during movement and reward animation

### Creatives
- **Squash & Stretch** on player hop (arc stretch + landing squash)
- **Model rotation** — idle at 90°, snaps to 0° before hopping, returns to 90° on landing
- **Coin fly animation** from reward popup icon to inventory slot
- **Particle FX**: jump dust, dice dust, per-item reward burst, confetti on start tile pass-through
- Random player model spawned from a pool of 5 at game start

---

## Architecture

### Event System

`GameEvents.cs` is a static event bus. No system holds a direct reference to another — they communicate exclusively through events.

```csharp
GameEvents.OnDiceRollCompleted += HandleRollCompleted;  // subscribe
GameEvents.RollRequested(values);                        // publish
GameEvents.OnDiceRollCompleted -= HandleRollCompleted;  // unsubscribe
```

Subscribe in `OnEnable`, unsubscribe in `OnDisable`.

### Object Pooling

All runtime-spawned objects use pools to avoid `Instantiate`/`Destroy` per frame:

| Pool | Owner | Size |
|---|---|---|
| TileView | BoardManager | 7 |
| TileModel | BoardManager | 10 |
| Coin (UI Image) | RewardPopupUI | 20 |
| JumpFX, DustFX | FXManager | 6 / 4 |
| RewardFX (×3) | FXManager | 4 each |
| ConfettiFX | FXManager | 2 |

---

## Map Generation

The board is defined in `Resources/board_data.json` and loaded at runtime via `JsonBoardLoader`. The data is deserialized into a `BoardData` object containing a list of `TileData` entries, each with an index, reward type, and reward amount.

`BoardManager` maintains a **sliding window** of 7 visible `TileView` objects. As the player advances, tiles that fall off the left edge are recycled to the right — repositioned, reinitialised with new data, and assigned a new `TileModel` from the pool.

The board loops infinitely. The player's absolute index never resets; the data index is derived with a modulo formula that handles negative indices correctly:

```csharp
_boardData.tiles[((absoluteIndex % TileCount) + TileCount) % TileCount]
```

At startup, the window starts at `-LeftBuffer` so the tiles to the left of the start position are already visible, giving the illusion of a continuous road.

Each tile's 3D mesh is picked randomly from a pool of 10 `TileModel` prefabs and attached on initialisation.

---

## Persistence

`SaveManager` writes a `save.json` file to `Application.persistentDataPath` (platform-specific, e.g. `AppData/LocalLow` on Windows). The file is created on first save and loaded automatically on startup.

Saved fields:

| Field | Default |
|---|---|
| `apples` | 0 |
| `pears` | 0 |
| `strawberries` | 0 |
| `diceCount` | 2 |

In the Editor, the **ClearData** button on the `SaveManager` component resets all fields to default and overwrites the file immediately.

---

## Scripts

### Core

| Script | Responsibility |
|---|---|
| `GameEvents.cs` | Static event bus. Decouples all systems. |
| `GameManager.cs` | Handles tile landing — applies reward, triggers FX and popup. |
| `BoardManager.cs` | Loads JSON, manages TileView + TileModel pools, sliding window scroll. |
| `DiceController.cs` | Physics dice roll, SteerToFace corrective torque, final alignment. |
| `InventoryManager.cs` | Item quantities. Fires `OnInventoryChanged`. |
| `SaveManager.cs` | JSON persistence for inventory and dice count. Inspector has a **ClearData** button (Editor only) to reset save data. |
| `JsonBoardLoader.cs` | Deserializes `board_data.json` into `BoardData`. |

### Controllers

| Script | Responsibility |
|---|---|
| `PlayerController.cs` | Hop movement, squash & stretch, model rotation, confetti trigger. |
| `TileView.cs` | Tile visual: index label, reward icon, reward amount. |
| `FXManager.cs` | Singleton. Particle pool for jump, dust, reward, confetti FX. |

### UI

| Script | Responsibility |
|---|---|
| `DiceInputUI.cs` | Dice count selector, roll button, entry animations. |
| `DiceEntryUI.cs` | Single dice input field. Accepts 1–6; empty fields fall back to random. |
| `InventoryUI.cs` | Item counts with punch animation. Tracks coins in-flight independently from InventoryManager. |
| `RewardPopupUI.cs` | Reward popup with Play→Close animator, coin pool, coin fly coroutine. |

### Models / Interfaces

| Script | Responsibility |
|---|---|
| `ItemType.cs` | Enum: Apple, Pear, Strawberry. |
| `TileData.cs` | Tile data model parsed from JSON. |
| `DiceRollResult.cs` | Dice values + sum. |
| `ItemIconLibrary.cs` | ScriptableObject: sprite lookup by ItemType. |
| `IDiceRoller.cs` | Interface for dice rolling. |
| `IInventoryService.cs` | Interface for inventory operations. |
| `ITileReward.cs` | Interface for tile reward application. |
| `IBoardLoader.cs` | Interface for board data loading. |

---

## Game Flow

```
Game Start
    ↓ BoardManager loads JSON, creates tile pool
    ↓ DiceController creates dice pool
    ↓ PlayerController spawns random model
Roll Button Pressed
    ↓ GameEvents.RollRequested → DiceController.StartRoll
    ↓ Physics + SteerToFace + FinalAlign
    ↓ GameEvents.DiceRollCompleted → PlayerController.MoveBySteps
    ↓ Player hops tile by tile (squash & stretch)
    ↓ GameEvents.PlayerLanded → GameManager.HandleLandedOnTile
    ↓ (if reward) FX + RewardPopup + coin fly → InventoryUI.PunchAndIncrement
    ↓ GameEvents.RewardAnimationCompleted → Roll button re-enabled
```

---

## Assets

- 3D Models: [Sketchfab](https://sketchfab.com), [Kenney.nl](https://kenney.nl)

---

## Built With

- Unity 6 (6000.0.X)
- C#
- TextMeshPro
- Git
