# Changelog

All notable changes to QCL Studio by mijkeeee are documented here.
Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versioning follows Semantic Versioning.

## [1.4.4] - 2026-12-31

### Fixed

- Flattened quantized weapon geometry (for example `wpn_railgun_05_00_tp`, `wpn_railgun_02_00_tp`, `wpn_rocket_launcher_03_00_tp`): the 97-byte block-bound scanner only accepted a `256` scale field and strictly consecutive ids, so records using other multiples of 128 or non-consecutive ids (0,5,10,15,20) were ignored and the model fell back to cube-like bounds. Authored block proportions are now detected (`wpn_railgun_05_00_tp` 123.9×101.7×120 → 31.8×37.1×125.9; `wpn_rocket_launcher_03_00_tp` 66.7×30.5×126.9 → 29.3×41.1×127).
- `wpn_q2_railgun_01_00_tp` texture/overlay issues: the LOD0 red glow shell is kept while the duplicate LOD1 `green_armor` (`moreglow`) shell is dropped; the default-material red armor plate is rendered as an opaque painted plate instead of an additive pink FX overlay, and per-surface material names survive LOD/drop filtering (no more texture-name-guess binding).

## [1.4.3] - 2026-12-30

### Fixed

- `Tools / Actions` panel height was fixed to 360 px while its 15 stacked controls need ~425 px, so lower buttons (`Hide/Show selected surface`, `Screenshot (F12)`, `Batch convert → QL MD3...`) were clipped. The panel now sizes to fit its contents (430–500 px, bounded by the log panel), and all 15 action controls are visible.
- Version metadata updated to 1.4.3.

## [1.4.2] - 2026-12-30

### Fixed

- `Export MD3/QL` now copies the resolved drop-in textures into `<export>/textures/` for QC TPL/QCM1 exports (for example `wpn_lightning_gun_04_00_tp`), instead of leaving an empty `textures/` folder and a `.skin` that references missing files. Textures are resolved from the loaded texture cache/QC root (including `.pct` decoded to PNG) and named to match the `.skin` entries.
- Export log now reports `EXPORT TEXTURES <model> copied=N`.
- Version metadata updated to 1.4.2.

## [1.4.1] - 2026-12-30

### Fixed

- Champion faces/body parts that use the texture alpha channel as a mask (for example Engineer/Eisen `ch_engineer_01_head`, where alpha is 0 on the face) rendered black with colored speckles. `LoadTexture` used GDI+ `Graphics.DrawImage` for conversion, which premultiplied alpha and zeroed RGB wherever alpha was 0; now textures are cloned directly to 32bpp ARGB preserving straight RGB and alpha bytes (same approach as `LoadTextureOpaque`). Fixes dark/glitched faces on affected champions and any other texture with non-opaque alpha used as an opacity/customization mask.
- Version metadata updated to 1.4.1.

## [1.4.0] - 2026-12-30

### Added

- GitHub update checker: on startup QCL Studio checks the latest release in `dvmikeeee/QCL-Studio` and notifies when a newer version is available, showing version, release date and full release notes / fix description.
- `Help -> Check for updates...` and Tools panel `Check for updates...` button; manual check shows release notes even when the app is already up to date.
- Green status-bar badge `Update vX.Y.Z available` appears when a new release exists; click it to reopen the release notes dialog.
- One-click `Install update`: downloads the executable from the release asset or the tagged `ModelViewerNative.exe` in the repository (with `main` fallback), validates the PE file, replaces the running executable after exit via a temporary updater script and restarts QCL Studio automatically.
- Dismissed versions are remembered per version so the startup notification is not repeated for the same release; a newer release notifies again.
- CLI diagnostics: `--updatecheck` logs latest release metadata and notes, `--noupdatecheck` disables the startup check.
- Release-notes dialog has `Open release page` button and displays release body from GitHub Releases API.

### Changed

- `MiniJson` parser now supports full JSON escapes (`\"`, `\\`, `\/`, `\b`, `\f`, `\r`, `\n`, `\uXXXX`), needed for GitHub API descriptions.
- Build script explicitly references `System.dll` for `HttpWebRequest`/`WebClient`/`WebException`.
- Version metadata updated to 1.4.0.

## [1.3.0] - 2026-12-30

### Added

