# T-14 Armata Mod for Gunner, HEAT, PC! (GHPC)

Standalone **MelonLoader** mod that adds the **T-14 Armata** main battle tank to **Gunner, HEAT, PC! (GHPC)** — complete with a custom 3D model, zero-donor fitted composite armor & unmanned turret X-Ray interior, **Afghanit Hard-Kill APS** with slow-motion intercept HitCam & End-Mission AAR replay, calibrated **3UBK25 Sokol-V** fire-and-forget IR top-attack ATGM, **3BM70 Vacuum-2** APFSDS, **Irbis-K** white-hot / black-hot thermal optics, 2-axis stabilized **12.7mm Kord RCWS** with LRF ballistics, smoke grenade launchers, and the optional **CampaignAllModern** companion mod.

- **Latest version:** `v1.9.18`
- **Tested on:** Gunner, HEAT, PC! `0.1.0-alpha` (Unity `2022.3.62f2`), MelonLoader `v0.7.3`
- **Repository:** https://github.com/SwithinHalee/T14-Armata-GHPC-Mod

---

## In-Game Screenshots

| Front View | Side View |
| :---: | :---: |
| ![T-14 Armata Front View](docs/screenshots/front-view.jpg) | ![T-14 Armata Side View](docs/screenshots/side-view.jpg) |

| Day Sight | Irbis-K Thermal Sight (White-Hot) |
| :---: | :---: |
| ![T-14 Armata Day Sight](docs/screenshots/day-sight.jpg) | ![T-14 Armata Thermal Sight](docs/screenshots/thermal-sight.jpg) |

### Live X-Ray Interior View
![T-14 Armata X-Ray View](docs/screenshots/xray-view.jpg)

---

## Features

- **Zero-Donor Custom 3D Model, Fitted Armor & X-Ray Interior**
  - Custom hull, thin-armored unmanned turret shroud, 18 spinning roadwheels/idlers/sprockets, scrolling tracks, triangular nose-pike composite core, fitted hull/side composite armor, and 1-hit destructible **Malachit ERA** panels (each panel disappears visually & functionally once detonated).
  - Isolated front 3-crew armored capsule (Driver, Gunner, Commander lowered cleanly behind the front composite bulkhead), 32-round isolated carousel autoloader with zero donor T-80B ammo/hatch/component ghosts, radar panels, and full **Armor Lab** + **End-Mission AAR HitCam** compatibility.
- **2A82-1M 125mm Main Gun & Ammunition**
  - **`3BM70 Vacuum-2 APFSDS`** — `1000 mm` RHA penetration (configurable via `ApfsdsPenMm_3BM70`), `2050 m/s` muzzle velocity.
  - **`3UBK25 Sokol-V ATGM`** — switchable between **Fire-and-Forget IR Top-Attack** (calibrated flat-launch → climb → cruise → dive curve with outer-armor impact detonation & interactive web curve editor in `viewer/sokol.html`) and **Direct SACLOS** guidance aligned straight to the gunner crosshair.
  - Reactive gun depression limits over the raised rear engine deck so the barrel never clips through the rear hull.
- **Afghanit Hard-Kill Active Protection System (APS)**
  - Intercepts incoming ATGMs and main-caliber tank shells (ignores autocannon rounds like 25mm/30mm), tracking remaining charges (`10/10` default, configurable).
  - Includes live **slow-motion APS intercept HitCam** (with clean `"Intercepted"` status banner) and registers intercepted rounds into **End-Mission AAR HitCam** replays.
- **Irbis-K Thermal / TVD Sight, Hunter-Killer & Threat Highlight**
  - Balanced **White-Hot (WHOT)** and **Black-Hot (BHOT)** HD FLIR polarity with boosted terrain readability, synced Day/TVD zoom, and reliable firing across mid-reload Day ↔ TVD switches.
  - **Hunter-Killer** target designation (`H` / `T`), stabilized **Auto-Tracker** lock (`X`) with clean corner markers (blue in `Sokol-V` top-attack mode), and line-of-sight **Aiming Threat Highlight** that excludes occluded or destroyed enemies.
- **2-Axis Stabilized 12.7mm Kord RCWS & Smoke Launchers**
  - Gyro-stabilized remote weapon station with smooth sensitivity, independent laser rangefinder (`E`) with ballistic superelevation, muzzle-aligned tracers in both 1P and 3P, muffled interior sight audio, and `T` shortcut directly from the commander hull hatch view.
  - Multi-salvo white smoke grenade pods & roof mortars matched to the turret geometry.
- **Mobility & Optional `CampaignAllModern.dll`**
  - Bidirectional `78 km/h` max forward & reverse speed enforced across both instant action and campaign modes.
  - Optional **`CampaignAllModern.dll`** enables modern tanks (T-14 Armata, Object 195 / T-95, etc.) across GHPC campaign platoons.

---

## Installation (GHPC MelonLoader Mod)

