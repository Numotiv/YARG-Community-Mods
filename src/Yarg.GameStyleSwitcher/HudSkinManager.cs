using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

namespace Yarg.GameStyleSwitcher;

internal static class HudSkinManager
{
    private static readonly Dictionary<string, Sprite> SpriteCache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, TMP_FontAsset> FontCache = new(StringComparer.OrdinalIgnoreCase);

    private static readonly string[] HudSubfolders =
    {
        "RB1", "RB2", "RB3", "RB4", "Beatles", "Lego", "GreenDay",
        "GH1", "GH2", "GH80s", "GH3", "GHA", "GHWT", "GHM", "GHSH", "GH5", "BH", "GHVH", "GHWoR"
    };

    public static void EnsureHudFoldersExist(string rootDir)
    {
        try
        {
            Directory.CreateDirectory(rootDir);
            foreach (string sub in HudSubfolders)
                Directory.CreateDirectory(Path.Combine(rootDir, sub));

            string readme = Path.Combine(rootDir, "README.txt");
            if (!File.Exists(readme))
            {
                File.WriteAllText(readme,
@"YARG Game Style Switcher — Custom Per-Game 2D HUD Skins
========================================================

Drop PNG sprites into HUD/<Game>/ (e.g. HUD/RB1/, HUD/RB3/, HUD/Lego/) to skin
YARG's gameplay HUD automatically per game!

Supported filenames (all optional — omitted files keep YARG's default):
  - star_empty.png      (128x128 RGBA — empty star slot)
  - star_progress.png   (128x128 RGBA — star fill-in-progress)
  - star_filled.png     (128x128 RGBA — earned star)
  - star_gold.png       (128x128 RGBA — earned Gold Star)
  - score_bg.png        (256x64  RGBA — Score Box backing frame)
  - score_overlay.png   (256x64  RGBA — Score Box glass/lens overlay)
  - solo_normal.png     (256x128 RGBA — Solo Box standard banner)
  - solo_perfect.png    (256x128 RGBA — Solo Box 100% banner)
  - solo_messy.png      (256x128 RGBA — Solo Box <60% banner)
  - fail_frame.png      (64x512  RGBA — Rock/Fail Meter vertical frame)
");
            }
        }
        catch
        {
            // Ignore read-only plugin directory
        }
    }

    public static Sprite TryLoadSprite(string gameFolderKey, string fileName, Vector4 border)
    {
        if (string.IsNullOrEmpty(gameFolderKey) || string.IsNullOrEmpty(Plugin.HudRootDir))
            return null;

        string fullPath = Path.Combine(Plugin.HudRootDir, gameFolderKey, fileName);
        if (!File.Exists(fullPath))
            return null;

        string cacheKey = $"{fullPath}|{border.x},{border.y},{border.z},{border.w}";
        if (SpriteCache.TryGetValue(cacheKey, out var cached) && cached != null)
            return cached;

        try
        {
            byte[] bytes = File.ReadAllBytes(fullPath);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(tex, bytes))
            {
                UnityEngine.Object.Destroy(tex);
                return null;
            }

            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.hideFlags = HideFlags.HideAndDontSave;

            var sprite = Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                border);
            sprite.name = $"GSS_{gameFolderKey}_{Path.GetFileNameWithoutExtension(fileName)}";
            sprite.hideFlags = HideFlags.HideAndDontSave;

            SpriteCache[cacheKey] = sprite;
            return sprite;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to load HUD sprite '{fullPath}': {ex.Message}");
            return null;
        }
    }

    public static TMP_FontAsset TryLoadFont(string gameFolderKey, string fileName)
    {
        if (string.IsNullOrEmpty(gameFolderKey) || string.IsNullOrEmpty(Plugin.HudRootDir))
            return null;

        string fullPath = Path.Combine(Plugin.HudRootDir, gameFolderKey, fileName);
        if (!File.Exists(fullPath))
            return null;

        if (FontCache.TryGetValue(fullPath, out var cached) && cached != null)
            return cached;

        try
        {
            var osFont = new Font(fullPath);
            osFont.hideFlags = HideFlags.HideAndDontSave;
            var tmpFont = TMP_FontAsset.CreateFontAsset(osFont);
            if (tmpFont != null)
            {
                tmpFont.name = $"GSS_Font_{gameFolderKey}_{Path.GetFileNameWithoutExtension(fileName)}";
                tmpFont.hideFlags = HideFlags.HideAndDontSave;
                FontCache[fullPath] = tmpFont;
                return tmpFont;
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to load HUD font '{fullPath}': {ex.Message}");
        }
        return null;
    }
}
