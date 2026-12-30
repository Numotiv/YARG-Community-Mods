# YARG Community Mods & Classic Careers Pack

Clean, plug-and-play community mods and progression-based Career Mode setlists for **YARG (Yet Another Rhythm Game)**.

👉 **[Download the Latest Release (.zip) Here](https://github.com/Numotiv/YARG-Community-Mods/releases/latest)** — includes pre-built `.dll` plugins and a 1-click Windows installer (**no `.NET SDK` or coding tools required!**).

| Component | What It Does | YARG Version | Requires BepInEx? |
| :--- | :--- | :--- | :--- |
| **[1. Pro Cymbal Toggles](#1-yarg-pro-cymbal-toggles-yargcymbaltogglesdll)** | Rock Band-style selective Pro Drum cymbal toggles (play Pro Drums with 1 or 2 cymbals!) + anti-static burst & noise filter | **Stable & Nightly** | Yes (auto-installed) |
| **[2. Game Style Switcher](#2-yarg-game-style-switcher-yarggamestyleswitcherdll)** | Pure-native per-game switcher for Guitar Hero, Rock Band, and Stage Tour — swaps YARG's built-in themes, straight-rail cameras, highway translucency, timing engines, Rock Meter difficulty, Band Streak mode, Star Power / Overdrive / Stage Power colors & ready text, **Auto 4-Lane Pro ↔ 5-Lane Drums** (Quickplay + Career), and clean HUD toggles | **Nightly** | Yes (auto-installed) |
| **[3. 33 Classic Careers](#3-33-classic-career-mode-campaigns-careers)** | Authentic venue-by-venue campaigns with real city/venue names, mandatory Encores, Boss Battles & Quest Mode for Guitar Hero 1–Warriors of Rock + On Tour, Rock Band 1–4, LEGO (w/ Rock Power Challenges), Beatles & Green Day — including dedicated Solo Instrument Tours! | **Nightly** | No |

---

## 1-Click Install (Windows — Easiest Method)

1. Download whichever `.zip` you want from **[Releases](https://github.com/Numotiv/YARG-Community-Mods/releases/latest)**:
   - `YARG-Complete-Community-Pack-v2.1.0.zip` *(all 3 together — pick what you want in the installer)*
   - `YARG-Pro-Cymbal-Toggles-v1.0.0.zip` *(just the 1/2/3-cymbal Pro Drums & anti-static mod)*
   - `YARG-Game-Style-Switcher-v2.1.0.zip` *(just the pure-native era style, timing engine, Rock Meter, Band Streak, Auto 4-Lane/5-Lane Drums & clean HUD mod)*
   - `YARG-Classic-Careers-Pack-v1.2.0.zip` *(just the 33 authentic Career Mode setlists)*
2. **Close YARG** if it is currently running.
3. Extract the `.zip` anywhere (Desktop, Downloads, etc.) and double-click **`Install.bat`**.
4. Pick your YARG installation (auto-detected from YARC Launcher, or paste a custom path) and choose what to install!
   - Automatically downloads and installs **BepInEx 5.4.23.6** and **ConfigurationManager v19.1** if you don't already have them.
   - Installs pre-compiled `.dll`s directly — no Visual Studio or `.NET SDK` needed.
5. Launch YARG and press **`F7`** anywhere (Main Menu, Song Select, or Pause) to configure either mod live! *(Installing over top of an older `F1` install automatically switches the menu hotkey to `F7` without touching your other settings.)*

> **Uninstall anytime:** Double-click `Install.bat` and choose `[U] Uninstall` to cleanly remove the mods or career pack while keeping your YARG settings and scores untouched.

---

## Component Details

### 1. YARG Pro Cymbal Toggles (`Yarg.CymbalToggles.dll`)
Finally play **Pro Drums** on a 1-cymbal or 2-cymbal drum kit (such as Hi-Hat + Crash without a Ride cymbal), just like in Rock Band!

- **Selective Pro Drum Cymbals (`F7` → `YARG Pro Cymbal Toggles`):**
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
**Pure Native Edition (`v2.1.0`) — Zero external images, meshes, or custom HUD overlays!**  
Automatically hot-swaps YARG Nightly's **built-in** themes, cameras, highway translucency, note/rail/bar colors, timing engines, Rock Meter difficulty, and Band Streak rules to match whichever Guitar Hero, Rock Band, or Stage Tour game you're playing — and cleanly restores your default profile when you exit back to menus (never overwrites your saved profile on disk!).

| Detected Game Era | Native Theme | Camera | Native Fretboard & Power Color | Authentic Timing Engine |
| :--- | :--- | :--- | :--- | :--- |
| **GH1 / GH2 / GH80s / On Tour** | `Circular (Beta)` | Straight-rail `Hero 2` | Dark PS2 GH + **Cyan** Star Power | Strict `±70 ms` (no infinite FE) |
| **GH3 / GH: Aerosmith** | `Circular (Beta)` | Straight-rail `Hero 3` | Obsidian/Crimson GH3 + **Cyan** Star Power | Classic loose `±90 ms` + Infinite FE |
| **GHWT / GHM / GHSH / GH5 / Band Hero / GHVH / WoR** | `Circular (Beta)` | Straight-rail `Hero World` | Steel-Blue GH + **Cyan** Star Power | `±80 ms` Guitar / `±75 ms` Drums + Infinite FE |
| **Rock Band 1 / AC/DC** | `Rectangular` | Straight-rail `RB1` (`Curve=0`) | ~72% translucent dark smoked glass + **Gold** Overdrive | Tight `±50 ms` (no lanes) |
| **Rock Band 2 / Beatles / LEGO / Green Day** | `Rectangular` | Straight-rail `RB2 Era` (`Curve=0`) | ~72–76% translucent smoked glass + **Gold** Overdrive | `±55 ms` (no lanes) |
| **Rock Band 3 / Blitz** | `Rectangular` | Straight-rail `RB3` (`Curve=0`) | ~82% smoky navy glass + **Gold** Overdrive | `±55 ms` + **Lanes enabled** |
| **Rock Band 4 / Rivals / VR** | `Rectangular` | Straight-rail `RB4` (`Curve=0`) | ~89% sleek dark modern glass + **Gold** Overdrive | `±60 ms` + **Lanes enabled** |
| **Stage Tour** | `Rectangular` | Straight-rail `Stage Tour` (`Curve=0`) | 100% solid dark charcoal + **Fiery Orange** Stage Power | Authentic `±100 ms` + Infinite FE + **Lanes enabled** |

- **100% Native YARG Visuals (Zero External Art):** Keeps YARG's clean native Score Box, Stars, Rock Meter, Solo Box, and Strikeline across every game — no hacky overlays, no broken shaders, and zero extra asset folders required.
- **CareerOnly by Default:** Keeps Quickplay pure vanilla YARG visually while automatically styling Career Mode per game (switchable to `Always` in `F7` if you want it in Quickplay too).
- **Auto-Switch 4-Lane Pro ↔ 5-Lane Drums (Quickplay + Career!):** Automatically switches active drum players to **5-Lane Drums** (Purple Kick + Orange Cymbal) on Guitar Hero songs and native 5-lane charts, and **4-Lane Pro Drums** (or 4-Lane Pads) on Rock Band / 4-lane songs — works in **both Quickplay and Career Mode** independently of `Switch Scope`, uses your existing profile bindings, and cleanly restores your original drum mode on exit!
- **Authentic Per-Game Rock Meter Difficulty & Band Streak Mode:**
  - Automatically matches each game's real Rock/Crowd Meter feel (`Hard` for RB1 & GH1/2/3/WoR, `Normal` for RB2/RB3/GHWT/GH5/Stage Tour, `Casual` for LEGO RB / Band Hero / RB4).
  - Automatically sets Band Note Streak per game (`Off` for Rock Band & Stage Tour, `Strict` for GH1–GHVH, `Lenient` for GH5 / Band Hero / Warriors of Rock).
- **Active Power Note, Rail & Ready-Banner Tints:**
  - **Guitar Hero:** Turns all notes, sustain tails, 3D side rails, and Star Power bar **electric cyan blue** while Star Power is actively draining.
  - **Stage Tour:** Turns all notes, sustain tails, 3D side rails, and energy bar **fiery orange** during Stage Power, and rewrites YARG's native ready callout to **`STAGE POWER READY!`**.
  - **Rock Band / Beatles:** Tints 3D side rails & energy bar **warm gold** (with **electric blue** Bass Groove rails) and rewrites YARG's native ready callout to **`OVERDRIVE READY!`** or **`BEATLEMANIA READY!`**.
- **Classic Blue Multiplier Circle Fix:** YARG normally tints the `1x / 2x / 3x / 4x` streak circle red whenever a custom timing engine is active. **`Keep Classic Blue Multiplier Circle`** (ON by default) restores the classic blue multiplier circle (and progressive RB3/RB4/GH/Stage Tour ring colors) while keeping authentic era timing engines active!
- **Authentic Per-Game Highway Transparency & Straight-Rail Cameras:** Uses YARG's native shader alpha (~72–76% smoked glass on classic RB, ~82–89% on RB3/RB4/Stage Tour, ~79–96% on GH) and flat straight-rail camera angles (`CurveFactor = 0`), both toggleable in `F7`.
- **Smart Video Intro Banner & Nightly Watermark Toggles:**
  - **Auto-Hide Song Intro Banner on Videos (`RockBandVideosOnly` default):** Hides YARG's top-left `SongInfoText` banner on pre-recorded Rock Band venue videos (which already bake their own song title card into the footage), while keeping it visible on Guitar Hero videos and non-video songs.
  - **Hide Nightly Build Watermark:** Cleanly hides YARG Nightly's top-left `NIGHTLY` build tag (live-toggleable in `F7`).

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
