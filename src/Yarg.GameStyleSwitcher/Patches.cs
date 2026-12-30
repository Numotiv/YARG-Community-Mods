using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YARG;
using YARG.Core;
using YARG.Core.Chart;
using YARG.Core.Engine;
using YARG.Core.Game;
using YARG.Core.Song;
using YARG.Gameplay;
using YARG.Gameplay.HUD;
using YARG.Gameplay.Player;
using YARG.Gameplay.Visuals;
using YARG.Menu.Persistent;
using YARG.Player;
using YARG.Venue;

namespace Yarg.GameStyleSwitcher;

/// <summary>
/// Pure native YARG Harmony patches: swaps built-in themes (Circular / Rectangular),
/// era-calibrated cameras, native highway colors &amp; transparency, authentic timing engines,
/// Rock Meter difficulties, Band Streak rules, native 3D rail/bar/multiplier tints,
/// GH cyan Star Power notes, Auto 4-Lane Pro / 5-Lane Drums, video intro banner hiding,
/// and Nightly watermark hiding. Zero custom images, meshes, or UI overlays!
/// </summary>
internal static class Patches
{
    private static readonly MethodInfo SetThemePreset = AccessTools.PropertySetter(typeof(YargPlayer), nameof(YargPlayer.ThemePreset));
    private static readonly MethodInfo SetCameraPreset = AccessTools.PropertySetter(typeof(YargPlayer), nameof(YargPlayer.CameraPreset));
    private static readonly MethodInfo SetHighwayPreset = AccessTools.PropertySetter(typeof(YargPlayer), nameof(YargPlayer.HighwayPreset));
    private static readonly MethodInfo SetColorProfile = AccessTools.PropertySetter(typeof(YargPlayer), nameof(YargPlayer.ColorProfile));
    private static readonly MethodInfo SetEnginePreset = AccessTools.PropertySetter(typeof(YargPlayer), nameof(YargPlayer.EnginePreset));
    private static readonly MethodInfo SetRockMeterPreset = AccessTools.PropertySetter(typeof(YargPlayer), nameof(YargPlayer.RockMeterPreset));

    private static readonly FieldInfo GameManagerBandComboTypeField = AccessTools.Field(typeof(GameManager), "_bandComboType");
    private static readonly FieldInfo ScoreBandComboObjectField = AccessTools.Field(typeof(ScoreBox), "_bandComboObject");

    private static readonly FieldInfo BgSourceField = AccessTools.Field(typeof(BackgroundManager), "_source");
    private static readonly FieldInfo SongInfoCanvasGroupField = AccessTools.Field(typeof(SongInfoText), "_canvasGroup");
    private static readonly FieldInfo DevWatermarkTextField = AccessTools.Field(typeof(DevWatermark), "_watermarkText");
    private static DevWatermark _cachedDevWatermark;

    // Native 3D rail, Star Power bar, ComboMeter & TextNotifications color handles
    private static readonly FieldInfo TrackTrimMaterialsField = AccessTools.Field(typeof(TrackMaterial), "_trimMaterials");
    private static readonly FieldInfo TrackGrooveStateField = AccessTools.Field(typeof(TrackMaterial), "_grooveState");
    private static readonly FieldInfo StarpowerBarRendererField = AccessTools.Field(typeof(StarpowerBar), "_starpowerBar");
    private static readonly FieldInfo ComboMeshField = AccessTools.Field(typeof(ComboMeter), "_comboMesh");
    private static readonly FieldInfo TextNotifBgField = AccessTools.Field(typeof(TextNotifications), "_notificationBackground");
    private static readonly FieldInfo TextNotifTextField = AccessTools.Field(typeof(TextNotifications), "_text");
    private static readonly FieldInfo TextNotifSpColorField = AccessTools.Field(typeof(TextNotifications), "_starpowerColor");

    private static readonly int BaseColorPropId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorPropId = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorPropId = Shader.PropertyToID("_EmissionColor");
    private static readonly int EmissionFloatPropId = Shader.PropertyToID("_EMISSION");
    private static readonly int MainColorPropId = Shader.PropertyToID("_MainColor");
    private static readonly int FlowColorPropId = Shader.PropertyToID("_FlowColor");
    private static readonly int PulseColorPropId = Shader.PropertyToID("_PulseColor");
    private static readonly int MultiplierColorPropId = Shader.PropertyToID("_MultiplierColor");

    // Authentic Guitar Hero active Star Power cyan note tinting handles
    private static readonly PropertyInfo GuitarPlayerProp = AccessTools.Property(typeof(FiveFretGuitarNoteElement), "Player");
    private static readonly PropertyInfo GuitarNoteRefProp = AccessTools.Property(typeof(FiveFretGuitarNoteElement), "NoteRef");
    private static readonly PropertyInfo GuitarSustainStateProp = AccessTools.Property(typeof(FiveFretGuitarNoteElement), "SustainState");
    private static readonly FieldInfo GuitarNoteGroupField = AccessTools.Field(typeof(FiveFretGuitarNoteElement), "NoteGroup");
    private static readonly FieldInfo GuitarSustainLineField = AccessTools.Field(typeof(FiveFretGuitarNoteElement), "_sustainLine");

    private static readonly PropertyInfo DrumPlayerProp = AccessTools.Property(typeof(FourLaneDrumsNoteElement), "Player");
    private static readonly PropertyInfo DrumNoteRefProp = AccessTools.Property(typeof(FourLaneDrumsNoteElement), "NoteRef");
    private static readonly FieldInfo DrumNoteGroupField = AccessTools.Field(typeof(FourLaneDrumsNoteElement), "NoteGroup");

