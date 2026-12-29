using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YARG.Gameplay;

namespace Yarg.GameStyleSwitcher;

internal sealed class GhEraTheme
{
    public string GameKey { get; set; }
    public Color ScoreDigits { get; set; }
    public Color Mult2Color { get; set; }
    public Color Mult3Color { get; set; }
    public Color Mult4Color { get; set; }
    public Color SpCyan { get; set; }
    public Color RailNormal { get; set; }
    public Color RailStarPower { get; set; }
    public float RailEmissionBoost { get; set; }
    public Color BarMain { get; set; }
    public Color BarFlow { get; set; }
    public Color BarPulse { get; set; }
    // Exact calibrated 1920x1080 single-player highway rail endpoints (symmetric +/- X)
    public float RailBottomX { get; set; }
    public float RailBottomY { get; set; }
    public float RailTopX { get; set; }
    public float RailTopY { get; set; }
}

internal static class GhEraCatalog
{
    private static readonly Dictionary<string, GhEraTheme> Themes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["GH1"] = MakeClassic("GH1"),
        ["GH2"] = MakeClassic("GH2"),
        ["GH80s"] = MakeClassic("GH80s"),
        ["GH3"] = MakeGh3("GH3"),
        ["GHA"] = MakeGh3("GHA"),
        ["GHWT"] = MakeBand("GHWT"),
        ["GHM"] = MakeBand("GHM"),
        ["GHSH"] = MakeBand("GHSH"),
        ["GHVH"] = MakeBand("GHVH"),
        ["GH5"] = MakeModern("GH5"),
        ["BH"] = MakeModern("BH"),
        ["GHWoR"] = MakeModern("GHWoR"),
    };

    private static GhEraTheme MakeClassic(string key) => new()
    {
        GameKey = key,
        ScoreDigits = Hex(0xFF, 0xEC, 0x9C),
        Mult2Color = Hex(0xFF, 0x9E, 0x18),
        Mult3Color = Hex(0x52, 0xE8, 0x38),
        Mult4Color = Hex(0xFF, 0xCC, 0x24),
        SpCyan = Hex(0x18, 0xE6, 0xFF),
        RailNormal = Hex(0xDC, 0xDF, 0xE8),
        RailStarPower = Hex(0x14, 0xEA, 0xFF),
        RailEmissionBoost = 2.2f,
        BarMain = Hex(0x10, 0xD0, 0xFF),
        BarFlow = Hex(0x88, 0xF8, 0xFF),
        BarPulse = new Color(1.4f, 4.2f, 5.0f, 1f),
        RailBottomX = 392f,
        RailBottomY = -540f,
        RailTopX = 148f,
        RailTopY = -48f,
    };

    private static GhEraTheme MakeGh3(string key) => new()
    {
        GameKey = key,
        ScoreDigits = Hex(0xC6, 0xFF, 0x4E), // Iconic GH3 neon green-gold score digits!
        Mult2Color = Hex(0xFF, 0xA2, 0x1C),
        Mult3Color = Hex(0x48, 0xF0, 0x40),
        Mult4Color = Hex(0xDF, 0x38, 0xFF),  // Iconic GH3 electric purple-magenta 4x!
        SpCyan = Hex(0x14, 0xEC, 0xFF),
        RailNormal = Hex(0xC8, 0xCE, 0xDC),
        RailStarPower = Hex(0x14, 0xF0, 0xFF),
        RailEmissionBoost = 2.35f,
        BarMain = Hex(0x0E, 0xD6, 0xFF),
        BarFlow = Hex(0x90, 0xFA, 0xFF),
        BarPulse = new Color(1.4f, 4.4f, 5.2f, 1f),
        // Pixel-measured directly from live YARG Nightly Hero 3 camera gameplay (slope 0.459)!
        RailBottomX = 383f,
        RailBottomY = -540f,
        RailTopX = 146f,
        RailTopY = -25f,
    };

    private static GhEraTheme MakeBand(string key) => new()
    {
        GameKey = key,
        ScoreDigits = Hex(0xFF, 0xDC, 0x62),
        Mult2Color = Hex(0xFF, 0x9C, 0x20),
        Mult3Color = Hex(0x50, 0xE6, 0x44),
        Mult4Color = Hex(0xFF, 0xB8, 0x24),
        SpCyan = Hex(0x1E, 0xE4, 0xFF),
        RailNormal = Hex(0xCC, 0xAC, 0x62),
        RailStarPower = Hex(0x18, 0xEC, 0xFF),
        RailEmissionBoost = 2.25f,
        BarMain = Hex(0x14, 0xD4, 0xFF),
        BarFlow = Hex(0x88, 0xF6, 0xFF),
        BarPulse = new Color(1.4f, 4.2f, 5.0f, 1f),
        RailBottomX = 380f,
        RailBottomY = -540f,
        RailTopX = 145f,
        RailTopY = -12f,
    };

    private static GhEraTheme MakeModern(string key) => new()
    {
        GameKey = key,
        ScoreDigits = Hex(0xE0, 0xF4, 0xFF),
        Mult2Color = Hex(0xFF, 0xA8, 0x28),
        Mult3Color = Hex(0x38, 0xE8, 0x80),
        Mult4Color = Hex(0x40, 0xC4, 0xFF),
        SpCyan = Hex(0x20, 0xF2, 0xFF),
        RailNormal = Hex(0x98, 0xA6, 0xB8),
        RailStarPower = Hex(0x20, 0xF4, 0xFF),
        RailEmissionBoost = 2.3f,
        BarMain = Hex(0x18, 0xDC, 0xFF),
        BarFlow = Hex(0x98, 0xFC, 0xFF),
        BarPulse = new Color(1.5f, 4.4f, 5.2f, 1f),
        RailBottomX = 380f,
        RailBottomY = -540f,
        RailTopX = 145f,
        RailTopY = -12f,
    };

    public static GhEraTheme Get(string gameKey)
    {
        if (string.IsNullOrEmpty(gameKey))
            return null;
        return Themes.TryGetValue(gameKey, out var t) ? t : MakeGh3(gameKey);
    }

    private static Color Hex(byte r, byte g, byte b, byte a = 255) =>
        new(r / 255f, g / 255f, b / 255f, a / 255f);
}

