using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.IO;

namespace Yarg.GameStyleSwitcher;

public enum SwitchScope
{
    Always,
    CareerOnly,
}

public enum SongInfoVideoMode
{
    RockBandVideosOnly,
    AllSongVideos,
    Never,
}

public enum HighwayPickMode
{
    RandomPerSong,
    FirstOnly,
}

public enum FourLaneDrumTarget
{
    ProDrums,
    FourLaneDrums,
}

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "com.tyler.yarg.gamestyleswitcher";
    public const string PluginName = "YARG Game Style Switcher";
    public const string PluginVersion = "1.9.1";

    internal static ManualLogSource Log { get; private set; }
    internal static Plugin Instance { get; private set; }
    internal static string HighwaysRootDir { get; private set; }
    internal static string HudRootDir { get; private set; }
    internal static string MeshesRootDir { get; private set; }

    internal ConfigEntry<bool> EnableStyleSwitching { get; private set; }
    internal ConfigEntry<SwitchScope> Scope { get; private set; }
    internal ConfigEntry<bool> SwitchVisuals { get; private set; }
    internal ConfigEntry<bool> AuthenticHighwayTransparency { get; private set; }
    internal ConfigEntry<bool> UseAuthenticStraightCameras { get; private set; }
    internal ConfigEntry<bool> SwitchEngineTiming { get; private set; }
    internal ConfigEntry<bool> SwitchRockMeterDifficulty { get; private set; }
    internal ConfigEntry<bool> SwitchBandStreakMode { get; private set; }
    internal ConfigEntry<bool> KeepBlueMultiplierCircle { get; private set; }
    internal ConfigEntry<bool> CyanNotesDuringStarPower { get; private set; }
    internal ConfigEntry<bool> EnableCustomHighwayTextures { get; private set; }
    internal ConfigEntry<HighwayPickMode> MultiHighwayMode { get; private set; }
    internal ConfigEntry<bool> EnableCustomHudSkins { get; private set; }
    internal ConfigEntry<bool> EnableRockBandEraFx { get; private set; }
    internal ConfigEntry<bool> EnableGuitarHeroEraFx { get; private set; }
    internal ConfigEntry<bool> RepositionHudForGuitarHero { get; private set; }
    internal ConfigEntry<bool> EnableOverdriveScreenAura { get; private set; }
    internal ConfigEntry<bool> EnableLegoBrickNotes { get; private set; }
    internal ConfigEntry<bool> EnableCustom3DMeshes { get; private set; }
    internal ConfigEntry<bool> EnableCustomStrikelines { get; private set; }
    internal ConfigEntry<SongInfoVideoMode> HideSongInfoOnVideo { get; private set; }
    internal ConfigEntry<bool> HideNightlyWatermark { get; private set; }
    internal ConfigEntry<bool> AutoSwitchDrumLanes { get; private set; }
    internal ConfigEntry<FourLaneDrumTarget> PreferredFourLaneDrumMode { get; private set; }
    internal ConfigEntry<bool> LogStyleChanges { get; private set; }

    private Harmony _harmony;

    private void Awake()
    {
        Instance = this;
        Log = Logger;

        string dllDir = Path.GetDirectoryName(Info.Location) ?? Paths.PluginPath;
        HighwaysRootDir = Path.Combine(dllDir, "Highways");
        HudRootDir = Path.Combine(dllDir, "HUD");
        MeshesRootDir = Path.Combine(dllDir, "Meshes");
        GameStyleCatalog.EnsureHighwayFoldersExist(HighwaysRootDir);
        HudSkinManager.EnsureHudFoldersExist(HudRootDir);
        OfficialMeshLoader.EnsureMeshFoldersExist(MeshesRootDir);

        EnableStyleSwitching = Config.Bind(
            "1. Style Switching",
            "Enable Style Switching",
            true,
            "Master toggle to automatically switch visuals and timing engine to match the Guitar Hero or Rock Band game being played.");

        Scope = Config.Bind(
            "1. Style Switching",
            "Switch Scope",
            SwitchScope.CareerOnly,
            "CareerOnly (default) = switch only in Career Mode so Quickplay stays pure default YARG. Always = switch in both Career Mode and Quickplay.");

        SwitchVisuals = Config.Bind(
            "1. Style Switching",
            "Switch Visuals (Theme, Camera, Highway, Colors)",
            true,
            "Swap round vs rectangular gems, era-matched camera angle, fretboard colors, and Star Power / Overdrive colors.");

        AuthenticHighwayTransparency = Config.Bind(
            "1. Style Switching",
            "Authentic Per-Game Highway Transparency",
            true,
            "Match each game's real highway opacity over the stage/video (e.g. ~72% smoked glass for RB1/RB2/LEGO/Green Day/Beatles, ~82% for RB3, ~89% for RB4, ~79-96% for Guitar Hero). Turn OFF for 100% solid opaque highways.");

        UseAuthenticStraightCameras = Config.Bind(
            "1. Style Switching",
            "Authentic Straight-Rail Rock Band Cameras",
            true,
            "Use straight-rail (CurveFactor = 0) camera angles calibrated to real RB1/RB2/RB3/RB4 gameplay screenshots instead of YARG's curved 'The Band' presets.");

        SwitchEngineTiming = Config.Bind(
            "1. Style Switching",
            "Switch Timing Engine (Authentic Era Windows)",
            true,
            "Swap hit windows, HOPO front-end behavior, and lane rules to match each game (e.g. loose infinite-frontend GH3 vs tight GH2 vs RB1/RB2/RB3/RB4).");

        SwitchRockMeterDifficulty = Config.Bind(
            "1. Style Switching",
            "Switch Rock Meter Difficulty (Authentic Per Game)",
            true,
            "Match each game's real Rock/Crowd Meter feel (unforgiving RB1 & GH1/2/3, balanced RB2/3/GHWT/GH5, forgiving LEGO RB & Band Hero, accessible RB4). Cleanly restored on exit.");

        SwitchBandStreakMode = Config.Bind(
            "1. Style Switching",
            "Switch Band Streak Mode (Off / Strict / Lenient)",
            true,
            "Authentic per-game Band Note Streak behavior: Off for all Rock Band games, Strict for GH1-GHVH (any miss resets shared streak), Lenient for GH5 / Band Hero / Warriors of Rock.");

        KeepBlueMultiplierCircle = Config.Bind(
            "1. Style Switching",
            "Keep Classic Blue Multiplier Circle",
            true,
            "YARG normally tints the 1x/2x/3x/4x multiplier circle red whenever a custom timing engine is active. Keep this ON to preserve the normal blue multiplier circle.");

        CyanNotesDuringStarPower = Config.Bind(
            "1. Style Switching",
            "Guitar Hero Cyan Notes During Star Power",
            true,
            "On Guitar Hero games, tint all notes and sustain tails electric cyan blue while Star Power is actively draining (authentic GH behavior).");

        EnableCustomHighwayTextures = Config.Bind(
            "2. Custom Highway Textures",
            "Enable Custom Highway Textures",
            true,
            "Load per-game / per-instrument / character highway PNG/JPG textures from the Highways/<Game>/ folder next to this plugin DLL.");

        MultiHighwayMode = Config.Bind(
            "2. Custom Highway Textures",
            "Multiple Highway Selection Mode",
            HighwayPickMode.RandomPerSong,
            "When a game folder (e.g. Highways/GH3/) contains multiple character highways, RandomPerSong picks one at random each song; FirstOnly always uses the first alphabetically.");

        EnableCustomHudSkins = Config.Bind(
            "3. Custom HUD Skins",
            "Enable Per-Game HUD Skins",
            true,
            "Swap Stars, Score Box, Solo Box, and Rock Meter frames/lenses from HUD/<Game>/ next to this plugin DLL.");

        EnableRockBandEraFx = Config.Bind(
            "3. Custom HUD Skins",
            "Authentic Rock Band Era FX & Animations",
            true,
            "On Rock Band games: blazing gold Overdrive 3D rails, authentic era Overdrive energy bar colors, progressive RB3/RB4 multiplier ring colors + punch animations, circular Crowd Meter instrument medallions, 'OVERDRIVE!' / 'BEATLEMANIA!' callouts, and Gold Stars bursts.");

        EnableGuitarHeroEraFx = Config.Bind(
            "3. Custom HUD Skins",
            "Authentic Guitar Hero Era FX & Lightning",
            true,
            "On Guitar Hero games: era-themed native ScoreBox/Stars/Rock Meter styling, blazing electric-cyan 3D rails, rail-calibrated crackling lightning bolts with forks, cyan Star Power bar & multiplier colors, and animated 'STAR POWER!' callout.");

        RepositionHudForGuitarHero = Config.Bind(
            "3. Custom HUD Skins",
            "Reposition Native HUD to Guitar Hero Sides (Left Score / Right Rock Meter)",
            true,
            "In Guitar Hero single-player, move YARG's native ScoreBox (Score, Stars & Streak) to the lower-left highway flank and native FailMeter (Rock Meter) to the right flank — era-authentic layout with zero duplicate widgets! Never overwrites saved HUD positions.");

        EnableOverdriveScreenAura = Config.Bind(
            "3. Custom HUD Skins",
            "Overdrive Golden Screen Aura & Sparkles",
            true,
            "During Rock Band Overdrive / Beatlemania, show a subtle warm golden perimeter glow and rising golden sparkles along the Crowd Meter and highway flanks.");

        EnableLegoBrickNotes = Config.Bind(
            "3. Custom HUD Skins",
            "3D LEGO Brick Notes (LEGO Rock Band)",
            true,
            "Transform rectangular notes into authentic 3D 1x2 LEGO bricks (using official Meshes/Lego/*.obj when present, or procedural fallback) with raised cylindrical studs and exploding brick hit bursts whenever playing LEGO Rock Band!");

        EnableCustom3DMeshes = Config.Bind(
            "3. Custom HUD Skins",
            "Load Custom Per-Game 3D Gem Meshes (Meshes/<Game>/)",
            true,
            "Automatically swap YARG's 3D note geometry with Wavefront .obj files found in Meshes/<Game>/ (gem_normal.obj, gem_hopo.obj, gem_drum.obj, gem_cymbal.obj, or LEGO gem_base.obj + gem_body.obj).");

        EnableCustomStrikelines = Config.Bind(
            "3. Custom HUD Skins",
            "Load Custom Per-Game Strikelines (HUD/<Game>/fret_*.png)",
            true,
            "Apply per-game strikeline fret art (fret_0..4.png / drum_fret_0..3.png) cleanly onto YARG's 3D strikeline buttons.");

        HideSongInfoOnVideo = Config.Bind(
            "4. Video Background HUD",
            "Auto-Hide Song Intro Banner on Videos",
            SongInfoVideoMode.RockBandVideosOnly,
            "RockBandVideosOnly = hide YARG's top-left song intro banner on Rock Band per-song videos (which bake their own intro text), while keeping it on GH videos and non-video songs. AllSongVideos = hide on every per-song video. Never = always show YARG's banner.");

        HideNightlyWatermark = Config.Bind(
            "4. Video Background HUD",
            "Hide Nightly Build Watermark",
            true,
            "Hide the 'NIGHTLY' build tag watermark in the top-left corner of YARG Nightly (live-toggleable in F1).");
        HideNightlyWatermark.SettingChanged += (_, _) => Patches.ApplyNightlyWatermarkVisibility();

        AutoSwitchDrumLanes = Config.Bind(
            "5. Auto Drum Mode (Quickplay + Career)",
            "Auto-Switch 4-Lane Pro / 5-Lane Drums",
            true,
            "Automatically switch active drum players to 5-Lane Drums (Purple Kick + Orange Cymbal!) on Guitar Hero songs and 4-Lane Pro Drums on Rock Band / 4-lane songs — works in BOTH Quickplay and Career Mode! Cleanly restores your original drum mode on exit.");

        PreferredFourLaneDrumMode = Config.Bind(
            "5. Auto Drum Mode (Quickplay + Career)",
            "Preferred 4-Lane Mode (Rock Band / 4-Lane Songs)",
            FourLaneDrumTarget.ProDrums,
            "Which 4-lane drum instrument to switch to on Rock Band and non-GH songs: ProDrums (default, with cymbals) or FourLaneDrums (pads only).");

        LogStyleChanges = Config.Bind(
            "6. Diagnostics",
            "Log Active Style Changes",
            true,
            "Write a summary line to BepInEx/LogOutput.log whenever a song style, custom highway texture, or HUD override is applied.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(Patches));
        Patches.PatchFretArrayInitializers(_harmony);

        Log.LogInfo($"{PluginName} v{PluginVersion} loaded (Scope={Scope.Value}, Visuals={SwitchVisuals.Value}, Transp={AuthenticHighwayTransparency.Value}, StraightCam={UseAuthenticStraightCameras.Value}, RbEraFx={EnableRockBandEraFx.Value}, GhEraFx={EnableGuitarHeroEraFx.Value}, Engine={SwitchEngineTiming.Value}, RockMeter={SwitchRockMeterDifficulty.Value}, BandStreak={SwitchBandStreakMode.Value}, CyanSPNotes={CyanNotesDuringStarPower.Value}, CustomHW={EnableCustomHighwayTextures.Value}).");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }
}
