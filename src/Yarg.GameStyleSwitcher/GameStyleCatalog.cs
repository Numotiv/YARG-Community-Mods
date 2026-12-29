using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using YARG.Career;
using YARG.Core;
using YARG.Core.Engine;
using YARG.Core.Game;
using YARG.Core.Song;
using YARG.Settings.Customization;
using YARG.Themes;

namespace Yarg.GameStyleSwitcher;

public enum GameStyleId
{
    None,
    GH1_2_80s,
    GH3_Aerosmith,
    GH_Modern,
    RB1,
    RB2,
    BeatlesRB,
    LegoRB,
    GreenDayRB,
    RB3,
    RB4,
}

internal sealed class StyleBundle
{
    public GameStyleId Id { get; set; }
    public string DisplayName { get; set; }
    public string ThemeName { get; set; }
    public string CameraName { get; set; }
    public CameraPreset AuthenticCamera { get; set; }
    public bool UseGuitarHeroColors { get; set; }
    public HighwayPreset Highway { get; set; }
    public EnginePreset Engine { get; set; }
    public bool IsRockBandFamily { get; set; }
}

internal static class GameStyleCatalog
{
    private static readonly Guid CustomRb4HighwayId = new("4b400001-7262-4000-8000-000000000001");
    private static readonly Guid CustomRb4EngineId = new("4b400002-7262-4000-8000-000000000002");
    private static readonly Random Rng = new();

    private static readonly string[] HighwaySubfolders =
    {
        "GH1", "GH2", "GH80s", "GH3", "GHA", "GHWT", "GHM", "GHSH", "GH5", "BH", "GHVH", "GHWoR",
        "RB1", "RB2", "RB3", "RB4", "Beatles", "Lego", "GreenDay"
    };

    private static readonly Dictionary<Guid, GameStyleId> CareerGuidMap = new()
    {
        // Guitar Hero PS2 / DS classic era
        [new Guid("ed66d926-475b-5273-a6d6-52740bab38c7")] = GameStyleId.GH1_2_80s,     // Guitar Hero
        [new Guid("503e7302-46aa-5f9c-93f9-737c872b6311")] = GameStyleId.GH1_2_80s,     // Guitar Hero II
        [new Guid("b9ca3e88-6260-5750-a191-87f57699c19e")] = GameStyleId.GH1_2_80s,     // Guitar Hero Encore: Rocks the 80s
        [new Guid("93255bd5-a6e5-5613-b955-e3ec50eb8a60")] = GameStyleId.GH1_2_80s,     // Guitar Hero: On Tour
        [new Guid("b28b0485-de9b-5b6e-8941-134eb6876760")] = GameStyleId.GH1_2_80s,     // Guitar Hero On Tour: Decades
        [new Guid("9a73a359-174f-588c-85ba-c0eb4e015558")] = GameStyleId.GH1_2_80s,     // Guitar Hero On Tour: Modern Hits

        // Guitar Hero III / Aerosmith era
        [new Guid("94017f06-3823-5509-8ee4-732f63e98833")] = GameStyleId.GH3_Aerosmith, // Guitar Hero III: Legends of Rock
        [new Guid("ce8a7319-b71c-54bf-b929-e7c77b8dd622")] = GameStyleId.GH3_Aerosmith, // Guitar Hero: Aerosmith

        // Guitar Hero World Tour -> Warriors of Rock era
        [new Guid("83d715b1-503d-5960-a0bc-b4b33e1bcab2")] = GameStyleId.GH_Modern,     // Guitar Hero World Tour
        [new Guid("16200a79-2cff-5652-89f1-704efc51c0c3")] = GameStyleId.GH_Modern,     // Guitar Hero: Metallica
        [new Guid("6d3bd9f5-e294-5fdd-8dec-96a0891dcd4b")] = GameStyleId.GH_Modern,     // Guitar Hero: Smash Hits
        [new Guid("d7093c3c-7604-501d-941a-d6d453e2f9e2")] = GameStyleId.GH_Modern,     // Guitar Hero 5
        [new Guid("a127b7f5-9c2f-5d38-b6b5-8c19b449dc0a")] = GameStyleId.GH_Modern,     // Band Hero
        [new Guid("2779e791-8502-56db-9e6e-cafc843fd498")] = GameStyleId.GH_Modern,     // Guitar Hero: Van Halen

        // Rock Band eras
        [new Guid("1104b3ed-3a61-5595-8816-907aa7f7edc5")] = GameStyleId.RB1,           // Rock Band 1
        [new Guid("19243451-589b-5d2b-9feb-d8002f998b60")] = GameStyleId.RB2,           // Rock Band 2
        [new Guid("e48314cf-3f82-55d9-87cb-d31040e251c2")] = GameStyleId.BeatlesRB,     // The Beatles: Rock Band
        [new Guid("c275c1c6-ea05-5a3e-b463-8d79da358bc8")] = GameStyleId.LegoRB,        // LEGO Rock Band
        [new Guid("481a5850-351c-5dbd-9835-b0d7e873d0cc")] = GameStyleId.GreenDayRB,    // Green Day: Rock Band
        [new Guid("5ff8d486-638e-5a14-b4b1-3e7ec01e31db")] = GameStyleId.RB3,           // Rock Band 3
        [new Guid("b0851f58-d529-51b6-9863-0ea8ebe0209c")] = GameStyleId.RB4,           // Rock Band 4

        // Stage Tour keeps default profile
        [new Guid("d6bed649-2d32-5d69-87f8-824c1114d270")] = GameStyleId.None,
    };

    private static Dictionary<GameStyleId, StyleBundle> _bundles;
    private static ColorProfile _ghHybridColorProfile;