/// <summary>
/// High-energy crackling electric-cyan Guitar Hero Star Power rail lightning!
/// Locked to the exact measured rail slope of YARG's GH cameras: renders a thick blazing
/// outer cyan electric aura + twin jagged white-hot crackling bolts + dynamic outward forks,
/// fading smoothly at the exact top of the highway (zero overhang into the sky!).
/// </summary>
internal sealed class GhLightningGraphic : MaskableGraphic
{
    private const int SegmentsPerBolt = 15;
    private const int ForkCount = 6;

    private readonly Vector2[][] _auraBands = { new Vector2[SegmentsPerBolt + 1], new Vector2[SegmentsPerBolt + 1] };
    private readonly Vector2[][] _boltPoints =
    {
        new Vector2[SegmentsPerBolt + 1],
        new Vector2[SegmentsPerBolt + 1],
        new Vector2[SegmentsPerBolt + 1],
        new Vector2[SegmentsPerBolt + 1],
    };
    private readonly Vector2[][] _forks = new Vector2[ForkCount][];
    private readonly bool[] _forkActive = new bool[ForkCount];

    private readonly System.Random _rng = new();
    private float _regenTimer;
    private float _intensity;
    private Color _cyanColor = new(0.08f, 0.92f, 1f, 1f);
    private GhEraTheme _theme;

    public void SetTheme(GhEraTheme theme)
    {
        _theme = theme;
        for (int i = 0; i < ForkCount; i++)
            _forks[i] ??= new Vector2[4];
    }

    public void SetState(float intensity, Color cyanColor)
    {
        bool wasVisible = _intensity > 0.01f;
        _intensity = Mathf.Clamp01(intensity);
        _cyanColor = cyanColor;

        if (_intensity > 0.01f)
        {
            _regenTimer -= Time.unscaledDeltaTime;
            if (!wasVisible || _regenTimer <= 0f)
            {
                _regenTimer = 0.036f; // ~28fps crisp electric crackle!
                RegenerateBolts();
                SetVerticesDirty();
            }
        }
        else if (wasVisible)
        {
            SetVerticesDirty();
        }
    }

