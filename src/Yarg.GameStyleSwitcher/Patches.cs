using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using YARG;
using YARG.Core;
using YARG.Core.Chart;
using YARG.Core.Game;
using YARG.Core.Song;
using YARG.Gameplay;
using YARG.Gameplay.HUD;
using YARG.Gameplay.Player;
using YARG.Gameplay.Visuals;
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

    private static readonly FieldInfo BgSourceField = AccessTools.Field(typeof(BackgroundManager), "_source");
    private static readonly FieldInfo SongInfoCanvasGroupField = AccessTools.Field(typeof(SongInfoText), "_canvasGroup");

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

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameManager), "CreatePlayers")]
    private static void GameManager_CreatePlayers_Prefix(GameManager __instance)
    {
        _inCreatePlayers = false;
        _activeGameplayBundle = null;
        _activeSpecificGameKey = null;

        var plugin = Plugin.Instance;
        if (plugin == null || !plugin.EnableStyleSwitching.Value)
            return;

        if (__instance == null || __instance.IsReplay)
            return;

        var song = __instance.Song ?? GlobalVariables.State.CurrentSong;
        var career = GlobalVariables.State.CurrentCareer;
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
            if (plugin.LogStyleChanges.Value)
            {
                Plugin.Log.LogInfo(
                    $"[Style] Applying '{_activeGameplayBundle.DisplayName}' (GameKey={_activeSpecificGameKey}) for '{song?.Name}' " +
                    $"(Visuals={plugin.SwitchVisuals.Value}: Theme={_activeGameplayBundle.ThemeName}, Cam={_activeGameplayBundle.CameraName}, HW={_activeGameplayBundle.Highway.Name}; " +
                    $"Engine={plugin.SwitchEngineTiming.Value}: {_activeGameplayBundle.Engine.Name}).");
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
        if (_activeGameplayBundle == null)
            return;

        _activeGameplayBundle = null;
        _activeSpecificGameKey = null;
        _inCreatePlayers = false;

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

        string key = ResolveCurrentHudGameKey();
        if (string.IsNullOrEmpty(key))
            return;

        try
        {
            var border = new Vector4(16f, 12f, 16f, 12f);
            var bg = HudSkinManager.TryLoadSprite(key, "score_bg.png", border);
            var ov = HudSkinManager.TryLoadSprite(key, "score_overlay.png", border);

            if (bg != null && ScoreBgField?.GetValue(__instance) is Image bgImg && bgImg != null)
            {
                bgImg.sprite = bg;
                bgImg.type = Image.Type.Sliced;
            }
            if (ov != null && ScoreOverlayField?.GetValue(__instance) is Image ovImg && ovImg != null)
            {
                ovImg.sprite = ov;
                ovImg.type = Image.Type.Sliced;
            }
            if ((bg != null || ov != null) && Plugin.Instance?.LogStyleChanges.Value == true)
                Plugin.Log.LogInfo($"[HUD] Applied '{key}' ScoreBox/Star/Solo/RockMeter HUD skin.");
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

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FailMeter), nameof(FailMeter.Initialize))]
    private static void FailMeter_Initialize_Postfix(FailMeter __instance)
    {
        if (__instance == null)
            return;

        string key = ResolveCurrentHudGameKey();
        if (string.IsNullOrEmpty(key))
            return;

        try
        {
            var frame = HudSkinManager.TryLoadSprite(key, "fail_frame.png", new Vector4(10f, 24f, 10f, 24f));
            if (frame == null)
                return;

            var slider = FailBandSliderField?.GetValue(__instance) as Slider;
            var fillImg = FailFillImageField?.GetValue(__instance) as Image;
            if (slider != null)
            {
                var bgTr = slider.transform.Find("Background");
                var bgImg = bgTr != null ? bgTr.GetComponent<Image>() : slider.GetComponent<Image>();
                if (bgImg != null && bgImg != fillImg)
                {
                    bgImg.sprite = frame;
                    bgImg.type = Image.Type.Sliced;
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"FailMeter skinning error ({key}): {ex.Message}");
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
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"Failed to hide SongInfoText: {ex.Message}");
        }
    }
}
