# YARG Community Mods & Classic Careers Pack

Clean, plug-and-play community mods and progression-based Career Mode setlists for **YARG (Yet Another Rhythm Game)**.

👉 **[Download the Latest Release (.zip) Here](https://github.com/Numotiv/YARG-Community-Mods/releases/latest)** — includes pre-built `.dll` plugins and a 1-click Windows installer (**no `.NET SDK` or coding tools required!**).

| Component | What It Does | YARG Version | Requires BepInEx? |
| :--- | :--- | :--- | :--- |
| **[1. Pro Cymbal Toggles](#1-yarg-pro-cymbal-toggles-yargcymbaltogglesdll)** | Rock Band-style selective Pro Drum cymbal toggles (play Pro Drums with 1 or 2 cymbals!) + anti-static burst & noise filter | **Stable & Nightly** | Yes (auto-installed) |
| **[2. Game Style Switcher](#2-yarg-game-style-switcher-yarggamestyleswitcherdll)** | Auto-switches authentic visuals (round vs rectangular gems, camera, fretboard, Star Power colors) **and** authentic era timing engines per GH/RB game + keeps the classic blue multiplier circle + auto-hides overlapping intro text on Rock Band videos | **Nightly** | Yes (auto-installed) |
| **[3. 33 Classic Careers](#3-33-classic-career-mode-campaigns-careers)** | Authentic venue-by-venue campaigns with real city/venue names, mandatory Encores, Boss Battles & Quest Mode for Guitar Hero 1–Warriors of Rock + On Tour, Rock Band 1–4, LEGO (w/ Rock Power Challenges), Beatles & Green Day — including dedicated Solo Instrument Tours! | **Nightly** | No |

---

## 1-Click Install (Windows — Easiest Method)

1. Download whichever `.zip` you want from **[Releases](https://github.com/Numotiv/YARG-Community-Mods/releases/latest)**:
   - `YARG-Complete-Community-Pack-v1.8.0.zip` *(all 3 together — pick what you want in the installer)*
   - `YARG-Pro-Cymbal-Toggles-v1.0.0.zip` *(just the 1/2/3-cymbal Pro Drums & anti-static mod)*
   - `YARG-Game-Style-Switcher-v1.8.0.zip` *(just the era style/timing/Rock Meter/Band Streak switcher — CareerOnly by default, **Auto 4-Lane Pro ↔ 5-Lane Drums in Quickplay + Career**, full Rock Band Overdrive/Beatlemania FX, metallic-tray 3D LEGO brick notes + exploding LEGO hit bricks, Guitar Hero native era-skinned/repositioned HUD & crackling lightning, and Nightly watermark toggle!)*
   - `YARG-Classic-Careers-Pack-v1.2.0.zip` *(just the 33 authentic Career Mode setlists)*
2. **Close YARG** if it is currently running.
3. Extract the `.zip` anywhere (Desktop, Downloads, etc.) and double-click **`Install.bat`**.
4. Pick your YARG installation (auto-detected from YARC Launcher, or paste a custom path) and choose what to install!
   - Automatically downloads and installs **BepInEx 5.4.23.6** and **ConfigurationManager v19.1** if you don't already have them.
   - Installs pre-compiled `.dll`s directly — no Visual Studio or `.NET SDK` needed.
5. Launch YARG and press **`F1`** anywhere (Main Menu, Song Select, or Pause) to configure either mod live!

> **Uninstall anytime:** Double-click `Install.bat` and choose `[U] Uninstall` to cleanly remove the mods or career pack while keeping your YARG settings and scores untouched.

---

## Component Details

### 1. YARG Pro Cymbal Toggles (`Yarg.CymbalToggles.dll`)
Finally play **Pro Drums** on a 1-cymbal or 2-cymbal drum kit (such as Hi-Hat + Crash without a Ride cymbal), just like in Rock Band!

- **Selective Pro Drum Cymbals (`F1` → `YARG Pro Cymbal Toggles`):**
  - Independently toggle **Yellow Cymbal (Hi-Hat)**, **Blue Cymbal (Ride)**, and **Green Cymbal (Crash)** ON or OFF.
  - Disabled cymbals automatically convert to their matching tom/pad on the highway, in chords, in activations/lanes, and in `YargDrumsEngine` — and disabled cymbal inputs remap to the matching pad.
  - **2-cymbal kit tip (Hi-Hat + Crash):** Set **Blue Cymbal = OFF** and keep Yellow & Green ON!
  - Changes take effect on song start or restart.
- **Anti-Static & Crosstalk Filter (works on 4-Lane & Pro Drums):**
  - **Block Multi-Pad Static Bursts:** Drops impossible simultaneous bursts when 3+ non-kick pads/cymbals trigger at once (common with static discharge across drum racks; 0 ms added latency).
  - **Velocity Threshold (Noise Gate) & Pad Debounce (ms):** Optional extra filters alongside YARG's built-in profile settings.
  - **Log Drum Hits (Diagnostic):** Briefly toggle on to inspect raw pad velocities, time deltas, and simultaneous pad masks in `BepInEx/LogOutput.log`.

---

### 2. YARG Game Style Switcher (`Yarg.GameStyleSwitcher.dll`)
Automatically hot-swaps YARG Nightly's **look and timing feel** to match whichever Guitar Hero or Rock Band game you're playing — and cleanly restores your default profile when you exit back to menus (never overwrites your saved profile on disk!).

| Detected Game Era | Gems / Theme | Camera | Fretboard & Star Power | Authentic Timing Engine |
| :--- | :--- | :--- | :--- | :--- |
| **GH1 / GH2 / GH80s / On Tour** | `Circular (Beta)` | `Hero 2` | Dark PS2 GH + Cyan SP | Strict `±70 ms` (no infinite FE) |
| **GH3 / GH: Aerosmith** | `Circular (Beta)` | `Hero 3` | Obsidian/Crimson GH3 + Cyan SP | Classic loose `±90 ms` + Infinite FE |
| **GHWT / GHM / GHSH / GH5 / Band Hero / GHVH / WoR** | `Circular (Beta)` | `Hero Traveling the World` | Steel-Blue GH + Cyan SP | `±80 ms` Guitar / `±75 ms` Drums + Infinite FE |
| **Rock Band 1 / AC/DC** | `Rectangular` | Straight-rail `RB1` (`Curve=0`) | ~72% translucent dark smoked glass + Gold OD scrollwork | Tight `±50 ms` (no lanes) |
| **Rock Band 2 / Beatles / LEGO / Green Day** | `Rectangular` | Straight-rail `RB2 Era` (`Curve=0`) | ~72–76% translucent game-themed smoked glass + Gold OD | `±55 ms` (no lanes) |
| **Rock Band 3 / Blitz** | `Rectangular` | Straight-rail `RB3` (`Curve=0`) | ~82% smoky navy glass w/ blue filigree + Gold OD | `±55 ms` + **Lanes enabled** |
| **Rock Band 4 / Rivals / VR** | `Rectangular` | Straight-rail `RB4` (`Curve=0`) | ~89% sleek dark modern glass + Gold OD | `±60 ms` + **Lanes enabled** |

- **Authentic Guitar Hero Era Native HUD & Rail-Calibrated Crackling Lightning (`Authentic Guitar Hero Era FX & Lightning`):**
  - **Era-Authentic Native YARG HUD (Zero Duplicate Widgets!):** Skins YARG's own native ScoreBox, 5 Stars, Solo Box, and Rock Meter with Guitar Hero era frames, sharp beveled 5-point GH stars, era-colored condensed rock numerals (neon green-gold on GH3!), and cyan-pulsing instrument medallions — and cleanly repositions ScoreBox to the lower-left highway flank and Rock Meter to the right flank in GH single-player (without modifying saved HUD positions!).
  - **Live Crackling Moving Lightning Rails & `"STAR POWER!"` Callout:** Real animated 28fps jagged electric-cyan lightning bolts + outward forks crackling along the exact measured angle of both outer rails during Star Power + blazing HDR cyan 3D rails + popping electric sparks + `"STAR POWER!"` rock callout!
- **Authentic Per-Game Rock Meter Difficulty & Band Streak Mode (`Switch Rock Meter Difficulty` & `Switch Band Streak Mode`):**
  - Automatically matches each game's real Rock/Crowd Meter feel (unforgiving RB1 & GH1/2/3, balanced RB2/RB3/GHWT/GH5, family-friendly LEGO RB & Band Hero, accessible RB4) without modifying your saved profile.
  - Automatically configures Band Note Streak per game (`Off` for all Rock Band games, `Strict` for GH1–GHVH where any miss resets the shared streak, `Lenient` for GH5 / Band Hero / Warriors of Rock).
- **Authentic Rock Band Era FX & Animations (`Authentic Rock Band Era FX & Animations`):**
  - **Reactive 3D Metallic Side Rails:** Brushed chrome (RB1/2/3/LEGO), vintage champagne-bronze (Beatles), dark titanium (RB4) rails smoothly shift to electric blue in Bass Groove and ignite in pulsing HDR gold during Overdrive!
  - **Authentic Overdrive / Beatlemania Callouts & Sunbursts:** Rewrites `STAR POWER READY!` → `OVERDRIVE READY!` (or `BEATLEMANIA READY!` on The Beatles: Rock Band), and triggers an animated spinning golden sunburst `OVERDRIVE!` / `BEATLEMANIA!` callout banner + `GOLD STARS!` celebration burst!
  - **Overdrive Golden Screen Aura & Rising Sparkles:** Subtle warm golden perimeter flash/breathing aura + rising golden sparkles along the Crowd Meter and highway flanks while Overdrive is draining (toggleable in `F1`).
  - **Progressive Multiplier Colors & Punch Animations:** Classic RB1/2 blue → gold OD, and authentic RB3/RB4 progressive ramp (`2x` amber → `3x` emerald → `4x` sapphire → `5x/6x` Bass Groove cyan → `OD` gold) with a snappy scale-pop on multiplier jumps!
  - **Crowd Meter Glossy Glass Lens, Instrument Medallions & Overdrive Halo:** Wraps every sliding instrument icon in an authentic era-matched circular medallion (black disc + white ring + crisp white Fender/Gibson/Drums/Mic/Keys silhouettes!) with a pulsing golden sunburst halo during Overdrive!
  - **Procedural 3D LEGO Brick Notes (`3D LEGO Brick Notes`):** On **LEGO Rock Band**, dynamically replaces rectangular notes with procedural 3D glossy 1x2 LEGO bricks topped with two raised cylindrical LEGO studs (plus white-studded HOPOs, 1x6 studded Open bars, and round studded Cymbal dishes) inheriting YARG's live note colors & Overdrive glow!
  - **Auto-Switch 4-Lane Pro ↔ 5-Lane Drums (Quickplay + Career!):** Automatically switches drum players to **5-Lane Drums** (Purple Kick + Orange Cymbal!) on Guitar Hero songs and native 5-lane charts, and **4-Lane Pro Drums** on Rock Band / 4-lane songs — works in **both Quickplay and Career Mode** independently of `Switch Scope`, uses your existing profile bindings (`DeviceInfo.RefreshGameMode()`), and cleanly restores your original mode on exit!
  - **Hide Nightly Build Watermark (`Hide Nightly Build Watermark`):** Cleanly hides YARG Nightly's top-left `NIGHTLY` build tag (live-toggleable in `F1`).
- **Authentic Per-Game Highway Translucency (`Authentic Per-Game Highway Transparency`):** Calibrated directly against real gameplay footage — Rock Band 1/2/LEGO/Green Day/Beatles render as authentic smoked glass (~72–76% opacity) letting stage venues & videos shine through behind crisp notes and rails, while RB3 (~82%), RB4 (~89%), and GH eras (~79–96%) each match their real transparency (toggleable in `F1`).
- **Authentic Straight-Rail Rock Band Cameras (`Authentic Straight-Rail Rock Band Cameras`):** Replaces YARG's curved downward-bending `The Band 1–4` presets (`CurveFactor = 0.5`) with flat, straight-rail cameras (`CurveFactor = 0`) calibrated to real RB1–RB4 gameplay angles (toggleable in `F1`).
- **Classic Blue Multiplier Circle Fix:** YARG normally tints the `1x / 2x / 3x / 4x` streak circle red whenever a custom timing engine is active. **`Keep Classic Blue Multiplier Circle`** (ON by default in `F1`) keeps the normal blue multiplier circle while keeping the authentic era timing engine active.
- **Authentic Guitar Hero Cyan Star Power Notes:** When Star Power is actively draining on any Guitar Hero game, **every note and sustain tail on the highway turns electric cyan blue** (works on Guitar/Bass and Drums!), snapping right back to normal colors when Star Power ends.
- **Drop-In Per-Game / Per-Instrument / Multi-Character Highway Textures:** Automatically creates `Highways/<Game>/` folders next to the plugin DLL (`GH1`, `GH2`, `GH80s`, `GH3`, `GHA`, `GHWT`, `GHM`, `GHSH`, `GH5`, `BH`, `GHVH`, `GHWoR`, `RB1`, `RB2`, `RB3`, `RB4`, `Beatles`, `Lego`, `GreenDay`):
  - **Rock Band per-instrument highways:** Drop `guitar.png`, `bass.png`, `drums.png`, or `keys.png` inside e.g. `Highways/RB1/` to give each instrument its own authentic track pattern!
  - **Guitar Hero character highways:** Drop multiple `.png`/`.jpg` character highways into e.g. `Highways/GH3/` (`axel_steel.png`, `johnny_napalm.png`, `slash.png`, etc.) and the mod picks one automatically per song (`RandomPerSong` or `FirstOnly` in `F1`)!
  - **Optional side rails:** Add `side.png` or `<name>_side.png` to customize track trim edges too.
- **Drop-In Per-Game 2D HUD Skins (`HUD/<Game>/`):** Automatically creates `HUD/<Game>/` folders next to the plugin DLL (`RB1`, `RB2`, `RB3`, `RB4`, `Beatles`, `Lego`, `GreenDay`, `GH1`–`GHWoR`). Drop in `star_empty.png`, `star_progress.png`, `star_filled.png`, `star_gold.png`, `score_bg.png`, `score_overlay.png`, `solo_normal.png`, `solo_perfect.png`, `solo_messy.png`, `fail_frame.png`, `fail_lens.png`, `inst_badge_ring.png`, or `icon_guitar/bass/drums/vocals/keys.png` to hot-swap Stars, Score Box, Solo Box, Rock Meter frames, and instrument medallions per game (toggleable in `F1`)!
- **Pro Drums Safe:** On Guitar Hero games, 4-Lane / Pro Drums keeps standard Rock Band pad/cymbal & Orange kick colors while turning Star Power cyan.
- **Smart Video Intro Banner Fix:** Pre-recorded Rock Band venue videos bake their own top-left song title card into the video, overlapping YARG's `SongInfoText` banner. This mod **automatically hides YARG's top-left intro text on Rock Band per-song videos** while keeping it visible on Guitar Hero videos (which have clean stage footage without baked-in text) and non-video songs.
- **Live `F1` Settings:**
  - `Switch Scope`: **CareerOnly** (default — keeps Quickplay pure vanilla YARG!) or **Always** (Career + Quickplay)
  - Independently toggle **Switch Visuals**, **Switch Timing Engine**, **Keep Classic Blue Multiplier Circle**, **Guitar Hero Cyan Notes During Star Power**, and **Enable Custom Highway Textures**
  - `Multiple Highway Selection Mode`: **RandomPerSong** / **FirstOnly**
  - `Auto-Hide Song Intro Banner on Videos`: **RockBandVideosOnly** (default) / **AllSongVideos** / **Never**

---

### 3. 33 Classic Career Mode Campaigns (`careers/`)
Includes authentic venue-by-venue progressions with real city/venue names, mandatory locked **Encores**, **Boss Battles**, **Quest Mode**, **Rock Power Challenges**, and dedicated **Solo Instrument Tours** for every game that had differing instrument progressions (see [careers/CAREERS.md](careers/CAREERS.md) for the complete table):
- **Rock Band 1 (4 Campaigns):** Band World Tour (Warmup → Impossible) **PLUS** authentic 9-city Solo Tours for **Guitar**, **Drums**, and **Vocals** (*Boston — Charles Pub* → *Moscow — Dynamite Palace* with mandatory city Encores culminating in *Green Grass and High Tides*, *Run to the Hills*, and *Won't Get Fooled Again*, plus *Rio de Janeiro* Bonus Songs!).
- **Guitar Hero Classic (5 Campaigns):** GH1 (exact 6 venues), GH II Xbox 360 (exact 8 venues + all 8 mandatory Encores culminating in *Free Bird*), GH Encore: Rocks the 80s (exact 6 venues + all 6 Encores), GH III: Legends of Rock (exact 8 venues + all 5 Encores + Tom Morello, Slash & Lou Boss Battles + *TTFAF* Credits Encore), and GH: Aerosmith (exact 6 historical venues + all 6 Encores + Joe Perry Guitar Battle).
- **Guitar Hero Band, Solo & Quest Era (15 Campaigns):** GH World Tour, GH: Metallica, GH: Smash Hits, and GH: Van Halen each include **Band Tour**, **Guitar Career**, and **Drum Career** with their exact original venue orders and Encores — plus unified authentic tours for **Guitar Hero 5** (14 venues), **Band Hero** (11 venues), and **Guitar Hero: Warriors of Rock** (all 11 **Quest Mode** chapters incl. Rush *2112*, Battle With The Beast & Demi-God of Rock!).
- **Guitar Hero On Tour Trilogy (3 Campaigns):** On Tour, Decades, and Modern Hits.
- **Rock Band 2–4 & Spin-Offs (6 Campaigns):** Rock Band 2, Rock Band 3, Rock Band 4, **LEGO Rock Band** (all 7 Story tiers + all 9 authentic LEGO **Rock Power Challenges**), **The Beatles: Rock Band** (chronological 8-chapter Story Mode + DLC), and **Green Day: Rock Band** (3-venue chronological Story Mode).

> **Song Pack Note:** These careers match songs by their exact chart SHA-1 `SongHash` from the standard official Clone Hero / Rhythmverse spreadsheet song packs. Only songs you have in your library will be playable. *(Contains JSON career definitions only — **no copyrighted songs, audio, or charts** are included!)*

---

## Manual Install (Linux / macOS / Advanced Users)

1. Install [BepInEx 5 (x64)](https://github.com/BepInEx/BepInEx/releases) and [BepInEx.ConfigurationManager](https://github.com/BepInEx/BepInEx.ConfigurationManager/releases) into your YARG installation directory.
2. Copy the `.dll` file(s) from `plugins/` into `<YARG Install>/BepInEx/plugins/`.
3. For the Career Pack (YARG Nightly), copy the `.json` files from `careers/` into:
   - **Windows:** `%LOCALAPPDATA%Low\YARC\YARG\nightly\custom\careers\`
   - **Linux:** `~/.config/unity3d/YARC/YARG/nightly/custom/careers/`
   - **macOS:** `~/Library/Application Support/YARC/YARG/nightly/custom/careers/`

---

## Building from Source

Requires the **.NET SDK** (`.NET 8+` or `.NET 10`) and a local YARG installation with BepInEx 5 installed:

```powershell
# Build Pro Cymbal Toggles (Stable or Nightly)
dotnet build src/Yarg.CymbalToggles/Yarg.CymbalToggles.csproj -c Release -p:YargDir="C:\Path\To\YARG\installation"

# Build Game Style Switcher (Nightly)
dotnet build src/Yarg.GameStyleSwitcher/Yarg.GameStyleSwitcher.csproj -c Release -p:YargDir="C:\Path\To\YARG\Nightly\installation"
```

---

## About This Project (AI Transparency)

**Made with AI, driven and tested by a human.**  
The C# plugin code, Harmony patches, PowerShell installer, and Career Mode JSON setlists in this repository were written with AI assistance. All feature ideas, design direction, authentic gameplay tuning, bug catching (like the custom-engine red multiplier circle and Rock Band vs. Guitar Hero video intro differences), and live in-game verification on real drum hardware, YARG Stable, and YARG Nightly were driven and tested by a human player.

Bug reports, suggestions, and pull requests are very welcome!

## License
Released under the [MIT License](LICENSE). Community project — not affiliated with YARC or YARG Official.