    private void RegenerateBolts()
    {
        float bx = _theme?.RailBottomX ?? 383f;
        float by = _theme?.RailBottomY ?? -540f;
        float tx = _theme?.RailTopX ?? 146f;
        float ty = _theme?.RailTopY ?? -25f;

        Vector2 leftBot = new(-bx, by);
        Vector2 leftTop = new(-tx, ty);
        Vector2 rightBot = new(bx, by);
        Vector2 rightTop = new(tx, ty);

        GenerateBolt(_auraBands[0], leftBot + new Vector2(-10f, 0f), leftTop + new Vector2(-4f, 0f), 9f, 0.65f);
        GenerateBolt(_auraBands[1], rightBot + new Vector2(10f, 0f), rightTop + new Vector2(4f, 0f), 9f, 0.65f);

        GenerateBolt(_boltPoints[0], leftBot + new Vector2(-4f, 0f), leftTop + new Vector2(-2f, 0f), 20f, 1.0f);
        GenerateBolt(_boltPoints[1], leftBot + new Vector2(-14f, 0f), leftTop + new Vector2(-6f, 0f), 14f, 0.9f);
        GenerateBolt(_boltPoints[2], rightBot + new Vector2(4f, 0f), rightTop + new Vector2(2f, 0f), 20f, 1.0f);
        GenerateBolt(_boltPoints[3], rightBot + new Vector2(14f, 0f), rightTop + new Vector2(6f, 0f), 14f, 0.9f);

        for (int f = 0; f < ForkCount; f++)
        {
            _forks[f] ??= new Vector2[4];
            _forkActive[f] = _rng.NextDouble() < 0.72;
            if (!_forkActive[f])
                continue;

            bool left = f < ForkCount / 2;
            var parent = _boltPoints[left ? 0 : 2];
            int idx = _rng.Next(2, SegmentsPerBolt - 3);
            Vector2 p0 = parent[idx];
            float outSign = left ? -1f : 1f;
            float len = 28f + (float)_rng.NextDouble() * 44f;
            float yUp = 16f + (float)_rng.NextDouble() * 34f;
            Vector2 p3 = p0 + new Vector2(outSign * len, yUp);
            _forks[f][0] = p0;
            _forks[f][1] = Vector2.Lerp(p0, p3, 0.36f) + new Vector2(outSign * 6f, ((float)_rng.NextDouble() - 0.5f) * 18f);
            _forks[f][2] = Vector2.Lerp(p0, p3, 0.72f) + new Vector2(outSign * 4f, ((float)_rng.NextDouble() - 0.5f) * 16f);
            _forks[f][3] = p3;
        }
    }

    private void GenerateBolt(Vector2[] pts, Vector2 start, Vector2 end, float jitter, float envScale)
    {
        Vector2 dir = (end - start).normalized;
        Vector2 perp = new(-dir.y, dir.x);

        pts[0] = start;
        pts[SegmentsPerBolt] = end;

        for (int i = 1; i < SegmentsPerBolt; i++)
        {
            float t = i / (float)SegmentsPerBolt;
            Vector2 basePt = Vector2.Lerp(start, end, t);
            float env = Mathf.Sin(t * Mathf.PI) * (1.15f - 0.60f * t) * envScale;
            float offset = ((float)_rng.NextDouble() * 2f - 1f) * jitter * env;
            pts[i] = basePt + perp * offset;
        }
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (_intensity <= 0.01f)
            return;

        Color outerAura = new(_cyanColor.r, _cyanColor.g, _cyanColor.b, 0.28f * _intensity);
        Color midAura = new(Mathf.Lerp(_cyanColor.r, 1f, 0.25f), Mathf.Lerp(_cyanColor.g, 1f, 0.25f), 1f, 0.42f * _intensity);
        for (int a = 0; a < _auraBands.Length; a++)
        {
            EmitPolyline(vh, _auraBands[a], 44f, outerAura, 0.58f);
            EmitPolyline(vh, _auraBands[a], 22f, midAura, 0.64f);
        }

        Color glowCol = new(_cyanColor.r, _cyanColor.g, _cyanColor.b, 0.56f * _intensity);
        Color coreCol = new(0.95f, 0.99f, 1f, 0.98f * _intensity);
        for (int b = 0; b < _boltPoints.Length; b++)
        {
            bool primary = (b == 0 || b == 2);
            EmitPolyline(vh, _boltPoints[b], primary ? 13f : 8f, glowCol, 0.66f);
            EmitPolyline(vh, _boltPoints[b], primary ? 4.0f : 2.2f, coreCol, 0.68f);
        }

        Color forkGlow = new(_cyanColor.r, _cyanColor.g, _cyanColor.b, 0.45f * _intensity);
        Color forkCore = new(0.92f, 0.99f, 1f, 0.88f * _intensity);
        for (int f = 0; f < ForkCount; f++)
        {
            if (!_forkActive[f] || _forks[f] == null)
                continue;
            EmitPolyline(vh, _forks[f], 7.5f, forkGlow, 0.35f);
            EmitPolyline(vh, _forks[f], 2.2f, forkCore, 0.35f);
        }
    }

