# QCL Studio by mijkeeee

© 2026 by mijkeeee  
Разработка: 2026

**Version 1.4.4** - Native OpenGL model viewer, asset inspector and Quake Live MD3 converter for Quake Champions third-person weapons and champions, with Quake Live player assembly, skins and animations, full original QC animation library, original TPL weapon locators, weapon animation clip browser, original QC sound/voice playback browser, interactive rigged companions (Recon Drone / Engineer Turret) and built-in GitHub update notifications with release notes.

`QCL Studio` (executable `ModelViewerNative.exe` for compatibility) is a lightweight Windows desktop application (C#, WinForms, OpenGL 2) for inspecting original Quake Champions model geometry and converting it to Quake Live–compatible MD3 packages. It renders models natively without WebView2/HTML.

## Features

- Open and inspect `.qcm1` and `.md3` models.
- Third-person (`_tp`) weapons and all 17 Quake Champions with skins, vanity accessories and companions.
- Interactive rigged QC companions: Strogg & Peeker Recon Drone (`Default` / `Angelic` / `Lore`, 34/18/23-bone rigs) and Eisen/Engineer Turret (45-bone rig): original Morpheme idle/locomotion/deploy/shoot animations, `View -> Companion action (deploy / fire)`, `View -> Companion destroy / break` (explosion + respawn), original muzzle locators, projectile FX, weapon sounds and champion ability VO. CLI: `--compaction`, `--compbreak`, `--compskin <auto|default|angelic|lore>`.
- Quake Live player character assembly from `lower.md3` / `upper.md3` / `head.md3` with per-frame attachment tags (`tag_torso`, `tag_head`), supporting both game files (`assets\models\players\<name>`) and converted packs (`ql-md3-pack\players\anarki`).
- QL Skins panel: lists and applies game `.skin` variants per part (default, blue, red, bright, sport, etc.) with original RGB colours.
- Full QC animation library + clip panel: all original Morpheme clips for 17 champions (175–211 clips each; menu, movement, crouch/jump/land, abilities, taunts, weapon handling) and all TPL-baked weapon clips (shoot, muzzle, QD_*, reload, barrel, zoom, empty).
- Original QC weapon locators: fire origin from `muzzle_tip`/`tip_muzzle`/`tip_mzl`/`tip`/`tip1..3`, shell ejection from `shells`/`shells_l`/`shells_r`, glow point from `tip_light`/`tip_charge`.
- Original QC sound & voice browser: extracts embedded FSB5 data from `D:\QC\[sound]\desktop\*.bank` and plays real game audio (weapon sounds, champion VO, announcer localizations, SFX, map ambience) through local `fmod.dll` (FMOD5 C API); searchable list with play/stop/copy.
- QL Animations panel: parses `animation.cfg`, lists all `BOTH_*` / `TORSO_*` / `LEGS_*` clips, plays with the game FPS/loop rules, remaps lower.md3 frames over the skipped torso-only frames, and separates torso/legs tracks.
- Correct model assembly: LOD0 selection, authored block-bounds placement, `fileWorld` animation bind matrices, handedness-safe winding.
- Crease-aware smooth normals, normal/specular/emissive maps, forward/side lighting.
- Internal FX and liquids (portal, energy fields, water tanks, lava, dark-matter orb layers) rendered through a dedicated FX shader; external protruding FX planes are filtered out.
- Accurate weapon fire origins: QL `tag_flash`/`tag_weapon` from MD3, normalized QL tag offsets for raw QCM1.
- Champion hair alpha-cutout, wind sway, eye surfaces; skin/color switching.
- Blender-like camera (orbit, pan, zoom), Rest pose, original-scale toggle.
- Screenshots (F12) with model/weapon annotations; copy surface lists.
- Batch converter: QCM1/QCM1 library (folder/zip) → QL-style MD3 pack (high/medium/low quality, smart atlas merge or per-texture/none, weapons/champions scope, optional keep-FX).
- Built-in GitHub updater: automatic check on startup plus `Help -> Check for updates...` / Tools panel `Check for updates...`; notification dialog shows version, release date and full release notes/fixes; green status-bar badge `Update vX.Y.Z available`; `Install update` downloads the release executable, replaces the app and restarts automatically. CLI: `--updatecheck` (log latest release + notes), `--noupdatecheck`.
- CLI/audit mode for automated screenshot and integrity sweeps (`--audit`, `--shots`, `--auditout`).

## Screenshots

Generated screenshots are intentionally not stored in this repository because they contain third-party game assets. The viewer can save annotated screenshots to `screenshots/` with `F12`.

## Requirements

- Windows, .NET Framework 4.x (for running the prebuilt executable).
- OpenGL 2.0 capable GPU/driver.
- To build from source: `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` (or `build.ps1`).
- To use the batch QL MD3 converter: Node.js with `meshoptimizer`, Python + Pillow (`scripts/qc-to-ql-md3.mjs`, `scripts/ql_md3_atlas.py`), and the converter scripts from the companion workspace. The standalone viewer itself does not require Node.js or Python.
- Animated companions use the local rig pack `companions/*.qcm1`, `reports/rigs/companion_*.json` and `qc_animations/companion_*` generated from original `D:\QC` files by `scripts/build-companions.mjs`; if the rig pack is absent the viewer falls back to the static TPL companion.

## Build

```powershell
.\build.ps1
```

Or manually:

```powershell
& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ `
  /out:ModelViewerNative.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  /win32icon:ModelViewerNative.ico src\ModelViewerNative.cs
```

## Usage

1. Launch `ModelViewerNative.exe`.
2. Use **File → Open MD3/QCM1…**, **Open folder…**, or scan the Quake Champions root folder from the Tools panel.
3. Select a model, skin, accessory or companion from the browser/side panels.
4. Drag with mouse to orbit, `Shift`/middle-drag to pan, wheel to zoom; `F12` saves an annotated screenshot.
5. **Tools → Batch convert → QL MD3…** builds a QL MD3 library from a QCM1 folder or archive.

Supported CLI flags include `--audit <dir>`, `--shots <dir>`, `--auditout <tsv>`, `--dist`, `--yaw`, `--pitch`, `--anim`, `--animframe`, `--accessory`, `--nocompanion`, and for Quake Live players `--qlskin <name>`, `--qlanim <clip>`, `--qlframe <n>`. A player folder can be passed as the first argument (for example `ql-md3-pack\players\anarki`).

## Donations (optional)

Donations are completely optional. Funds go to supporting the site **https://qlivers.ru/** and the development of **QCL Studio**:

https://www.donationalerts.com/r/mijkeeee

In the app, use the **♥ Donate** button in the bottom-right corner (status bar) or in **Help → Description... / About us...**.

## Versioning

Versioning follows Semantic Versioning (`MAJOR.MINOR.PATCH`):

- **MAJOR** — breaking format/CLI/API changes.
- **MINOR** — new features (new renderers, converters, panels, model types).
- **PATCH** — bug fixes and accuracy/performance improvements.

Every release updates `VERSION`, `CHANGELOG.md`, the assembly metadata (`AssemblyVersion`/`AssemblyFileVersion`/`AssemblyInformationalVersion`) and `AppVersion` in `src/ModelViewerNative.cs`.

## Author and Copyright

© 2026 by mijkeeee
Разработка: 2026

Copyright © 2026 **mijkeeee**. All rights reserved.

Licensed under the **PolyForm Noncommercial License 1.0.0** — see `LICENSE` and `NOTICE`.

Non-commercial use only. Modification, creation of your own non-commercial variants/forks, improvements, patches and feature suggestions are allowed. Any use, copy, modification, fork or distribution must retain `LICENSE` and `NOTICE`, credit the original author **mijkeeee**, and include a link to https://github.com/dvmikeeee/QCL-Studio. See `LICENSING.md` for details.

## Legal Notice

QCL Studio is an independent, unofficial fan-made tool. It is not affiliated with, sponsored by, or endorsed by id Software, Bethesda Softworks, ZeniMax Media, or any game publisher.

Quake Champions, Quake Live, Quake and all related names, models, textures, sounds and other game assets are the property of their respective owners. **No game assets, extracted models, textures, sounds or game data are included in this repository.** The tool reads assets from a user's own local game installation; users are responsible for complying with the applicable game's license terms and local law.
