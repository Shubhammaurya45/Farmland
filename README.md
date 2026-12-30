# 🌾 My Farmland

### A Cozy 3D Farming Adventure Built with Unity

Grow crops, harvest fruits, manage your farm, sell your produce, and unlock new farmland in this relaxing farming adventure!

<p align="center">
  <a href="https://shubhammaurya45.itch.io/myfarmland">
    <img src="https://img.shields.io/badge/Download-Play%20on%20itch.io-FA5C5C?logo=itchdotio&logoColor=white" alt="Play on itch.io">
  </a>
  <img src="https://img.shields.io/badge/Unity-6000.3.25f1-black?logo=unity" alt="Unity Version">
  <img src="https://img.shields.io/badge/Platform-Android-green?logo=android" alt="Android">
  <img src="https://img.shields.io/badge/Genre-Farming%20Simulation-8BC34A" alt="Genre">
  <img src="https://img.shields.io/badge/Version-0.1.0-blue" alt="Version">
</p>

---

## 🎮 About the Game

**My Farmland** is a cozy 3D farming simulation game developed using **Unity 6 and C#**, designed for Android devices.

Start with a small piece of farmland and gradually build your own farming world. Plant seeds, water crops, harvest vegetables, collect fruits from trees, and sell your produce at the market to earn coins.

Use your earnings to unlock new areas, expand your farmland, and grow your farming business.

The game features simple touch controls, a colorful 3D environment, an inventory system, and automatic save functionality.

## 📱 Game Information

| Information | Details |
|---|---|
| Game Name | My Farmland |
| Developer | Shubh Studio |
| Game Engine | Unity 6 |
| Unity Version | 6000.3.25f1 |
| Render Pipeline | Universal Render Pipeline (URP) |
| Platform | Android |
| Orientation | Portrait |
| Minimum Android Version | Android 7.1 (API 25) |
| Current Version | 0.1.0 (Prototype) |
| Download Size | Approximately 50 MB |
| Internet Requirement | Offline after installation |
| Price | Free |
| Advertisements | No ads |
| In-App Purchases | None |

## 📥 Download & Installation

**Play or download the game:**