    private static void EmitPolyline(VertexHelper vh, Vector2[] pts, float baseWidth, Color baseColor, float fadeStartT)
    {
        for (int i = 0; i < pts.Length - 1; i++)
        {
            float t0 = i / (float)(pts.Length - 1);
            float t1 = (i + 1) / (float)(pts.Length - 1);

            float a0 = t0 > fadeStartT ? Mathf.Clamp01(1f - (t0 - fadeStartT) / (1f - fadeStartT)) : 1f;
            float a1 = t1 > fadeStartT ? Mathf.Clamp01(1f - (t1 - fadeStartT) / (1f - fadeStartT)) : 1f;

            float w0 = baseWidth * (1.0f - 0.52f * t0);
            float w1 = baseWidth * (1.0f - 0.52f * t1);

            Vector2 p0 = pts[i];
            Vector2 p1 = pts[i + 1];
            Vector2 seg = p1 - p0;
            float len = seg.magnitude;
            if (len < 0.001f)
                continue;

            Vector2 n = new(-seg.y / len, seg.x / len);

            Color32 c0 = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * a0);
            Color32 c1 = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * a1);

            int idx = vh.currentVertCount;
            vh.AddVert(p0 - n * (w0 * 0.5f), c0, Vector2.zero);
            vh.AddVert(p0 + n * (w0 * 0.5f), c0, Vector2.up);
            vh.AddVert(p1 + n * (w1 * 0.5f), c1, Vector2.one);
            vh.AddVert(p1 - n * (w1 * 0.5f), c1, Vector2.right);

            vh.AddTriangle(idx, idx + 1, idx + 2);
            vh.AddTriangle(idx, idx + 2, idx + 3);
        }
    }
}

/// <summary>
/// Clean, non-duplicating Guitar Hero FX overlay: drives crackling rail-locked lightning bolts,
/// electric cyan sparks, subtle screen-edge Star Power aura, and the animated "STAR POWER!"
/// callout while letting YARG's own era-skinned & GH-positioned ScoreBox, Stars, and FailMeter
/// shine natively with zero duplicate numbers!
/// </summary>
internal sealed class GuitarHeroOverlayFx : MonoBehaviour
{
    public static GuitarHeroOverlayFx Active { get; private set; }
    public bool IsStarPowerActive => _spActive;

    private static Sprite _sparkSprite;
    private static Sprite _auraSprite;
    private static Sprite _radialSprite;

    private GhEraTheme _theme;
    private GameManager _gameManager;
    private Canvas _canvas;

    private Image _auraImage;
    private GhLightningGraphic _lightning;
    private float _spIntensity;
    private float _deployFlash;

    private TMP_FontAsset _rockFont;

    private RectTransform _calloutRoot;
    private CanvasGroup _calloutGroup;
    private Image _calloutRadial;
    private TextMeshProUGUI _calloutText;
    private float _calloutTimer;
    private float _calloutDuration;

    private bool _spActive;
    private bool _wasSpActive;
    private bool _songEnded;

    private sealed class SparkSlot
    {
        public RectTransform Rect;
        public Image Img;
        public float Life;
        public float MaxLife;
        public Vector2 Velocity;
        public float BaseScale;
        public bool Alive;
    }

    private const int SparkPoolSize = 24;
    private readonly SparkSlot[] _sparks = new SparkSlot[SparkPoolSize];
    private float _sparkAccum;
    private readonly System.Random _rng = new();

