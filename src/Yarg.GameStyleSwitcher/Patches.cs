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
using YARG.Themes;
using YARG.Venue;

namespace Yarg.GameStyleSwitcher;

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

    // HUD skinning reflection handles (Tier 1: Stars, ScoreBox, SoloBox, FailMeter)
    private static readonly FieldInfo StarProgressField = AccessTools.Field(typeof(StarDisplay), "_starProgress");
    private static readonly FieldInfo StarCompletedField = AccessTools.Field(typeof(StarDisplay), "_completedStar");
    private static readonly FieldInfo StarCompletedGoldField = AccessTools.Field(typeof(StarDisplay), "_completedGold");
    private static readonly FieldInfo StarGoldProgressField = AccessTools.Field(typeof(StarDisplay), "_goldProgress");
    private static readonly FieldInfo StarWhiteField = AccessTools.Field(typeof(StarDisplay), "_white");

    private static readonly FieldInfo ScoreBgField = AccessTools.Field(typeof(ScoreBox), "_backgroundImage");
    private static readonly FieldInfo ScoreOverlayField = AccessTools.Field(typeof(ScoreBox), "_overlayImage");

    private static readonly FieldInfo SoloNormalField = AccessTools.Field(typeof(SoloBox), "_soloSpriteNormal");
    private static readonly FieldInfo SoloPerfectField = AccessTools.Field(typeof(SoloBox), "_soloSpritePerfect");
    private static readonly FieldInfo SoloMessyField = AccessTools.Field(typeof(SoloBox), "_soloSpriteMessy");

    private static readonly FieldInfo FailBandSliderField = AccessTools.Field(typeof(FailMeter), "_bandSlider");
    private static readonly FieldInfo FailFillImageField = AccessTools.Field(typeof(FailMeter), "_fillImage");
    private static readonly FieldInfo FailSpGlowField = AccessTools.Field(typeof(FailMeter), "_meterSpGlow");
    private static readonly FieldInfo FailPlayerSlidersField = AccessTools.Field(typeof(FailMeter), "_playerSliders");
    private static readonly FieldInfo FailPlayersListField = AccessTools.Field(typeof(FailMeter), "_players");
    private static readonly FieldInfo FailSpActiveField = AccessTools.Field(typeof(FailMeter), "_sp");
    private static readonly FieldInfo FailMeterContainerField = AccessTools.Field(typeof(FailMeter), "_meterContainer");

    // Authentic Rock Band & Guitar Hero live FX reflection handles (3D rails, 3D lightning, Overdrive bar, ComboMeter, TextNotifications, StarScoreDisplay)
    private static readonly FieldInfo TrackMeshField = AccessTools.Field(typeof(TrackMaterial), "_trackMesh");
    private static readonly FieldInfo TrackTrimMaterialsField = AccessTools.Field(typeof(TrackMaterial), "_trimMaterials");
    private static readonly FieldInfo TrackGrooveStateField = AccessTools.Field(typeof(TrackMaterial), "_grooveState");
    private static readonly FieldInfo StarpowerBarRendererField = AccessTools.Field(typeof(StarpowerBar), "_starpowerBar");
    private static readonly FieldInfo ComboMeshField = AccessTools.Field(typeof(ComboMeter), "_comboMesh");
    private static readonly FieldInfo ComboMultiplierTextField = AccessTools.Field(typeof(ComboMeter), "_multiplierText");
    private static readonly FieldInfo TextNotifBgField = AccessTools.Field(typeof(TextNotifications), "_notificationBackground");
    private static readonly FieldInfo TextNotifTextField = AccessTools.Field(typeof(TextNotifications), "_text");
    private static readonly MethodInfo TextNotifForceResetMethod = AccessTools.Method(typeof(TextNotifications), "ForceReset");
    private static readonly FieldInfo ScoreTextField = AccessTools.Field(typeof(ScoreBox), "_scoreText");
    private static readonly FieldInfo ScoreBandComboTextField = AccessTools.Field(typeof(ScoreBox), "_bandComboText");
    private static readonly FieldInfo StarScoreCurrentField = AccessTools.Field(typeof(StarScoreDisplay), "_currentStar");
    private static readonly FieldInfo StarScoreGoldField = AccessTools.Field(typeof(StarScoreDisplay), "_isGoldAchieved");
    private static readonly FieldInfo FretTopColorField = AccessTools.Field(typeof(Fret), "_originalUnityTopColor");

    private static readonly int BaseColorPropId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorPropId = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorPropId = Shader.PropertyToID("_EmissionColor");
    private static readonly int EmissionFloatPropId = Shader.PropertyToID("_EMISSION");
    private static readonly int MainColorPropId = Shader.PropertyToID("_MainColor");
    private static readonly int FlowColorPropId = Shader.PropertyToID("_FlowColor");
    private static readonly int PulseColorPropId = Shader.PropertyToID("_PulseColor");
    private static readonly int MultiplierColorPropId = Shader.PropertyToID("_MultiplierColor");

    private static readonly Dictionary<int, int> LastComboDisplayMult = new();
    private static readonly Dictionary<int, bool> LastStarpowerBarActive = new();
    private static readonly List<(Image Img, Color BaseColor)> ActiveFailMedallionRings = new();
    private static readonly List<Image> ActiveFailMedallionGlows = new();
    private static readonly List<(Slider Slider, Image FillImg)> ActiveCustomFillMeters = new();
    private static readonly List<(YargPlayer Player, GameMode OrigMode, Instrument OrigInst)> SwappedDrumPlayers = new();
    private static bool _anyStarpowerActiveCache;
    private static int _lastStarCount = -1;
    private static bool _lastGoldAchieved;

    // Reflection handles for authentic Guitar Hero active Star Power cyan note tinting
    private static readonly PropertyInfo GuitarPlayerProp = AccessTools.Property(typeof(FiveFretGuitarNoteElement), "Player");
    private static readonly PropertyInfo GuitarNoteRefProp = AccessTools.Property(typeof(FiveFretGuitarNoteElement), "NoteRef");
    private static readonly PropertyInfo GuitarSustainStateProp = AccessTools.Property(typeof(FiveFretGuitarNoteElement), "SustainState");
    private static readonly FieldInfo GuitarNoteGroupField = AccessTools.Field(typeof(FiveFretGuitarNoteElement), "NoteGroup");
    private static readonly FieldInfo GuitarSustainLineField = AccessTools.Field(typeof(FiveFretGuitarNoteElement), "_sustainLine");

    private static readonly PropertyInfo DrumPlayerProp = AccessTools.Property(typeof(FourLaneDrumsNoteElement), "Player");
    private static readonly PropertyInfo DrumNoteRefProp = AccessTools.Property(typeof(FourLaneDrumsNoteElement), "NoteRef");
    private static readonly FieldInfo DrumNoteGroupField = AccessTools.Field(typeof(FourLaneDrumsNoteElement), "NoteGroup");

    private static readonly UnityEngine.Color GhActiveSpCyan = new(0.08f, 0.91f, 1.0f, 1.0f);
    private static readonly UnityEngine.Color GhActiveSpMetal = new(0.60f, 0.96f, 1.0f, 1.0f);

    private static bool _inCreatePlayers;
    private static StyleBundle _activeGameplayBundle;
    private static string _activeSpecificGameKey;
    private static GameManager _activeGameManager;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameManager), "CreatePlayers")]
    private static void GameManager_CreatePlayers_Prefix(GameManager __instance)
    {
        _inCreatePlayers = false;
        _activeGameplayBundle = null;
        _activeSpecificGameKey = null;
        _activeGameManager = __instance;
        LastComboDisplayMult.Clear();
        LastStarpowerBarActive.Clear();
        ActiveFailMedallionRings.Clear();
        ActiveFailMedallionGlows.Clear();
        ActiveCustomFillMeters.Clear();
        SwappedDrumPlayers.Clear();
        _anyStarpowerActiveCache = false;
        _lastStarCount = -1;
        _lastGoldAchieved = false;
        RockBandOverlayFx.DestroyActive();
        GuitarHeroOverlayFx.DestroyActive();

        var plugin = Plugin.Instance;
        if (plugin == null)
            return;

        if (__instance == null || __instance.IsReplay)
            return;

        var song = __instance.Song ?? GlobalVariables.State.CurrentSong;
        var career = GlobalVariables.State.CurrentCareer;

        // Works in BOTH Quickplay and Career Mode independently of SwitchScope!
        if (plugin.AutoSwitchDrumLanes.Value && song != null)
        {
            ApplyAutoDrumLaneSwitch(__instance, song, plugin);
        }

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

            // Spawn Guitar Hero overlay HUD + crackling lightning controller if applicable
            var ghTheme = ResolveActiveGhTheme();
            if (ghTheme != null)
                GuitarHeroOverlayFx.EnsureForCurrentSong(ghTheme, __instance);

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

                bool loadedCustomTexture = false;
                if (plugin.EnableCustomHighwayTextures.Value && !string.IsNullOrEmpty(_activeSpecificGameKey))
                {
                    var inst = __instance.Profile?.CurrentInstrument ?? Instrument.FiveFretGuitar;
                    highway = GameStyleCatalog.TryBuildTexturedHighway(
                        highway,
                        _activeSpecificGameKey,
                        inst,
                        plugin.MultiHighwayMode.Value,
                        plugin.AuthenticHighwayTransparency.Value,
                        out string texLabel);

                    if (texLabel != null)
                    {
                        loadedCustomTexture = true;
                        if (plugin.LogStyleChanges.Value)
                            Plugin.Log.LogInfo($"[Highway] Loaded custom texture '{texLabel}' for instrument {inst} (AuthenticTransparency={plugin.AuthenticHighwayTransparency.Value}, Cam={camera.Name}).");
                    }
                }

                if (!loadedCustomTexture && !string.IsNullOrEmpty(_activeSpecificGameKey))
                {
                    highway = GameStyleCatalog.ApplyHighwayTransparency(
                        highway,
                        _activeSpecificGameKey,
                        plugin.AuthenticHighwayTransparency.Value);
                }

                SetThemePreset?.Invoke(__instance, new object[] { theme });
                SetCameraPreset?.Invoke(__instance, new object[] { camera });
                SetColorProfile?.Invoke(__instance, new object[] { colors });
                SetHighwayPreset?.Invoke(__instance, new object[] { highway });
            }

            if (plugin.SwitchEngineTiming.Value)
            {
                var engine = _activeGameplayBundle.Id == GameStyleId.RB4
                    ? GameStyleCatalog.ResolveRb4EngineFallback(_activeGameplayBundle.Engine)
                    : _activeGameplayBundle.Engine;

                SetEnginePreset?.Invoke(__instance, new object[] { engine });
            }

            if (plugin.SwitchRockMeterDifficulty.Value)
            {
                var rockMeter = GameStyleCatalog.ResolveRockMeterPreset(_activeSpecificGameKey, _activeGameplayBundle.Id);
                SetRockMeterPreset?.Invoke(__instance, new object[] { rockMeter });
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogError($"Failed to apply game style '{_activeGameplayBundle.DisplayName}': {ex}");
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(ComboMeter), nameof(ComboMeter.Initialize))]
    private static void ComboMeter_Initialize_Prefix(ref EnginePreset preset)
    {
        // YARG intentionally colors the multiplier circle red for any non-default EnginePreset.
        // Keep the classic blue color when our mod swaps in an authentic era engine.
        if (_activeGameplayBundle != null
            && Plugin.Instance?.KeepBlueMultiplierCircle.Value == true
            && preset != null
            && preset != EnginePreset.SoloTaps
            && !EnginePreset.Defaults.Contains(preset))
        {
            preset = EnginePreset.Default;
        }
    }

    // Authentic Guitar Hero Star Power: tint ALL active notes + sustain tails electric cyan blue while SP is active!
    [HarmonyPostfix]
    [HarmonyPatch(typeof(FiveFretGuitarNoteElement), "UpdateColor")]
    private static void FiveFretGuitarNoteElement_UpdateColor_Postfix(FiveFretGuitarNoteElement __instance)
    {
        if (__instance == null
            || _activeGameplayBundle == null
            || !_activeGameplayBundle.UseGuitarHeroColors
            || Plugin.Instance?.CyanNotesDuringStarPower.Value != true)
        {
            return;
        }

        try
        {
            var player = GuitarPlayerProp?.GetValue(__instance) as FiveFretGuitarPlayer;
            if (player == null || player.Engine == null || !player.Engine.EngineStats.IsStarPowerActive)
                return;

            var note = GuitarNoteRefProp?.GetValue(__instance) as GuitarNote;
            if (note == null || note.WasMissed)
                return;

            if (GuitarNoteGroupField?.GetValue(__instance) is NoteGroup ng && ng != null)
            {
                ng.SetColorWithEmission(GhActiveSpCyan, GhActiveSpCyan);
                ng.SetMetalColor(GhActiveSpMetal);
            }

            if (note.IsSustain && GuitarSustainLineField?.GetValue(__instance) is SustainLine sl && sl != null)
            {
                var state = (SustainState)(GuitarSustainStateProp?.GetValue(__instance) ?? SustainState.Waiting);
                sl.SetState(state, GhActiveSpCyan);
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
            || !_activeGameplayBundle.UseGuitarHeroColors
            || Plugin.Instance?.CyanNotesDuringStarPower.Value != true)
        {
            return;
        }

        try
        {
            var player = DrumPlayerProp?.GetValue(__instance) as DrumsPlayer;
            if (player == null || player.Engine == null || !player.Engine.EngineStats.IsStarPowerActive)
                return;

            var note = DrumNoteRefProp?.GetValue(__instance) as DrumNote;
            if (note == null || note.WasMissed)
                return;

            if (DrumNoteGroupField?.GetValue(__instance) is NoteGroup ng && ng != null)
            {
                ng.SetColorWithEmission(GhActiveSpCyan, GhActiveSpCyan);
                ng.SetMetalColor(GhActiveSpMetal);
            }
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameManager), "OnDestroy")]
    private static void GameManager_OnDestroy_Postfix(GameManager __instance)
    {
        // Always restore any auto-switched 4-lane / 5-lane drum players cleanly!
        RestoreAutoDrumLaneSwitches();

        if (_activeGameplayBundle == null)
            return;

        _activeGameplayBundle = null;
        _activeSpecificGameKey = null;
        _activeGameManager = null;
        _inCreatePlayers = false;
        LastComboDisplayMult.Clear();
        LastStarpowerBarActive.Clear();
        ActiveFailMedallionRings.Clear();
        ActiveFailMedallionGlows.Clear();
        ActiveCustomFillMeters.Clear();
        _anyStarpowerActiveCache = false;
        _lastStarCount = -1;
        _lastGoldAchieved = false;
        RockBandOverlayFx.DestroyActive();
        GuitarHeroOverlayFx.DestroyActive();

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
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to toggle DevWatermark visibility: {ex.Message}");
        }
    }

    // Auto-hide YARG's SongInfoText intro banner when a per-song video plays (zero flicker)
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
            if (BgSourceField != null)
            {
                var sourceObj = BgSourceField.GetValue(__instance);
                if (sourceObj is VenueSource vs && vs != VenueSource.Song)
                    return;
            }

            var song = GlobalVariables.State.CurrentSong;
            if (mode == SongInfoVideoMode.RockBandVideosOnly
                && !GameStyleCatalog.IsRockBandSong(song, GlobalVariables.State.CurrentCareer))
            {
                return;
            }

            var songInfo = UnityEngine.Object.FindFirstObjectByType<SongInfoText>();
            if (songInfo != null && songInfo.gameObject.activeInHierarchy)
            {
                HideSongInfoImmediate(songInfo, $"BackgroundManager loaded per-song video for '{song?.Name}'");
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"Error in LoadVideoBackground HUD hide hook: {ex.Message}");
        }
    }

    private static string ResolveCurrentHudGameKey()
    {
        var plugin = Plugin.Instance;
        if (plugin == null || !plugin.EnableStyleSwitching.Value || !plugin.EnableCustomHudSkins.Value)
            return null;

        if (!string.IsNullOrEmpty(_activeSpecificGameKey))
            return _activeSpecificGameKey;

        var song = GlobalVariables.State.CurrentSong;
        var career = GlobalVariables.State.CurrentCareer;
        bool careerOnly = plugin.Scope.Value == SwitchScope.CareerOnly;
        var styleId = GameStyleCatalog.DetectStyle(song, career, careerOnly);
        if (styleId == GameStyleId.None)
            return null;

        return GameStyleCatalog.DetectSpecificGameFolderKey(song, career, styleId);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(StarDisplay), "Awake")]
    private static void StarDisplay_Awake_Postfix(StarDisplay __instance)
    {
        if (__instance == null)
            return;

        string key = ResolveCurrentHudGameKey();
        if (string.IsNullOrEmpty(key))
            return;

        try
        {
            var empty = HudSkinManager.TryLoadSprite(key, "star_empty.png", Vector4.zero);
            var prog = HudSkinManager.TryLoadSprite(key, "star_progress.png", Vector4.zero);
            var filled = HudSkinManager.TryLoadSprite(key, "star_filled.png", Vector4.zero);
            var gold = HudSkinManager.TryLoadSprite(key, "star_gold.png", Vector4.zero);

            if (empty != null && __instance.TryGetComponent<Image>(out var rootImg))
                rootImg.sprite = empty;
            if (prog != null && StarProgressField?.GetValue(__instance) is Image pImg && pImg != null)
                pImg.sprite = prog;
            if (filled != null && StarCompletedField?.GetValue(__instance) is Image cImg && cImg != null)
                cImg.sprite = filled;
            if (filled != null && StarWhiteField?.GetValue(__instance) is Image wImg && wImg != null)
                wImg.sprite = filled;
            if (gold != null && StarCompletedGoldField?.GetValue(__instance) is Image cgImg && cgImg != null)
                cgImg.sprite = gold;
            if (gold != null && StarGoldProgressField?.GetValue(__instance) is Image gpImg && gpImg != null)
                gpImg.sprite = gold;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"StarDisplay skinning error ({key}): {ex.Message}");
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ScoreBox), "Start")]
    private static void ScoreBox_Start_Postfix(ScoreBox __instance)
    {
        if (__instance == null)
            return;

        // Apply per-game Band Streak visibility & GH native HUD styling
        try
        {
            if (_activeGameplayBundle != null && Plugin.Instance?.EnableStyleSwitching.Value == true)
            {
                if (Plugin.Instance.SwitchBandStreakMode.Value
                    && ScoreBandComboObjectField?.GetValue(__instance) is GameObject bandComboObj
                    && bandComboObj != null)
                {
                    var bandCombo = GameStyleCatalog.ResolveBandComboType(_activeSpecificGameKey, _activeGameplayBundle.Id);
                    bandComboObj.SetActive(bandCombo != BandComboType.Off);
                }

                var ghTheme = ResolveActiveGhTheme();
                if (ghTheme != null)
                {
                    GuitarHeroOverlayFx.EnsureForCurrentSong(ghTheme, _activeGameManager);

                    // Style YARG's native ScoreBox digits in era-authentic GH colors & bold condensed rock numerals!
                    var counterFont = HudSkinManager.TryLoadFont(_activeSpecificGameKey, "gh_counter.ttf")
                        ?? HudSkinManager.TryLoadFont("GH3", "gh_counter.ttf");

                    if (ScoreTextField?.GetValue(__instance) is TextMeshProUGUI scTmp && scTmp != null)
                    {
                        scTmp.color = ghTheme.ScoreDigits;
                        if (counterFont != null)
                            scTmp.font = counterFont;
                    }
                    if (ScoreBandComboTextField?.GetValue(__instance) is TextMeshProUGUI bcTmp && bcTmp != null)
                    {
                        bcTmp.color = Color.Lerp(Color.white, ghTheme.ScoreDigits, 0.35f);
                        if (counterFont != null)
                            bcTmp.font = counterFont;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"ScoreBox era styling error: {ex.Message}");
        }

        string key = ResolveCurrentHudGameKey();
        if (string.IsNullOrEmpty(key))
            return;

        // Apply era-authentic Rock Band score typography (RB1/RB2 geometric Chakra Petch, LEGO bold Poppins, RB3 Rajdhani, RB4 Exo/Chakra)
        try
        {
            if (ResolveActiveRbTheme() != null && ScoreTextField?.GetValue(__instance) is TextMeshProUGUI rbScoreTmp && rbScoreTmp != null)
            {
                var rbFont = HudSkinManager.TryLoadFont(key, "rb_score.ttf");
                if (rbFont != null)
                {
                    rbScoreTmp.font = rbFont;
                    rbScoreTmp.characterSpacing = string.Equals(key, "RB1", StringComparison.OrdinalIgnoreCase) ? 2.5f : 1.0f;
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"RB ScoreBox font styling error ({key}): {ex.Message}");
        }

        try
        {
            bool useSimpleScore = ResolveActiveRbTheme() != null;
            var border = useSimpleScore ? Vector4.zero : new Vector4(16f, 12f, 16f, 12f);
            var bg = HudSkinManager.TryLoadSprite(key, "score_bg.png", border);
            var ov = HudSkinManager.TryLoadSprite(key, "score_overlay.png", border);

            if (bg != null && ScoreBgField?.GetValue(__instance) is Image bgImg && bgImg != null)
            {
                bgImg.sprite = bg;
                bgImg.type = useSimpleScore ? Image.Type.Simple : Image.Type.Sliced;
            }
            if (ov != null && ScoreOverlayField?.GetValue(__instance) is Image ovImg && ovImg != null)
            {
                ovImg.sprite = ov;
                ovImg.type = useSimpleScore ? Image.Type.Simple : Image.Type.Sliced;
            }
            if (ScoreTextField?.GetValue(__instance) is TextMeshProUGUI scoreTmp && scoreTmp != null)
            {
                RockBandOverlayFx.TryRegisterFont(scoreTmp.font);
            }
            if ((bg != null || ov != null) && Plugin.Instance?.LogStyleChanges.Value == true)
                Plugin.Log.LogInfo($"[HUD] Applied '{key}' ScoreBox/Star/Solo/RockMeter HUD skin.");

            var rbTheme = ResolveActiveRbTheme();
            if (rbTheme != null)
                RockBandOverlayFx.EnsureForCurrentSong(rbTheme);
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"ScoreBox skinning error ({key}): {ex.Message}");
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(SoloBox), nameof(SoloBox.StartSolo))]
    private static void SoloBox_StartSolo_Prefix(SoloBox __instance)
    {
        if (__instance == null)
            return;

        string key = ResolveCurrentHudGameKey();
        if (string.IsNullOrEmpty(key))
            return;

        try
        {
            var border = new Vector4(24f, 24f, 24f, 24f);
            var sNorm = HudSkinManager.TryLoadSprite(key, "solo_normal.png", border);
            var sPerf = HudSkinManager.TryLoadSprite(key, "solo_perfect.png", border);
            var sMess = HudSkinManager.TryLoadSprite(key, "solo_messy.png", border);

            if (sNorm != null) SoloNormalField?.SetValue(__instance, sNorm);
            if (sPerf != null) SoloPerfectField?.SetValue(__instance, sPerf);
            if (sMess != null) SoloMessyField?.SetValue(__instance, sMess);
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"SoloBox skinning error ({key}): {ex.Message}");
        }
    }

    // Reposition YARG's own native ScoreDisplay (lower-left) and FailMeter (right flank) on Guitar Hero single-player!
    // Runs right after DraggableHudElement.OnSongStarted so it cleanly overrides layout for this song only without saving to disk.
    [HarmonyPostfix]
    [HarmonyPatch(typeof(DraggableHudElement), "OnSongStarted")]
    private static void DraggableHudElement_OnSongStarted_Postfix(DraggableHudElement __instance)
    {
        if (__instance == null)
            return;

        var ghTheme = ResolveActiveGhTheme();
        if (ghTheme == null || Plugin.Instance?.RepositionHudForGuitarHero.Value != true || !IsSinglePlayerGameplay())
            return;

        try
        {
            var rt = __instance.RectTransform ?? __instance.GetComponent<RectTransform>();
            if (rt == null)
                return;

            bool isScore = __instance.GetComponentInChildren<ScoreBox>(true) != null
                || __instance.gameObject.name.IndexOf("Score", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isFail = __instance.GetComponentInChildren<FailMeter>(true) != null
                || __instance.gameObject.name.IndexOf("Fail", StringComparison.OrdinalIgnoreCase) >= 0
                || __instance.gameObject.name.IndexOf("Rock", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isScore)
            {
                // Guitar Hero iconic lower-left flank: Score + 5 GH Stars + Note Streak bar!
                rt.anchorMin = new Vector2(0.035f, 0.27f);
                rt.anchorMax = new Vector2(0.035f, 0.27f);
                rt.pivot = new Vector2(0f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
            }
            else if (isFail)
            {
                // Guitar Hero iconic right flank: GH-skinned vertical Rock Meter + glowing cyan SP aura!
                rt.anchorMin = new Vector2(0.885f, 0.44f);
                rt.anchorMax = new Vector2(0.885f, 0.44f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"GH HUD reposition error: {ex.Message}");
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FailMeter), nameof(FailMeter.Initialize))]
    private static void FailMeter_Initialize_Postfix(FailMeter __instance)
    {
        if (__instance == null)
            return;

        var ghTheme = ResolveActiveGhTheme();
        if (ghTheme != null)
            GuitarHeroOverlayFx.EnsureForCurrentSong(ghTheme, _activeGameManager);

        string key = ResolveCurrentHudGameKey();
        if (string.IsNullOrEmpty(key))
            return;

        try
        {
            bool isLegoMeter = string.Equals(key, "Lego", StringComparison.OrdinalIgnoreCase);
            var failBorder = isLegoMeter ? Vector4.zero : new Vector4(10f, 24f, 10f, 24f);
            var frame = HudSkinManager.TryLoadSprite(key, "fail_frame.png", failBorder);
            var bgSprite = HudSkinManager.TryLoadSprite(key, "fail_bg.png", failBorder);
            var customFill = HudSkinManager.TryLoadSprite(key, "fail_fill.png", Vector4.zero);
            var lens = HudSkinManager.TryLoadSprite(key, "fail_lens.png", failBorder);

            var slider = FailBandSliderField?.GetValue(__instance) as Slider;
            var fillImg = FailFillImageField?.GetValue(__instance) as Image;
            if (slider != null)
            {
                if (isLegoMeter || customFill != null)
                {
                    var spGlowImg = FailSpGlowField?.GetValue(__instance) as Image;
                    var pSlidersCheck = FailPlayerSlidersField?.GetValue(__instance) as Slider[];

                    // Scale _bandSlider horizontally so LEGO Rock Band's tall rectangular brick has authentic width!
                    if (isLegoMeter)
                        slider.transform.localScale = new Vector3(1.80f, 1.0f, 1.0f);

                    var masks = slider.GetComponentsInChildren<Mask>(true);
                    for (int m = 0; m < masks.Length; m++)
                    {
                        if (masks[m] != null)
                            masks[m].enabled = false;
                    }

                    // Wire official vertical LEGO CrowdMeter_Stud.png onto fillImg with Image.Type.Filled (Vertical)
                    // so the 10 beveled LEGO brick segments reveal cleanly brick-by-brick without ever squashing!
                    if (fillImg != null)
                    {
                        if (customFill != null)
                        {
                            fillImg.sprite = customFill;
                            fillImg.type = Image.Type.Filled;
                            fillImg.fillMethod = Image.FillMethod.Vertical;
                            fillImg.fillOrigin = (int)Image.OriginVertical.Bottom;
                            fillImg.fillAmount = slider.normalizedValue;
                            fillImg.preserveAspect = false;
                            var frt = fillImg.rectTransform;
                            frt.anchorMin = Vector2.zero;
                            frt.anchorMax = Vector2.one;
                            frt.offsetMin = Vector2.zero;
                            frt.offsetMax = Vector2.zero;
                            ActiveCustomFillMeters.Add((slider, fillImg));
                        }
                        else
                        {
                            fillImg.sprite = null;
                        }
                    }

                    var allMeterImgs = __instance.GetComponentsInChildren<Image>(true);
                    for (int k = 0; k < allMeterImgs.Length; k++)
                    {
                        var ci = allMeterImgs[k];
                        if (ci == null)
                            continue;
                        if (ci == fillImg || ci == spGlowImg || ci.gameObject.name.StartsWith("GSS_", StringComparison.Ordinal))
                            continue;
                        if (ci.gameObject.name.Equals("Background", StringComparison.OrdinalIgnoreCase))
                            continue;

                        bool isPlayerSliderChild = false;
                        if (pSlidersCheck != null)
                        {
                            for (int p = 0; p < pSlidersCheck.Length; p++)
                            {
                                if (pSlidersCheck[p] != null && ci.transform.IsChildOf(pSlidersCheck[p].transform))
                                {
                                    isPlayerSliderChild = true;
                                    break;
                                }
                            }
                        }
                        if (isPlayerSliderChild)
                            continue;

                        ci.enabled = false;
                    }

                    if (Plugin.Instance?.LogStyleChanges.Value == true)
                        Plugin.Log?.LogInfo($"[FailMeter-{key}] Applied official tall brick meter (customFill={customFill != null}, frame={frame != null}, bg={bgSprite != null}).");
                }

                var bgTr = slider.transform.Find("Background");
                var bgImg = bgTr != null ? bgTr.GetComponent<Image>() : slider.GetComponent<Image>();
                var chosenBg = bgSprite ?? frame;
                if (chosenBg != null && bgImg != null && bgImg != fillImg)
                {
                    bgImg.sprite = chosenBg;
                    bgImg.type = (isLegoMeter || customFill != null) ? Image.Type.Simple : Image.Type.Sliced;
                    if (isLegoMeter || customFill != null)
                    {
                        bgImg.enabled = true;
                        bgImg.color = Color.white;
                    }
                }

                var chosenOverlay = (isLegoMeter && customFill != null && frame != null) ? frame : lens;
                if (chosenOverlay != null && slider.transform.Find("GSS_FailLens") == null)
                {
                    var lensGo = new GameObject("GSS_FailLens", typeof(RectTransform), typeof(Image));
                    lensGo.transform.SetParent(slider.transform, false);
                    lensGo.transform.SetAsLastSibling();
                    var lr = lensGo.GetComponent<RectTransform>();
                    lr.anchorMin = Vector2.zero;
                    lr.anchorMax = Vector2.one;
                    lr.offsetMin = Vector2.zero;
                    lr.offsetMax = Vector2.zero;
                    var lImg = lensGo.AddComponent<Image>();
                    lImg.sprite = chosenOverlay;
                    lImg.type = (isLegoMeter || customFill != null) ? Image.Type.Simple : Image.Type.Sliced;
                    lImg.raycastTarget = false;
                    lImg.color = new Color(1f, 1f, 1f, (isLegoMeter || customFill != null) ? 0.96f : 0.55f);
                }
            }

            // Authentic Overdrive / Star Power glow tint + circular instrument medallions (both RB Gold & GH Cyan!)
            var rbTheme = ResolveActiveRbTheme();
            Color? spAccent = rbTheme != null ? rbTheme.AccentGold : (ghTheme != null ? ghTheme.SpCyan : (Color?)null);
            if (spAccent.HasValue)
            {
                var acc = spAccent.Value;
                if (FailSpGlowField?.GetValue(__instance) is Image spGlow && spGlow != null)
                    spGlow.color = new Color(acc.r, acc.g, acc.b, spGlow.color.a > 0.05f ? spGlow.color.a : 0.9f);

                ActiveFailMedallionRings.Clear();
                ActiveFailMedallionGlows.Clear();
                var ringSprite = RockBandOverlayFx.GetMedallionSprite(key);
                var glowSprite = HudSkinManager.TryLoadSprite(key, "inst_badge_glow.png", Vector4.zero);
                var playersList = FailPlayersListField?.GetValue(__instance) as List<EngineManager.EngineContainer>;
                if (FailPlayerSlidersField?.GetValue(__instance) is Slider[] pSliders && pSliders != null)
                {
                    for (int i = 0; i < pSliders.Length; i++)
                    {
                        var ps = pSliders[i];
                        if (ps == null || ps.handleRect == null)
                            continue;

                        // In YARG's FailMeter, the handle icon Image sits directly on ps.handleRect itself!
                        // Unity uGUI ALWAYS renders children ON TOP of their parent's Image, so we hide the
                        // parent handle Image and build 3 clean sibling layers underneath handleRect:
                        //   0: GSS_MedallionGlow (Overdrive / SP halo burst behind medallion)
                        //   1: GSS_MedallionRing (black/era circular medallion bezel)
                        //   2: GSS_InstrumentIcon (crisp white Fender / Gibson / Drums / Mic / Keys ON TOP!)
                        Color origColor = Color.white;
                        Sprite origSprite = null;
                        var origImgs = ps.handleRect.GetComponentsInChildren<Image>(true);
                        for (int j = 0; j < origImgs.Length; j++)
                        {
                            var im = origImgs[j];
                            if (im == null || im.gameObject.name.StartsWith("GSS_", StringComparison.Ordinal))
                                continue;
                            origColor = im.color;
                            origSprite = im.sprite;
                            im.enabled = false;
                        }

                        if (glowSprite != null && ps.handleRect.Find("GSS_MedallionGlow") == null)
                        {
                            var glowGo = new GameObject("GSS_MedallionGlow", typeof(RectTransform), typeof(Image));
                            glowGo.transform.SetParent(ps.handleRect, false);
                            var gr = glowGo.GetComponent<RectTransform>();
                            gr.anchorMin = new Vector2(0.5f, 0.5f);
                            gr.anchorMax = new Vector2(0.5f, 0.5f);
                            gr.anchoredPosition = Vector2.zero;
                            gr.sizeDelta = new Vector2(84f, 84f);
                            var gImg = glowGo.GetComponent<Image>();
                            gImg.sprite = glowSprite;
                            gImg.raycastTarget = false;
                            gImg.color = new Color(1f, 1f, 1f, 0f);
                            ActiveFailMedallionGlows.Add(gImg);
                        }

                        bool isLegoGame = string.Equals(key, "Lego", StringComparison.OrdinalIgnoreCase);
                        Instrument slotInst = (playersList != null && i < playersList.Count && playersList[i] != null)
                            ? playersList[i].Instrument
                            : Instrument.FiveFretGuitar;

                        Sprite customIcon = null;
                        if (playersList != null && i < playersList.Count && playersList[i] != null)
                        {
                            string iconFile = MapInstrumentToIconFile(slotInst);
                            customIcon = HudSkinManager.TryLoadSprite(key, iconFile, Vector4.zero);
                        }

                        // Official Harmonix all_icons.tex medallions (Lego, RB1, RB2, GreenDay) already include
                        // the authentic black disc + crisp double ring baked in! Skip duplicate ring when present.
                        bool hasCompleteOfficialMedallion = customIcon != null
                            && (isLegoGame
                                || string.Equals(key, "RB1", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(key, "RB2", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(key, "GreenDay", StringComparison.OrdinalIgnoreCase));
                        Color legoInstColor = (isLegoGame && !hasCompleteOfficialMedallion) ? GetLegoInstrumentColor(slotInst) : Color.white;

                        if (!hasCompleteOfficialMedallion && ringSprite != null && ps.handleRect.Find("GSS_MedallionRing") == null)
                        {
                            var ringGo = new GameObject("GSS_MedallionRing", typeof(RectTransform), typeof(Image));
                            ringGo.transform.SetParent(ps.handleRect, false);
                            var rr = ringGo.GetComponent<RectTransform>();
                            rr.anchorMin = new Vector2(0.5f, 0.5f);
                            rr.anchorMax = new Vector2(0.5f, 0.5f);
                            rr.anchoredPosition = Vector2.zero;
                            rr.sizeDelta = new Vector2(54f, 54f);
                            var rImg = ringGo.AddComponent<Image>();
                            rImg.sprite = ringSprite;
                            rImg.raycastTarget = false;
                            rImg.color = legoInstColor;
                            ActiveFailMedallionRings.Add((rImg, legoInstColor));
                        }

                        if (ps.handleRect.Find("GSS_InstrumentIcon") == null)
                        {
                            Sprite chosenIcon = customIcon ?? origSprite;
                            bool keepHarmonyTint = !isLegoGame && !hasCompleteOfficialMedallion && slotInst == Instrument.Harmony;

                            var iconGo = new GameObject("GSS_InstrumentIcon", typeof(RectTransform), typeof(Image));
                            iconGo.transform.SetParent(ps.handleRect, false);
                            iconGo.transform.SetAsLastSibling(); // ALWAYS on top of medallion disc!
                            var ir = iconGo.GetComponent<RectTransform>();
                            ir.anchorMin = new Vector2(0.5f, 0.5f);
                            ir.anchorMax = new Vector2(0.5f, 0.5f);
                            ir.anchoredPosition = Vector2.zero;
                            float iconDim = hasCompleteOfficialMedallion ? 56f : 38f;
                            ir.sizeDelta = new Vector2(iconDim, iconDim);
                            var iImg = iconGo.AddComponent<Image>();
                            iImg.sprite = chosenIcon;
                            iImg.preserveAspect = true;
                            iImg.raycastTarget = false;
                            iImg.color = keepHarmonyTint ? origColor : legoInstColor;
                            if (hasCompleteOfficialMedallion)
                                ActiveFailMedallionRings.Add((iImg, Color.white));
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"FailMeter skinning error ({key}): {ex.Message}");
        }
    }

    private static bool IsSinglePlayerGameplay()
    {
        if (_activeGameManager == null)
            return true;
        if (_activeGameManager.YargPlayers != null)
            return _activeGameManager.YargPlayers.Count <= 1;
        return _activeGameManager.Players == null || _activeGameManager.Players.Count <= 1;
    }

    private static RbEraTheme ResolveActiveRbTheme()
    {
        var plugin = Plugin.Instance;
        if (plugin == null || !plugin.EnableStyleSwitching.Value || !plugin.EnableRockBandEraFx.Value)
            return null;
        if (_activeGameplayBundle == null || !_activeGameplayBundle.IsRockBandFamily)
            return null;
        return RbEraCatalog.Get(_activeSpecificGameKey);
    }

    private static GhEraTheme ResolveActiveGhTheme()
    {
        var plugin = Plugin.Instance;
        if (plugin == null || !plugin.EnableStyleSwitching.Value || !plugin.EnableGuitarHeroEraFx.Value)
            return null;
        if (_activeGameplayBundle == null || _activeGameplayBundle.IsRockBandFamily)
            return null;
        return GhEraCatalog.Get(_activeSpecificGameKey);
    }

    // 1. Reactive 3D Metallic Highway Side Rails (RB Gold Overdrive / Groove Blue & GH Electric Cyan Star Power!)
    [HarmonyPostfix]
    [HarmonyPatch(typeof(TrackMaterial), "Update")]
    private static void TrackMaterial_Update_Postfix(TrackMaterial __instance)
    {
        if (__instance == null)
            return;

        var rbTheme = ResolveActiveRbTheme();
        var ghTheme = rbTheme == null ? ResolveActiveGhTheme() : null;
        if (rbTheme == null && ghTheme == null)
            return;

        try
        {
            if (TrackTrimMaterialsField?.GetValue(__instance) is not List<Material> trims || trims.Count == 0)
                return;

            float sp = Mathf.Clamp01(__instance.StarpowerState);
            float groove = TrackGrooveStateField != null ? (float)TrackGrooveStateField.GetValue(__instance) : 0f;
            float fail = Mathf.Clamp01(__instance.FailState);

            Color railNorm = rbTheme != null ? rbTheme.RailNormal : ghTheme.RailNormal;
            Color railGroove = rbTheme != null ? rbTheme.RailGroove : ghTheme.RailNormal;
            Color railSp = rbTheme != null ? rbTheme.RailOverdrive : ghTheme.RailStarPower;
            float emBoost = rbTheme != null ? rbTheme.RailEmissionBoost : ghTheme.RailEmissionBoost;

            Color baseCol = rbTheme != null
                ? Color.Lerp(railNorm, railGroove, Mathf.Clamp01(groove))
                : railNorm;
            baseCol = Color.Lerp(baseCol, railSp, sp);
            if (fail > 0.01f)
            {
                float failPulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 10f);
                baseCol = Color.Lerp(baseCol, new Color(1f, 0.16f, 0.14f, 1f), fail * (0.45f + 0.45f * failPulse));
            }

            float spPulse = rbTheme != null
                ? (0.84f + 0.16f * Mathf.Sin(Time.time * 7.5f))
                : (0.78f + 0.22f * Mathf.Sin(Time.time * 15f)); // Faster electric crackle pulse on GH!

            Color emissive = Color.black;
            if (sp > 0.01f)
                emissive = railSp * (sp * emBoost * spPulse);
            else if (rbTheme != null && groove > 0.05f)
                emissive = railGroove * (groove * 0.45f);

            for (int i = 0; i < trims.Count; i++)
            {
                var mat = trims[i];
                if (mat == null)
                    continue;

                if (mat.HasProperty(BaseColorPropId))
                    mat.SetColor(BaseColorPropId, baseCol);
                if (mat.HasProperty(ColorPropId))
                    mat.SetColor(ColorPropId, baseCol);

                if (mat.HasProperty(EmissionColorPropId))
                {
                    if (sp > 0.01f || (rbTheme != null && groove > 0.05f))
                    {
                        mat.EnableKeyword("_EMISSION");
                        mat.DisableKeyword("_EMISSION_DISABLED");
                        if (mat.HasProperty(EmissionFloatPropId))
                            mat.SetFloat(EmissionFloatPropId, 1f);
                        mat.SetColor(EmissionColorPropId, emissive);
                    }
                    else
                    {
                        mat.SetColor(EmissionColorPropId, Color.black);
                    }
                }
            }
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    // 2. Authentic Era Overdrive / Star Power Bar Colors + Live Activation & Bulb/Lightning Telemetry
    [HarmonyPostfix]
    [HarmonyPatch(typeof(StarpowerBar), nameof(StarpowerBar.SetStarpower))]
    private static void StarpowerBar_SetStarpower_Postfix(StarpowerBar __instance, double starpowerAmount, bool starpowerActive, bool codaStarted)
    {
        if (__instance == null)
            return;

        var rbTheme = ResolveActiveRbTheme();
        var ghTheme = rbTheme == null ? ResolveActiveGhTheme() : null;
        if (rbTheme == null && ghTheme == null)
            return;

        try
        {
            int id = __instance.GetInstanceID();
            bool wasTracked = LastStarpowerBarActive.TryGetValue(id, out bool prevActive);
            if (!wasTracked)
            {
                if (StarpowerBarRendererField?.GetValue(__instance) is MeshRenderer mr && mr != null && mr.material != null)
                {
                    var mat = mr.material;
                    Color bMain = rbTheme != null ? rbTheme.BarMain : ghTheme.BarMain;
                    Color bFlow = rbTheme != null ? rbTheme.BarFlow : ghTheme.BarFlow;
                    Color bPulse = rbTheme != null ? rbTheme.BarPulse : ghTheme.BarPulse;
                    if (mat.HasProperty(MainColorPropId)) mat.SetColor(MainColorPropId, bMain);
                    if (mat.HasProperty(FlowColorPropId)) mat.SetColor(FlowColorPropId, bFlow);
                    if (mat.HasProperty(PulseColorPropId)) mat.SetColor(PulseColorPropId, bPulse);
                }
            }

            bool effActive = starpowerActive && !codaStarted;
            float effAmount = codaStarted ? 0f : (float)starpowerAmount;

            if (ghTheme != null)
            {
                var ghFx = GuitarHeroOverlayFx.EnsureForCurrentSong(ghTheme, _activeGameManager);
                ghFx?.UpdateStarPower(effAmount, effActive);
            }

            if (!wasTracked || prevActive != effActive)
            {
                LastStarpowerBarActive[id] = effActive;

                bool anyActive = false;
                foreach (var kv in LastStarpowerBarActive)
                {
                    if (kv.Value)
                    {
                        anyActive = true;
                        break;
                    }
                }

                if (anyActive != _anyStarpowerActiveCache)
                {
                    _anyStarpowerActiveCache = anyActive;
                    if (rbTheme != null)
                    {
                        var fx = RockBandOverlayFx.EnsureForCurrentSong(rbTheme);
                        fx?.SetOverdriveActive(anyActive);
                    }
                }
            }
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    // 3. Authentic Multiplier Ring Colors (RB Progressive / GH3 Magenta->Cyan) + Punch Scale Animation
    [HarmonyPostfix]
    [HarmonyPatch(typeof(ComboMeter), nameof(ComboMeter.SetCombo))]
    private static void ComboMeter_SetCombo_Postfix(ComboMeter __instance, int multiplier, int displayMultiplier, int maxMultiplier, int combo, bool codaStarted)
    {
        if (__instance == null || codaStarted)
            return;

        var rbTheme = ResolveActiveRbTheme();
        var ghTheme = rbTheme == null ? ResolveActiveGhTheme() : null;
        if (rbTheme == null && ghTheme == null)
            return;

        try
        {
            Color col;
            if (rbTheme != null)
            {
                col = RbEraCatalog.GetMultiplierColor(rbTheme, multiplier, displayMultiplier, maxMultiplier);
            }
            else
            {
                bool ghSp = displayMultiplier > multiplier || (GuitarHeroOverlayFx.Active?.IsStarPowerActive == true);
                col = ghSp
                    ? ghTheme.SpCyan
                    : multiplier switch
                    {
                        <= 1 => new Color(0.32f, 0.36f, 0.44f, 1f),
                        2 => ghTheme.Mult2Color,
                        3 => ghTheme.Mult3Color,
                        _ => ghTheme.Mult4Color,
                    };
            }

            if (ComboMeshField?.GetValue(__instance) is MeshRenderer cm && cm != null && cm.material != null)
            {
                if (cm.material.HasProperty(MultiplierColorPropId))
                    cm.material.SetColor(MultiplierColorPropId, col);
            }

            int id = __instance.GetInstanceID();
            LastComboDisplayMult.TryGetValue(id, out int prevDisplay);
            if (displayMultiplier > prevDisplay && displayMultiplier >= 2 && rbTheme != null)
            {
                if (ComboMultiplierTextField?.GetValue(__instance) is TextMeshPro tmp && tmp != null)
                {
                    var fx = RockBandOverlayFx.EnsureForCurrentSong(rbTheme);
                    fx?.PunchTransform(tmp.transform, displayMultiplier > multiplier ? 1.44f : 1.30f, 0.22f);
                }
            }
            LastComboDisplayMult[id] = displayMultiplier;
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    // 4. Rewrite "STAR POWER READY!" -> "OVERDRIVE READY!" / "BEATLEMANIA READY!" on RB, or tint Cyan on GH
    [HarmonyPrefix]
    [HarmonyPatch(typeof(TextNotifications), "ShowNextNotification")]
    private static void TextNotifications_ShowNextNotification_Prefix(TextNotifications __instance, ref string notificationText)
    {
        if (string.IsNullOrEmpty(notificationText))
            return;

        var rbTheme = ResolveActiveRbTheme();
        var ghTheme = rbTheme == null ? ResolveActiveGhTheme() : null;
        if (rbTheme == null && ghTheme == null)
            return;

        try
        {
            if (TextNotifTextField?.GetValue(__instance) is TextMeshProUGUI tmp && tmp != null)
                RockBandOverlayFx.TryRegisterFont(tmp.font);

            if (notificationText.IndexOf("STAR POWER", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (rbTheme != null)
                {
                    notificationText = rbTheme.OverdriveReadyText;
                    if (TextNotifBgField?.GetValue(__instance) is Image bg && bg != null)
                        bg.color = rbTheme.AccentGold;
                }
                else if (ghTheme != null)
                {
                    if (TextNotifBgField?.GetValue(__instance) is Image bg && bg != null)
                        bg.color = ghTheme.SpCyan;
                }
            }
        }
        catch
        {
            // Non-fatal
        }
    }

    // 5. Animate Crowd / Rock Meter Instrument Medallion Glow + Sync Brick-by-Brick Official Fill
    [HarmonyPostfix]
    [HarmonyPatch(typeof(FailMeter), "Update")]
    private static void FailMeter_Update_Postfix(FailMeter __instance)
    {
        if (__instance == null)
            return;

        // Keep official vertical LEGO brick fill anchored 0..1 and reveal brick-by-brick via fillAmount (zero squashing!)
        for (int i = ActiveCustomFillMeters.Count - 1; i >= 0; i--)
        {
            var entry = ActiveCustomFillMeters[i];
            if (entry.Slider == null || entry.FillImg == null)
            {
                ActiveCustomFillMeters.RemoveAt(i);
                continue;
            }
            var frt = entry.FillImg.rectTransform;
            if (frt.anchorMin != Vector2.zero || frt.anchorMax != Vector2.one)
            {
                frt.anchorMin = Vector2.zero;
                frt.anchorMax = Vector2.one;
                frt.offsetMin = Vector2.zero;
                frt.offsetMax = Vector2.zero;
            }
            entry.FillImg.fillAmount = entry.Slider.normalizedValue;
        }

        if (ActiveFailMedallionRings.Count == 0)
            return;

        var rbTheme = ResolveActiveRbTheme();
        var ghTheme = rbTheme == null ? ResolveActiveGhTheme() : null;
        if (rbTheme == null && ghTheme == null)
            return;

        try
        {
            bool sp = FailSpActiveField != null && (bool)FailSpActiveField.GetValue(__instance);
            float pulse = 0.80f + 0.20f * Mathf.Sin(Time.unscaledTime * 7.5f);
            Color spCol = rbTheme != null ? rbTheme.AccentGold : ghTheme.SpCyan;
            Color target = sp
                ? Color.Lerp(spCol, Color.white, 0.20f * pulse)
                : Color.white;
            float scale = sp ? (1.04f + 0.05f * pulse) : 1.0f;

            for (int i = ActiveFailMedallionRings.Count - 1; i >= 0; i--)
            {
                var entry = ActiveFailMedallionRings[i];
                if (entry.Img == null)
                {
                    ActiveFailMedallionRings.RemoveAt(i);
                    continue;
                }
                entry.Img.color = sp ? Color.Lerp(entry.BaseColor, target, 0.65f) : entry.BaseColor;
                entry.Img.rectTransform.localScale = new Vector3(scale, scale, 1f);
            }

            for (int i = ActiveFailMedallionGlows.Count - 1; i >= 0; i--)
            {
                var gImg = ActiveFailMedallionGlows[i];
                if (gImg == null)
                {
                    ActiveFailMedallionGlows.RemoveAt(i);
                    continue;
                }
                float gAlpha = sp ? (0.72f + 0.24f * pulse) : 0f;
                gImg.color = new Color(1f, 1f, 1f, gAlpha);
                if (sp)
                {
                    float gScale = 1.0f + 0.10f * pulse;
                    gImg.rectTransform.localScale = new Vector3(gScale, gScale, 1f);
                    gImg.rectTransform.Rotate(0f, 0f, -Time.unscaledDeltaTime * 38f);
                }
            }
        }
        catch
        {
            // Keep per-frame rendering safe
        }
    }

    // 7. Official Per-Game 3D Gem Meshes (Meshes/<Game>/*.obj) + Procedural LEGO Brick Fallback!
    [HarmonyPostfix]
    [HarmonyPatch(typeof(NoteGroup), nameof(NoteGroup.Initialize))]
    private static void NoteGroup_Initialize_Postfix(NoteGroup __instance)
    {
        var plugin = Plugin.Instance;
        if (__instance == null || plugin == null || !plugin.EnableStyleSwitching.Value)
            return;

        string key = _activeSpecificGameKey;
        if (string.IsNullOrEmpty(key))
            return;

        bool isLego = string.Equals(key, "Lego", StringComparison.OrdinalIgnoreCase);
        if (plugin.EnableCustom3DMeshes.Value && (!isLego || plugin.EnableLegoBrickNotes.Value))
        {
            if (OfficialMeshLoader.TryApplyOfficialGems(__instance, key))
                return;
        }

        if (isLego && plugin.EnableLegoBrickNotes.Value)
        {
            LegoNoteBuilder.ApplyToNoteGroup(__instance);
        }
    }

    // 8. Official Per-Game Strikelines (patched dynamically onto all FretArray.Initialize overloads)
    internal static void PatchFretArrayInitializers(Harmony harmony)
    {
        try
        {
            var postfix = new HarmonyMethod(typeof(Patches), nameof(FretArray_Initialize_Postfix));
            var methods = AccessTools.GetDeclaredMethods(typeof(FretArray));
            int count = 0;
            for (int i = 0; i < methods.Count; i++)
            {
                if (methods[i].Name == "Initialize")
                {
                    harmony.Patch(methods[i], postfix: postfix);
                    count++;
                }
            }
            if (Plugin.Instance?.LogStyleChanges.Value == true)
                Plugin.Log?.LogInfo($"[Strikeline] Hooked {count} FretArray.Initialize overload(s).");
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to hook FretArray.Initialize: {ex.Message}");
        }
    }

    private static void FretArray_Initialize_Postfix(FretArray __instance)
    {
        var plugin = Plugin.Instance;
        if (__instance == null
            || plugin == null
            || !plugin.EnableStyleSwitching.Value
            || !plugin.EnableCustomStrikelines.Value
            || string.IsNullOrEmpty(_activeSpecificGameKey))
        {
            return;
        }

        OfficialMeshLoader.TryApplyOfficialStrikelines(__instance, _activeSpecificGameKey);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Fret), nameof(Fret.PlayHitAnimation))]
    private static void Fret_PlayHitAnimation_Postfix(Fret __instance)
    {
        TryTriggerLegoFretBurst(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Fret), nameof(Fret.PlayCymbalHitAnimation))]
    private static void Fret_PlayCymbalHitAnimation_Postfix(Fret __instance)
    {
        TryTriggerLegoFretBurst(__instance);
    }

    private static void TryTriggerLegoFretBurst(Fret fret)
    {
        if (fret == null
            || !string.Equals(_activeSpecificGameKey, "Lego", StringComparison.OrdinalIgnoreCase)
            || Plugin.Instance?.EnableStyleSwitching.Value != true
            || Plugin.Instance?.EnableLegoBrickNotes.Value != true
            || !IsSinglePlayerGameplay())
        {
            return;
        }

        try
        {
            Color col = FretTopColorField != null
                ? (Color)FretTopColorField.GetValue(fret)
                : new Color(1f, 0.85f, 0.2f, 1f);

            // Compute normalized horizontal lane slot (-1..+1) from sibling Frets under the same FretArray
            float normX = 0f;
            var parent = fret.transform.parent;
            if (parent != null)
            {
                float minX = float.MaxValue;
                float maxX = float.MinValue;
                var siblings = parent.GetComponentsInChildren<Fret>(false);
                for (int i = 0; i < siblings.Length; i++)
                {
                    if (siblings[i] == null) continue;
                    float sx = siblings[i].transform.localPosition.x;
                    if (sx < minX) minX = sx;
                    if (sx > maxX) maxX = sx;
                }
                if (maxX > minX + 0.01f)
                    normX = ((fret.transform.localPosition.x - minX) / (maxX - minX)) * 2f - 1f;
            }

            RockBandOverlayFx.Active?.BurstLegoHit(normX, col);
        }
        catch
        {
            // Keep per-hit rendering safe
        }
    }

    private static Color GetLegoInstrumentColor(Instrument inst)
    {
        // Authentic LEGO Rock Band color-coded instrument medallions (Yellow Vocals, Blue Drums, Red Guitar, Green Bass!)
        return inst switch
        {
            Instrument.FiveFretBass or Instrument.SixFretBass or Instrument.ProBass_17Fret or Instrument.ProBass_22Fret
                => new Color(0.14f, 0.85f, 0.28f, 1f), // LEGO Green
            Instrument.FourLaneDrums or Instrument.FiveLaneDrums or Instrument.ProDrums or Instrument.EliteDrums
                => new Color(0.14f, 0.54f, 1.00f, 1f), // LEGO Blue
            Instrument.Vocals or Instrument.Harmony
                => new Color(1.00f, 0.84f, 0.14f, 1f), // LEGO Yellow
            Instrument.Keys or Instrument.ProKeys
                => new Color(1.00f, 0.55f, 0.10f, 1f), // LEGO Orange
            _
                => new Color(0.94f, 0.17f, 0.14f, 1f), // LEGO Red (Guitar)
        };
    }

    // 6. Star Gain Sparkles & "GOLD STARS!" Celebratory Burst
    [HarmonyPostfix]
    [HarmonyPatch(typeof(StarScoreDisplay), nameof(StarScoreDisplay.SetStars))]
    private static void StarScoreDisplay_SetStars_Postfix(StarScoreDisplay __instance, float stars)
    {
        var rbTheme = ResolveActiveRbTheme();
        if (rbTheme == null || __instance == null)
            return;

        try
        {
            int curStar = StarScoreCurrentField != null ? (int)StarScoreCurrentField.GetValue(__instance) : (int)stars;
            bool goldNow = StarScoreGoldField != null ? (bool)StarScoreGoldField.GetValue(__instance) : stars >= 6f;

            if (_lastStarCount < 0)
            {
                _lastStarCount = curStar;
                _lastGoldAchieved = goldNow;
                return;
            }

            if (curStar > _lastStarCount && curStar >= 1 && curStar <= 5)
            {
                RockBandOverlayFx.EnsureForCurrentSong(rbTheme)?.TriggerStarGainShimmer();
            }
            if (goldNow && !_lastGoldAchieved)
            {
                RockBandOverlayFx.EnsureForCurrentSong(rbTheme)?.TriggerGoldStarsCelebration();
            }

            _lastStarCount = curStar;
            _lastGoldAchieved = goldNow;
        }
        catch
        {
            // Non-fatal
        }
    }

    // Cleanly dismiss Star Power lightning / Overdrive aura the instant the highway lowers at song end (or mid-song break)
    [HarmonyPrefix]
    [HarmonyPatch(typeof(CameraPositioner), nameof(CameraPositioner.Lower))]
    private static void CameraPositioner_Lower_Prefix(bool isGameplayEnd)
    {
        try
        {
            RockBandOverlayFx.Active?.ForceStopEffects(permanent: isGameplayEnd);
            GuitarHeroOverlayFx.Active?.ForceStopEffects(permanent: isGameplayEnd);
        }
        catch
        {
            // Non-fatal
        }
    }

    internal static void ClearActiveReadyNotifications()
    {
        if (TextNotifForceResetMethod == null || TextNotifTextField == null)
            return;

        try
        {
            var all = UnityEngine.Object.FindObjectsByType<TextNotifications>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                var tn = all[i];
                if (tn == null || !tn.isActiveAndEnabled)
                    continue;

                if (TextNotifTextField.GetValue(tn) is TextMeshProUGUI tmp && tmp != null)
                {
                    string txt = tmp.text ?? string.Empty;
                    if (txt.IndexOf("READY", StringComparison.OrdinalIgnoreCase) >= 0
                        || txt.IndexOf("STAR POWER", StringComparison.OrdinalIgnoreCase) >= 0
                        || txt.IndexOf("OVERDRIVE", StringComparison.OrdinalIgnoreCase) >= 0
                        || txt.IndexOf("BEATLEMANIA", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        TextNotifForceResetMethod.Invoke(tn, null);
                    }
                }
            }
        }
        catch
        {
            // Non-fatal
        }
    }

    private static string MapInstrumentToIconFile(Instrument inst)
    {
        return inst switch
        {
            Instrument.FiveFretBass or Instrument.SixFretBass or Instrument.ProBass_17Fret or Instrument.ProBass_22Fret => "icon_bass.png",
            Instrument.FourLaneDrums or Instrument.FiveLaneDrums or Instrument.ProDrums or Instrument.EliteDrums => "icon_drums.png",
            Instrument.Vocals or Instrument.Harmony => "icon_vocals.png",
            Instrument.Keys or Instrument.ProKeys => "icon_keys.png",
            _ => "icon_guitar.png",
        };
    }

    private static bool IsLightMedallionGame(string key)
    {
        return string.Equals(key, "RB1", StringComparison.OrdinalIgnoreCase)
            || string.Equals(key, "RB2", StringComparison.OrdinalIgnoreCase)
            || string.Equals(key, "RB3", StringComparison.OrdinalIgnoreCase)
            || string.Equals(key, "Beatles", StringComparison.OrdinalIgnoreCase)
            || string.Equals(key, "GreenDay", StringComparison.OrdinalIgnoreCase);
    }

    private static void ApplyAutoDrumLaneSwitch(GameManager gm, SongEntry song, Plugin plugin)
    {
        try
        {
            var players = gm.YargPlayers ?? PlayerContainer.Players;
            if (players == null || players.Count == 0)
                return;

            // Detect song origin regardless of SwitchScope (so Quickplay gets GH 5-lane drums too!)
            var detected = GameStyleCatalog.DetectStyle(song, GlobalVariables.State.CurrentCareer, careerOnly: false);
            bool isGhSong = detected is GameStyleId.GH1_2_80s or GameStyleId.GH3_Aerosmith or GameStyleId.GH_Modern;

            bool has5Lane = song.HasInstrument(Instrument.FiveLaneDrums);
            bool hasPro = song.HasInstrument(Instrument.ProDrums);
            bool has4Lane = song.HasInstrument(Instrument.FourLaneDrums);

            bool wantFiveLane = (isGhSong && has5Lane)
                || (!hasPro && !has4Lane && has5Lane);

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
            Plugin.Log?.LogWarning($"[AutoDrums] Error switching drum mode: {ex.Message}");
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
            catch (Exception ex)
            {
                Plugin.Log?.LogWarning($"[AutoDrums] Non-fatal error restoring drum mode: {ex.Message}");
            }
        }
        SwappedDrumPlayers.Clear();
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
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"Failed to hide SongInfoText: {ex.Message}");
        }
    }
}
