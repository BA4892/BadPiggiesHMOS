# Rise and Swine — HarmonyOS Edition

> Based on the maintenance branch of [Bad-Piggies-Original](https://github.com/BP-Innovation/Bad-Piggies-Original) (originally `bad-piggies-2.3.6`), adapted for the **HarmonyOS (OpenHarmony)** platform.

Tested platforms: **PC, Mac & Linux standalone versions, Android, WebGL**, and **OpenHarmony devices**.

---

## Project Details

| Item | Description |
|------|------|
| Engine | **Tuanjie Engine 1.9.1** (based on Unity 2022.3.62t9) |
| Package Name | `com.rovio.badpiggies` (OpenHarmony) |
| Script Backend | IL2CPP |
| Target Architecture | ARM64 |
| Default Frame Rate | 120 FPS |
| Interface Language | Chinese |

### Upgrade and Migration Details

- Unity 2018.4 → Unity Engine 1.9.1 (Unity 2022.3)
- Removed deprecated APIs: `GUIText`, `GUITexture`, `GUILayer` → Replaced with `UI.Text`, `RawImage`
- Configured native HarmonyOS build targets
- Localized all button text on the cracker panel
- Added AssetBundle load timeout protection to prevent Editor mode from freezing

---

## Origin of the Name

I suspect that *“When Pigs Fly”* was the original title of *“The Mischievous Pig”* before its release (which happens to be the name of a chapter in the official version). *“Rise and Swine”* is also a chapter in the game; it replaced *“When Pigs Fly”* as Chapter 2, so I named this project after it.

---

## Build Instructions

### 1. Clone the project

```bash
git clone https://gitcode.com/LiquidStudio/BadPiggiesHMOS.git
```

Then open the project in Unity Engine 1.9.1 or later.

### 2. Build AssetBundles

In the Unity menu bar, execute:
```
Assets > Build AssetBundles
```
This will automatically copy all `.unity3d` files from `Assets/AssetBundles/` to `StreamingAssets/AssetBundles/`.

### 3. Run / Package

- **Editor Testing**: Simply click the Play button
- **OpenHarmony Packaging**: `File > Build Settings` → Select **OpenHarmony** → `Build` → Open the generated project in DevEco Studio, sign and package it as `.hap`
- **Other Platforms**: Select the corresponding platform and follow the same build process

---

## Modification Features

This branch adds the following modifications to the original game:

### 🎮 Modifier (Free Build)

| Feature | Description |
|------|------|
| **Free Build Mode** | When enabled, there are no part restrictions; any part can be placed freely |
| **Remove Start Game Restrictions** | No pig/egg/pumpkin required; no chassis connectivity required; can start from any state |
| **Remove Item Usage Restrictions** | Super Glue, Super Magnets, Turbo Boost, and Night Vision can be used in all levels |
| **Unlimited Super Blueprints** | Use Super Blueprints an unlimited number of times for free; no purchases or consumption required |
| **Double-Click to Exit Free Exploration** | The double-click exit behavior has been removed; only

Translated with DeepL.com (free version)