    public static GuitarHeroOverlayFx EnsureForCurrentSong(GhEraTheme theme, GameManager gm)
    {
        if (theme == null)
            return null;

        if (Active != null)
        {
            if (Active._theme?.GameKey == theme.GameKey)
            {
                if (gm != null) Active._gameManager = gm;
                return Active;
            }
            DestroyActive();
        }

        try
        {
            var go = new GameObject("YARG_GameStyleSwitcher_GhOverlayFx");
            var fx = go.AddComponent<GuitarHeroOverlayFx>();
            fx.Initialize(theme, gm);
            Active = fx;
            return fx;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Could not initialize GuitarHeroOverlayFx: {ex.Message}");
            return null;
        }
    }

    public static void DestroyActive()
    {
        if (Active != null)
        {
            try
            {
                Destroy(Active.gameObject);
            }
            catch
            {
                // Ignore if scene already unloaded
            }
            Active = null;
        }
    }

    public void ForceStopEffects(bool permanent = true)
    {
        if (permanent)
            _songEnded = true;

        _spActive = false;
        _wasSpActive = false;
        _spIntensity = 0f;
        _deployFlash = 0f;
        _calloutTimer = 0f;
        _sparkAccum = 0f;

        if (_calloutGroup != null)
            _calloutGroup.alpha = 0f;

        if (_auraImage != null && _theme != null)
            _auraImage.color = new Color(_theme.SpCyan.r, _theme.SpCyan.g, _theme.SpCyan.b, 0f);

        if (_lightning != null && _theme != null)
            _lightning.SetState(0f, _theme.SpCyan);

        for (int i = 0; i < SparkPoolSize; i++)
        {
            var s = _sparks[i];
            if (s == null)
                continue;
            s.Alive = false;
            if (s.Img != null && s.Img.gameObject.activeSelf)
                s.Img.gameObject.SetActive(false);
        }

        if (permanent && _canvas != null)
            _canvas.enabled = false;
    }

    public void UpdateStarPower(float amount, bool active)
    {
        if (_songEnded)
            return;

        _spActive = active;

        if (active && !_wasSpActive)
        {
            _wasSpActive = true;
            _deployFlash = 1.0f;
            Patches.ClearActiveReadyNotifications();
            TriggerStarPowerBanner();
            for (int i = 0; i < 10; i++)
                SpawnElectricSpark();
        }
        else if (!active && _wasSpActive)
        {
            _wasSpActive = false;
        }
    }

    public void TriggerStarPowerBanner()
    {
        if (_calloutText == null)
            return;

        ApplyFontOrFallback(_calloutText, _rockFont);
        _calloutText.text = "STAR POWER!";
        _calloutDuration = 1.25f;
        _calloutTimer = _calloutDuration;
    }

    private TMP_FontAsset LoadGhFont(string fileName)
    {
        var f = HudSkinManager.TryLoadFont(_theme.GameKey, fileName);
        if (f != null)
            return f;
        if (!string.Equals(_theme.GameKey, "GH3", StringComparison.OrdinalIgnoreCase))
            return HudSkinManager.TryLoadFont("GH3", fileName);
        return null;
    }

    private void Initialize(GhEraTheme theme, GameManager gm)
    {
        _theme = theme;
        _gameManager = gm;
        EnsureSprites();
        _rockFont = LoadGhFont("gh_rock.ttf");

        _canvas = gameObject.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 1; // Below Pause Menu & ConfigurationManager!

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // 1. Subtle electric-cyan Star Power edge aura
        var auraGo = CreateUiChild("SpEdgeAura", transform);
        StretchFull(auraGo.GetComponent<RectTransform>());
        _auraImage = auraGo.AddComponent<Image>();
        _auraImage.sprite = _auraSprite;
        _auraImage.raycastTarget = false;
        _auraImage.color = new Color(theme.SpCyan.r, theme.SpCyan.g, theme.SpCyan.b, 0f);

        // 2. Exact rail-calibrated crackling electric-cyan lightning + outer aura + forks
        var lightGo = CreateUiChild("CracklingLightning", transform);
        var lightRect = lightGo.GetComponent<RectTransform>();
        lightRect.anchorMin = new Vector2(0.5f, 0.5f);
        lightRect.anchorMax = new Vector2(0.5f, 0.5f);
        lightRect.anchoredPosition = Vector2.zero;
        lightRect.sizeDelta = new Vector2(1920f, 1080f);
        _lightning = lightGo.AddComponent<GhLightningGraphic>();
        _lightning.SetTheme(theme);
        _lightning.raycastTarget = false;

        // 3. Electric-cyan spark pool
        var spCont = CreateUiChild("ElectricSparks", transform);
        StretchFull(spCont.GetComponent<RectTransform>());
        for (int i = 0; i < SparkPoolSize; i++)
        {
            var sg = CreateUiChild($"GhSpark_{i}", spCont.transform);
            var sr = sg.GetComponent<RectTransform>();
            sr.anchorMin = Vector2.zero;
            sr.anchorMax = Vector2.zero;
            sr.sizeDelta = new Vector2(30f, 30f);
            var si = sg.AddComponent<Image>();
            si.sprite = _sparkSprite;
            si.raycastTarget = false;
            sg.SetActive(false);
            _sparks[i] = new SparkSlot { Rect = sr, Img = si };
        }

        // 4. Upper-center Animated "STAR POWER!" Banner
        BuildStarPowerCallout();
    }