- Rigged and skinned original QC companions: Strogg & Peeker Recon Drone (`cc_drone`, `cc_drone_angelic`, `cc_drone_lore`) with 34/18/23-bone Morpheme rigs and loops (`IDLE`, `FWD/BWD/LEFT/RIGHT`, `START_*`, `STOP_*`), and Eisen/Engineer Turret (`cc_engineer_turret`) with 45-bone rig and clips (`TURREL_IDLE`, `TURRET_START`, `TURRET_SHOOT`).
- Companion interaction in viewer: `View -> Companion action (deploy / fire)` — drone plays start → forward flight + plasma bursts → stop, turret unfolds and fires a 3-shot burst; `View -> Companion destroy / break` — explosion effect, hide/death sound and respawn after 2.4s.
- Original companion FX and audio: muzzle locators from QC TPL (`muzzle_tip`, `sfx_source_pt`, `cntr_gun_01`), `wpn_drone_plasma` projectile model, tracer/glow flashes, FMOD sounds (`qk_char_strogg_ability_drone_*`, `qk_char_engineer_ability_turret_*`) and ability VO (`qk_vo_strogginfiltrator_ability_activate_*`, `qk_vo_terada_ability_activate_*`).
- Companion drone variant selector: `View -> Companion drone variant` (Auto / Default / Angelic / Lore).
- Rigged companion QCM1 pack in `companions/` and animation libraries in `qc_animations/companion_*` built by `scripts/build-companions.mjs`; companion rig JSON in `reports/rigs/companion_*.json`.
- CLI options `--compaction`, `--compbreak`, `--compskin <auto|default|angelic|lore>` for automated companion verification.

### Changed

- Companion surfaces now stay under companion rig control (champion rig no longer overwrites them); weapon FX tick works for companion shots.
- Version metadata updated to 1.3.0.

## [1.2.0] - 2026-12-30

### Added

- Original QC Sounds & VO browser (`QC Sounds & VO...` in Tools panel): loads embedded FSB5 sample banks from all `.bank` files in `D:\QC\[sound]\desktop` (weapons, characters, VO, announcer localizations, SFX, ambience) through local `fmod.dll` (FMOD5 C API) and plays every subsound with real original audio.
- Sound browser controls: bank selector, live search filter, play/stop, copy sound name, duration; double-click to play; 1200+ weapon sounds, 2100+ VO lines, 480+ announcer lines per language, ambient/SFX banks available.
- CLI diagnostic `--soundtest <bank|all>` to verify FMOD bank loading and playback in logs.

### Changed

- Version metadata updated to 1.2.0.

## [1.1.0] - 2026-12-30

### Added

- Full Quake Champions animation library: all original Morpheme clips for 17 champions (main menu, movement, crouch/jump/land, abilities, taunts, weapon handling) built into `qc_animations/<champion>/MANIFEST.json` with categories and metadata.
- Animations panel now works for QC champions and original QC weapons: click any clip to play it (QC champion clips via rig channel mapping; TPL-baked weapon clips including shoot/muzzle/QD_*/reload/barrel/zoom/empty).
- Original QC weapon locator table (217 TPL templates, 40 KB compact data): fire origin from `muzzle_tip` / `tip_muzzle` / `tip_mzl` / `muzzle` / `tip` / `tip1..3` in QC model space.
- Shell ejection now uses original QC `shells` / `shells_l` / `shells_r` locators (with fallback); added `tip_light` / `tip_charge` FX glow point.

### Changed

- QCM1 weapon firing no longer falls back to normalized QL offsets when an original QC locator table entry exists; original locator positions are logged in `FIRE locator ...`.
- Version metadata updated to 1.1.0.

## [1.0.16] - 2026-12-30

### Changed

- Donate button returned to the status bar (right side) as a colored status item: bright orange background with white bold text so it stands out from the dark panel.
- Version metadata updated to 1.0.16.

## [1.0.15] - 2026-12-30

### Changed

- App Donate button moved to a dedicated bright orange button in the bottom-right corner (white bold text, visible above the dark status bar, repositions on resize).
- Version metadata updated to 1.0.15.

## [1.0.14] - 2026-12-30

### Added

- Donate button in the bottom-right corner (status bar) and in Help -> Description/About dialogs; opens `https://www.donationalerts.com/r/mijkeeee`.
- Donations note in the in-app description and README: donations are optional and support the site `https://qlivers.ru/` and QCL Studio development.

### Changed

- Version metadata updated to 1.0.14.

## [1.0.13] - 2026-12-30

### Fixed

