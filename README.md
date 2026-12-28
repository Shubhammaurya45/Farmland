# Farmland

A casual 3D farming game made with Unity (URP), designed for mobile (portrait) with a mouse/touch on-screen joystick.

You start on a small plot of land, grow crops, shake fruit from trees, sell your harvest at the market for coins, and spend those coins to unlock more land chunks — then do it all again.

> Product name: **My Farmland** · Company: **ShubhStudio** · Version: **0.1.0**

---

## Gameplay

- **Grow crops** — Corn and Tomato fields. Pick the **Sow** tool and the character throws seeds onto empty tiles; the field becomes *Sown*. Pick the **Water** tool and the character waters the sown tiles; once every tile is watered the field becomes *Watered*. Pick the **Harvest** tool to collect the ripe crop.
- **Harvest fruit trees** — Apple, Lemon and Pear trees. Walk into a tree's zone and the **Shake** button appears. Hold it to shake the tree: a progress slider fills and ripe fruits drop off one by one (each dropped fruit counts as harvested). The tree exits shake mode once the slider is full.
- **Market** — Walk to the market buyer stand to sell everything in your inventory at once. Each crop is worth its configured price in coins (see `Assets/Farmland/Data/FruitsData`), and coin particles celebrate the sale.
- **Unlock chunks** — The world is a grid of chunks. Locked chunks are fenced off and show a price tag; each coin you spend reduces the price by 1. When the price reaches 0 the chunk unlocks, its walls update, and the surrounding world re-renders. More chunks mean more crop fields and fruit trees.
- **Inventory & coins** — Harvested crops stack in your inventory (shown in the HUD with counts and icons), and coins are tracked in the HUD.
- **Saving** — Progress is saved automatically and restored on the next launch (see [Save Data](#save-data)).

Crop / fruit types defined in `CropType`: **Corn, Tomato, Apple, Lemon, Pear**.

---

## Controls

| Action | Input |
| --- | --- |
| Move | Drag anywhere on the screen — a floating on-screen joystick appears where you touch |
| Select farming tool | Tap the **Sow**, **Water** or **Harvest** button in the field tool UI |
| Shake a fruit tree | Hold the on-screen **Shake** button while standing in the tree's zone |
| Sell crops | Walk into the market buyer's trigger area |
| Menu / back | On-screen **Back** button |

The joystick, tool buttons and shake button are all UI-based, so the same controls work with touch and with a mouse in the editor.

---

## Tech Stack

- **Unity** `6000.3.25f1` (Unity 6.3) — see `ProjectSettings/ProjectVersion.txt`
- **Render pipeline** — Universal Render Pipeline (URP) `17.3.0`
  - Two quality levels (`ProjectSettings/QualitySettings.asset`): **Mobile** (`Assets/Settings/Mobile_RPAsset.asset` + `Mobile_Renderer.asset`) and **PC** (`Assets/Settings/PC_RPAsset.asset` + `PC_Renderer.asset`)
  - HDR off, shadow distance 40 m, additional lights disabled; PC uses 2 shadow cascades, Mobile uses 1
- **Input System** `1.20.1` (UI pointer events drive the joystick and buttons)
- **TextMeshPro** (via `com.unity.ugui 2.0.0`) for UI text
- **Cinemachine** `3.1.8` for cameras
- **PrimeTween** (local package `Packages/com.kyrylokuzyk.primetween.tgz`) for tree shake and UI/transition tweens
- **NaughtyAttributes** (`Assets/NaughtyAttributes`, MIT) for inspector buttons such as `Add500Coin`
- **Target settings** — portrait orientation, Android min SDK 25

Full package list: [`Packages/manifest.json`](Packages/manifest.json)

---

## Project Structure

```
Assets/
├── Farmland/
│   ├── Animations/        character, crop and tree animations + controllers
│   ├── Audio/             music, ambience and sound effects
│   ├── Data/              CropData / FruitData ScriptableObjects, Audio Data
│   ├── ImpotedAssets/     third-party art & audio packs (fences, crops, characters, skybox, menu, market stand…)
│   ├── Material/          project materials & shaders
│   ├── Prefabs/           player chunks, crop fields, trees, fruits, market, joystick, audio manager
│   ├── Scenes/
│   │   ├── MainMenu.unity       entry scene (Play / Exit)
│   │   ├── LoadingScene.unity   async loading screen with progress bar
│   │   ├── GameScene.unity      the playable world
│   │   └── Mobile_Joystick.unity
│   └── Scripts/           all gameplay C# (see below)
├── NaughtyAttributes/     third-party inspector attributes
├── Plugins/               package/plugin files
├── Settings/              URP pipeline & renderer assets
├── Static Soul Studio/    market stand model
├── TextMesh Pro/          TMP essentials
└── Mobile Farming Game/   shared animation/material assets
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

## Opening the Project

1. Install **Unity 6000.3.25f1** with the modules for your target platform (Android Build Support for mobile builds; Windows/Mac/Linux build support for desktop).
2. Clone the repository and open the project folder (`Farmland`) from Unity Hub.
3. Wait for the first import to finish (URP and TextMesh Pro import large shader/resource sets the first time).
4. Open `Assets/Farmland/Scenes/MainMenu.unity` and press **Play**.

### Running the game

- **In the editor:** open `MainMenu.unity` and press Play. Play → LoadingScene → GameScene.
- **Note on the editor:** `Application.targetFrameRate` is only forced to 60 in non-editor builds, so the editor keeps its own frame cap and stays responsive.
- **Exit button** calls `Application.Quit()`; in the editor it does nothing visible, which is normal.

---

## Building

1. Open **File → Build Profiles** (or *Build Settings*).
2. Confirm the scene list is **MainMenu**, **LoadingScene**, **GameScene** (all enabled).
3. Choose a platform:
   - **Android:** switch platform to Android, connect a device or build an APK/AAB. Minimum API level is 25. Portrait orientation is preset.
   - **Windows / macOS / Linux:** switch platform and build.
4. Pick the **Mobile** or **PC** quality level in *Project Settings → Quality* depending on the target device.

The Mobile pipeline asset and Mobile quality level are the intended defaults for phones; PC is a lighter variant for desktop.

---

## Save Data

- Location: `Application.persistentDataPath/Saves/MyGameSave.json`
  - Windows example: `C:\Users\<user>\AppData\LocalLow\ShubhStudio\My Farmland\Saves\MyGameSave.json`
  - Android example: `/storage/emulated/0/Android/data/<package>/files/Saves/MyGameSave.json`
- Format: plain JSON (`JsonUtility`), written atomically through a `.tmp` file so a crash mid-write does not corrupt the save.
- Stored state: coins, inventory items, unlocked/chunk prices, crop-field state (sown/watered/harvested).
- Saves are **debounced** (~1.5 s) during gameplay and flushed when needed (e.g. unlocking a chunk, quitting).
- To reset progress, delete `MyGameSave.json` (or call `SaveSystem.DeleteSave("MyGameSave")`).

> Note: entering Play mode in the editor will write to the same save file the built game uses on that machine. Back it up before testing if you care about the progress.

---

## Performance Notes

The project is tuned to stay light on low-end phones:

- **Rendering:** URP with HDR off, additional lights off, 40 m shadow distance, SSAO off on PC, 1–2 shadow cascades, terrain holes / LOD cross-fade / light cookies / reflection probes / lens flares disabled, GPU Resident Drawer off; particle raycast budgets lowered (64 Mobile / 128 PC).
- **Assets:** UI textures compressed to ASTC and downscaled, FBX meshes use low compression with read/write off and camera/light import disabled, long music/ambience streams as Vorbis (CompressedInMemory), short SFX decompressed or ADPCM, mono where appropriate.
- **Scripts:** cached component/material/layer/manager lookups, debounced save writes, reused particle-collision buffers, event-driven UI updates instead of per-frame polling, and a 60 FPS cap in player builds.
- **Quality levels:** Mobile and PC assets/renderers are separate so desktop does not pay for mobile-only overhead and vice versa.

---

## Credits & Third-Party Assets

Third-party content lives under `Assets/` and keeps its original folder names:

- **PrimeTween** — tweening library (`Packages/com.kyrylokuzyk.primetween.tgz`)
- **NaughtyAttributes** — inspector attributes (`Assets/NaughtyAttributes`)
- **Asset packs** in `Assets/Farmland/ImpotedAssets/` (folder name preserved as-is):
  - Cartoon Farm Crops
  - Low Poly Fruits
  - Mobile Farmer
  - HYPERCASUAL - Male Characters
  - GuruGames - Fence Pack
  - Design Toolbox
  - Fantasy Skybox FREE
  - Pandazole Ultimate Pack
  - mainMenu
- **Additional art/audio:** `Assets/Static Soul Studio/Medieval Greengrocer Stand`, `Assets/Mobile Farming Game`, `Assets/Farmland/Audio` (music, ambience, SFX), `Assets/Farmland/ImpotedAssets` audio clips.

Please check each pack's original license/store page before redistributing or shipping assets.

---

## License

No license file is currently included in this repository. Unless a license is added, all rights are reserved by the author.