    private void BuildStarPowerCallout()
    {
        var callGo = CreateUiChild("GhStarPowerCallout", transform);
        _calloutRoot = callGo.GetComponent<RectTransform>();
        _calloutRoot.anchorMin = new Vector2(0.5f, 0.78f);
        _calloutRoot.anchorMax = new Vector2(0.5f, 0.78f);
        _calloutRoot.anchoredPosition = Vector2.zero;
        _calloutRoot.sizeDelta = new Vector2(740f, 175f);
        _calloutGroup = callGo.AddComponent<CanvasGroup>();
        _calloutGroup.alpha = 0f;
        _calloutGroup.blocksRaycasts = false;
        _calloutGroup.interactable = false;

        var radGo = CreateUiChild("SpRadial", callGo.transform);
        var radRect = radGo.GetComponent<RectTransform>();
        radRect.anchorMin = new Vector2(0.5f, 0.5f);
        radRect.anchorMax = new Vector2(0.5f, 0.5f);
        radRect.sizeDelta = new Vector2(420f, 420f);
        _calloutRadial = radGo.AddComponent<Image>();
        _calloutRadial.sprite = _radialSprite;
        _calloutRadial.raycastTarget = false;
        _calloutRadial.color = new Color(_theme.SpCyan.r, _theme.SpCyan.g, _theme.SpCyan.b, 0.56f);

        var txtGo = CreateUiChild("SpCalloutText", callGo.transform);
        StretchFull(txtGo.GetComponent<RectTransform>());
        _calloutText = txtGo.AddComponent<TextMeshProUGUI>();
        ApplyFontOrFallback(_calloutText, _rockFont);
        _calloutText.text = "STAR POWER!";
        _calloutText.fontSize = _rockFont != null ? 74f : 64f;
        _calloutText.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        _calloutText.alignment = TextAlignmentOptions.Center;
        _calloutText.textWrappingMode = TextWrappingModes.NoWrap;
        _calloutText.characterSpacing = 5f;
        _calloutText.color = Color.Lerp(Color.white, _theme.SpCyan, 0.28f);
        _calloutText.outlineWidth = 0.28f;
        _calloutText.outlineColor = new Color32(0, 20, 36, 245);
        _calloutText.raycastTarget = false;
    }

    private void Update()
    {
        if (_songEnded)
            return;

        if (_gameManager == null)
            _gameManager = FindFirstObjectByType<GameManager>();

        bool songEnding = _gameManager != null
            && (_gameManager.PlayerHasFailed
                || (_gameManager.SongLength > 1.0 && _gameManager.SongTime >= _gameManager.SongLength - 0.15));
        if (songEnding)
        {
            ForceStopEffects(permanent: true);
            return;
        }

        bool paused = _gameManager != null && _gameManager.Paused;
        if (_canvas != null && _canvas.enabled == paused)
            _canvas.enabled = !paused;
        if (paused)
            return;

        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f || dt > 0.25f)
            dt = 0.016f;