    private static readonly Color GhActiveSpCyan = new(0.08f, 0.91f, 1.0f, 1.0f);
    private static readonly Color GhActiveSpMetal = new(0.60f, 0.96f, 1.0f, 1.0f);
    private static readonly Color StagePowerOrange = new(1.00f, 0.46f, 0.06f, 1.0f);
    private static readonly Color StagePowerOrangeMetal = new(1.00f, 0.74f, 0.34f, 1.0f);
    private static readonly Color DefaultBlueMult = new(0f, 0.50f, 0.69f, 1f);

    private static readonly List<(YargPlayer Player, GameMode OrigMode, Instrument OrigInst)> SwappedDrumPlayers = new();
    private static readonly Dictionary<int, BasePlayer> ComboMeterPlayerCache = new();

    private static bool _inCreatePlayers;
    private static StyleBundle _activeGameplayBundle;
    private static string _activeSpecificGameKey;

    private static bool IsActiveRockBand => _activeGameplayBundle != null && GameStyleCatalog.IsRockBandFamily(_activeGameplayBundle.Id);
    private static bool IsActiveStageTour => _activeGameplayBundle != null && _activeGameplayBundle.Id == GameStyleId.StageTour;
    private static bool IsActiveGuitarHero => _activeGameplayBundle != null && !IsActiveRockBand && !IsActiveStageTour;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameManager), "CreatePlayers")]
    private static void GameManager_CreatePlayers_Prefix(GameManager __instance)
    {
        _inCreatePlayers = false;
        _activeGameplayBundle = null;
        _activeSpecificGameKey = null;
        SwappedDrumPlayers.Clear();

        var plugin = Plugin.Instance;
        if (plugin == null || __instance == null || __instance.IsReplay)
            return;

        var song = __instance.Song ?? GlobalVariables.State.CurrentSong;
        var career = GlobalVariables.State.CurrentCareer;

        // Auto 4-Lane Pro <-> 5-Lane Drums works in BOTH Quickplay and Career Mode!
        if (plugin.AutoSwitchDrumLanes.Value && song != null)
            ApplyAutoDrumLaneSwitch(__instance, song, plugin);

        if (!plugin.EnableStyleSwitching.Value)
            return;

        bool careerOnly = plugin.Scope.Value == SwitchScope.CareerOnly;
        var styleId = GameStyleCatalog.DetectStyle(song, career, careerOnly);
        if (styleId == GameStyleId.None)
        {
            if (plugin.LogStyleChanges.Value && song != null)
                Plugin.Log.LogInfo($"[Style] Keeping default profile for '{song.Name}' (Source='{song.Source.Original}', Career={(career != null ? career.CareerId.ToString() : "none")}).");
            return;
        }

        _activeGameplayBundle = GameStyleCatalog.GetBundle(styleId);
        _activeSpecificGameKey = GameStyleCatalog.DetectSpecificGameFolderKey(song, career, styleId);
        if (_activeGameplayBundle != null)
        {
            _inCreatePlayers = true;

            if (plugin.SwitchBandStreakMode.Value && GameManagerBandComboTypeField != null)
            {
                var bandCombo = GameStyleCatalog.ResolveBandComboType(_activeSpecificGameKey, styleId);
                GameManagerBandComboTypeField.SetValue(__instance, bandCombo);
            }

            if (plugin.LogStyleChanges.Value)
            {
                var bandStr = plugin.SwitchBandStreakMode.Value
                    ? GameStyleCatalog.ResolveBandComboType(_activeSpecificGameKey, styleId).ToString()
                    : "unchanged";
                var rmStr = plugin.SwitchRockMeterDifficulty.Value
                    ? GameStyleCatalog.ResolveRockMeterPreset(_activeSpecificGameKey, styleId).Name
                    : "unchanged";
                Plugin.Log.LogInfo(
                    $"[Style] Applying '{_activeGameplayBundle.DisplayName}' (GameKey={_activeSpecificGameKey}) for '{song?.Name}' " +
                    $"(Visuals={plugin.SwitchVisuals.Value}: Theme={_activeGameplayBundle.ThemeName}, Cam={_activeGameplayBundle.CameraName}, HW={_activeGameplayBundle.Highway.Name}; " +
                    $"Engine={plugin.SwitchEngineTiming.Value}: {_activeGameplayBundle.Engine.Name}; RockMeter={rmStr}; BandStreak={bandStr}).");
            }
        }
    }

    [HarmonyFinalizer]
    [HarmonyPatch(typeof(GameManager), "CreatePlayers")]
    private static Exception GameManager_CreatePlayers_Finalizer(Exception __exception)
    {
        _inCreatePlayers = false;
        return __exception;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(YargPlayer), nameof(YargPlayer.RefreshPresets))]
    private static void YargPlayer_RefreshPresets_Postfix(YargPlayer __instance)
    {
        if (!_inCreatePlayers || _activeGameplayBundle == null || __instance == null || __instance.IsReplay)
            return;

        var plugin = Plugin.Instance;
        if (plugin == null)
            return;

        try
        {
            if (plugin.SwitchVisuals.Value)
            {
                var theme = GameStyleCatalog.ResolveTheme(_activeGameplayBundle.ThemeName);
                var camera = GameStyleCatalog.ResolveCamera(_activeGameplayBundle, plugin.UseAuthenticStraightCameras.Value);
                var colors = GameStyleCatalog.ResolveColorProfile(_activeGameplayBundle.UseGuitarHeroColors);
                var highway = _activeGameplayBundle.Id == GameStyleId.RB4
                    ? GameStyleCatalog.ResolveRb4HighwayFallback(_activeGameplayBundle.Highway)
                    : _activeGameplayBundle.Highway;

                highway = GameStyleCatalog.ApplyAuthenticTransparency(
                    highway, _activeSpecificGameKey, plugin.AuthenticHighwayTransparency.Value);

                if (theme != null && SetThemePreset != null)
                    SetThemePreset.Invoke(__instance, new object[] { theme });
                if (camera != null && SetCameraPreset != null)
                    SetCameraPreset.Invoke(__instance, new object[] { camera });
                if (highway != null && SetHighwayPreset != null)
                    SetHighwayPreset.Invoke(__instance, new object[] { highway });
                if (colors != null && SetColorProfile != null)
                    SetColorProfile.Invoke(__instance, new object[] { colors });
            }

            if (plugin.SwitchEngineTiming.Value && _activeGameplayBundle.Engine != null && SetEnginePreset != null)
                SetEnginePreset.Invoke(__instance, new object[] { _activeGameplayBundle.Engine });

            if (plugin.SwitchRockMeterDifficulty.Value && SetRockMeterPreset != null)
            {
                var rmPreset = GameStyleCatalog.ResolveRockMeterPreset(_activeSpecificGameKey, _activeGameplayBundle.Id);
                if (rmPreset != null)
                    SetRockMeterPreset.Invoke(__instance, new object[] { rmPreset });
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogError($"Failed to apply style '{_activeGameplayBundle.DisplayName}': {ex}");
        }
    }

    // Native YARG ScoreBox Band Streak visibility (hide Band Streak counter on Rock Band games where BandComboType == Off)
    [HarmonyPostfix]
    [HarmonyPatch(typeof(ScoreBox), "Start")]
    private static void ScoreBox_Start_Postfix(ScoreBox __instance)
    {
        if (__instance == null || _activeGameplayBundle == null)
            return;

        if (Plugin.Instance?.SwitchBandStreakMode.Value != true)
            return;

        try
        {
            var bandCombo = GameStyleCatalog.ResolveBandComboType(_activeSpecificGameKey, _activeGameplayBundle.Id);
            if (bandCombo == BandComboType.Off && ScoreBandComboObjectField?.GetValue(__instance) is GameObject bandObj && bandObj != null)
                bandObj.SetActive(false);
        }
        catch
        {
            // Non-fatal
        }
    }

    // Authentic active Star Power / Stage Power note tinting (Cyan on Guitar Hero, fiery Orange on Stage Tour!)
    [HarmonyPostfix]
    [HarmonyPatch(typeof(FiveFretGuitarNoteElement), "UpdateColor")]
    private static void FiveFretGuitarNoteElement_UpdateColor_Postfix(FiveFretGuitarNoteElement __instance)
    {
        if (__instance == null
            || _activeGameplayBundle == null
            || Plugin.Instance?.CyanNotesDuringStarPower.Value != true)
        {
            return;
        }

        bool isGh = _activeGameplayBundle.UseGuitarHeroColors;
        bool isSt = IsActiveStageTour;
        if (!isGh && !isSt)
            return;

        try
        {
            var player = GuitarPlayerProp?.GetValue(__instance) as FiveFretGuitarPlayer;
            if (player == null || player.Engine == null || !player.Engine.EngineStats.IsStarPowerActive)
                return;

            var note = GuitarNoteRefProp?.GetValue(__instance) as GuitarNote;
            if (note == null || note.WasMissed)
                return;

            Color activeCol = isSt
                ? (note.IsStarPower ? new Color(1.00f, 1.00f, 1.00f, 1f) : StagePowerOrange)
                : (note.IsStarPower ? new Color(0.88f, 0.98f, 1.00f, 1f) : GhActiveSpCyan);
            Color activeMetal = isSt ? StagePowerOrangeMetal : GhActiveSpMetal;

            if (GuitarNoteGroupField?.GetValue(__instance) is NoteGroup ng && ng != null)
            {
                ng.SetColorWithEmission(activeCol, activeCol);
                ng.SetMetalColor(activeMetal);
            }

            if (note.IsSustain && GuitarSustainLineField?.GetValue(__instance) is SustainLine sl && sl != null)
            {
                var state = (SustainState)(GuitarSustainStateProp?.GetValue(__instance) ?? SustainState.Waiting);
                sl.SetState(state, activeCol);
            }
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FourLaneDrumsNoteElement), "UpdateColor")]
    private static void FourLaneDrumsNoteElement_UpdateColor_Postfix(FourLaneDrumsNoteElement __instance)
    {
        if (__instance == null
            || _activeGameplayBundle == null
            || Plugin.Instance?.CyanNotesDuringStarPower.Value != true)
        {
            return;
        }

        bool isGh = _activeGameplayBundle.UseGuitarHeroColors;
        bool isSt = IsActiveStageTour;
        if (!isGh && !isSt)
            return;

        try
        {
            var player = DrumPlayerProp?.GetValue(__instance) as DrumsPlayer;
            if (player == null || player.Engine == null || !player.Engine.EngineStats.IsStarPowerActive)
                return;

            var note = DrumNoteRefProp?.GetValue(__instance) as DrumNote;
            if (note == null || note.WasMissed)
                return;

            Color activeCol = isSt
                ? (note.IsStarPower ? new Color(1.00f, 1.00f, 1.00f, 1f) : StagePowerOrange)
                : (note.IsStarPower ? new Color(0.88f, 0.98f, 1.00f, 1f) : GhActiveSpCyan);
            Color activeMetal = isSt ? StagePowerOrangeMetal : GhActiveSpMetal;

            if (DrumNoteGroupField?.GetValue(__instance) is NoteGroup ng && ng != null)
            {
                ng.SetColorWithEmission(activeCol, activeCol);
                ng.SetMetalColor(activeMetal);
            }
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    // Native 3D Highway Rail colors (Gold Overdrive on RB, Cyan Star Power on GH)
    [HarmonyPostfix]
    [HarmonyPatch(typeof(TrackMaterial), nameof(TrackMaterial.Initialize))]
    private static void TrackMaterial_Initialize_Postfix(TrackMaterial __instance)
    {
        ApplyNativeRailTrimColors(__instance, starpowerActive: false);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(TrackMaterial), nameof(TrackMaterial.StarpowerMode), MethodType.Setter)]
    private static void TrackMaterial_StarpowerMode_Postfix(TrackMaterial __instance, bool value)
    {
        ApplyNativeRailTrimColors(__instance, value);
    }

    private static void ApplyNativeRailTrimColors(TrackMaterial trackMat, bool starpowerActive)
    {
        if (trackMat == null || _activeGameplayBundle == null || Plugin.Instance?.EraMatchedRailAndBarColors.Value != true)
            return;

        try
        {
            if (TrackTrimMaterialsField?.GetValue(trackMat) is not Material[] trims || trims.Length == 0)
                return;

            float groove = TrackGrooveStateField != null ? (float)TrackGrooveStateField.GetValue(trackMat) : 0f;
            GetEraRailColors(_activeSpecificGameKey, IsActiveRockBand, out var railNormal, out var railGroove, out var railActive);

            Color baseCol = starpowerActive
                ? railActive
                : Color.Lerp(railNormal, railGroove, Mathf.Clamp01(groove));

            Color emCol = starpowerActive
                ? railActive * 1.75f
                : (groove > 0.1f ? railGroove * (0.45f * groove) : Color.black);
            emCol.a = 1f;

            for (int i = 0; i < trims.Length; i++)
            {
                var m = trims[i];
                if (m == null) continue;
                if (m.HasProperty(BaseColorPropId)) m.SetColor(BaseColorPropId, baseCol);
                if (m.HasProperty(ColorPropId)) m.SetColor(ColorPropId, baseCol);
                if (m.HasProperty(EmissionColorPropId)) m.SetColor(EmissionColorPropId, emCol);
                if (m.HasProperty(EmissionFloatPropId)) m.SetFloat(EmissionFloatPropId, starpowerActive ? 1f : (groove > 0.1f ? 0.5f : 0f));
                if (starpowerActive || groove > 0.1f) m.EnableKeyword("_EMISSION");
            }
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    // Native Star Power / Overdrive energy bar color (Gold on RB, Electric Cyan on GH)
    [HarmonyPostfix]
    [HarmonyPatch(typeof(StarpowerBar), nameof(StarpowerBar.SetStarpower))]
    private static void StarpowerBar_SetStarpower_Postfix(StarpowerBar __instance, bool starpowerActive)
    {
        if (__instance == null || _activeGameplayBundle == null || Plugin.Instance?.EraMatchedRailAndBarColors.Value != true)
            return;

        try
        {
            if (StarpowerBarRendererField?.GetValue(__instance) is not MeshRenderer mr || mr == null || mr.material == null)
                return;

            GetEraBarColors(_activeSpecificGameKey, IsActiveRockBand, out var mainCol, out var flowCol, out var pulseCol);
            var mat = mr.material;
            if (mat.HasProperty(MainColorPropId)) mat.SetColor(MainColorPropId, mainCol);
            if (mat.HasProperty(FlowColorPropId)) mat.SetColor(FlowColorPropId, flowCol);
            if (mat.HasProperty(PulseColorPropId)) mat.SetColor(PulseColorPropId, starpowerActive ? pulseCol * 1.15f : pulseCol);
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    // Keep classic blue multiplier circle (prevent YARG's red custom-engine tint) + authentic era multiplier ring colors!
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ComboMeter), nameof(ComboMeter.Initialize))]
    private static void ComboMeter_Initialize_Prefix(ref EnginePreset preset)
    {
        if (_activeGameplayBundle != null
            && Plugin.Instance?.KeepBlueMultiplierCircle.Value == true
            && preset != null
            && preset != EnginePreset.SoloTaps
            && !EnginePreset.Defaults.Contains(preset))
        {
            preset = EnginePreset.Default;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ComboMeter), nameof(ComboMeter.Initialize))]
    private static void ComboMeter_Initialize_Postfix(ComboMeter __instance)
    {
        ComboMeter_SetCombo_Postfix(__instance, 1, 1, 4);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ComboMeter), nameof(ComboMeter.SetCombo))]
    private static void ComboMeter_SetCombo_Postfix(ComboMeter __instance, int multiplier, int displayMultiplier, int maxMultiplier)
    {
        if (__instance == null || _activeGameplayBundle == null)
            return;

        bool keepBlue = Plugin.Instance?.KeepBlueMultiplierCircle.Value == true;
        bool eraColors = Plugin.Instance?.EraMatchedRailAndBarColors.Value == true;
        if (!keepBlue && !eraColors)
            return;

        try
        {
            if (ComboMeshField?.GetValue(__instance) is not MeshRenderer cm || cm == null || cm.material == null)
                return;
            if (!cm.material.HasProperty(MultiplierColorPropId))
                return;

            // TrackPlayer passes stats.ScoreMultiplier (already doubled during SP) as `multiplier`,
            // so check IsStarPowerActive directly from the owning BasePlayer's engine!
            int id = __instance.GetInstanceID();
            if (!ComboMeterPlayerCache.TryGetValue(id, out var bp) || bp == null)
            {
                bp = __instance.GetComponentInParent<BasePlayer>();
                ComboMeterPlayerCache[id] = bp;
            }

            bool spActive = bp?.BaseStats?.IsStarPowerActive == true
                || (maxMultiplier > 0 && multiplier > maxMultiplier);
            int baseMult = spActive && multiplier >= 2 ? multiplier / 2 : multiplier;

            Color col;
            if (eraColors)
            {
                col = GetEraMultiplierColor(_activeSpecificGameKey, IsActiveRockBand, baseMult, spActive);
            }
            else
            {
                // Keep classic blue circle (preventing YARG's red custom-engine tint)
                col = spActive
                    ? new Color(1.0f, 0.82f, 0.22f, 1f)
                    : DefaultBlueMult;
            }

            cm.material.SetColor(MultiplierColorPropId, col);
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    // Native TextNotifications text rewrite ("STAR POWER READY!" / "STARPOWER READY!" -> "OVERDRIVE READY!" / "BEATLEMANIA READY!")
    [HarmonyPrefix]
    [HarmonyPatch(typeof(TextNotifications), "ShowNextNotification")]
    private static void TextNotifications_ShowNextNotification_Prefix(TextNotifications __instance, ref string notificationText)
    {
        if (string.IsNullOrEmpty(notificationText)
            || _activeGameplayBundle == null
            || Plugin.Instance?.EraMatchedRailAndBarColors.Value != true)
        {
            return;
        }

        try
        {
            if (IsStarPowerReadyText(notificationText))
            {
                if (IsActiveRockBand)
                {
                    bool isBeatles = string.Equals(_activeSpecificGameKey, "Beatles", StringComparison.OrdinalIgnoreCase);
                    notificationText = isBeatles ? "BEATLEMANIA READY!" : "OVERDRIVE READY!";
                    var gold = GetEraAccentColor(_activeSpecificGameKey, isRockBand: true);
                    TextNotifSpColorField?.SetValue(__instance, gold);
                    if (TextNotifBgField?.GetValue(__instance) is Image bg && bg != null)
                        bg.color = gold;
                }
                else if (IsActiveStageTour)
                {
                    notificationText = "STAGE POWER READY!";
                    TextNotifSpColorField?.SetValue(__instance, StagePowerOrange);
                    if (TextNotifBgField?.GetValue(__instance) is Image bg && bg != null)
                        bg.color = StagePowerOrange;
                }
                else if (IsActiveGuitarHero)
                {
                    TextNotifSpColorField?.SetValue(__instance, GhActiveSpCyan);
                    if (TextNotifBgField?.GetValue(__instance) is Image bg && bg != null)
                        bg.color = GhActiveSpCyan;
                }
            }
        }
        catch
        {
            // Non-fatal
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(TextNotifications), "ShowNextNotification")]
    private static void TextNotifications_ShowNextNotification_Postfix(TextNotifications __instance)
    {
        if (__instance == null
            || _activeGameplayBundle == null
            || Plugin.Instance?.EraMatchedRailAndBarColors.Value != true)
        {
            return;
        }

        try
        {
            if (TextNotifTextField?.GetValue(__instance) is TextMeshProUGUI tmp && tmp != null && IsStarPowerReadyText(tmp.text))
            {
                if (IsActiveRockBand)
                {
                    bool isBeatles = string.Equals(_activeSpecificGameKey, "Beatles", StringComparison.OrdinalIgnoreCase);
                    tmp.text = isBeatles ? "BEATLEMANIA READY!" : "OVERDRIVE READY!";
                    if (TextNotifBgField?.GetValue(__instance) is Image bg && bg != null)
                        bg.color = GetEraAccentColor(_activeSpecificGameKey, isRockBand: true);
                }
                else if (IsActiveStageTour)
                {
                    tmp.text = "STAGE POWER READY!";
                    if (TextNotifBgField?.GetValue(__instance) is Image bg && bg != null)
                        bg.color = StagePowerOrange;
                }
                else if (IsActiveGuitarHero)
                {
                    if (TextNotifBgField?.GetValue(__instance) is Image bg && bg != null)
                        bg.color = GhActiveSpCyan;
                }
            }
        }
        catch
        {
            // Non-fatal
        }
    }

    private static bool IsStarPowerReadyText(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;
        return text.IndexOf("STAR POWER", StringComparison.OrdinalIgnoreCase) >= 0
            || text.IndexOf("STARPOWER", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    // Auto-repair broken/overlapping MIDI vocal phrase markers (e.g. Stage Tour converted charts where
    // stacked Note 105 events orphan 80-95% of real lyrics) live in memory without modifying notes.mid!
    [HarmonyPrefix]
    [HarmonyPatch(typeof(LyricBar), "OnChartLoaded")]
    private static void LyricBar_OnChartLoaded_Prefix(SongChart chart)
    {
        if (chart == null || chart.GlobalEvents == null || chart.GlobalEvents.Count == 0 || chart.Lyrics == null)
            return;

        try
        {
            const string lyricPrefix = "lyric ";
            var rawLyrics = new List<(double Time, uint Tick, string Text)>();
            var globals = chart.GlobalEvents;
            for (int i = 0; i < globals.Count; i++)
            {
                var ev = globals[i];
                if (ev == null || string.IsNullOrEmpty(ev.Text))
                    continue;
                if (ev.Text.StartsWith(lyricPrefix, StringComparison.Ordinal))
                {
                    string raw = ev.Text.Substring(lyricPrefix.Length).Trim();
                    if (raw.Length > 0 && raw != "+" && !raw.StartsWith("[", StringComparison.Ordinal))
                        rawLyrics.Add((ev.Time, ev.Tick, raw));
                }
            }

            if (rawLyrics.Count < 8)
                return;

            int parsedCount = 0;
            var existing = chart.Lyrics.Phrases;
            for (int i = 0; i < existing.Count; i++)
                parsedCount += existing[i]?.Lyrics?.Count ?? 0;

            // Only repair when >25% of real lyrics were dropped by broken phrase markers
            if (parsedCount >= rawLyrics.Count * 0.75)
                return;

            var parsed = new List<LyricEvent>(rawLyrics.Count);
            for (int i = 0; i < rawLyrics.Count; i++)
            {
                var (time, tick, raw) = rawLyrics[i];
                var flags = LyricSymbolFlags.None;
                if (raw.IndexOf('#') >= 0 || raw.IndexOf('^') >= 0 || raw.IndexOf('*') >= 0)
                    flags |= LyricSymbolFlags.NonPitched;

                // Strip control symbols first so e.g. "Mem-#" still detects trailing '-'
                string clean = raw
                    .Replace("#", "")
                    .Replace("^", "")
                    .Replace("*", "")
                    .Replace("$", "")
                    .Replace("%", "")
                    .Replace("/", "")
                    .Replace("+", "")
                    .Replace("§", " ")
                    .Replace("_", " ")
                    .Trim();

                if (clean.EndsWith("-", StringComparison.Ordinal))
                {
                    flags |= LyricSymbolFlags.JoinWithNext;
                    clean = clean.Substring(0, clean.Length - 1);
                }
                else if (clean.EndsWith("=", StringComparison.Ordinal))
                {
                    flags |= LyricSymbolFlags.HyphenateWithNext;
                    clean = clean.Substring(0, clean.Length - 1);
                }

                if (clean.Length == 0)
                    continue;

                parsed.Add(new LyricEvent(flags, clean, time, tick, false));
            }

            if (parsed.Count < 4)
                return;

            var rebuilt = new List<LyricsPhrase>();
            var cur = new List<LyricEvent>();
            for (int i = 0; i < parsed.Count; i++)
            {
                var item = parsed[i];
                if (cur.Count > 0)
                {
                    var prev = cur[cur.Count - 1];
                    double gap = item.Time - prev.Time;
                    bool midWord = prev.JoinOrHyphenateWithNext;

                    if (!midWord && (gap >= 1.35 || (cur.Count >= 7 && gap >= 0.45) || cur.Count >= 11))
                    {
                        AddRebuiltPhrase(rebuilt, cur, item.Time, item.Tick);
                        cur = new List<LyricEvent>();
                    }
                }
                cur.Add(item);
            }
            if (cur.Count > 0)
                AddRebuiltPhrase(rebuilt, cur, double.MaxValue, uint.MaxValue);

            if (rebuilt.Count > 0)
            {
                existing.Clear();
                existing.AddRange(rebuilt);
                if (Plugin.Instance?.LogStyleChanges.Value == true)
                {
                    Plugin.Log?.LogInfo(
                        $"[Lyrics] Repaired broken MIDI vocal phrases for '{GlobalVariables.State.CurrentSong?.Name}' (raw={parsed.Count}, was={parsedCount} -> rebuilt={rebuilt.Count} phrases).");
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"[Lyrics] Non-fatal lyric repair error: {ex.Message}");
        }
    }

    private static void AddRebuiltPhrase(List<LyricsPhrase> target, List<LyricEvent> lyrics, double nextStartTime, uint nextStartTick)
    {
        var first = lyrics[0];
        var last = lyrics[lyrics.Count - 1];
        double endTime = Math.Max(last.Time + 0.65, first.Time + 0.50);
        if (nextStartTime < double.MaxValue)
            endTime = Math.Min(endTime, Math.Max(last.Time + 0.15, nextStartTime - 0.05));
        double timeLen = Math.Max(0.25, endTime - first.Time);

        uint endTick = last.Tick + 240;
        if (nextStartTick < uint.MaxValue && endTick > nextStartTick)
            endTick = Math.Max(last.Tick + 1, nextStartTick);
        uint tickLen = endTick > first.Tick ? endTick - first.Tick : 1;

        target.Add(new LyricsPhrase(first.Time, timeLen, first.Tick, tickLen, lyrics));
    }

    // Auto-hide YARG's top-left SongInfoText intro banner when a per-song video plays
    [HarmonyPrefix]
    [HarmonyPatch(typeof(SongInfoText), "Start")]
    private static bool SongInfoText_Start_Prefix(SongInfoText __instance)
    {
        var plugin = Plugin.Instance;
        if (plugin == null || __instance == null)
            return true;

        var mode = plugin.HideSongInfoOnVideo.Value;
        if (mode == SongInfoVideoMode.Never)
            return true;

        var song = GlobalVariables.State.CurrentSong;
        if (song == null || !GameStyleCatalog.SongFolderHasVideo(song))
            return true;

        if (mode == SongInfoVideoMode.RockBandVideosOnly
            && !GameStyleCatalog.IsRockBandSong(song, GlobalVariables.State.CurrentCareer))
        {
            return true;
        }

        HideSongInfoImmediate(__instance, $"local song video detected for '{song.Name}' (Mode={mode})");
        return false;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(BackgroundManager), "LoadVideoBackground")]
    private static void BackgroundManager_LoadVideoBackground_Postfix(BackgroundManager __instance)
    {
        var plugin = Plugin.Instance;
        if (plugin == null || __instance == null)
            return;

        var mode = plugin.HideSongInfoOnVideo.Value;
        if (mode == SongInfoVideoMode.Never)
            return;

        try
        {
            if (BgSourceField != null && BgSourceField.GetValue(__instance) is VenueSource vs && vs != VenueSource.Song)
                return;

            var song = GlobalVariables.State.CurrentSong;
            if (mode == SongInfoVideoMode.RockBandVideosOnly
                && !GameStyleCatalog.IsRockBandSong(song, GlobalVariables.State.CurrentCareer))
            {
                return;
            }

            var songInfo = UnityEngine.Object.FindFirstObjectByType<SongInfoText>();
            if (songInfo != null && songInfo.gameObject.activeInHierarchy)
                HideSongInfoImmediate(songInfo, $"BackgroundManager loaded per-song video for '{song?.Name}'");
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"Error in LoadVideoBackground HUD hide hook: {ex.Message}");
        }
    }

    private static void HideSongInfoImmediate(SongInfoText songInfo, string reason)
    {
        try
        {
            if (SongInfoCanvasGroupField?.GetValue(songInfo) is CanvasGroup cg && cg != null)
                cg.alpha = 0f;
            songInfo.gameObject.SetActive(false);

            if (Plugin.Instance?.LogStyleChanges.Value == true)
                Plugin.Log.LogInfo($"[HUD] Auto-hid SongInfoText ({reason}).");
        }
        catch
        {
            // Non-fatal
        }
    }

    // Hide YARG Nightly's top-left "NIGHTLY" build tag watermark (live-toggleable via F1)
    [HarmonyPostfix]
    [HarmonyPatch(typeof(DevWatermark), "Start")]
    private static void DevWatermark_Start_Postfix(DevWatermark __instance)
    {
        _cachedDevWatermark = __instance;
        ApplyNightlyWatermarkVisibility();
    }

    internal static void ApplyNightlyWatermarkVisibility()
    {
        try
        {
            var wm = _cachedDevWatermark != null
                ? _cachedDevWatermark
                : UnityEngine.Object.FindFirstObjectByType<DevWatermark>(FindObjectsInactive.Include);
            if (wm == null)
                return;

            _cachedDevWatermark = wm;
            bool hide = Plugin.Instance?.HideNightlyWatermark?.Value ?? false;
            if (DevWatermarkTextField?.GetValue(wm) is TextMeshProUGUI tmp && tmp != null)
            {
                tmp.enabled = !hide;
                tmp.gameObject.SetActive(!hide);
            }
        }
        catch
        {
            // Non-fatal
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameManager), "OnDestroy")]
    private static void GameManager_OnDestroy_Postfix(GameManager __instance)
    {
        RestoreAutoDrumLaneSwitches();

        if (_activeGameplayBundle == null)
            return;

        _activeGameplayBundle = null;
        _activeSpecificGameKey = null;
        _inCreatePlayers = false;
        ComboMeterPlayerCache.Clear();

        try
        {
            var players = __instance?.YargPlayers;
            if (players != null)
            {
                foreach (var player in players)
                {
                    if (player != null && !player.IsReplay)
                        player.RefreshPresets();
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"Non-fatal error restoring player presets after gameplay: {ex.Message}");
        }
    }

    private static void ApplyAutoDrumLaneSwitch(GameManager gm, SongEntry song, Plugin plugin)
    {
        try
        {
            var players = gm.YargPlayers ?? PlayerContainer.Players;
            if (players == null || players.Count == 0)
                return;

            var detected = GameStyleCatalog.DetectStyle(song, GlobalVariables.State.CurrentCareer, careerOnly: false);
            bool isGhSong = detected is GameStyleId.GH1_2_80s or GameStyleId.GH3_Aerosmith or GameStyleId.GH_Modern;

            bool has5Lane = song.HasInstrument(Instrument.FiveLaneDrums);
            bool hasPro = song.HasInstrument(Instrument.ProDrums);
            bool has4Lane = song.HasInstrument(Instrument.FourLaneDrums);

            bool wantFiveLane = (isGhSong && has5Lane) || (!hasPro && !has4Lane && has5Lane);

            GameMode targetMode;
            Instrument targetInst;
            if (wantFiveLane)
            {
                targetMode = GameMode.FiveLaneDrums;
                targetInst = Instrument.FiveLaneDrums;
            }
            else
            {
                targetMode = GameMode.FourLaneDrums;
                targetInst = plugin.PreferredFourLaneDrumMode.Value == FourLaneDrumTarget.ProDrums && hasPro
                    ? Instrument.ProDrums
                    : (has4Lane ? Instrument.FourLaneDrums : Instrument.ProDrums);
            }

            if (!song.HasInstrument(targetInst))
                return;

            for (int i = 0; i < players.Count; i++)
            {
                var player = players[i];
                if (player == null || player.IsReplay || player.SittingOut || player.Profile == null)
                    continue;

                var prof = player.Profile;
                bool isDrumPlayer = prof.GameMode == GameMode.FourLaneDrums
                    || prof.GameMode == GameMode.FiveLaneDrums
                    || prof.CurrentInstrument == Instrument.FourLaneDrums
                    || prof.CurrentInstrument == Instrument.ProDrums
                    || prof.CurrentInstrument == Instrument.FiveLaneDrums;
                if (!isDrumPlayer)
                    continue;

                if (prof.GameMode == targetMode && prof.CurrentInstrument == targetInst)
                    continue;

                if (player.DeviceInfo == null || !player.DeviceInfo.HasGameplayBindingsForMode(targetMode))
                {
                    Plugin.Log?.LogInfo($"[AutoDrums] Skipped switching '{prof.Name}' to {targetMode} for '{song.Name}' — no {targetMode} bindings mapped on this profile yet.");
                    continue;
                }

                var origMode = prof.GameMode;
                var origInst = prof.CurrentInstrument;
                SwappedDrumPlayers.Add((player, origMode, origInst));

                prof.GameMode = targetMode;
                prof.CurrentInstrument = targetInst;
                player.DeviceInfo.RefreshGameMode();
                player.RefreshPresets();

                if (plugin.LogStyleChanges.Value)
                {
                    Plugin.Log?.LogInfo(
                        $"[AutoDrums] Switched '{prof.Name}' {origMode}/{origInst} -> {targetMode}/{targetInst} for '{song.Name}' (GH={isGhSong}).");
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"AutoDrumLaneSwitch error: {ex.Message}");
        }
    }

    private static void RestoreAutoDrumLaneSwitches()
    {
        if (SwappedDrumPlayers.Count == 0)
            return;

        for (int i = 0; i < SwappedDrumPlayers.Count; i++)
        {
            var (player, origMode, origInst) = SwappedDrumPlayers[i];
            if (player == null || player.Profile == null)
                continue;

            try
            {
                player.Profile.GameMode = origMode;
                player.Profile.CurrentInstrument = origInst;
                player.DeviceInfo?.RefreshGameMode();
                player.RefreshPresets();
            }
            catch
            {
                // Ignore teardown races
            }
        }
        SwappedDrumPlayers.Clear();
    }

    // Pure native era color helpers (zero external images!)
    private static Color GetEraAccentColor(string key, bool isRockBand)
    {
        if (string.Equals(key, "StageTour", StringComparison.OrdinalIgnoreCase))
            return StagePowerOrange;
        if (!isRockBand)
            return GhActiveSpCyan;

        return key switch
        {
            "Beatles" => new Color(1.00f, 0.90f, 0.56f, 1f),
            "GreenDay" => new Color(0.78f, 1.00f, 0.32f, 1f),
            "Lego" => new Color(1.00f, 0.87f, 0.19f, 1f),
            _ => new Color(1.00f, 0.82f, 0.20f, 1f),
        };
    }

    private static void GetEraRailColors(string key, bool isRockBand, out Color normal, out Color groove, out Color active)
    {
        if (string.Equals(key, "StageTour", StringComparison.OrdinalIgnoreCase))
        {
            normal = new Color(0.70f, 0.68f, 0.78f, 1f);
            groove = new Color(0.68f, 0.38f, 0.96f, 1f);
            active = StagePowerOrange;
            return;
        }
        if (!isRockBand)
        {
            normal = new Color(0.68f, 0.72f, 0.78f, 1f);
            groove = new Color(0.32f, 0.78f, 1.00f, 1f);
            active = GhActiveSpCyan;
            return;
        }

        switch (key)
        {
            case "Beatles":
                normal = new Color(0.80f, 0.72f, 0.55f, 1f);
                groove = new Color(0.45f, 0.77f, 0.60f, 1f);
                active = new Color(1.00f, 0.91f, 0.59f, 1f);
                break;
            case "GreenDay":
                normal = new Color(0.60f, 0.66f, 0.62f, 1f);
                groove = new Color(0.22f, 0.85f, 0.47f, 1f);
                active = new Color(0.78f, 1.00f, 0.32f, 1f);
                break;
            default:
                normal = new Color(0.74f, 0.77f, 0.82f, 1f);
                groove = new Color(0.16f, 0.56f, 1.00f, 1f);
                active = new Color(1.00f, 0.82f, 0.20f, 1f);
                break;
        }
    }

    private static void GetEraBarColors(string key, bool isRockBand, out Color mainCol, out Color flowCol, out Color pulseCol)
    {
        if (string.Equals(key, "StageTour", StringComparison.OrdinalIgnoreCase))
        {
            mainCol = new Color(1.00f, 0.44f, 0.04f, 1f);
            flowCol = new Color(1.00f, 0.76f, 0.24f, 1f);
            pulseCol = new Color(4.00f, 2.10f, 0.40f, 1f);
            return;
        }
        if (!isRockBand)
        {
            mainCol = new Color(0.06f, 0.82f, 1.00f, 1f);
            flowCol = new Color(0.55f, 0.96f, 1.00f, 1f);
            pulseCol = new Color(0.90f, 3.20f, 4.00f, 1f);
            return;
        }

        switch (key)
        {
            case "Beatles":
                mainCol = new Color(0.96f, 0.79f, 0.36f, 1f);
                flowCol = new Color(1.00f, 0.96f, 0.74f, 1f);
                pulseCol = new Color(3.40f, 3.00f, 1.80f, 1f);
                break;
            case "GreenDay":
                mainCol = new Color(0.71f, 1.00f, 0.18f, 1f);
                flowCol = new Color(0.93f, 1.00f, 0.54f, 1f);
                pulseCol = new Color(2.80f, 3.80f, 1.00f, 1f);
                break;
            default:
                mainCol = new Color(1.00f, 0.72f, 0.08f, 1f);
                flowCol = new Color(1.00f, 0.91f, 0.36f, 1f);
                pulseCol = new Color(3.80f, 2.90f, 1.00f, 1f);
                break;
        }
    }

    private static Color GetEraMultiplierColor(string key, bool isRockBand, int baseMult, bool spActive)
    {
        if (string.Equals(key, "StageTour", StringComparison.OrdinalIgnoreCase))
        {
            if (spActive)
                return new Color(1.00f, 0.86f, 0.20f, 1f); // Golden-Yellow during active Stage Power
            return baseMult switch
            {
                <= 1 => new Color(0.16f, 0.86f, 0.30f, 1f), // 1x Green
                2 => new Color(0.95f, 0.18f, 0.18f, 1f),    // 2x Red
                3 or 4 => new Color(0.12f, 0.68f, 1.00f, 1f), // 3x & 4x Blue
                _ => new Color(0.16f, 0.82f, 1.00f, 1f),    // 5x/6x Bass Groove Cyan-Blue
            };
        }
        if (!isRockBand)
        {
            if (spActive)
                return GhActiveSpCyan;
            return baseMult switch
            {
                <= 1 => new Color(0.36f, 0.42f, 0.50f, 1f),
                2 => new Color(0.92f, 0.76f, 0.16f, 1f),
                3 => new Color(0.18f, 0.80f, 0.34f, 1f),
                4 => new Color(0.86f, 0.24f, 0.84f, 1f),
                _ => GhActiveSpCyan,
            };
        }

        if (spActive)
            return GetEraAccentColor(key, isRockBand: true);

        if (baseMult >= 5)
            return new Color(0.18f, 0.78f, 1.00f, 1f); // Bass Groove

        bool progressive = string.Equals(key, "RB3", StringComparison.OrdinalIgnoreCase)
            || string.Equals(key, "RB4", StringComparison.OrdinalIgnoreCase);

        if (!progressive)
            return baseMult <= 1 ? new Color(0.32f, 0.38f, 0.46f, 1f) : new Color(0.08f, 0.48f, 0.94f, 1f);

        return baseMult switch
        {
            <= 1 => new Color(0.35f, 0.40f, 0.47f, 1f),
            2 => new Color(0.91f, 0.55f, 0.09f, 1f),
            3 => new Color(0.10f, 0.73f, 0.45f, 1f),
            4 => new Color(0.11f, 0.51f, 1.00f, 1f),
            _ => new Color(0.18f, 0.78f, 1.00f, 1f),
        };
    }
}
