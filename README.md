# T-14 Armata Mod for Gunner, HEAT, PC! (GHPC)

Standalone **MelonLoader** mod that adds the **T-14 Armata** main battle tank to **Gunner, HEAT, PC! (GHPC)** — complete with a custom 3D model, unmanned turret & armored crew capsule X-ray interior, **Afghanit Hard-Kill APS**, **3UBK25 Sokol-V** fire-and-forget IR top-attack ATGM, **3BM70 Vacuum-2** APFSDS, **Irbis-K** white-hot / black-hot thermal optics, **12.7mm Kord RCWS**, smoke grenade launchers, and the optional **CampaignAllModern** companion mod.

- **Latest version:** `v1.8.8`
- **Tested on:** Gunner, HEAT, PC! `0.1.0-alpha` (Unity `2022.3.62f2`), MelonLoader `v0.7.3`
- **Repository:** https://github.com/SwithinHalee/T14-Armata-GHPC-Mod

---

## Features

- **Custom 3D Model & Fitted Armor / X-Ray Interior**
  - Custom hull, unmanned turret, rotating roadwheels/tracks, 7-block front hull **Malachit ERA**, side skirts, and rear transmission bay.
  - 3-crew isolated front armored capsule with internal bulkhead wall, carousel autoloader, radar panels, APS launchers, and synced X-ray damage model.
- **2A82-1M 125mm Main Gun & Ammunition**
  - **`3BM70 Vacuum-2 APFSDS`** — `1000 mm` RHA penetration (configurable via `ApfsdsPenMm_3BM70`), `2050 m/s` muzzle velocity.
  - **`3UBK25 Sokol-V ATGM`** — switchable between **Fire-and-Forget IR Top-Attack** (smooth climb → cruise → top-attack dive onto target outer armor for external HEAT detonation + inward shaped-charge jet) and **Direct SACLOS** guidance aligned directly to the gunner crosshair.
  - Full rack restock compatibility (ammo visual hiding preserves native GHPC rack loading logic).
- **Afghanit Hard-Kill Active Protection System (APS)**
  - Intercepts incoming ATGMs, tank shells (`>= 55 mm`), and high-velocity APFSDS kinetic darts (`>= 18 mm`, `950–2500 m/s`) using swept lookahead detection.
  - Tracks exact remaining interceptor charges (`10/10` default, configurable) with an on-screen HUD badge.
- **Irbis-K Thermal / TVD Sight, Hunter-Killer & Threat Highlight**
  - Crisp **White-Hot (WHOT)** and **Black-Hot (BHOT)** FLIR polarity with boosted terrain readability, synced Day/TVD zoom, and realistic reticle overlay.
  - **Hunter-Killer** target designation from commander/exterior view and **Auto-Tracker** lock (`X`) with target bounding brackets.
  - **Aiming Threat Highlight** — alerts when enemy vehicles, helicopters, or infantry actively aim at or guide an ATGM toward your T-14 (toggle via `ShowThreatHighlight`).
- **12.7mm Kord RCWS & Smoke Launchers**
  - Selectable remote weapon station with synchronized 3D yaw/pitch, independent laser rangefinder, and native donor MG ballistics (`300`-round belt default).
  - Multi-salvo smoke grenade launchers matched to the turret cylinder geometry using native GHPC smoke effects.
- **Mobility & Performance**
  - Bidirectional `78 km/h` max forward and reverse speed.
  - Lightweight FLIR shader toggling (avoids per-frame shadow/SSR overhead) and cached unit bounds/renderer lookups for high FPS.
- **Optional: `CampaignAllModern.dll`**
  - Enables modern vehicles across GHPC campaign platoons instead of early Cold War lineups.

---

## Installation (GHPC MelonLoader Mod)

