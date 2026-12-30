using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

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
    public const string PluginVersion = "2.1.0";

    internal static ManualLogSource Log { get; private set; }
    internal static Plugin Instance { get; private set; }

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
    internal ConfigEntry<bool> EraMatchedRailAndBarColors { get; private set; }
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

        EnableStyleSwitching = Config.Bind(
            "1. Style Switching",
            "Enable Style Switching",
            true,
            "Master toggle to automatically switch native YARG themes, cameras, colors, timing engines, and difficulties to match the Guitar Hero or Rock Band game being played.");

        Scope = Config.Bind(
            "1. Style Switching",
            "Switch Scope",
            SwitchScope.CareerOnly,
            "CareerOnly (default) = switch only in Career Mode so Quickplay stays pure default YARG. Always = switch in both Career Mode and Quickplay.");

        SwitchVisuals = Config.Bind(
            "1. Style Switching",
            "Switch Native Theme, Camera, Highway & Note Colors",
            true,
            "Swap YARG's built-in Circular (GH) vs Rectangular (RB) notes, era-matched camera angles, native highway colors, and Star Power / Overdrive note colors.");

        AuthenticHighwayTransparency = Config.Bind(
            "1. Style Switching",
            "Authentic Per-Game Highway Transparency",
            true,
            "Match each game's real highway opacity over the stage/video using YARG's native highway shader (~72% smoked glass for RB1/RB2/LEGO/Green Day/Beatles, ~82% for RB3, ~89% for RB4, ~79-96% for Guitar Hero). Turn OFF for 100% solid opaque highways.");

        UseAuthenticStraightCameras = Config.Bind(
            "1. Style Switching",
            "Authentic Straight-Rail Cameras",
            true,
            "Use straight-rail (CurveFactor = 0) camera angles calibrated to each Rock Band / Guitar Hero era instead of curved camera presets.");

        SwitchEngineTiming = Config.Bind(
            "1. Style Switching",
            "Switch Timing Engine (Authentic Era Windows)",
            true,
            "Swap hit windows, HOPO front-end behavior, and lane rules to match each game (e.g. strict RB1 HOPOs, loose infinite-frontend GH3, tight GH2, modern RB4/GH5).");

        SwitchRockMeterDifficulty = Config.Bind(
            "1. Style Switching",
            "Switch Rock Meter Difficulty (Authentic Per Game)",
            true,
            "Match each game's native Rock Meter feel (Hard for RB1 & GH1/2/3/WoR, Normal for RB2/3/GHWT/GH5, Casual for LEGO RB / Band Hero / RB4). Cleanly restored on exit.");

        SwitchBandStreakMode = Config.Bind(
            "1. Style Switching",
            "Switch Band Streak Mode (Off / Strict / Lenient)",
            true,
            "Authentic per-game Band Note Streak behavior: Off for all Rock Band games, Strict for GH1-GHVH (any miss resets shared streak), Lenient for GH5 / Band Hero / Warriors of Rock.");

        KeepBlueMultiplierCircle = Config.Bind(
            "1. Style Switching",
            "Keep Classic Blue Multiplier Circle",
            true,
            "YARG normally tints the 1x/2x/3x/4x multiplier circle red whenever a custom timing engine is active. Keep this ON to preserve the classic blue multiplier circle.");

        CyanNotesDuringStarPower = Config.Bind(
            "1. Style Switching",
            "Guitar Hero Cyan Notes During Star Power",
            true,
            "On Guitar Hero games, tint all notes and sustain tails electric cyan blue while Star Power is actively draining (authentic GH behavior).");

        EraMatchedRailAndBarColors = Config.Bind(
            "1. Style Switching",
            "Era-Matched Native 3D Rail, Bar & Multiplier Colors",
            true,
            "Tint YARG's native 3D highway rails, Star Power / Overdrive energy bar, multiplier ring, and native ready banner text (gold Overdrive / Beatlemania on Rock Band, electric cyan Star Power on Guitar Hero). Uses zero external images.");

        AutoSwitchDrumLanes = Config.Bind(
            "2. Auto Drum Mode (Quickplay + Career)",
            "Auto-Switch 4-Lane Pro / 5-Lane Drums",
            true,
            "Automatically switch active drum players to 5-Lane Drums (Purple Kick + Orange Cymbal) on Guitar Hero songs and 4-Lane Pro Drums on Rock Band / 4-lane songs — works in BOTH Quickplay and Career Mode! Cleanly restores your original drum mode on exit.");

        PreferredFourLaneDrumMode = Config.Bind(
            "2. Auto Drum Mode (Quickplay + Career)",
            "Preferred 4-Lane Mode (Rock Band / 4-Lane Songs)",
            FourLaneDrumTarget.ProDrums,
            "Which 4-lane drum instrument to switch to on Rock Band and non-GH songs: ProDrums (default, with cymbals) or FourLaneDrums (pads only).");

        HideSongInfoOnVideo = Config.Bind(
            "3. Video Background & Clean HUD",
            "Auto-Hide Song Intro Banner on Videos",
            SongInfoVideoMode.RockBandVideosOnly,
            "RockBandVideosOnly = hide YARG's top-left song intro banner on Rock Band per-song videos (which bake their own intro text), while keeping it on GH videos and non-video songs. AllSongVideos = hide on every per-song video. Never = always show YARG's banner.");

        HideNightlyWatermark = Config.Bind(
            "3. Video Background & Clean HUD",
            "Hide Nightly Build Watermark",
            true,
            "Hide the 'NIGHTLY' build tag watermark in the top-left corner of YARG Nightly (live-toggleable in F1).");
        HideNightlyWatermark.SettingChanged += (_, _) => Patches.ApplyNightlyWatermarkVisibility();

        LogStyleChanges = Config.Bind(
            "4. Diagnostics",
            "Log Active Style Changes",
            true,
            "Write a summary line to BepInEx/LogOutput.log whenever a song style or auto drum switch is applied.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(Patches));

        Log.LogInfo($"{PluginName} v{PluginVersion} loaded (Pure Native Edition — Scope={Scope.Value}, Visuals={SwitchVisuals.Value}, Transp={AuthenticHighwayTransparency.Value}, StraightCam={UseAuthenticStraightCameras.Value}, Engine={SwitchEngineTiming.Value}, RockMeter={SwitchRockMeterDifficulty.Value}, BandStreak={SwitchBandStreakMode.Value}, CyanSPNotes={CyanNotesDuringStarPower.Value}, AutoDrums={AutoSwitchDrumLanes.Value}).");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }
}
