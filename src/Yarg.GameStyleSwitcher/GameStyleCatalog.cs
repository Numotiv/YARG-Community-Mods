using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using YARG.Career;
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
    public bool UseGuitarHeroColors { get; set; }
    public HighwayPreset Highway { get; set; }
    public EnginePreset Engine { get; set; }
    public bool IsRockBandFamily { get; set; }
}

internal static class GameStyleCatalog
{
    private static readonly Guid CustomRb4HighwayId = new("4b400001-7262-4000-8000-000000000001");
    private static readonly Guid CustomRb4EngineId = new("4b400002-7262-4000-8000-000000000002");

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

    public static bool IsRockBandFamily(GameStyleId id) =>
        id is GameStyleId.RB1 or GameStyleId.RB2 or GameStyleId.BeatlesRB
            or GameStyleId.LegoRB or GameStyleId.GreenDayRB or GameStyleId.RB3 or GameStyleId.RB4;

    public static GameStyleId DetectStyle(SongEntry song, CareerContext career, bool careerOnly)
    {
        // 1. Career context always takes priority when active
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

        // 2. Match by song Source icon/code (fast & reliable)
        string src = song.Source.Original ?? string.Empty;
        var bySource = MatchSourceCode(src);
        if (bySource != GameStyleId.None)
            return bySource;

        // 3. Fallback: match by parent game folder path (e.g. <Songs>\Guitar Hero III - Legends of Rock\...)
        string loc = song.ActualLocation ?? song.Location ?? string.Empty;
        if (!string.IsNullOrEmpty(loc))
        {
            var byPath = MatchTextToStyle(loc);
            if (byPath != GameStyleId.None)
                return byPath;
        }

        return GameStyleId.None;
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

        // Guitar Hero (check most specific names before generic "guitar hero")
        if (t.Contains("guitar hero iii") || t.Contains("legends of rock") || t.Contains("aerosmith"))
            return GameStyleId.GH3_Aerosmith;
        if (t.Contains("world tour") || t.Contains("metallica") || t.Contains("smash hits")
            || t.Contains("guitar hero 5") || t.Contains("band hero") || t.Contains("van halen")
            || t.Contains("warriors of rock"))
            return GameStyleId.GH_Modern;
        if (t.Contains("guitar hero ii") || t.Contains("rocks the 80s") || t.Contains("on tour")
            || t.Contains("\\guitar hero\\") || t.Contains("/guitar hero/") || t == "guitar hero")
            return GameStyleId.GH1_2_80s;

        // Rock Band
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
        var all = ThemePreset.Defaults;
        var found = all.FirstOrDefault(t => string.Equals(t.Name, themeName, StringComparison.OrdinalIgnoreCase));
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

    private static Color Hex(string rgba)
    {
        // Accepts RRGGBB or RRGGBBAA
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
        string groove1, string groove2, string groove3, string groovePattern,
        float baseWaviness, float sideWaviness)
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
        hp.BaseWaviness = baseWaviness;
        hp.SideWaviness = sideWaviness;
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

        // Era-authentic fretboard highways
        var hwGh2 = MakeHighway(
            "Classic GH (PS2)", "00D8FFFF",
            "14131AFF", "2E2A3842", "FFFFFF00", "403A4FFF",
            "261A12FF", "5C381C48", "FFFFFF00", "8A542AFF",
            0.12f, 0.10f);

        var hwGh3 = MakeHighway(
            "GH3 Legends of Rock", "1CE8FFFF",
            "160F1DFF", "36214744", "FFFFFF00", "52336BFF",
            "330E1AFF", "751C304A", "FFFFFF00", "B52B49FF",
            0.25f, 0.20f);

        var hwGhMod = MakeHighway(
            "GH Modern (WT–WoR)", "24C2FFFF",
            "111722FF", "26354D44", "FFFFFF00", "3B5378FF",
            "122945FF", "275C964A", "FFFFFF00", "3B82D6FF",
            0.18f, 0.14f);

        var hwRb1 = MakeHighway(
            "Rock Band 1", "FFD54AFF",
            "0E1015FF", "252A3638", "FFFFFF00", "384052FF",
            "172233FF", "2E486B46", "FFFFFF00", "4B72A6FF",
            0.0f, 0.0f);

        var hwRb2 = MakeHighway(
            "Rock Band 2", "FFCC33FF",
            "0D1017FF", "2830423A", "FFFFFF00", "3D4963FF",
            "0C2042FF", "1D4EA648", "FFFFFF00", "3672E0FF",
            0.0f, 0.0f);

        var hwBeatles = MakeHighway(
            "The Beatles: Rock Band", "FFE9A8FF",
            "1B140EFF", "3D2E1E44", "FFFFFF00", "5E472EFF",
            "33230CFF", "6E4B184A", "FFFFFF00", "A67428FF",
            0.0f, 0.0f);

        var hwLego = MakeHighway(
            "LEGO Rock Band", "FFD83DFF",
            "11182EFF", "26386B44", "FFFFFF00", "3C56A3FF",
            "18346BFF", "2B61C74A", "FFFFFF00", "4585FFFF",
            0.0f, 0.0f);

        var hwGreenDay = MakeHighway(
            "Green Day: Rock Band", "B8FF8AFF",
            "0C160FFF", "1E382644", "FFFFFF00", "2E593BFF",
            "0E331AFF", "1F70384A", "FFFFFF00", "32B35AFF",
            0.0f, 0.0f);

        var hwRb3 = MakeHighway(
            "Rock Band 3", "FFCC33FF",
            "0C0F18FF", "262F453C", "FFFFFF00", "3B486BFF",
            "0A214AFF", "1D52BA4A", "FFFFFF00", "387CFF",
            0.0f, 0.0f);

        var hwRb4Fallback = MakeHighway(
            "Rock Band 4", "FFCC33FF",
            "0C0E14FF", "2A324438", "FFFFFF00", "3A4458FF",
            "001B44FF", "1A5CD648", "FFFFFF00", "3B82F6FF",
            0.0f, 0.0f);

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