1. Install a legitimate Steam copy of **Gunner, HEAT, PC!**.
2. Install **[MelonLoader v0.7.3](https://github.com/LavaGang/MelonLoader)** into your GHPC `Bin` folder (`...\Gunner HEAT PC\Bin`).
3. Copy the contents of [`release/Mods/`](release/Mods) into `<GHPC>\Bin\Mods\`:
   - `T14Armata.dll`
   - `T14Armata/` (required `.t14mesh` meshes and PNG textures)
   - `CampaignAllModern.dll` *(optional)*
4. Launch GHPC. The tank appears as **T-14 Armata** (uses the base-game **T-80B** donor unit internally).

> **Note:** On first launch, MelonLoader generates configuration options in `UserData/MelonPreferences.cfg` under the `T14Armata` category (`AfghanitCharges`, `ApfsdsPenMm_3BM70`, `ReloadSeconds`, `ThermalTerrainBoost`, `ShowThreatHighlight`, `TopAttackAtgmEnabled`, `MaxSpeedKmh`, etc.).

---

## Controls

| Key | Action |
| --- | --- |
| `V` | Switch between `125mm` Main Gun and `12.7mm Kord RCWS` |
| `J` | Toggle `3UBK25 Sokol-V ATGM` mode (`IR TOP-ATK` ↔ `DIRECT SACLOS`) |
| `X` | Toggle Auto-Tracker target lock |
| `T` / `N` | Toggle Day TV ↔ B&W Thermal (in RCWS sight) |
| `LCtrl + T` | Toggle thermal polarity (`WHOT` ↔ `BHOT`) |
| `H` | Hunter-Killer designate target to main gun (in RCWS; `T` or `H` in exterior view) |
| `E` | Fire RCWS laser rangefinder |
| `G` | Deploy smoke grenades |

---

## Changelog Highlights

- **`v1.8.8`** — Fixed `3UBK25 Sokol-V` detonating inside target hulls: replaced interior snap with outer-armor-surface raycast alignment (`LiveRound` layer mask), forced `ImpactFuseTime = 0f` for instant external HEAT detonation + inward shaped-charge jet, and stopped guidance once `_detonated` / `_jetActive` triggers.
- **`v1.8.7`** — Smoothed `Sokol-V` top-attack trajectory to a continuous climb → cruise → dive curve with lookahead steering.
- **`v1.8.2–v1.8.6`** — Performance pass (lightweight FLIR keyword switching, cached unit bounds/renderers), eliminated `Sokol-V` overshoot/orbiting/mid-air fuse detonation, zeroed donor wobble/spiral.
- **`v1.8.0–v1.8.1`** — Added `3UBK25 Sokol-V` Fire-and-Forget IR top-attack mode, upgraded `3BM69` → `3BM70 Vacuum-2` (`1000 mm` pen), fixed ammo rack restock, aligned ATGM crosshair proxy, and added enemy aiming threat highlights.
- **`v1.7.5`** — Balanced `12.7mm Kord RCWS` to native donor MG ballistics and fixed RWS feed loading.

---

## Build from Source

Source files are in [`src/`](src):
- [`src/T14Armata.cs`](src/T14Armata.cs) — main MelonLoader mod (C# 5, `.NET Framework` `csc.exe` with `/codepage:65001` to preserve Cyrillic TVD labels)
- [`src/CampaignAllModern.cs`](src/CampaignAllModern.cs) — optional modern campaign mod

Compile against the assemblies inside `<GHPC>\Bin\MelonLoader\net35\` and `<GHPC>\Bin\GHPC_Data\Managed\` (including `Assembly-CSharp.dll`, `netstandard.dll`, `MemoryPack.Core.dll`, `Unity.Postprocessing.Runtime.dll`, `Unity.ResourceManager.dll`, `Unity.Addressables.dll`, and Unity core/physics/UI modules).

---

## Interactive 3D Inspector

[`viewer/`](viewer) contains a static Three.js inspector displaying the T-14 Armata mesh, armor plates, and internal X-ray layout:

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