    public static void EnsureHighwayFoldersExist(string rootDir)
    {
        try
        {
            Directory.CreateDirectory(rootDir);
            foreach (string sub in HighwaySubfolders)
                Directory.CreateDirectory(Path.Combine(rootDir, sub));

            string readme = Path.Combine(rootDir, "README.txt");
            if (!File.Exists(readme))
            {
                File.WriteAllText(readme,
@"YARG Game Style Switcher — Custom Per-Game & Per-Instrument Highway Textures
============================================================================

Drop any scrolling highway .png or .jpg files into the matching game folder!

1. PER-INSTRUMENT HIGHWAYS (ideal for Rock Band 1/2/3/4):
   Name files by instrument inside any game folder (e.g. Highways/RB1/):
     - guitar.png   (5-fret / 6-fret / Pro Guitar)
     - bass.png     (Bass / Pro Bass)
     - drums.png    (4-lane / 5-lane / Pro Drums)
     - keys.png     (Keys / Pro Keys)
     - default.png  (fallback for any instrument)

2. MULTI-CHARACTER HIGHWAYS (ideal for Guitar Hero 1/2/3/WT/GHM/GH5):
   Drop as many character highway PNGs as you want into a game folder
   (e.g. Highways/GH3/axel_steel.png, johnny_napalm.png, slash.png).
   The mod automatically picks one at random each song (or FirstOnly via F1)!

3. OPTIONAL SIDE RAIL TEXTURES:
   Add side.png (or <highway_name>_side.png) to also customize the track edges.
");
            }
        }
        catch
        {
            // Non-fatal if plugin directory is read-only
        }
    }

    public static bool IsRockBandFamily(GameStyleId id) =>
        id is GameStyleId.RB1 or GameStyleId.RB2 or GameStyleId.BeatlesRB
            or GameStyleId.LegoRB or GameStyleId.GreenDayRB or GameStyleId.RB3 or GameStyleId.RB4;

    public static GameStyleId DetectStyle(SongEntry song, CareerContext career, bool careerOnly)
    {
        if (career != null && career.CareerId != Guid.Empty)
        {
            if (CareerGuidMap.TryGetValue(career.CareerId, out var mapped))
                return mapped;

            var preset = CustomContentManager.Careers?.GetPresetById(career.CareerId);
            if (preset != null && !string.IsNullOrEmpty(preset.Name))
            {
                var byName = MatchTextToStyle(preset.Name);
                if (byName != GameStyleId.None)
                    return byName;
            }
        }

        if (careerOnly)
            return GameStyleId.None;

        if (song == null)
            return GameStyleId.None;

        string src = song.Source.Original ?? string.Empty;
        var bySource = MatchSourceCode(src);
        if (bySource != GameStyleId.None)
            return bySource;

        string loc = song.ActualLocation ?? song.Location ?? string.Empty;
        if (!string.IsNullOrEmpty(loc))
        {
            var byPath = MatchTextToStyle(loc);
            if (byPath != GameStyleId.None)
                return byPath;
        }

        return GameStyleId.None;
    }

    public static string DetectSpecificGameFolderKey(SongEntry song, CareerContext career, GameStyleId fallbackStyle)
    {
        string text = string.Empty;
        if (career != null && career.CareerId != Guid.Empty)
        {
            var preset = CustomContentManager.Careers?.GetPresetById(career.CareerId);
            if (preset != null && !string.IsNullOrEmpty(preset.Name))
                text = preset.Name;
        }

        if (string.IsNullOrEmpty(text) && song != null)
        {
            string src = (song.Source.Original ?? string.Empty).Trim().ToLowerInvariant();
            string bySrc = src switch
            {
                "gh1" => "GH1",
                "gh2" or "gh2dlc" => "GH2",
                "gh80s" => "GH80s",
                "gh3" or "gh3dlc" => "GH3",
                "gha" => "GHA",
                "ghwt" or "ghwtdlc" => "GHWT",
                "ghm" or "ghmdlc" => "GHM",
                "ghsh" => "GHSH",
                "gh5" or "gh5dlc" => "GH5",
                "bh" => "BH",
                "ghvh" => "GHVH",
                "ghwor" or "ghwordlc" or "gh6" or "gh6dlc" => "GHWoR",
                "rb1" or "rb1dlc" or "acdc" or "rbacdc" => "RB1",
                "rb2" or "rb2dlc" => "RB2",
                "rb3" or "rb3dlc" or "rbb" or "rbblitz" => "RB3",
                "rb4" or "rb4dlc" or "rb4_rivals" or "rbrivals" or "rbvr" => "RB4",
                "tbrb" or "tbrbdlc" or "beatles" => "Beatles",
                "lrb" or "lrbdlc" => "Lego",
                "gdrb" or "gdrbdlc" => "GreenDay",
                _ => null,
            };
            if (bySrc != null)
                return bySrc;

            text = song.ActualLocation ?? song.Location ?? string.Empty;
        }

        string t = text.ToLowerInvariant();
        if (t.Contains("guitar hero iii") || t.Contains("legends of rock")) return "GH3";
        if (t.Contains("aerosmith")) return "GHA";
        if (t.Contains("world tour")) return "GHWT";
        if (t.Contains("metallica")) return "GHM";
        if (t.Contains("smash hits")) return "GHSH";
        if (t.Contains("guitar hero 5")) return "GH5";
        if (t.Contains("band hero")) return "BH";
        if (t.Contains("van halen")) return "GHVH";
        if (t.Contains("warriors of rock")) return "GHWoR";
        if (t.Contains("rocks the 80s")) return "GH80s";
        if (t.Contains("guitar hero ii")) return "GH2";
        if (t.Contains("guitar hero")) return "GH1";
        if (t.Contains("beatles")) return "Beatles";
        if (t.Contains("lego rock band")) return "Lego";
        if (t.Contains("green day")) return "GreenDay";
        if (t.Contains("rock band 4") || t.Contains("rivals")) return "RB4";
        if (t.Contains("rock band 3") || t.Contains("blitz")) return "RB3";
        if (t.Contains("rock band 2")) return "RB2";
        if (t.Contains("rock band 1") || t.Contains("acdc")) return "RB1";

        return fallbackStyle switch
        {
            GameStyleId.GH1_2_80s => "GH2",
            GameStyleId.GH3_Aerosmith => "GH3",
            GameStyleId.GH_Modern => "GHWT",
            GameStyleId.RB1 => "RB1",
            GameStyleId.RB2 => "RB2",
            GameStyleId.BeatlesRB => "Beatles",
            GameStyleId.LegoRB => "Lego",
            GameStyleId.GreenDayRB => "GreenDay",
            GameStyleId.RB3 => "RB3",
            GameStyleId.RB4 => "RB4",
            _ => null,
        };
    }

    public static HighwayPreset TryBuildTexturedHighway(
        HighwayPreset basePreset,
        string gameFolderKey,
        Instrument instrument,
        HighwayPickMode pickMode,
        bool authenticTransparency,
        out string chosenTextureLabel)
    {
        chosenTextureLabel = null;
        if (string.IsNullOrEmpty(gameFolderKey) || string.IsNullOrEmpty(Plugin.HighwaysRootDir))
            return basePreset;

        string dir = Path.Combine(Plugin.HighwaysRootDir, gameFolderKey);
        if (!Directory.Exists(dir))
            return basePreset;

        try
        {
            string instStem = instrument switch
            {
                Instrument.FiveFretBass or Instrument.SixFretBass or Instrument.ProBass_17Fret or Instrument.ProBass_22Fret => "bass",
                Instrument.FourLaneDrums or Instrument.FiveLaneDrums or Instrument.ProDrums or Instrument.EliteDrums => "drums",
                Instrument.Keys or Instrument.ProKeys => "keys",
                _ => "guitar",
            };

            string[] exts = { ".png", ".jpg", ".jpeg" };
            string chosenBg = null;

            // 1. Instrument-specific texture first (ideal for Rock Band's per-instrument track patterns!)
            foreach (string ext in exts)
            {
                string p = Path.Combine(dir, instStem + ext);
                if (File.Exists(p))
                {
                    chosenBg = p;
                    break;
                }
            }

            // 2. Otherwise pick from all available highway textures in this game folder (ideal for GH character highways!)
            if (chosenBg == null)
            {
                var candidates = Directory.GetFiles(dir)
                    .Where(f =>
                    {
                        string ext = Path.GetExtension(f).ToLowerInvariant();
                        if (ext != ".png" && ext != ".jpg" && ext != ".jpeg")
                            return false;
                        string stem = Path.GetFileNameWithoutExtension(f).ToLowerInvariant();
                        return stem != "side" && !stem.EndsWith("_side")
                            && stem != "guitar" && stem != "bass" && stem != "drums" && stem != "keys";
                    })
                    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (candidates.Count > 0)
                {
                    chosenBg = pickMode == HighwayPickMode.RandomPerSong
                        ? candidates[Rng.Next(candidates.Count)]
                        : candidates[0];
                }
                else
                {
                    // Fallback to default.png if present
                    foreach (string ext in exts)
                    {
                        string p = Path.Combine(dir, "default" + ext);
                        if (File.Exists(p))
                        {
                            chosenBg = p;
                            break;
                        }
                    }
                }
            }

            if (chosenBg == null)
                return basePreset;

            // Check optional side rail texture (<name>_side.png or side.png)
            string chosenSide = null;
            string bgStem = Path.GetFileNameWithoutExtension(chosenBg);
            foreach (string sideName in new[] { bgStem + "_side", "side" })
            {
                foreach (string ext in exts)
                {
                    string p = Path.Combine(dir, sideName + ext);
                    if (File.Exists(p))
                    {
                        chosenSide = p;
                        break;
                    }
                }
                if (chosenSide != null)
                    break;
            }

            var clone = (HighwayPreset)basePreset.CopyWithNewName($"{basePreset.Name} ({bgStem})");
            // Keep DefaultPreset = true so TrackMaterial.Preset.FromHighwayPreset uses our exact FileInfo path
            // without trying to rebase it into YARG's custom/highwayPresets extra-content directory!
            clone.DefaultPreset = true;
            clone.BackgroundImage = new FileInfo(chosenBg);
            clone.SideImage = chosenSide != null ? new FileInfo(chosenSide) : null;

            // In YARG's Track.shadergraph:
            //   SurfaceDescription.Alpha = smoothstep(0, 1, _Layer_1_Color.a) -> controls real highway translucency over stage/video!
            //   Layer 1 = dark smoked-glass backing color + overall highway translucency alpha
            //   Layer 2 = BackgroundImage (_Layer_2_Texture) -> FFFFFFFF (or subtle tint) so texture & lane dividers render crisply
            //   Layer 3 = unused overlay -> 0% alpha
            //   Layer 4 = SideImage (_Layer_4_Texture) -> normal-play side pattern tint; overridden at full brightness by _Starpower_Color during OD/SP!
            bool isBass = instStem == "bass";
            bool isRb = gameFolderKey is "RB1" or "RB2" or "RB3" or "RB4" or "Beatles" or "Lego" or "GreenDay";

            string alphaHex = GetAuthenticAlphaHex(gameFolderKey, authenticTransparency);
            string base1Rgb = gameFolderKey switch
            {
                "Beatles" => "0E1812",
                "Lego" => "101836",
                "RB3" => "080C18",
                "RB4" => "090B11",
                "GreenDay" => "060A08",
                _ => "06070B",
            };
            string groove1Rgb = (isBass || isRb) ? "001E5C" : base1Rgb;

            // Normal-play Layer 2 tint: keep bright crisp lane lines, subtle cool sheen on RB3/LEGO, warm sage on Beatles
            string base2Rgba = gameFolderKey switch
            {
                "RB3" => "DCE6FFFF",
                "Lego" => "E6F0FFFF",
                "Beatles" => "ECF5E8FF",
                _ => "FFFFFFFF",
            };

            // Authentic normal-play Layer 4 (side pattern) visibility:
            //   RB1 / RB2 / LEGO / Green Day: clean smoked glass during normal play (ornate gold filigree erupts ONLY in Overdrive!)
            //   RB3: subtle royal-blue ornate filigree during normal play -> blazing gold in Overdrive
            //   Beatles: soft sage botanical leaves during normal play -> warm golden-cream in Overdrive
            //   RB4: clean dark charcoal with faint sheen -> crisp gold in Overdrive
            //   Guitar Hero: clean character/dark highway -> electric cyan lightning edges during Star Power
            string normalPat = chosenSide == null
                ? "FFFFFF00"
                : gameFolderKey switch
                {
                    "RB3" => "244CB858",
                    "Beatles" => "9AC4A058",
                    "RB4" => "38466028",
                    "RB1" or "RB2" or "Lego" or "GreenDay" => "20202008",
                    _ => "30587008",
                };

            string groovePat = chosenSide == null
                ? "FFFFFF00"
                : gameFolderKey switch
                {
                    "RB3" => isBass ? "60B4FFAA" : "3A6AE078",
                    "Beatles" => "B8D8AE70",
                    "RB4" => isBass ? "60B0FFA8" : "4878C048",
                    "RB1" or "RB2" or "Lego" or "GreenDay" => isBass ? "58A8FF90" : "28487818",
                    _ => "38688814",
                };

            clone.BackgroundBaseColor1 = Hex(base1Rgb + alphaHex);
            clone.BackgroundBaseColor2 = Hex(base2Rgba);
            clone.BackgroundBaseColor3 = Hex("FFFFFF00");
            clone.BackgroundPatternColor = Hex(normalPat);
            clone.BackgroundGrooveBaseColor1 = Hex(groove1Rgb + alphaHex);
            clone.BackgroundGrooveBaseColor2 = isBass
                ? Hex("6BB4FFFF")
                : (isRb ? Hex("C4DCFFFF") : Hex(base2Rgba));
            clone.BackgroundGrooveBaseColor3 = Hex("FFFFFF00");
            clone.BackgroundGroovePatternColor = Hex(groovePat);
            clone.BaseWaviness = 0f;
            clone.SideWaviness = 0f;

            chosenTextureLabel = $"{gameFolderKey}/{Path.GetFileName(chosenBg)}";
            return clone;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Could not load custom highway texture for {gameFolderKey}: {ex.Message}");
            return basePreset;
        }
    }

    public static bool IsRockBandSong(SongEntry song, CareerContext career)
    {
        var style = DetectStyle(song, career, careerOnly: false);
        return IsRockBandFamily(style);
    }

    private static GameStyleId MatchSourceCode(string rawSource)
    {
        if (string.IsNullOrWhiteSpace(rawSource))
            return GameStyleId.None;

        string s = rawSource.Trim().ToLowerInvariant();
        return s switch
        {
            "gh1" or "gh2" or "gh2dlc" or "gh80s" or "ghot" or "ghotd" or "ghotmh" => GameStyleId.GH1_2_80s,
            "gh3" or "gh3dlc" or "gha" => GameStyleId.GH3_Aerosmith,
            "ghwt" or "ghwtdlc" or "ghm" or "ghmdlc" or "ghsh" or "gh5" or "gh5dlc"
                or "bh" or "ghvh" or "ghwor" or "ghwordlc" or "gh6" or "gh6dlc" => GameStyleId.GH_Modern,
            "rb1" or "rb1dlc" or "acdc" or "rbacdc" => GameStyleId.RB1,
            "rb2" or "rb2dlc" => GameStyleId.RB2,
            "tbrb" or "tbrbdlc" or "beatles" => GameStyleId.BeatlesRB,
            "lrb" or "lrbdlc" => GameStyleId.LegoRB,
            "gdrb" or "gdrbdlc" => GameStyleId.GreenDayRB,
            "rb3" or "rb3dlc" or "rbb" or "rbblitz" => GameStyleId.RB3,
            "rb4" or "rb4dlc" or "rb4_rivals" or "rbrivals" or "rbvr" => GameStyleId.RB4,
            "stagetour" => GameStyleId.None,
            _ => GameStyleId.None,
        };
    }

    private static GameStyleId MatchTextToStyle(string text)
    {
        string t = text.ToLowerInvariant();

        if (t.Contains("stage tour"))
            return GameStyleId.None;

        if (t.Contains("guitar hero iii") || t.Contains("legends of rock") || t.Contains("aerosmith"))
            return GameStyleId.GH3_Aerosmith;
        if (t.Contains("world tour") || t.Contains("metallica") || t.Contains("smash hits")
            || t.Contains("guitar hero 5") || t.Contains("band hero") || t.Contains("van halen")
            || t.Contains("warriors of rock"))
            return GameStyleId.GH_Modern;
        if (t.Contains("guitar hero ii") || t.Contains("rocks the 80s") || t.Contains("on tour")
            || t.Contains("\\guitar hero\\") || t.Contains("/guitar hero/") || t == "guitar hero")
            return GameStyleId.GH1_2_80s;

        if (t.Contains("beatles"))
            return GameStyleId.BeatlesRB;
        if (t.Contains("lego rock band"))
            return GameStyleId.LegoRB;
        if (t.Contains("green day"))
            return GameStyleId.GreenDayRB;
        if (t.Contains("rock band 4") || t.Contains("rock band rivals") || t.Contains("rock band vr"))
            return GameStyleId.RB4;
        if (t.Contains("rock band 3") || t.Contains("rock band blitz"))
            return GameStyleId.RB3;
        if (t.Contains("rock band 2"))
            return GameStyleId.RB2;
        if (t.Contains("rock band 1") || t.Contains("acdc") || t.Contains("ac/dc"))
            return GameStyleId.RB1;

        return GameStyleId.None;
    }

    public static StyleBundle GetBundle(GameStyleId id)
    {
        EnsureInitialized();
        return _bundles.TryGetValue(id, out var b) ? b : null;
    }

    public static ThemePreset ResolveTheme(string themeName)
    {
        var found = ThemePreset.Defaults.FirstOrDefault(t => string.Equals(t.Name, themeName, StringComparison.OrdinalIgnoreCase));
        if (found != null)
            return found;

        var custom = CustomContentManager.ThemePresets?.CustomPresets;
        if (custom != null)
        {
            found = custom.FirstOrDefault(t => string.Equals(t.Name, themeName, StringComparison.OrdinalIgnoreCase));
            if (found != null)
                return found;
        }
        return ThemePreset.Default;
    }

    public static CameraPreset ResolveCamera(StyleBundle bundle, bool useAuthenticStraightCameras)
    {
        if (useAuthenticStraightCameras && bundle?.AuthenticCamera != null)
            return bundle.AuthenticCamera;

        return ResolveCamera(bundle?.CameraName);
    }

    public static CameraPreset ResolveCamera(string cameraName)
    {
        var found = CameraPreset.Defaults.FirstOrDefault(c => string.Equals(c.Name, cameraName, StringComparison.OrdinalIgnoreCase));
        if (found != null)
            return found;

        var custom = CustomContentManager.CameraSettings?.CustomPresets;
        if (custom != null)
        {
            found = custom.FirstOrDefault(c => string.Equals(c.Name, cameraName, StringComparison.OrdinalIgnoreCase));
            if (found != null)
                return found;
        }
        return CameraPreset.Default;
    }

    public static ColorProfile ResolveColorProfile(bool guitarHeroColors)
    {
        if (!guitarHeroColors)
            return ColorProfile.Default;

        if (_ghHybridColorProfile == null)
        {
            // Keep RB-style 4-lane/Pro Drums pad & cymbal colors intact (familiar Orange kick),
            // while applying Guitar Hero's iconic fret + Cyan Star Power palette!
            var cp = (ColorProfile)ColorProfile.Default.CopyWithNewName("GH Hybrid (Auto)");
            cp.FiveFretGuitar = ColorProfile.CircularDefault.FiveFretGuitar.Copy();
            var cDrums = ColorProfile.CircularDefault.FourLaneDrums;
            cp.FourLaneDrums.KickStarpower = cDrums.KickStarpower;
            cp.FourLaneDrums.RedDrumStarpower = cDrums.RedDrumStarpower;
            cp.FourLaneDrums.YellowDrumStarpower = cDrums.YellowDrumStarpower;
            cp.FourLaneDrums.BlueDrumStarpower = cDrums.BlueDrumStarpower;
            cp.FourLaneDrums.GreenDrumStarpower = cDrums.GreenDrumStarpower;
            cp.FourLaneDrums.RedCymbalStarpower = cDrums.RedCymbalStarpower;
            cp.FourLaneDrums.YellowCymbalStarpower = cDrums.YellowCymbalStarpower;
            cp.FourLaneDrums.BlueCymbalStarpower = cDrums.BlueCymbalStarpower;
            cp.FourLaneDrums.GreenCymbalStarpower = cDrums.GreenCymbalStarpower;
            cp.FourLaneDrums.DoubleKickStarpower = cDrums.DoubleKickStarpower;
            _ghHybridColorProfile = cp;
        }
        return _ghHybridColorProfile;
    }

    public static HighwayPreset ResolveRb4HighwayFallback(HighwayPreset fallback)
    {
        var custom = CustomContentManager.HighwayPresets?.GetPresetById(CustomRb4HighwayId);
        return custom ?? fallback;
    }

    public static EnginePreset ResolveRb4EngineFallback(EnginePreset fallback)
    {
        var custom = CustomContentManager.EnginePresets?.GetPresetById(CustomRb4EngineId);
        return custom ?? fallback;
    }

    public static HighwayPreset ApplyHighwayTransparency(HighwayPreset basePreset, string gameFolderKey, bool authenticTransparency)
    {
        if (!authenticTransparency || basePreset == null || string.IsNullOrEmpty(gameFolderKey))
            return basePreset;

        string alphaHex = GetAuthenticAlphaHex(gameFolderKey, true);
        int a = Convert.ToInt32(alphaHex, 16);
        var clone = (HighwayPreset)basePreset.CopyWithNewName(basePreset.Name);
        clone.DefaultPreset = basePreset.DefaultPreset;
        clone.BackgroundBaseColor1 = Color.FromArgb(a, basePreset.BackgroundBaseColor1.R, basePreset.BackgroundBaseColor1.G, basePreset.BackgroundBaseColor1.B);
        clone.BackgroundGrooveBaseColor1 = Color.FromArgb(a, basePreset.BackgroundGrooveBaseColor1.R, basePreset.BackgroundGrooveBaseColor1.G, basePreset.BackgroundGrooveBaseColor1.B);
        return clone;
    }

    private static string GetAuthenticAlphaHex(string gameFolderKey, bool authenticTransparency)
    {
        if (!authenticTransparency)
            return "FF";

        // Track.shadergraph computes SurfaceDescription.Alpha = smoothstep(0, 1, _Layer_1_Color.a).
        // Calibrated directly against real gameplay screenshots & Harmonix's original alpha=192 textures:
        return gameFolderKey switch
        {
            "RB1" or "RB2" => "A6",                                // ~72% opaque smoked glass
            "Beatles" => "AA",                                     // ~74% opaque warm sage glass
            "GreenDay" => "AE",                                    // ~76% opaque glossy near-black glass
            "RB3" => "BA",                                         // ~82% opaque deep smoky navy glass
            "Lego" => "C4",                                        // ~86% opaque glossy midnight-indigo LEGO baseplate
            "RB4" => "CA",                                         // ~89% opaque sleek dark modern glass
            "GH1" or "GH2" or "GH80s" or "GH3" or "GHA" => "FF",   // 100% solid opaque classic GH fretboard
            "GHWT" or "GHM" or "GHSH" or "GHVH" => "E4",           // ~97% opaque dark band-era fretboard
            "GH5" or "BH" or "GHWoR" => "D4",                      // ~93% opaque sleek modern GH fretboard
            _ => "FF",
        };
    }

    public static RockMeterPreset ResolveRockMeterPreset(string gameFolderKey, GameStyleId fallbackStyle)
    {
        EnsureInitialized();
        string key = !string.IsNullOrEmpty(gameFolderKey)
            ? gameFolderKey
            : fallbackStyle switch
            {
                GameStyleId.GH1_2_80s => "GH2",
                GameStyleId.GH3_Aerosmith => "GH3",
                GameStyleId.GH_Modern => "GHWT",
                GameStyleId.RB1 => "RB1",
                GameStyleId.RB2 => "RB2",
                GameStyleId.BeatlesRB => "Beatles",
                GameStyleId.LegoRB => "Lego",
                GameStyleId.GreenDayRB => "GreenDay",
                GameStyleId.RB3 => "RB3",
                GameStyleId.RB4 => "RB4",
                _ => null,
            };

        return key switch
        {
            "RB1" => MakeRockMeter("Authentic RB1 (Strict)", 0.55f, 1.35f, 0.45f, 0.70f, 3.8f, 1.25f, 0.80f),
            "RB2" or "Beatles" or "GreenDay" => MakeRockMeter("Authentic RB2 Era (Normal)", 0.66f, 1.00f, 0.333f, 1.00f, 4.5f, 1.00f, 1.00f),
            "Lego" => MakeRockMeter("Authentic LEGO RB (Casual)", 0.85f, 0.55f, 0.15f, 1.85f, 5.0f, 0.45f, 1.85f),
            "RB3" => MakeRockMeter("Authentic RB3 (Normal+)", 0.72f, 0.90f, 0.30f, 1.15f, 5.0f, 0.90f, 1.15f),
            "RB4" => MakeRockMeter("Authentic RB4 (Accessible)", 0.80f, 0.80f, 0.25f, 1.30f, 5.0f, 0.80f, 1.30f),
            "GH1" or "GH2" or "GH80s" => MakeRockMeter("Authentic Classic GH (Hard)", 0.50f, 1.45f, 0.50f, 0.60f, 3.5f, 1.35f, 0.65f),
            "GH3" or "GHA" => MakeRockMeter("Authentic GH3 (Tough)", 0.50f, 1.30f, 0.45f, 0.75f, 4.8f, 1.25f, 0.75f),
            "GHWT" or "GHM" or "GHSH" or "GHVH" => MakeRockMeter("Authentic GH Band (Normal)", 0.55f, 1.10f, 0.35f, 0.95f, 4.5f, 1.05f, 0.95f),
            "GH5" or "GHWoR" => MakeRockMeter("Authentic Modern GH (Normal+)", 0.62f, 0.95f, 0.30f, 1.10f, 5.0f, 0.90f, 1.10f),
            "BH" => MakeRockMeter("Authentic Band Hero (Easy)", 0.82f, 0.65f, 0.18f, 1.65f, 5.0f, 0.55f, 1.65f),
            _ => RockMeterPreset.Normal,
        };
    }

    public static BandComboType ResolveBandComboType(string gameFolderKey, GameStyleId fallbackStyle)
    {
        if (IsRockBandFamily(fallbackStyle))
            return BandComboType.Off;

        return gameFolderKey switch
        {
            "RB1" or "RB2" or "RB3" or "RB4" or "Beatles" or "Lego" or "GreenDay" => BandComboType.Off,
            "GH5" or "BH" or "GHWoR" => BandComboType.Lenient,
            "GH1" or "GH2" or "GH80s" or "GH3" or "GHA" or "GHWT" or "GHM" or "GHSH" or "GHVH" => BandComboType.Strict,
            _ => fallbackStyle == GameStyleId.None ? BandComboType.Off : BandComboType.Strict,
        };
    }

    private static RockMeterPreset MakeRockMeter(
        string name,
        float startingHappiness,
        float missDamage,
        float overhitDamage,
        float hitRecovery,
        float starPowerEffect,
        float vocalsMissDamage,
        float vocalsHitRecovery)
    {
        return new RockMeterPreset(name, true)
        {
            StartingHappiness = startingHappiness,
            MissDamageMultiplier = missDamage,
            OverhitDamageMultiplier = overhitDamage,
            HitRecoveryMultiplier = hitRecovery,
            StarPowerEffectMultiplier = starPowerEffect,
            VocalsMissDamageMultiplier = vocalsMissDamage,
            VocalsHitRecoveryMultiplier = vocalsHitRecovery,
        };
    }

    private static CameraPreset MakeCamera(string name, float fov, float posY, float posZ, float rot, float fade, float curve)
    {
        return new CameraPreset(name, true)
        {
            FieldOfView = fov,
            PositionY = posY,
            PositionZ = posZ,
            Rotation = rot,
            FadeLength = fade,
            CurveFactor = curve,
        };
    }

    private static Color Hex(string rgba)
    {
        int r = Convert.ToInt32(rgba.Substring(0, 2), 16);
        int g = Convert.ToInt32(rgba.Substring(2, 2), 16);
        int b = Convert.ToInt32(rgba.Substring(4, 2), 16);
        int a = rgba.Length >= 8 ? Convert.ToInt32(rgba.Substring(6, 2), 16) : 255;
        return Color.FromArgb(a, r, g, b);
    }

    private static HighwayPreset MakeHighway(
        string name,
        string starPower,
        string base1, string base2, string base3, string pattern,
        string groove1, string groove2, string groove3, string groovePattern)
    {
        var hp = (HighwayPreset)HighwayPreset.Default.CopyWithNewName(name);
        hp.StarPowerColor = Hex(starPower);
        hp.BackgroundBaseColor1 = Hex(base1);
        hp.BackgroundBaseColor2 = Hex(base2);
        hp.BackgroundBaseColor3 = Hex(base3);
        hp.BackgroundPatternColor = Hex(pattern);
        hp.BackgroundGrooveBaseColor1 = Hex(groove1);
        hp.BackgroundGrooveBaseColor2 = Hex(groove2);
        hp.BackgroundGrooveBaseColor3 = Hex(groove3);
        hp.BackgroundGroovePatternColor = Hex(groovePattern);
        hp.NoteHeight = 1.0f;
        // Keep BaseWaviness & SideWaviness at 0 so the highway stays crisp & readable at 4x (no swirling!)
        hp.BaseWaviness = 0.0f;
        hp.SideWaviness = 0.0f;
        return hp;
    }

    private static EnginePreset MakeEngine(
        string name,
        bool infiniteFrontEnd,
        bool antiGhosting,
        bool enableLanes,
        double hopoLeniency,
        double strumLeniency,
        double guitarWindowSeconds,
        double drumWindowSeconds)
    {
        var ep = (EnginePreset)EnginePreset.Default.CopyWithNewName(name);

        ep.FiveFretGuitar.InfiniteFrontEnd = infiniteFrontEnd;
        ep.FiveFretGuitar.AntiGhosting = antiGhosting;
        ep.FiveFretGuitar.EnableLanes = enableLanes;
        ep.FiveFretGuitar.HopoLeniency = hopoLeniency;
        ep.FiveFretGuitar.StrumLeniency = strumLeniency;
        ep.FiveFretGuitar.StrumLeniencySmall = strumLeniency * 0.5;
        ep.FiveFretGuitar.HitWindow.IsDynamic = false;
        ep.FiveFretGuitar.HitWindow.MaxWindow = guitarWindowSeconds;
        ep.FiveFretGuitar.HitWindow.MinWindow = guitarWindowSeconds;

        ep.SixFretGuitar.InfiniteFrontEnd = infiniteFrontEnd;
        ep.SixFretGuitar.AntiGhosting = antiGhosting;
        ep.SixFretGuitar.EnableLanes = enableLanes;
        ep.SixFretGuitar.HopoLeniency = hopoLeniency;
        ep.SixFretGuitar.StrumLeniency = strumLeniency;
        ep.SixFretGuitar.HitWindow.IsDynamic = false;
        ep.SixFretGuitar.HitWindow.MaxWindow = guitarWindowSeconds;
        ep.SixFretGuitar.HitWindow.MinWindow = guitarWindowSeconds;

        ep.Drums.EnableLanes = enableLanes;
        ep.Drums.HitWindow.IsDynamic = false;
        ep.Drums.HitWindow.MaxWindow = drumWindowSeconds;
        ep.Drums.HitWindow.MinWindow = drumWindowSeconds;

        return ep;
    }

    private static void EnsureInitialized()
    {
        if (_bundles != null)
            return;

        // Authentic era engines
        var engGh2 = MakeEngine("GH1/GH2 Classic (±70ms, Strict)", false, true, false, 0.08, 0.05, 0.14, 0.14);
        var engGh3 = MakeEngine("GH3 Neversoft (±90ms, Inf FE)", true, false, false, 0.10, 0.07, 0.18, 0.16);
        var engGhMod = MakeEngine("GH Modern (±80ms, Inf FE)", true, false, false, 0.09, 0.06, 0.16, 0.15);
        var engRb1 = MakeEngine("Rock Band 1 (±50ms, Strict)", false, true, false, 0.06, 0.05, 0.10, 0.10);
        var engRb2 = MakeEngine("Rock Band 2 (±55ms)", false, true, false, 0.08, 0.05, 0.11, 0.11);
        var engRb3 = MakeEngine("Rock Band 3 (±55ms, Lanes)", false, true, true, 0.08, 0.05, 0.11, 0.11);
        var engRb4Fallback = MakeEngine("Rock Band 4 (±60ms, Lanes)", false, true, true, 0.08, 0.05, 0.12, 0.12);

        // Clean, readable, zero-swirl era fretboards (subtle Groove highlights instead of jarring swirls)
        var hwGh2 = MakeHighway(
            "Classic GH (PS2)", "00D8FFFF",
            "131218FF", "26233036", "FFFFFF00", "383345FF",
            "181620FF", "322C403C", "FFFFFF00", "4C4461FF");

        var hwGh3 = MakeHighway(
            "GH3 Legends of Rock", "14E8FFFF",
            "120F18FF", "271E3638", "FFFFFF00", "3E2F57FF",
            "171321FF", "35284A40", "FFFFFF00", "574378FF");

        var hwGhMod = MakeHighway(
            "GH Modern (WT–WoR)", "24C2FFFF",
            "10151FFF", "22304538", "FFFFFF00", "354B6BFF",
            "121E30FF", "27446940", "FFFFFF00", "3D69A3FF");

        var hwRb1 = MakeHighway(
            "Rock Band 1", "FFD54AFF",
            "0E1015FF", "252A3638", "FFFFFF00", "384052FF",
            "172233FF", "2E486B46", "FFFFFF00", "4B72A6FF");

        var hwRb2 = MakeHighway(
            "Rock Band 2", "FFCC33FF",
            "0D1017FF", "2830423A", "FFFFFF00", "3D4963FF",
            "0C2042FF", "1D4EA648", "FFFFFF00", "3672E0FF");

        var hwBeatles = MakeHighway(
            "The Beatles: Rock Band", "FFE9A8FF",
            "1B140EFF", "3D2E1E44", "FFFFFF00", "5E472EFF",
            "261B0EFF", "543B1644", "FFFFFF00", "855E22FF");

        var hwLego = MakeHighway(
            "LEGO Rock Band", "FFD83DFF",
            "11182EFF", "26386B44", "FFFFFF00", "3C56A3FF",
            "18346BFF", "2B61C74A", "FFFFFF00", "4585FFFF");

        var hwGreenDay = MakeHighway(
            "Green Day: Rock Band", "B8FF8AFF",
            "0C160FFF", "1E382644", "FFFFFF00", "2E593BFF",
            "0E2B16FF", "1D5C3046", "FFFFFF00", "2D994DFF");

        var hwRb3 = MakeHighway(
            "Rock Band 3", "FFCC33FF",
            "0C0F18FF", "262F453C", "FFFFFF00", "3B486BFF",
            "0A214AFF", "1D52BA4A", "FFFFFF00", "387CFFFF");

        var hwRb4Fallback = MakeHighway(
            "Rock Band 4", "FFCC33FF",
            "0C0E14FF", "2A324438", "FFFFFF00", "3A4458FF",
            "001B44FF", "1A5CD648", "FFFFFF00", "3B82F6FF");

        // Straight-rail Rock Band cameras calibrated against authentic gameplay screenshots (CurveFactor = 0)
        var camRb1 = MakeCamera("Authentic RB1", 53.0f, 2.36f, 1.32f, 22.0f, 1.35f, 0f);
        var camRb2Era = MakeCamera("Authentic RB2 Era", 51.5f, 2.48f, 1.15f, 22.5f, 1.30f, 0f);
        var camRb3 = MakeCamera("Authentic RB3", 57.0f, 2.26f, 1.52f, 22.0f, 1.25f, 0f);
        var camRb4 = MakeCamera("Authentic RB4", 61.5f, 2.52f, 1.22f, 19.5f, 1.25f, 0f);

        _bundles = new Dictionary<GameStyleId, StyleBundle>
        {
            [GameStyleId.GH1_2_80s] = new StyleBundle
            {
                Id = GameStyleId.GH1_2_80s,
                DisplayName = "Guitar Hero Classic (GH1/GH2/80s)",
                ThemeName = "Circular (Beta)",
                CameraName = "Hero 2",
                UseGuitarHeroColors = true,
                Highway = hwGh2,
                Engine = engGh2,
                IsRockBandFamily = false,
            },
            [GameStyleId.GH3_Aerosmith] = new StyleBundle
            {
                Id = GameStyleId.GH3_Aerosmith,
                DisplayName = "Guitar Hero III / Aerosmith",
                ThemeName = "Circular (Beta)",
                CameraName = "Hero 3",
                UseGuitarHeroColors = true,
                Highway = hwGh3,
                Engine = engGh3,
                IsRockBandFamily = false,
            },
            [GameStyleId.GH_Modern] = new StyleBundle
            {
                Id = GameStyleId.GH_Modern,
                DisplayName = "Guitar Hero Modern (WT–WoR)",
                ThemeName = "Circular (Beta)",
                CameraName = "Hero Traveling the World",
                UseGuitarHeroColors = true,
                Highway = hwGhMod,
                Engine = engGhMod,
                IsRockBandFamily = false,
            },
            [GameStyleId.RB1] = new StyleBundle
            {
                Id = GameStyleId.RB1,
                DisplayName = "Rock Band 1",
                ThemeName = "Rectangular",
                CameraName = "The Band 1",
                AuthenticCamera = camRb1,
                UseGuitarHeroColors = false,
                Highway = hwRb1,
                Engine = engRb1,
                IsRockBandFamily = true,
            },
            [GameStyleId.RB2] = new StyleBundle
            {
                Id = GameStyleId.RB2,
                DisplayName = "Rock Band 2",
                ThemeName = "Rectangular",
                CameraName = "The Band 2",
                AuthenticCamera = camRb2Era,
                UseGuitarHeroColors = false,
                Highway = hwRb2,
                Engine = engRb2,
                IsRockBandFamily = true,
            },
            [GameStyleId.BeatlesRB] = new StyleBundle
            {
                Id = GameStyleId.BeatlesRB,
                DisplayName = "The Beatles: Rock Band",
                ThemeName = "Rectangular",
                CameraName = "The Band 2",
                AuthenticCamera = camRb2Era,
                UseGuitarHeroColors = false,
                Highway = hwBeatles,
                Engine = engRb2,
                IsRockBandFamily = true,
            },
            [GameStyleId.LegoRB] = new StyleBundle
            {
                Id = GameStyleId.LegoRB,
                DisplayName = "LEGO Rock Band",
                ThemeName = "Rectangular",
                CameraName = "The Band 2",
                AuthenticCamera = camRb2Era,
                UseGuitarHeroColors = false,
                Highway = hwLego,
                Engine = engRb2,
                IsRockBandFamily = true,
            },
            [GameStyleId.GreenDayRB] = new StyleBundle
            {
                Id = GameStyleId.GreenDayRB,
                DisplayName = "Green Day: Rock Band",
                ThemeName = "Rectangular",
                CameraName = "The Band 2",
                AuthenticCamera = camRb2Era,
                UseGuitarHeroColors = false,
                Highway = hwGreenDay,
                Engine = engRb2,
                IsRockBandFamily = true,
            },
            [GameStyleId.RB3] = new StyleBundle
            {
                Id = GameStyleId.RB3,
                DisplayName = "Rock Band 3",
                ThemeName = "Rectangular",
                CameraName = "The Band 3",
                AuthenticCamera = camRb3,
                UseGuitarHeroColors = false,
                Highway = hwRb3,
                Engine = engRb3,
                IsRockBandFamily = true,
            },
            [GameStyleId.RB4] = new StyleBundle
            {
                Id = GameStyleId.RB4,
                DisplayName = "Rock Band 4",
                ThemeName = "Rectangular",
                CameraName = "The Band 4",
                AuthenticCamera = camRb4,
                UseGuitarHeroColors = false,
                Highway = hwRb4Fallback,
                Engine = engRb4Fallback,
                IsRockBandFamily = true,
            },
        };
    }

    public static bool SongFolderHasVideo(SongEntry song)
    {
        if (song == null)
            return false;

        string loc = song.ActualLocation ?? song.Location;
        if (string.IsNullOrEmpty(loc))
            return false;

        try
        {
            string dir = Directory.Exists(loc) ? loc : Path.GetDirectoryName(loc);
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
                return false;

            string[] names = { "video.mp4", "video.webm", "video.mkv", "video.avi", "video.ogv", "bg.mp4", "bg.webm" };
            foreach (string n in names)
            {
                if (File.Exists(Path.Combine(dir, n)))
                    return true;
            }
        }
        catch
        {
            // Ignore filesystem edge cases
        }
        return false;
    }
}
