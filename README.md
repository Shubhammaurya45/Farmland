# My Farmland

[![Play on itch.io](https://img.shields.io/badge/itch.io-Play%20on%20Android-FA5C5C?logo=itchdotio&logoColor=white)](https://shubhammaurya45.itch.io/myfarmland)

A cozy 3D farming game for Android, made with Unity (URP). Start with a small plot of land, grow crops, shake fruit from your trees, sell your harvest for coins — then spend those coins to unlock new chunks of farmland and grow your farm piece by piece.

**Play / Download:** [https://shubhammaurya45.itch.io/myfarmland](https://shubhammaurya45.itch.io/myfarmland)

- **Platform:** Android (portrait, touch screen)
- **Version:** 0.1.0 (prototype)
- **Requires:** Android 7.1 (API 25) or newer
- **Price:** Free — no ads, no in-app purchases
- **Offline:** Yes, once installed
- **Made with:** Unity 6000.3.25f1 (URP)

---

## Download & Install (Android)

1. Open the itch.io page on your phone: [shubhammaurya45.itch.io/myfarmland](https://shubhammaurya45.itch.io/myfarmland) and tap **Download** to get `MyFarmland.apk` (~50 MB).
2. Open the downloaded APK from your browser's Downloads list or from the **Files / Downloads** app.
3. If Android asks, allow **"Install unknown apps"** for the app you are opening the APK from (Chrome, Files, etc.), then tap **Install**.
4. If Play Protect shows *"Unsafe app blocked"* or *"App scan recommended"*, tap **Install anyway** — this is normal for APKs not distributed through the Play Store.
5. Launch **My Farmland** from your app drawer and play.

### Updating

Download the newer APK from the same itch.io page and install it over the old version. Your save is kept between updates unless you uninstall the game.

### Save data

- Progress is saved automatically to the app's local storage (`persistentDataPath/Saves/MyGameSave.json`).
- To reset progress: **Settings → Apps → My Farmland → Storage → Clear storage**.

### Troubleshooting

- **"App not installed"** — uninstall an older copy first or free up storage space.
- **Installer blocked** — enable *Install unknown apps* for your browser/file manager in **Settings → Apps → Special access → Install unknown apps**.
- **Slow on older phones** — close background apps; the game is tuned for low-end devices.

---

## Features

- **Grow crops** — Corn and Tomato fields. Pick the **Sow** tool and the character throws seeds onto empty tiles; the field becomes *Sown*. Pick the **Water** tool and the character waters the sown tiles; once every tile is watered the field becomes *Watered*. Pick the **Harvest** tool to collect the ripe crop.
- **Shake fruit trees** — Apple, Lemon and Pear trees. Walk into a tree's zone and the **Shake** button appears. Hold it to shake the tree: a progress slider fills and ripe fruits drop off one by one (each dropped fruit counts as harvested). The tree exits shake mode once the slider is full.
- **Sell at the market** — Walk to the market buyer stand to sell everything in your inventory at once. Each crop is worth its configured price in coins, and coin particles celebrate the sale.
- **Unlock new land** — The world is a grid of chunks. Locked chunks are fenced off and show a price tag; each coin you spend reduces the price by 1. When the price reaches 0 the chunk unlocks, its walls update, and the surrounding world re-renders. More chunks mean more crop fields and fruit trees.
- **Inventory & coins** — Harvested crops stack in your inventory (shown in the HUD with counts and icons), and coins are tracked in the HUD.
- **Simple touch controls** — Floating on-screen joystick for movement and large on-screen buttons for tools.
- **Auto-save** — Coins, inventory, crop fields, unlocked chunks and land prices are saved automatically and restored on the next launch.
- **Offline play** — No internet connection needed after installing.
- **No ads or in-app purchases.**

Crop / fruit types defined in `CropType`: **Corn, Tomato, Apple, Lemon, Pear**.

---

## How to Play

| Action | Input |
| --- | --- |
| Move | Drag anywhere on the screen — a floating on-screen joystick appears where you touch |
| Select farming tool | Tap the **Sow**, **Water** or **Harvest** button in the field tool UI |
| Shake a fruit tree | Hold the on-screen **Shake** button while standing in the tree's zone |
| Sell crops | Walk into the market buyer's trigger area |
| Menu / back | On-screen **Back** button |

The joystick, tool buttons and shake button are all UI-based, so the same controls work with touch and with a mouse in the editor.

---

## Tools & Tech Stack

| Tool / Library | Version / Source | Used for |
| --- | --- | --- |
| **Unity Editor** | `6000.3.25f1` (Unity 6.3) | Game engine, scenes, prefabs, build |
| **C#** | Unity scripting | All gameplay, UI, save system |
| **Universal Render Pipeline (URP)** | `17.3.0` | Rendering, shadows, Mobile/PC renderer assets |
| **Input System** | `1.20.1` | UI pointer events for joystick and buttons |
| **TextMeshPro** | via `com.unity.ugui 2.0.0` | UI text (prices, counts, HUD) |
| **Cinemachine** | `3.1.8` | Cameras |
| **PrimeTween** | local package `Packages/com.kyrylokuzyk.primetween.tgz` | Tree shake and UI/transition tweens |
| **NaughtyAttributes** | `Assets/NaughtyAttributes` (MIT) | Inspector buttons such as `Add500Coin` |
| **Unity Android Build Support** | Unity module | Android APK build (min SDK 25, portrait) |
| **Git + GitHub + itch.io** | — | Version control, source hosting and distribution |

- **Quality levels** (`ProjectSettings/QualitySettings.asset`): **Mobile** (`Assets/Settings/Mobile_RPAsset.asset` + `Mobile_Renderer.asset`) and **PC** (`Assets/Settings/PC_RPAsset.asset` + `PC_Renderer.asset`) — HDR off, shadow distance 40 m, additional lights disabled, PC uses 2 shadow cascades, Mobile uses 1.
- Full package list: [`Packages/manifest.json`](Packages/manifest.json)

---

## Assets Structure

```text
Farmland/
├── Assets/
│   ├── Farmland/                      Main game content
│   │   ├── Animations/                Character, crop & tree animation clips
│   │   ├── Animator/                  Animator controllers
│   │   ├── Audio/                     Music, ambience, SFX (12 clips)
│   │   │                              (main menu, in-game, coin, harvest, steps, river, tree shake, seed, select…)
│   │   ├── Data/                      ScriptableObject data
│   │   │   ├── Audio Data.asset
│   │   │   └── FruitsData/            AppleData, CornData, LemonData, PearData, TomatoData
│   │   ├── ImpotedAssets/             Third-party art & audio packs (original folder name kept)
│   │   │   ├── Cartoon_Farm_Crops/    Crop plants, tiles & fruits
│   │   │   ├── Design Toolbox/        Coins/particles & utility assets
│   │   │   ├── Fantasy Skybox FREE/   Skybox
│   │   │   ├── GuruGames - Fence Pack/ Fences for locked/unlocked chunks
│   │   │   ├── HYPERCASUAL - Male Characters/ Farmer character
│   │   │   ├── Low Poly Fruits/       Apple, lemon, pear fruit meshes
│   │   │   ├── Mobile Farmer/         Farmer animations / character assets
│   │   │   ├── Pandazole_Ultimate_Pack/ Environment & props
│   │   │   └── mainMenu/              Menu background / UI art
│   │   ├── Material/                  Project materials & shaders
│   │   ├── Prefabs/                   Game objects:
│   │   │                              Apple/Lemon/Pear trees & chunks, Apple/Lemon/Pear fruits,
│   │   │                              Corn & Tomato crop fields, CropTile, MarketChunk,
│   │   │                              Chunks, RestrictionWall, TreeCanvas, Mobile_Joystick,
│   │   │                              InventoryItemContainer, AudioManager
│   │   ├── Scenes/
│   │   │   ├── MainMenu.unity         Entry scene (Play / Exit)
│   │   │   ├── LoadingScene.unity     Async loading screen with progress bar
│   │   │   ├── GameScene.unity        Playable world
│   │   │   └── Mobile_Joystick.unity  Joystick test scene
│   │   └── Scripts/                   All gameplay C# (see below)
│   ├── Mobile Farming Game/           Shared animations & materials
│   ├── NaughtyAttributes/             Third-party inspector attributes (MIT)
│   ├── Plugins/                       Plugin / package files
│   ├── Settings/                      URP pipeline & renderer assets
│   │                                  (Mobile_RPAsset, Mobile_Renderer, PC_RPAsset, PC_Renderer)
│   ├── Static Soul Studio/
│   │   └── Medieval Greengrocer Stand/ Market stand model
│   └── TextMesh Pro/                  TMP essentials & fonts
├── Packages/
│   ├── manifest.json                  Package dependencies
│   └── com.kyrylokuzyk.primetween.tgz Local PrimeTween package
├── ProjectSettings/                   Unity project settings (version, quality, build scenes…)
├── .github/copilot-instructions.md    Contributor note
├── .editorconfig / .csharpierrc.json  Code style config
└── README.md
```

Build scenes (in order): `MainMenu` → `LoadingScene` → `GameScene`.

### Scripts overview (`Assets/Farmland/Scripts`)

| Folder | What it contains |
| --- | --- |
| `Audio/` | `AudioManager`, `AudioData`, `PlayerAudioEvents`, `FootStepAudio` |
| `InGameScript/Crop/` | `Crop`, `CropData`, `CropField`, `CropTile` — tile-by-tile sow → water → harvest flow |
| `InGameScript/Inventory/` | `Inventory`, `InventoryItem`, `InventoryDisplay`, `UICropContainer` |
| `InGameScript/Manager/` | `WorldManager` (chunk grid + walls), `UIManager`, `DataManager`, `CashManager`, `InventoryManager`, `TreeManager`, `TransationEffectManager`, `BackButton`, `Enums` |
| `InGameScript/MobileJoystick/` | `MobileJoystick` — dynamic on-screen joystick |
| `InGameScript/Particle/` | `SeedParticle`, `WaterParticle` — particle-to-crop collision |
| `InGameScript/Player/` | `PlayerMovement`, `PlayerAnimator`, `PlayerDetection`, `PlayerToolSelector`, `PlayerBuyerInteractor`, `PlayerAnimationEvent`, `PlayerAbility/*` |
| `InGameScript/Trees/` | `Tree`, `TreeShakeButtonInput`, `Fruits/Fruit` |
| `InGameScript/World/` | `Chunks`, `ChunkWalls` |
| `InGameScript/` | `UICashContainer` |
| `LoadingSceneScripts/` | `LoadingScreen` + `LoadingManager` (async scene loading) |
| `MenuScripts/` | `MainMenuManager` |
| `SaveSystem/` | `SaveManager`, `SaveSystem`, `GameSaveData`, `ChunkSaveManager`, `ChunkSaveData`, `CropSaveManager`, `CropFieldSaveData`, `InventoryItemSaveData` |

---

## Save Data Format

- Path: `Application.persistentDataPath/Saves/MyGameSave.json`
- Format: plain JSON (`JsonUtility`), written atomically through a `.tmp` file so a crash mid-write does not corrupt the save.
- Stored state: coins, inventory items, unlocked chunks and remaining chunk prices, crop-field state (sown/watered/harvested).
- Saves are debounced (~1.5 s) during gameplay and flushed on key events (unlocking a chunk, quitting).
- Reset progress in-game via Android app storage (see [Save data](#save-data)), or delete `MyGameSave.json`.

> Entering Play mode in the Unity editor writes to the same save file the editor uses on that machine. Back it up before testing if you care about the progress.

---

## Opening the Project in Unity

1. Install **Unity 6000.3.25f1** (Unity Hub → Installs) with **Android Build Support** (plus SDK/NDK/OpenJDK modules for building).
2. Clone the repository and open the `Farmland` folder from Unity Hub.
3. Wait for the first import to finish.
4. Open `Assets/Farmland/Scenes/MainMenu.unity` and press **Play**.

- `Application.targetFrameRate` is only forced to 60 in non-editor builds, so the editor keeps its own frame cap.
- The in-editor **Exit** button calls `Application.Quit()` and does nothing visible in the editor, which is normal.

### Building the Android APK

1. **File → Build Profiles** (or *Build Settings*) and confirm the scene list is **MainMenu**, **LoadingScene**, **GameScene** (all enabled).
2. Switch platform to **Android**.
3. In **Project Settings → Player → Android**: portrait orientation, minimum API level 25, package identifier (e.g. `com.ShubhStudio.MyFarmland`), and increase **Bundle Version Code** for every new release.
4. Choose the **Mobile** quality level in **Project Settings → Quality**.
5. Build the APK and upload it to itch.io (tag the upload as **Android**).

---

## Performance Notes

The project is tuned to stay light on low-end Android phones:

- **Rendering:** URP with HDR off, additional lights off, 40 m shadow distance, SSAO off on PC, 1–2 shadow cascades, terrain holes / LOD cross-fade / light cookies / reflection probes / lens flares disabled, GPU Resident Drawer off; particle raycast budgets lowered (64 Mobile / 128 PC).
- **Assets:** UI textures compressed to ASTC and downscaled, FBX meshes use low compression with read/write off and camera/light import disabled, long music/ambience streams as Vorbis (CompressedInMemory), short SFX decompressed or ADPCM, mono where appropriate.
- **Scripts:** cached component/material/layer/manager lookups, debounced save writes, reused particle-collision buffers, event-driven UI updates instead of per-frame polling, and a 60 FPS cap in player builds.
- **Quality levels:** Mobile and PC assets/renderers are separate so each device class only pays for what it needs.

---

## Credits & Third-Party Assets

- **Game design, code, scene work & integration:** Shubh Studio
- **PrimeTween** — Apache-2.0 (`Packages/com.kyrylokuzyk.primetween.tgz`)
- **NaughtyAttributes** — MIT (`Assets/NaughtyAttributes`)
- **Asset packs** (`Assets/Farmland/ImpotedAssets/`, folder name preserved as-is): Cartoon Farm Crops, Low Poly Fruits, Mobile Farmer, HYPERCASUAL - Male Characters, GuruGames - Fence Pack, Design Toolbox, Fantasy Skybox FREE, Pandazole Ultimate Pack, mainMenu
- **Additional assets:** `Assets/Static Soul Studio/Medieval Greengrocer Stand`, `Assets/Mobile Farming Game`, `Assets/Farmland/Audio`

Please check each pack's original license/store page before redistributing or shipping assets.

---

## License

No license file is currently included in this repository. Unless a license is added, all rights are reserved by the author.
