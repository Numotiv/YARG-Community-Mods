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

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "community.yarg.gamestyleswitcher";
    public const string PluginName = "YARG Game Style Switcher";
    public const string PluginVersion = "1.0.0";

    internal static ManualLogSource Log { get; private set; }
    internal static Plugin Instance { get; private set; }

    internal ConfigEntry<bool> EnableStyleSwitching { get; private set; }
    internal ConfigEntry<SwitchScope> Scope { get; private set; }
    internal ConfigEntry<bool> SwitchVisuals { get; private set; }
    internal ConfigEntry<bool> SwitchEngineTiming { get; private set; }
    internal ConfigEntry<bool> KeepBlueMultiplierCircle { get; private set; }
    internal ConfigEntry<SongInfoVideoMode> HideSongInfoOnVideo { get; private set; }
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
            "Master toggle to automatically switch visuals and timing engine to match the Guitar Hero or Rock Band game being played.");

        Scope = Config.Bind(
            "1. Style Switching",
            "Switch Scope",
            SwitchScope.Always,
            "Always = switch in both Career Mode and Quickplay (detected by Career, song source, or folder). CareerOnly = switch only while playing a Career Mode campaign.");

        SwitchVisuals = Config.Bind(
            "1. Style Switching",
            "Switch Visuals (Theme, Camera, Highway, Colors)",
            true,
            "Swap round vs rectangular gems, era-matched camera angle, fretboard colors/waviness, and Star Power / Overdrive colors.");

        SwitchEngineTiming = Config.Bind(
            "1. Style Switching",
            "Switch Timing Engine (Authentic Era Windows)",
            true,
            "Swap hit windows, HOPO front-end behavior, and lane rules to match each game (e.g. loose infinite-frontend GH3 vs tight GH2 vs RB1/RB2/RB3/RB4).");

        KeepBlueMultiplierCircle = Config.Bind(
            "1. Style Switching",
            "Keep Classic Blue Multiplier Circle",
            true,
            "YARG normally tints the 1x/2x/3x/4x multiplier circle red whenever a custom timing engine is active. Keep this ON to preserve the normal blue multiplier circle when era timing is switched.");

        HideSongInfoOnVideo = Config.Bind(
            "2. Video Background HUD",
            "Auto-Hide Song Intro Banner on Videos",
            SongInfoVideoMode.RockBandVideosOnly,
            "RockBandVideosOnly = hide YARG's top-left song intro banner on Rock Band per-song videos (which bake their own intro text), while keeping it on GH videos and non-video songs. AllSongVideos = hide on every per-song video. Never = always show YARG's banner.");

        LogStyleChanges = Config.Bind(
            "3. Diagnostics",
            "Log Active Style Changes",
            true,
            "Write a summary line to BepInEx/LogOutput.log whenever a song style or HUD override is applied.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(Patches));

        Log.LogInfo($"{PluginName} v{PluginVersion} loaded (Scope={Scope.Value}, Visuals={SwitchVisuals.Value}, Engine={SwitchEngineTiming.Value}, HideSongInfo={HideSongInfoOnVideo.Value}).");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }
}