- Original Quake Live player textures (Hunter, Anarki and all 26 QL players) now render with correct orientation: raw QL MD3 UV V-coordinate is flipped for original assets only, fixing vertically mirrored/mismatched textures.
- Hide `l_board` hoverboard deck surface in raw QL players by default (was covering Anarki's legs with a white/black board).
- Added native TGA texture decoding (uncompressed/RLE 24/32-bit) and PNG/JPG preference, fixing TGA-only QL textures (e.g. James).
- QL skin texture resolution: case-insensitive PNG/JPG/JPEG/TGA lookup, token-order fallback (`sport_blue_g` → `sport_g_blue`), default-skin fallback for missing textures; missing surfaces clear texture instead of keeping stale one.

### Added

- `scripts/build-ql-original-players.mjs`: clean extraction/rebuild of all 26 original QL players from `pak00.pk3` (1757 files including LOD MD3s, all skins/icons/textures, animation.cfg) + audit reports `reports/QL_ORIGINAL_PLAYERS_BUILD.json/.tsv`.

### Changed

- Conversion rules updated with original QL UV orientation, hoverboard hiding, TGA/skin fallback and full original player layout.
- Version metadata updated to 1.0.13.

## [1.0.12] - 2026-12-30

### Added

- Non-interactive app batch mode: `ModelViewerNative.exe --batchql [--batchout <dir>] [--keepfx]` runs the same full conversion as Tools -> Batch convert -> QL MD3 (high quality, smart merge, all weapons + 17 champions) and writes `batch-convert.log` into the output folder.
- Conversion rules documented (pack README + app Help): MD3 tag axis convention, hair/feather alpha-cutout rule, character lighting boost, hand/finger preservation with source vertex weights, rig/skinning coordinates and atlas/texture rules.

### Changed

- Version metadata updated to 1.0.12.

## [1.0.11] - 2026-12-30

### Fixed

- Hair/feather surfaces (`h_feathers`, feather/plume names) are now detected on MD3 surfaces, loaded with their alpha channel and alpha-tested instead of forced opaque (fixes Hunter's feather planes and hidden face in QL player models).
- QL player / rigged character lighting brightness increased to match the in-game QL look (faces and dark character skins no longer appear too dark); weapon lighting unchanged.
- Athena animated player: hands and fingers now keep full geometry detail with exact source-vertex skin weights (fixes spiky fingers from body decimation); body/legs remain 1200-tri for compact size.

### Changed

- QCM1->MD3 player converter carries source vertex indices through weld/merge/simplify and splits hand geometry out of body decimation when `--anim-tris` is used.
- Version metadata updated to 1.0.11.

## [1.0.10] - 2026-12-30

### Added

- Quake Live player assembly from parts (`lower.md3`, `upper.md3`, `head.md3`): opening any part or the player folder (for example `ql-md3-pack\players\anarki` or extracted `assets\models\players\<name>`) loads the full character.
- Game-faithful attachment via per-frame MD3 tags (`tag_torso`, `tag_head`); already-assembled converted packs (`ql-md3-pack`) are detected and rendered without double offsets.
- Skins panel for QL players: scans `<part>_<skin>.skin` / `<part>.skin`, lists all available skins and applies part textures with the game palette (`default`, team/colour skins such as `blue`, `red`, `sport`, etc.).
- Animations panel for QL players: parses `animation.cfg` (first frame, frame count, loop frames, fps, clip name), lists all `BOTH_*`, `TORSO_*`, `LEGS_*` clips, plays/pauses/steps them and shows the active clip/frame/skin.
- Game-accurate QL animation mapping: separate torso and legs tracks, lower.md3 frame remapping that skips the 63 torso-only source frames (`lowerFrame = cfgFrame - (legsStart - torsoStart)`), FPS playback and loop-frame handling, head locked to `tag_head` on the animated torso.
- New CLI flags `--qlskin <name>`, `--qlanim <clip>`, `--qlframe <n>` and folder argument support for player folders.

### Fixed

- QL player textures with non-opaque alpha channels (for example `tankjr.png`) now load with original RGB colours instead of being darkened/premultiplied.

### Changed

- Version metadata updated to 1.0.10.

## [1.0.9] - 2026-12-29

### Added

- Distinct projectile and beam models per weapon variant, not just per class:
  - each rocket launcher variant has its own procedural rocket body/nose/accent colours, fin count, booster layout, bands/ring and glow;
  - each lightning gun/shaft variant has its own bolt shape (classic, ring, thunder with branches, flame streams, segmented flame, archaic Q2 style, organic twin tendrils, valentine double helix);
  - each railgun variant has its own beam profile (solid beam, helix, triple rail, segmented, organic, Q1/Q2/Q3 styles, cross ticks).

### Changed

- Version metadata updated to 1.0.9.

## [1.0.8] - 2026-12-29

### Added

- Explicit per-weapon firing profile table for all 106 third-person weapons (exact model-name match instead of class-only substring rules).
- Each weapon now has its own fire kind, cadence, muzzle energy colour, tracer/projectile size, spin/pulse, spread, pellet count and shell/pump behaviour.
- Distinct fire types implemented for rails, lightning beams, plasma/hyperblaster/laser bolts, nails, orbs, rockets, BFG, tribolts, grenades, shotguns, machine guns, ice, water weapons, crossbow, ripper, napalm and melee gauntlets.

### Changed

- Version metadata updated to 1.0.8.

## [1.0.7] - 2026-12-29

### Fixed

- Menu order: **Help** is now always the last top-level menu item (after File, View and Settings).
- Version metadata updated to 1.0.7.

## [1.0.6] - 2026-12-29

### Changed

- GitHub repository renamed to **QCL-Studio** (`https://github.com/dvmikeeee/QCL-Studio`).
- Updated original-project links in app About dialog, README, NOTICE, LICENSING and CHANGELOG.
- Version metadata updated to 1.0.6.

## [1.0.5] - 2026-12-29

### Changed

- Renamed application to **QCL Studio by mijkeeee** (window title, About dialogs, screenshot watermark, assembly metadata, README, NOTICE, LICENSING).
- Executable filename remains `ModelViewerNative.exe` for compatibility with existing shortcuts/scripts.
- Version metadata updated to 1.0.5.

## [1.0.4] - 2026-12-29

### Changed

- Added `by mijkeeee` branding to the application title, in-app Description/About dialogs, metadata, NOTICE and docs.
- Updated copyright/author/attribution to mijkeeee and version metadata to 1.0.4.

## [1.0.3] - 2026-12-29

### Added

- In-app **Help → Description...** dialog: full application description, feature overview, quick start and versioning policy.
- In-app **Help → About us...** dialog: author, copyright, version, license/attribution terms, contribution and feedback info, legal notice, original repository link with "Open GitHub" and "Copy link" buttons.

### Changed

- Updated About menu structure, docs and version metadata to 1.0.3.

## [1.0.2] - 2026-12-29

### Changed

- Clarified license/attribution terms: explicitly allowed modification, creation of non-commercial forks/variants, improvements and submission of patches, pull requests, bug reports and feature suggestions under PolyForm Noncommercial 1.0.0 with attribution.
- Updated About dialog and version metadata to 1.0.2.

## [1.0.1] - 2026-12-29

### Changed

- Switched license from MIT to **PolyForm Noncommercial License 1.0.0** (non-commercial use only).
- Added mandatory attribution notice (`NOTICE`): credit **mijkeeee** and link to the original repository https://github.com/dvmikeeee/QCL-Studio on any use/copy/modification/fork/distribution.
- Updated About dialog, license metadata and app version to 1.0.1.

## [1.0.0] - 2026-12-29

### Added

- Native WinForms + OpenGL 2 model viewer for `.qcm1` and `.md3` files (no WebView2/HTML).
- Quake Champions third-person weapon support (106 weapons) and all 17 champions (head/upper/lower parts) with skins, vanity accessories and companions.
- Rig/skin animation pipeline: validated palette bone mapping, TPL chain 3-weight skinning, `.nsa` clip conversion, idle/shoot/reload playback, rest pose button.
- Champion hair: alpha-cutout, anisotropic highlight, procedural wind sway.
- Anarki hoverboard skins and external board replacement bound to the board bone; young/old Anarki model variants.
- Quake Live-style MD3 batch converter (folder or zip library): high/medium/low quality presets, smart atlas merge / per-texture / no merge, weapon and champion scopes, optional keep-FX.
- Correct model assembly: LOD0-only retention, nested duplicate removal, authored per-submesh block-bound placement (including fixed `lightning_gun_02` barrel cylinders), `fileWorld` animation bind matrices, handedness-safe winding.
- Accurate texture mapping: material `layer0.texName` priority (fixes e.g. `water_balloons_gun` normal-map-as-albedo), material UV tiling support (`water_waves_tank` 10x10), edge-padded NPOT atlas without alpha blending, tiled-UV textures kept separate.
- Internal FX/liquid classification and FX shader (portal, energy fields, water tanks, lava, dark-matter orb fireball/hole/lightning layers); external protruding FX and procedural ambient arcs removed.
- Correct fire origins: QL `tag_flash`/`tag_weapon` parsed from MD3, normalized QL `tag_flash` offsets for raw QCM1, per-weapon profile detection.
- Crease-aware smooth normals (bridging UV seams, preserving hard edges), normal/specular/emissive map support, and forward/fill studio lighting.
- Blender-like camera controls, original-scale toggle, screenshot capture (F12) with annotations, clipboard copy menus.
- CLI audit mode with automated screenshots and integrity checks.
- Version/about metadata, copyright and licensing files.

### Fixed

- Fixed animated weapon parts exploding/offset due to stale local node scale matrices.
- Fixed misplaced `lightning_gun_02` blue barrel cylinders via per-submesh block bounds.
- Fixed missing texture detail on `lightning_gun_05` (smooth normals/glass) and `nailgun_06` (portal texture retained instead of dropped, tiled UV safe).
- Fixed champion eye/hair texture export and stray `unholy_paladin` eye geometry.
- Fixed blurry/washed textures by keeping crisp sRGB lighting.
- Fixed duplicate/material atlas UV bleeding and wrong tiling on water/liquid surfaces.

## Unreleased

- Planned: additional exported auxiliary maps in QL packs, optional baked vertex animation, further converter refinements.
