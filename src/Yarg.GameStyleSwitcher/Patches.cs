using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using YARG;
using YARG.Core.Game;
using YARG.Core.Song;
using YARG.Gameplay;
using YARG.Gameplay.HUD;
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

    private static bool _inCreatePlayers;
    private static StyleBundle _activeGameplayBundle;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameManager), "CreatePlayers")]
    private static void GameManager_CreatePlayers_Prefix(GameManager __instance)
    {
        _inCreatePlayers = false;
        _activeGameplayBundle = null;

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
        if (_activeGameplayBundle != null)
        {
            _inCreatePlayers = true;
            if (plugin.LogStyleChanges.Value)
            {
                Plugin.Log.LogInfo(
                    $"[Style] Applying '{_activeGameplayBundle.DisplayName}' for '{song?.Name}' " +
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
                var camera = GameStyleCatalog.ResolveCamera(_activeGameplayBundle.CameraName);
                var colors = GameStyleCatalog.ResolveColorProfile(_activeGameplayBundle.UseGuitarHeroColors);
                var highway = _activeGameplayBundle.Id == GameStyleId.RB4
                    ? GameStyleCatalog.ResolveRb4HighwayFallback(_activeGameplayBundle.Highway)
                    : _activeGameplayBundle.Highway;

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

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameManager), "OnDestroy")]
    private static void GameManager_OnDestroy_Postfix(GameManager __instance)
    {
        if (_activeGameplayBundle == null)
            return;

        _activeGameplayBundle = null;
        _inCreatePlayers = false;

        // Cleanly restore every player's saved profile presets when leaving gameplay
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

    // Part A1: Hide YARG's SongInfoText intro banner when a per-song video plays (zero flicker)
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

    // Backup hook in case a per-song video is inside an .sng container or resolved dynamically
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
