# T-14 Armata mod for Gunner, HEAT, PC! (GHPC)

Custom standalone MelonLoader mod: T-14 Armata (3D model, X-ray interior, Afghanit APS, Irbis-K thermal/TVD, 12.7mm RCWS, 48 smoke grenades) + `CampaignAllModern` (modern vehicles in campaign).

Tested on GHPC 0.1.0-alpha, Unity 2022.3, MelonLoader 0.7.3. Requires a legitimate Steam copy of GHPC and the T-80B donor unit from the base game.

## Install
1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader) v0.7.3 into your GHPC `Bin` folder.
2. Copy everything in `release/Mods` into `<GHPC>\Bin\Mods`:
   - `T14Armata.dll` and the `T14Armata/` folder (meshes + textures)
   - `CampaignAllModern.dll` (optional)
3. Launch the game; the unit appears as **T-14 Armata**.

## Build
`src/T14Armata.cs` compiles with .NET Framework csc (C# 5), `/codepage:65001`, referencing GHPC/MelonLoader assemblies.

## 3D viewer
`viewer/` is a static inspector: `cd viewer && node server.js` then open http://127.0.0.1:8714/

## Credits / disclaimer
Fan-made, non-commercial, unaffiliated with Radian Simulations. The T-14 3D model is derived from a Sketchfab model; check the original license/author before redistribution and credit them here.