1. Install a legitimate Steam copy of **Gunner, HEAT, PC!**.
2. Install **[MelonLoader v0.7.3](https://github.com/LavaGang/MelonLoader)** into your GHPC `Bin` folder (`...\Gunner HEAT PC\Bin`).
3. Copy the contents of [`release/Mods/`](release/Mods) into `<GHPC>\Bin\Mods\`:
   - `T14Armata.dll`
   - `T14Armata/` (required `.t14mesh` meshes and PNG textures)
   - `CampaignAllModern.dll` *(optional)*
4. Launch GHPC. The tank appears as **T-14 Armata** (uses the base-game **T-80B** donor unit internally).

> **Note:** On first launch, MelonLoader generates configuration options in `UserData/MelonPreferences.cfg` under `[T14Armata]` (`AfghanitCharges`, `ApfsdsPenMm_3BM70`, `ReloadSeconds`, `ThermalTerrainBoost`, `ShowThreatHighlight`, `TopAttackAtgmEnabled`, `MaxSpeedKmh`, etc.).

---

## Controls

| Key | Action |
| --- | --- |
| `V` | Switch between `125mm 2A82-1M` Main Gun and `12.7mm Kord RCWS` |
| `J` | Toggle `3UBK25 Sokol-V ATGM` mode (`IR TOP-ATK` ↔ `DIRECT SACLOS`) |
| `X` | Toggle Auto-Tracker target lock |
| `T` | Direct Commander Hatch 3P ↔ RCWS Thermal (`CITV`) toggle |
| `N` | Toggle Day TV ↔ B&W Thermal (`Irbis-K` / RCWS) |
| `LCtrl + T` | Toggle thermal polarity (`WHOT` ↔ `BHOT`) |
| `H` | Hunter-Killer designate target to main gun |
| `E` | Fire laser rangefinder (Main Gun or RCWS ballistic elevation) |
| `G` | Deploy smoke grenades |
| `O` | Toggle live X-Ray interior view |

---

## Changelog Highlights

- **`v1.9.18`** — Hardened End-Mission AAR HitCam replay: suppressed rogue mid-AAR target respawns (fixing stacked/doubled T-14 models), synced `_armorRigRoot` & detached turret visibility on `OnDisable` / `DisplayAarShotImpl`, froze `AimablePlatform` during AAR to preserve historical turret aim, and guarded exterior renderers against hull-break hiding.
- **`v1.9.17`** — Calibrated custom `3UBK25 Sokol-V` top-attack flight curve (`flatEnd=0.234`, `climbEnd=0.511`, `diveStart=0.803`, `apexRatio=0.068`, `150 m/s`), fixed gunner Day/TVD vertical sight jitter, and bundled interactive `viewer/sokol.html` curve editor.
- **`v1.9.10–v1.9.16`** — Zero-donor fitted T-14 composite armor + front nose-pike composite core, thin unmanned turret armor, lowered 3-crew capsule with zero donor T-80B hatch/autoloader/transmission duplicates, full **Armor Lab** simulation compatibility, reactive rear-deck gun depression limits, and balanced **BHOT** contrast fix.
- **`v1.9.0–v1.9.9`** — Added slow-motion **Afghanit APS** intercept HitCam & End-Mission AAR intercept logging, 1-hit removable **Malachit ERA** X-Ray panels, 2-axis stabilized CITV/RCWS with LRF ballistics & muffled optic audio, line-of-sight aiming threat filter, and mid-reload Day ↔ TVD firing fix.
- **`v1.8.8`** — Fixed `3UBK25 Sokol-V` outer-armor HEAT detonation + inward shaped-charge jet and performance pass.
- **`v1.7.5–v1.8.7`** — Initial `Sokol-V` top-attack ATGM, `3BM70 Vacuum-2`, `12.7mm Kord RCWS`, and `CampaignAllModern` support.

---

## Build from Source

Source files are in [`src/`](src):
- [`src/T14Armata.cs`](src/T14Armata.cs) — main MelonLoader mod (C# 5, `.NET Framework` `csc.exe` with `/codepage:65001`)
- [`src/CampaignAllModern.cs`](src/CampaignAllModern.cs) — optional modern campaign mod

Compile against the assemblies inside `<GHPC>\Bin\MelonLoader\net35\` and `<GHPC>\Bin\GHPC_Data\Managed\` (including `Assembly-CSharp.dll`, `netstandard.dll`, `MemoryPack.Core.dll`, `UnityEngine.TerrainModule.dll`, `UnityEngine.VehiclesModule.dll`, `Unity.Postprocessing.Runtime.dll`, `Unity.ResourceManager.dll`, `Unity.Addressables.dll`, and Unity core/physics/UI modules).

---

## Interactive 3D Inspector & Sokol-V Curve Editor

[`viewer/`](viewer) contains a static Three.js inspector displaying the T-14 Armata mesh, armor plates, internal X-ray layout, and the `Sokol-V` trajectory curve simulator (`sokol.html`):

```bash
cd viewer
node server.js
# Open http://127.0.0.1:8714/
```

---

## Keywords

Gunner HEAT PC mod, GHPC T-14 Armata, GHPC MelonLoader mods, Russian modern tank GHPC, Afghanit APS GHPC, top-attack ATGM GHPC, 3UBK25 Sokol-V, 3BM70 Vacuum-2, Irbis-K thermal sight, GHPC modern campaign mod.

## Credits & Disclaimer

Fan-made, non-commercial mod unaffiliated with Radian Simulations. The T-14 3D mesh is derived from [Sketchfab — T-14 Armata](https://sketchfab.com/3d-models/t-14-armata-24c9a06973a64651a8b0baedee29fd57); review the original author's license and terms before redistributing.