        UpdateStarPowerEffects(dt);
        UpdateCalloutBanner(dt);
        UpdateSparks(dt);
    }

    private void UpdateStarPowerEffects(float dt)
    {
        bool auraEnabled = Plugin.Instance?.EnableOverdriveScreenAura.Value ?? true;

        float target = _spActive ? 1f : 0f;
        _spIntensity = Mathf.Lerp(_spIntensity, target, dt * (_spActive ? 9f : 4.5f));

        if (_deployFlash > 0f)
            _deployFlash = Mathf.Max(0f, _deployFlash - dt * 2.8f);

        if (_lightning != null)
        {
            bool singleTrack = _gameManager == null || _gameManager.Players == null || _gameManager.Players.Count <= 1;
            _lightning.SetState(singleTrack ? _spIntensity : 0f, _theme.SpCyan);
        }

        if (_auraImage != null)
        {
            float a = auraEnabled
                ? Mathf.Clamp01(_spIntensity * (0.16f + 0.06f * Mathf.Sin(Time.unscaledTime * 8.5f)) + _deployFlash * 0.30f)
                : 0f;
            _auraImage.color = new Color(_theme.SpCyan.r, _theme.SpCyan.g, _theme.SpCyan.b, a);
        }
    }

    private void UpdateCalloutBanner(float dt)
    {
        if (_calloutTimer <= 0f)
        {
            if (_calloutGroup != null && _calloutGroup.alpha > 0f)
                _calloutGroup.alpha = 0f;
            return;
        }

        _calloutTimer = Mathf.Max(0f, _calloutTimer - dt);
        float p = 1f - (_calloutTimer / Mathf.Max(0.01f, _calloutDuration));

        float scale = p < 0.14f
            ? Mathf.Lerp(0.45f, 1.18f, 1f - Mathf.Pow(1f - p / 0.14f, 3f))
            : (p < 0.28f ? Mathf.Lerp(1.18f, 1.0f, (p - 0.14f) / 0.14f) : 1.0f + (p - 0.28f) * 0.14f);
        float alpha = p < 0.12f ? p / 0.12f : (p > 0.72f ? 1f - Mathf.Pow((p - 0.72f) / 0.28f, 2f) : 1f);

        _calloutGroup.alpha = Mathf.Clamp01(alpha);
        _calloutRoot.localScale = new Vector3(scale, scale, 1f);
        _calloutRoot.anchoredPosition = new Vector2(0f, p * 44f);
        if (_calloutRadial != null)
            _calloutRadial.rectTransform.Rotate(0f, 0f, dt * 75f);
    }

    private void UpdateSparks(float dt)
    {
        if (_spActive)
        {
            _sparkAccum += dt * 16f;
            while (_sparkAccum >= 1f)
            {
                _sparkAccum -= 1f;
                SpawnElectricSpark();
            }
        }

        for (int i = 0; i < SparkPoolSize; i++)
        {
            var s = _sparks[i];
            if (!s.Alive)
                continue;

            s.Life -= dt;
            if (s.Life <= 0f)
            {
                s.Alive = false;
                s.Img.gameObject.SetActive(false);
                continue;
            }

            float p = 1f - (s.Life / s.MaxLife);
            s.Rect.anchoredPosition += s.Velocity * dt;
            float fade = 1f - p * p;
            float sc = s.BaseScale * (1.1f - 0.55f * p);
            s.Rect.localScale = new Vector3(sc, sc, 1f);
            s.Img.color = new Color(
                Mathf.Lerp(_theme.SpCyan.r, 1f, 0.45f),
                Mathf.Lerp(_theme.SpCyan.g, 1f, 0.45f),
                1f,
                fade * 0.95f);
        }
    }

    private void SpawnElectricSpark()
    {
        bool left = _rng.NextDouble() < 0.5;
        float t = (float)_rng.NextDouble() * 0.85f;
        float bx = _theme?.RailBottomX ?? 383f;
        float tx = _theme?.RailTopX ?? 146f;
        float by = (_theme?.RailBottomY ?? -540f) + 540f;
        float ty = (_theme?.RailTopY ?? -25f) + 540f;

        float x = left ? Mathf.Lerp(960f - bx, 960f - tx, t) : Mathf.Lerp(960f + bx, 960f + tx, t);
        float y = Mathf.Lerp(by + 20f, ty - 15f, t);

        for (int i = 0; i < SparkPoolSize; i++)
        {
            var s = _sparks[i];
            if (s.Alive)
                continue;

            s.Alive = true;
            s.MaxLife = 0.30f + (float)_rng.NextDouble() * 0.36f;
            s.Life = s.MaxLife;
            s.BaseScale = 0.65f + (float)_rng.NextDouble() * 0.72f;
            float outX = (left ? -1f : 1f) * (45f + (float)_rng.NextDouble() * 110f);
            s.Velocity = new Vector2(outX, 65f + (float)_rng.NextDouble() * 115f);
            s.Rect.anchoredPosition = new Vector2(x, y);
            s.Img.gameObject.SetActive(true);
            return;
        }
    }

    private static void ApplyFontOrFallback(TextMeshProUGUI tmp, TMP_FontAsset preferred)
    {
        if (tmp == null)
            return;

        if (preferred != null)
        {
            tmp.font = preferred;
            return;
        }

        if (!RockBandOverlayFx.IsValidAlphaFont(RockBandOverlayFx.CachedGameFont))
            RockBandOverlayFx.CachedGameFont = null;

        if (RockBandOverlayFx.CachedGameFont == null)
        {
            if (RockBandOverlayFx.IsValidAlphaFont(TMP_Settings.defaultFontAsset))
            {
                RockBandOverlayFx.CachedGameFont = TMP_Settings.defaultFontAsset;
            }
            else
            {
                var all = FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] != null && all[i] != tmp && RockBandOverlayFx.IsValidAlphaFont(all[i].font))
                    {
                        RockBandOverlayFx.CachedGameFont = all[i].font;
                        break;
                    }
                }
            }
        }

        if (RockBandOverlayFx.CachedGameFont != null)
            tmp.font = RockBandOverlayFx.CachedGameFont;
    }

    private static GameObject CreateUiChild(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void StretchFull(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    private static void EnsureSprites()
    {
        _sparkSprite ??= BuildSparkSprite();
        _auraSprite ??= BuildAuraSprite();
        _radialSprite ??= BuildRadialSprite();
    }

    private static Sprite MakeSprite(Texture2D tex)
    {
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        tex.hideFlags = HideFlags.HideAndDontSave;
        var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        sp.hideFlags = HideFlags.HideAndDontSave;
        return sp;
    }

    private static Sprite BuildSparkSprite()
    {
        const int sz = 40;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = sz * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = Mathf.Abs(x - c) / c;
                float dy = Mathf.Abs(y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float core = Mathf.Pow(Mathf.Clamp01(1f - d * 1.25f), 2.0f);
                float sx = Mathf.Clamp01(1f - dy * 6f) * Mathf.Clamp01(1f - dx);
                float sy = Mathf.Clamp01(1f - dx * 6f) * Mathf.Clamp01(1f - dy);
                float a = Mathf.Clamp01(core + Mathf.Max(sx, sy) * 0.9f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        return MakeSprite(tex);
    }

    private static Sprite BuildAuraSprite()
    {
        const int sz = 128;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        for (int y = 0; y < sz; y++)
        {
            float ny = y / (float)(sz - 1);
            for (int x = 0; x < sz; x++)
            {
                float nx = x / (float)(sz - 1);
                float ex = Mathf.Clamp01(1f - Mathf.Min(nx, 1f - nx) * 5.2f);
                float eb = Mathf.Clamp01(1f - ny * 4.5f) * 0.55f;
                float a = Mathf.Clamp01(Mathf.Pow(ex, 1.8f) * 0.95f + Mathf.Pow(eb, 2f) * 0.6f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        return MakeSprite(tex);
    }

    private static Sprite BuildRadialSprite()
    {
        const int sz = 128;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = sz * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            float dy = (y - c) / c;
            for (int x = 0; x < sz; x++)
            {
                float dx = (x - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d >= 1f) { tex.SetPixel(x, y, Color.clear); continue; }
                float ang = Mathf.Atan2(dy, dx);
                float rays = 0.5f + 0.5f * Mathf.Cos(ang * 16f);
                float fall = Mathf.Pow(1f - d, 1.6f);
                float core = Mathf.Pow(Mathf.Clamp01(1f - d * 2f), 2f);
                float a = Mathf.Clamp01(fall * (0.25f + 0.75f * rays * rays) + core * 0.85f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        return MakeSprite(tex);
    }
}
