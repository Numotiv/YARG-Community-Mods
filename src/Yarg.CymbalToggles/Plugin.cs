using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using YARG.Core.Chart;

namespace Yarg.CymbalToggles;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "community.yarg.cymbaltoggles";
    public const string PluginName = "YARG Pro Cymbal Toggles";
    public const string PluginVersion = "1.0.0";

    internal static ManualLogSource Log { get; private set; }

    // Pro Drum Cymbal Toggles
    internal static ConfigEntry<bool> EnableYellowCymbal { get; private set; }
    internal static ConfigEntry<bool> EnableBlueCymbal { get; private set; }
    internal static ConfigEntry<bool> EnableGreenCymbal { get; private set; }

    // Anti-Static & Noise Filter
    internal static ConfigEntry<float> MinVelocityThreshold { get; private set; }
    internal static ConfigEntry<int> PadDebounceMs { get; private set; }
    internal static ConfigEntry<bool> BlockMultiPadBursts { get; private set; }
    internal static ConfigEntry<int> MultiPadBurstWindowMs { get; private set; }
    internal static ConfigEntry<bool> LogDrumHits { get; private set; }

    private Harmony _harmony;

    /// <summary>
    /// Matched by type name by BepInEx.ConfigurationManager (press F1 in-game).
    /// </summary>
    private sealed class ConfigurationManagerAttributes
    {
        public string DispName;
        public int? Order;
        public bool? ShowRangeAsPercent;
        public bool? IsAdvanced;
    }

    private void Awake()
    {
        Log = Logger;

        const string cymbalsSection = "1. Pro Drum Cymbals";
        const string filterSection = "2. Anti-Static & Noise Filter";

        EnableYellowCymbal = Config.Bind(
            cymbalsSection,
            "EnableYellowCymbal",
            true,
            new ConfigDescription(
                "Enable Yellow Cymbal (Hi-Hat) in Pro Drums. When OFF, yellow cymbal notes automatically convert to yellow pads. Takes effect on song start or restart.",
                null,
                new ConfigurationManagerAttributes
                {
                    DispName = "Yellow Cymbal",
                    Order = 100
                }));

        EnableBlueCymbal = Config.Bind(
            cymbalsSection,
            "EnableBlueCymbal",
            true,
            new ConfigDescription(
                "Enable Blue Cymbal (Ride) in Pro Drums. When OFF, blue cymbal notes automatically convert to blue pads. Takes effect on song start or restart.",
                null,
                new ConfigurationManagerAttributes
                {
                    DispName = "Blue Cymbal",
                    Order = 90
                }));

        EnableGreenCymbal = Config.Bind(
            cymbalsSection,
            "EnableGreenCymbal",
            true,
            new ConfigDescription(
                "Enable Green Cymbal (Crash) in Pro Drums. When OFF, green cymbal notes automatically convert to green pads. Takes effect on song start or restart.",
                null,
                new ConfigurationManagerAttributes
                {
                    DispName = "Green Cymbal",
                    Order = 80
                }));

        MinVelocityThreshold = Config.Bind(
            filterSection,
            "MinVelocityThreshold",
            0f,
            new ConfigDescription(
                "Extra velocity noise gate for drum pads and cymbals (0% = off; YARG also has per-pad Press Point in Profile Bindings). Kick pedal is excluded.",
                new AcceptableValueRange<float>(0f, 0.95f),
                new ConfigurationManagerAttributes
                {
                    DispName = "Velocity Threshold (Noise Gate)",
                    Order = 70,
                    ShowRangeAsPercent = true
                }));

        PadDebounceMs = Config.Bind(
            filterSection,
            "PadDebounceMs",
            0,
            new ConfigDescription(
                "Extra per-pad debounce in milliseconds (0 = off; YARG also has per-pad Debounce in Profile Bindings). Blocks double-triggers and static chatter.",
                new AcceptableValueRange<int>(0, 100),
                new ConfigurationManagerAttributes
                {
                    DispName = "Pad Debounce (ms)",
                    Order = 60
                }));

        BlockMultiPadBursts = Config.Bind(
            filterSection,
            "BlockMultiPadBursts",
            false,
            new ConfigDescription(
                "Drops impossible simultaneous bursts when 3 or more non-kick pads/cymbals trigger at once (common with static electricity discharges across the drum rack).",
                null,
                new ConfigurationManagerAttributes
                {
                    DispName = "Block Multi-Pad Static Bursts",
                    Order = 50
                }));

        MultiPadBurstWindowMs = Config.Bind(
            filterSection,
            "MultiPadBurstWindowMs",
            5,
            new ConfigDescription(
                "Time window in milliseconds used to detect 3+ simultaneous non-kick pad static bursts.",
                new AcceptableValueRange<int>(1, 25),
                new ConfigurationManagerAttributes
                {
                    DispName = "Multi-Pad Burst Window (ms)",
                    Order = 45,
                    IsAdvanced = true
                }));

        LogDrumHits = Config.Bind(
            filterSection,
            "LogDrumHits",
            false,
            new ConfigDescription(
                "Logs every drum hit's pad, velocity, time delta, simultaneous pad count/mask, and filter status to BepInEx/LogOutput.log. Turn on briefly to inspect static false triggers.",
                null,
                new ConfigurationManagerAttributes
                {
                    DispName = "Log Drum Hits (Diagnostic)",
                    Order = 40
                }));

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(Patches));

        Log.LogInfo(
            $"{PluginName} {PluginVersion} loaded " +
            $"(Yellow={StateStr(EnableYellowCymbal.Value)}, " +
            $"Blue={StateStr(EnableBlueCymbal.Value)}, " +
            $"Green={StateStr(EnableGreenCymbal.Value)}, " +
            $"VelGate={MinVelocityThreshold.Value:P0}, " +
            $"Debounce={PadDebounceMs.Value}ms, " +
            $"BurstFilter={StateStr(BlockMultiPadBursts.Value)}, " +
            $"HitLog={StateStr(LogDrumHits.Value)})");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static bool AnyCymbalDisabled =>
        !EnableYellowCymbal.Value || !EnableBlueCymbal.Value || !EnableGreenCymbal.Value;

    internal static int RemapDisabledCymbalPad(int pad)
    {
        if (!EnableYellowCymbal.Value && pad == (int)FourLaneDrumPad.YellowCymbal)
            return (int)FourLaneDrumPad.YellowDrum;

        if (!EnableBlueCymbal.Value && pad == (int)FourLaneDrumPad.BlueCymbal)
            return (int)FourLaneDrumPad.BlueDrum;

        if (!EnableGreenCymbal.Value && pad == (int)FourLaneDrumPad.GreenCymbal)
            return (int)FourLaneDrumPad.GreenDrum;

        return pad;
    }

    internal static string StateStr(bool enabled) => enabled ? "ON" : "OFF";
}