[🌾 Download My Farmland – itch.io](https://shubhammaurya45.itch.io/myfarmland)

### How to Install

1. Open the [My Farmland download page](https://shubhammaurya45.itch.io/myfarmland) on your Android phone.
2. Download the `MyFarmland.apk` file.
3. Open the downloaded APK from your Downloads folder.
4. If Android requests permission, allow installation from that source.
5. Follow the installation instructions.
6. Launch My Farmland and start building your farm!

### Updating the Game

Download the latest APK from the same itch.io page and install it over the existing version.

Your saved progress is normally preserved when updating without uninstalling the existing application.

### Save Data

Your game progress is automatically stored locally on your device.

**Save file location:**

```text
Application.persistentDataPath/
└── Saves/
    └── MyGameSave.json
```

The save file contains:

- Total coins
- Inventory items
- Unlocked farmland
- Remaining land unlock prices
- Crop field progress

To reset your progress:

`Android Settings → Apps → My Farmland → Storage → Clear Storage`

**Note:** Clearing app storage deletes your saved game progress.

## 🌱 Game Features

### 🌽 1. Crop Farming

Grow different crops and manage your fields through a simple farming system.

**Available crops:**
- Corn
- Tomato

**How farming works:**

1. **Sow:** Select the Sow tool and plant seeds on empty field tiles.
2. **Water:** Select the Water tool to water the planted crops.
3. **Harvest:** Once the crop is ready, select the Harvest tool to collect your produce.

Each field progresses through different stages as you complete the farming activities.

### 🍎 2. Fruit Tree System

Grow and harvest fruits from different fruit trees.

**Available fruit trees:**
- Apple Tree
- Lemon Tree
- Pear Tree

**How it works:**

1. Walk near a fruit tree.
2. The Shake button appears when you enter its interaction zone.
3. Hold the Shake button to shake the tree.
4. Watch the progress slider as the tree shakes.
5. Ripe fruits fall from the tree and are automatically added to your inventory.

### 🏪 3. Market & Selling System

Sell your harvested crops and fruits at the market to earn coins.

- Visit the market buyer stand.
- Enter the buyer's interaction area.
- Sell all available inventory items at once.
- Earn coins based on configured selling prices.
- Enjoy coin particle effects when completing a sale.

### 🔓 4. Expand Your Farmland

Start with a limited farming area and gradually expand your world.

The farmland uses a grid-based chunk system.

- Locked areas are surrounded by fences.
- Each locked chunk has an unlock price.
- Spend coins to reduce the remaining unlock price.
- Unlock new chunks when their price reaches zero.
- Gain access to additional farming areas and fruit trees.

### 🎒 5. Inventory & Coin System

The inventory system keeps track of everything you harvest.

- Harvested crops and fruits are stored in your inventory.
- Inventory items display their icons and quantities.
- Collected coins are displayed in the HUD.
- Selling produce converts inventory items into coins.

### 💾 6. Automatic Save System

Your progress is automatically saved during gameplay.

The save system stores:

- Coins and inventory
- Crop field states
- Unlocked farmland chunks
- Remaining land prices

When you reopen the game, your previous progress is restored automatically.

### 📱 7. Mobile-Friendly Controls

The game is designed for Android phones with portrait orientation.

- Floating on-screen joystick for character movement.
- Large farming tool buttons.
- Interactive tree-shaking button.
- Touch-friendly UI elements.

The same UI controls can also be tested using a mouse inside the Unity Editor.

### 🎵 8. Audio & Visual Experience

The game includes audio and visual elements to make farming more engaging.

- Background music
- Environmental ambience
- Footstep sounds
- Coin collection and selling sounds
- Crop harvesting and seed planting sounds
- Water and tree-shaking sounds
- Particle effects and animated interactions

## 🕹️ How to Play

| Action | Controls |
|---|---|
| Move Character | Drag anywhere on the screen |
| Plant Seeds | Tap the Sow button |
| Water Crops | Tap the Water button |
| Harvest Crops | Tap the Harvest button |
| Shake Fruit Trees | Hold the Shake button |
| Sell Produce | Walk into the market buyer's area |
| Return to Menu | Tap the Back button |

**Tip:** Explore your farmland, harvest your produce, sell it at the market, and use your coins to unlock new areas.

## 🛠️ Technologies & Tools

| Technology | Version | Purpose |
|---|---|---|
| Unity Editor | 6000.3.25f1 | Game development |
| C# | Unity scripting | Gameplay programming |
| Universal Render Pipeline | 17.3.0 | 3D rendering |
| Input System | 1.20.1 | Input and UI interactions |
| TextMeshPro | 2.0.0 | UI text rendering |
| Cinemachine | 3.1.8 | Camera management |
| PrimeTween | Local package | Animations and transitions |
| NaughtyAttributes | MIT | Inspector enhancements |
| Unity Android Build Support | Unity module | Android APK builds |
| Git & GitHub | — | Version control |
| itch.io | — | Game distribution |

### Graphics Configuration

The project includes separate rendering configurations for different device capabilities.

- **Mobile:** Optimized rendering settings for Android devices.
- **PC:** Separate rendering configuration for PC testing.

Both configurations use URP with HDR disabled and optimized lighting and shadow settings.

For the complete package dependency list, see [`Packages/manifest.json`](Packages/manifest.json).

## 📂 Project Structure

Below is an overview of the main project directories.

```text
Farmland/
│
├── Assets/
│   │
│   ├── Farmland/
│   │   ├── Animations/
│   │   ├── Animator/
│   │   ├── Audio/
│   │   ├── Data/
│   │   │   └── FruitsData/
│   │   ├── ImpotedAssets/
│   │   ├── Material/
│   │   ├── Prefabs/
│   │   ├── Scenes/
│   │   └── Scripts/
│   │
│   ├── Mobile Farming Game/
│   ├── NaughtyAttributes/
│   ├── Plugins/
│   ├── Settings/
│   ├── Static Soul Studio/
│   └── TextMesh Pro/
│
├── Packages/
│   ├── manifest.json
│   └── com.kyrylokuzyk.primetween.tgz
│
├── ProjectSettings/
├── .github/
├── .editorconfig
├── .csharpierrc.json
└── README.md
```

### Main Scenes

| Scene | Description |
|---|---|
| `MainMenu.unity` | Main menu with Play and Exit options |
| `LoadingScene.unity` | Asynchronous loading screen |
| `GameScene.unity` | Main playable farming environment |
| `Mobile_Joystick.unity` | Joystick testing scene |

**Scene Loading Flow:**

`MainMenu → LoadingScene → GameScene`

## 💾 Save System – Technical Details

The game uses a local JSON-based save system to preserve player progress.

**Save Location:**

```text
Application.persistentDataPath/Saves/MyGameSave.json
```

**Implementation Details:**

- Uses Unity's `JsonUtility` for JSON serialization.
- Saves data through a temporary `.tmp` file before replacing the main save file.
- Automatically saves progress during gameplay.
- Uses debounced save operations (approximately 1.5 seconds).
- Flushes important changes during events such as unlocking land and quitting.

**Stored Data:**

| Data | Description |
|---|---|
| Coins | Player's total coin balance |
| Inventory | Collected crops and fruits |
| Unlocked Chunks | Previously unlocked farmland |
| Chunk Prices | Remaining unlock prices |
| Crop States | Sown, watered and harvested states |

**Developer Note:** Running the game in Unity Editor uses the editor's local persistent data path. Back up your save file before testing if you want to preserve your existing progress.

## 🚀 Getting Started – Unity Setup

Want to explore the project or contribute to its development? Follow these steps.

### Prerequisites

Install the following:

- Unity Hub
- Unity 6000.3.25f1
- Android Build Support
- Android SDK, NDK and OpenJDK modules (for Android builds)
- Visual Studio or another C# IDE
- Git and Git LFS

### 1. Clone the Repository

```bash
git clone <YOUR_REPOSITORY_URL>
```

### 2. Open the Project

1. Open Unity Hub.
2. Select **Add Project from Disk**.
3. Choose the cloned `Farmland` project folder.
4. Open it using Unity 6000.3.25f1.
5. Wait for Unity to import all assets and packages.

### 3. Open the Main Scene

Navigate to:

```text
Assets/Farmland/Scenes/MainMenu.unity
```

Open the scene and press the Play button to run the game.

### 4. Build for Android

1. Open **File → Build Profiles**.
2. Select Android as the target platform.
3. Confirm that the following scenes are enabled and in the correct order:
   - MainMenu
   - LoadingScene
   - GameScene
4. Open **Project Settings → Player → Android**.
5. Configure portrait orientation.
6. Set the minimum API level to 25.
7. Configure the package identifier.
8. Select the Mobile quality level.
9. Build the Android APK.

After building, the APK can be uploaded to itch.io for distribution.

## ⚡ Performance Optimization

My Farmland includes several optimizations to support smooth gameplay on lower-end Android devices.

**Rendering Optimizations**

- Universal Render Pipeline with HDR disabled.
- Reduced shadow distance.
- Additional lights disabled.
- Mobile-specific rendering configuration.
- Optimized shadow cascades.
- Unnecessary rendering features disabled.

**Asset Optimizations**

- ASTC texture compression for UI textures.
- Optimized FBX mesh import settings.
- Compressed audio for music and ambience.
- Optimized sound effects.
- Disabled unnecessary mesh read/write operations.

**Code Optimizations**

- Cached component, material and manager references.
- Debounced save operations.
- Reused particle-collision buffers.
- Event-driven UI updates.
- 60 FPS target in non-editor builds.

Separate Mobile and PC rendering configurations help tailor the experience to different hardware capabilities.

## 🐛 Troubleshooting

| Problem | Possible Solution |
|---|---|
| App not installed | Check available storage or remove an older conflicting installation. |
| Installation blocked | Check Android's installation permission for the app opening the APK. |
| Slow performance | Close background applications and use a suitable device quality setting. |
| Game progress missing | Check whether the app was uninstalled or its storage was cleared. |
| Unity package errors | Check package dependencies and allow Unity to complete package resolution. |

## 🔮 Future Improvements

Planned features and improvements:

- [ ] Add more crop varieties.
- [ ] Introduce additional fruit trees.
- [ ] Add more farmland environments.
- [ ] Expand the market and trading system.
- [ ] Add more farming activities.
- [ ] Improve character animations and interactions.
- [ ] Introduce additional customization options.
- [ ] Improve mobile performance and optimization.
- [ ] Add more sound effects and environmental details.
- [ ] Expand the farming world with new unlockable areas.

## 🙌 Credits & Third-Party Assets

**Game Development**

- Game design, C# programming, scene development and integration: **Shubham Maurya**.

**Third-Party Packages**

- PrimeTween – Apache-2.0.
- NaughtyAttributes – MIT.

**Art & Environment Assets**

The project uses third-party asset packs, including:

- Cartoon Farm Crops
- Low Poly Fruits
- Mobile Farmer
- HYPERCASUAL - Male Characters
- GuruGames – Fence Pack
- Design Toolbox
- Fantasy Skybox FREE
- Pandazole Ultimate Pack
- Medieval Greengrocer Stand

Additional assets are included in the project's `ImportedAssets`, `Mobile Farming Game`, and `Audio` folders.

Please check the original asset-store licenses before redistributing or commercially shipping third-party assets.

## 📄 License

No license file is currently included in this repository.

Unless a license is added, all rights are reserved by the author. Third-party assets remain subject to their respective licenses.

---

## 👨‍💻 Developer

**Shubham Maurya**

Unity Game Developer | C# Programmer

- [GitHub](https://github.com/YOUR_USERNAME)
- [LinkedIn](https://www.linkedin.com/)
- [itch.io – My Farmland](https://shubhammaurya45.itch.io/myfarmland)

---

<p align="center">
  ⭐ If you enjoy My Farmland, consider giving this repository a star!
</p>

<p align="center">
  <strong>Made with Unity and C# ❤️</strong>
</p>
