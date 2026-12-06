# Nocturney

A 3D endless-runner-style dodging game set at night. You steer a glowing cube down
a dark path, avoid obstacles, collect **Mystic crystals** and use them to power
jump and slow-motion pads.

I made it in high school (around 2021), starting from
[Brackeys](https://www.youtube.com/@Brackeys)' "How to make a Video Game"
Unity tutorial series, and then kept extending it with my own levels, mechanics,
menus and a shop.

<p align="center">
  <img src="docs/images/title-screen.png" alt="Nocturney title screen" width="49%">
  <img src="docs/images/gameplay.png" alt="Gameplay in tutorial level 1" width="49%">
</p>

## Gameplay

- The cube moves forward on its own. You steer left and right to avoid obstacles
  and stay on the path. Hitting an obstacle or falling off restarts the level.
- **Mystic crystals** are collected along the way. The more you carry, the
  brighter the light around your cube.
- **Pads** cost one Mystic crystal each. Press Space while you're on one:
  - **Jump pads** launch you into the air with a random flip.
  - **Slow-motion pads** slow time down for a stretch of the track.
- The death counter at the start of each level shows how many tries it has taken.

### Controls

| Action | Keys |
|---|---|
| Move left / right | `A` / `D` or `←` / `→` |
| Use a pad | `Space` |
| Pause | `Esc` (also `P` in the web version) |

Controls are keyboard only. There are no touch controls.

### Levels

| Collection | Levels | Notes |
|---|---|---|
| Tutorial | 6 | Start here |
| Base | 10 | The main levels |
| Mystic | 6 | |
| Impossible | 4 | Unlocked after 15 levels. Unusual challenges such as invisible obstacles and hidden paths |

Levels unlock one after another. Progress is saved automatically.

### Shop

The shop has alternative models for the player cube. Some are unlocked by
reaching a level (for example `6t` means "complete tutorial level 6"), others are
bought with Mystic crystals. Each model has to be bought before the next one.

## Project

| | |
|---|---|
| Engine | Unity. The exact version is in [`ProjectSettings/ProjectVersion.txt`](ProjectSettings/ProjectVersion.txt) |
| Rendering | Universal Render Pipeline (URP) with post-processing |
| Language | C#. Code and comments are partly in Italian |
| Tweening | [LeanTween](https://github.com/dentedpixel/LeanTween) |

### Opening the project

1. Install the Unity version listed in `ProjectSettings/ProjectVersion.txt` through
   [Unity Hub](https://unity.com/download).
2. In Unity Hub, choose **Add › Add project from disk** and select this folder.
3. Open `Assets/Scenes/StartScene.unity` and press Play.

The first time you open it, Unity rebuilds the `Library/` folder, which can take a
few minutes.

### Folder structure

```
Assets/
├── Scenes/            StartScene, Menù, Crediti and the levels
│   ├── Tutorial/      t1–t6
│   ├── Normali/       n1–n10 (base) and Imp1–Imp4 (impossible)
│   └── Mistici/       m1–m6 (mystic)
├── Scripts/           Gameplay, UI and save code
├── Resources/         Player models and materials, obstacle presets
├── Meshes&Prefabs/    3D models, level pieces and UI prefabs
├── Materials/, Fonts/, Animations/
└── LeanTween/         Third-party tweening library
```

Main scripts:

| Script | What it does |
|---|---|
| `Movimento.cs` | Forward thrust and left/right movement |
| `Collisione.cs` | Obstacle collisions and the death effect |
| `GameManager.cs` | Level completion, restarts, unlocking and the player model |
| `MisticManager.cs` | Mystic crystal pickups |
| `PedanaBehaviour.cs` | Jump and slow-motion pads |
| `SaveManager.cs` | Saves and loads progress |
| `ShopManager.cs` | The model shop |
| `LevelSelection.cs`, `ButtonBlocker.cs` | Level select menu and locked levels |
| `LevelComplete.cs` | Which scene loads after each level |
| `PauseMenu.cs` | Pause menu |

> **Note:** `LevelComplete.cs` relies on scene build indexes (the end of each
> collection). If you add, remove or reorder scenes in **Build Settings**, update
> those indexes too.

### Building

Desktop builds use the normal **File › Build Settings** window, with
`StartScene` first in the scene list.

A browser (Web) version is being prepared on the `publishing-fixes` branch. It
upgrades the project to Unity 6 and adds a **Tools › Build for Combo (Web)** menu
item and a ZIP check script.

## Credits

- Game by **Hinoki**
- Based on [Brackeys](https://www.youtube.com/@Brackeys)' Unity tutorial series
- [LeanTween](https://github.com/dentedpixel/LeanTween) by Dented Pixel (MIT license)
- [Roboto](https://fonts.google.com/specimen/Roboto) font by Google (Apache License 2.0)
