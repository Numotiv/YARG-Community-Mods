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
    public Color AmpBody { get; set; }
    public Color AmpBezel { get; set; }
    public Color ScoreDigits { get; set; }
    public Color StreakPip { get; set; }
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
        AmpBody = Hex(0x18, 0x16, 0x1B, 0xEC),
        AmpBezel = Hex(0xD8, 0xC2, 0x6E),
        ScoreDigits = Hex(0xF6, 0xF8, 0xFF),
        StreakPip = Hex(0xFF, 0xD2, 0x38),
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
        // Hero 2 camera (flatter angle)
        RailBottomX = 392f,
        RailBottomY = -540f,
        RailTopX = 148f,
        RailTopY = -48f,
    };

    private static GhEraTheme MakeGh3(string key) => new()
    {
        GameKey = key,
        AmpBody = Hex(0x13, 0x10, 0x1B, 0xEE),
        AmpBezel = Hex(0xB8, 0xBC, 0xCC),
        ScoreDigits = Hex(0xC6, 0xFF, 0x4E), // Iconic GH3 neon green-gold 7-segment LED digits!
        StreakPip = Hex(0xFF, 0x5A, 0xEE),   // Iconic GH3 hot pink-white streak lamps!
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
        AmpBody = Hex(0x17, 0x14, 0x11, 0xEC),
        AmpBezel = Hex(0xCE, 0xAA, 0x5C),
        ScoreDigits = Hex(0xFF, 0xDC, 0x62),
        StreakPip = Hex(0xFF, 0xAA, 0x28),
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
        // Hero Traveling the World camera
        RailBottomX = 380f,
        RailBottomY = -540f,
        RailTopX = 145f,
        RailTopY = -12f,
    };

    private static GhEraTheme MakeModern(string key) => new()
    {
        GameKey = key,
        AmpBody = Hex(0x10, 0x14, 0x1D, 0xEC),
        AmpBezel = Hex(0x8E, 0xA2, 0xBC),
        ScoreDigits = Hex(0xE0, 0xF4, 0xFF),
        StreakPip = Hex(0x38, 0xD4, 0xFF),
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

        // Soft undulating electric aura bands hugging just outside each outer rail (GH3 style!)
        GenerateBolt(_auraBands[0], leftBot + new Vector2(-10f, 0f), leftTop + new Vector2(-4f, 0f), 9f, 0.65f);
        GenerateBolt(_auraBands[1], rightBot + new Vector2(10f, 0f), rightTop + new Vector2(4f, 0f), 9f, 0.65f);

        // Primary & secondary jagged electric bolts crackling right along both rails!
        GenerateBolt(_boltPoints[0], leftBot + new Vector2(-4f, 0f), leftTop + new Vector2(-2f, 0f), 20f, 1.0f);
        GenerateBolt(_boltPoints[1], leftBot + new Vector2(-14f, 0f), leftTop + new Vector2(-6f, 0f), 14f, 0.9f);
        GenerateBolt(_boltPoints[2], rightBot + new Vector2(4f, 0f), rightTop + new Vector2(2f, 0f), 20f, 1.0f);
        GenerateBolt(_boltPoints[3], rightBot + new Vector2(14f, 0f), rightTop + new Vector2(6f, 0f), 14f, 0.9f);

        // Dynamic electric fork offshoots snapping outward off the rails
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
            // Keep tight against rail at bottom & fade jitter cleanly toward top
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

        // Layer 1: Wide blazing cyan electric rail aura (matches GH3's glowing cyan outer border!)
        Color outerAura = new(_cyanColor.r, _cyanColor.g, _cyanColor.b, 0.28f * _intensity);
        Color midAura = new(Mathf.Lerp(_cyanColor.r, 1f, 0.25f), Mathf.Lerp(_cyanColor.g, 1f, 0.25f), 1f, 0.42f * _intensity);
        for (int a = 0; a < _auraBands.Length; a++)
        {
            EmitPolyline(vh, _auraBands[a], 44f, outerAura, 0.58f);
            EmitPolyline(vh, _auraBands[a], 22f, midAura, 0.64f);
        }

        // Layer 2: Twin crackling jagged bolts (cyan halo + razor-sharp white-hot core)
        Color glowCol = new(_cyanColor.r, _cyanColor.g, _cyanColor.b, 0.56f * _intensity);
        Color coreCol = new(0.95f, 0.99f, 1f, 0.98f * _intensity);
        for (int b = 0; b < _boltPoints.Length; b++)
        {
            bool primary = (b == 0 || b == 2);
            EmitPolyline(vh, _boltPoints[b], primary ? 13f : 8f, glowCol, 0.66f);
            EmitPolyline(vh, _boltPoints[b], primary ? 4.0f : 2.2f, coreCol, 0.68f);
        }

        // Layer 3: Dynamic outward electric forks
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

internal sealed class GuitarHeroOverlayFx : MonoBehaviour
{
    public static GuitarHeroOverlayFx Active { get; private set; }
    public bool IsStarPowerActive => _spActive;

    private static Sprite _fallbackGaugeSprite;
    private static Sprite _fallbackNeedleSprite;
    private static Sprite _fallbackBulbSprite;
    private static Sprite _fallbackAmpPanelSprite;
    private static Sprite _circleOrbSprite;
    private static Sprite _starSprite;
    private static Sprite _sparkSprite;
    private static Sprite _auraSprite;
    private static Sprite _radialSprite;

    private GhEraTheme _theme;
    private GameManager _gameManager;
    private Canvas _canvas;

    // Screen-edge electric-cyan Star Power aura + exact rail-hugging crackling lightning
    private Image _auraImage;
    private GhLightningGraphic _lightning;
    private float _spIntensity;
    private float _deployFlash;

    // Authentic GH3 runtime fonts (loaded from HUD/GH3/*.ttf if present)
    private TMP_FontAsset _ledFont;
    private TMP_FontAsset _rockFont;
    private TMP_FontAsset _counterFont;

    // Animated "STAR POWER!" callout banner
    private RectTransform _calloutRoot;
    private CanvasGroup _calloutGroup;
    private Image _calloutRadial;
    private TextMeshProUGUI _calloutText;
    private float _calloutTimer;
    private float _calloutDuration;

    // Right flank: Curved Speedometer Rock Meter + 5 Iconic Vacuum-Tube Star Power Bulbs
    private RectTransform _rockMeterRoot;
    private Image _gaugeImg;
    private RectTransform _needleRect;
    private Image _rockLabelGlow;
    private readonly Image[] _spBulbs = new Image[5];
    private float _smoothedHappiness = 0.5f;
    private bool _usingCustomGaugeArt;
    private bool _usingCustomAmpArt;

    // Left flank: GH Score Amp + 5 Stars + 10 Streak Lamps + Giant Multiplier Orb + Streak Readout
    private RectTransform _ampRoot;
    private TextMeshProUGUI _scoreText;
    private TextMeshProUGUI _streakText;
    private TextMeshProUGUI _multText;
    private Image _multOrb;
    private readonly Image[] _starImgs = new Image[5];
    private readonly Image[] _streakPips = new Image[10];
    private int _lastDisplayedScore = -1;
    private int _lastDisplayedStreak = -1;
    private int _lastDisplayedMult = -1;
    private float _multPunchTimer;

    // Normalized Star Power tracking (fed directly from StarpowerBar)
    private float _spAmount;
    private bool _spActive;
    private bool _wasSpActive;

    // Electric cyan sparks pool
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

    public void UpdateStarPower(float amount, bool active)
    {
        _spAmount = Mathf.Clamp01(amount);
        _spActive = active;

        if (active && !_wasSpActive)
        {
            _wasSpActive = true;
            _deployFlash = 1.0f;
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

    private Sprite LoadGhSprite(string fileName, Sprite fallback)
    {
        var sp = HudSkinManager.TryLoadSprite(_theme.GameKey, fileName, Vector4.zero);
        if (sp != null)
            return sp;
        if (!string.Equals(_theme.GameKey, "GH3", StringComparison.OrdinalIgnoreCase))
        {
            sp = HudSkinManager.TryLoadSprite("GH3", fileName, Vector4.zero);
            if (sp != null)
                return sp;
        }
        return fallback;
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
        EnsureFallbackSprites();

        // Load authentic GH3 7-segment LED, Heavy Metal/Rock, and Mechanical Counter fonts!
        _ledFont = LoadGhFont("gh_led.ttf");
        _rockFont = LoadGhFont("gh_rock.ttf");
        _counterFont = LoadGhFont("gh_counter.ttf");

        _canvas = gameObject.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 1; // Below Pause Menu & ConfigurationManager!

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // 1. Electric-cyan Star Power edge aura
        var auraGo = CreateUiChild("SpEdgeAura", transform);
        StretchFull(auraGo.GetComponent<RectTransform>());
        _auraImage = auraGo.AddComponent<Image>();
        _auraImage.sprite = _auraSprite;
        _auraImage.raycastTarget = false;
        _auraImage.color = new Color(theme.SpCyan.r, theme.SpCyan.g, theme.SpCyan.b, 0f);

        // 2. Exact rail-calibrated crackling electric-cyan lightning + outer cyan energy aura!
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

        // 4. Right-flank Curved Speedometer Rock Meter + 5 Vacuum-Tube Star Power Bulbs
        BuildSpeedometerRockMeter();

        // 5. Left-flank Guitar Hero Score Amp + 5 Stars + 10 Streak Pips + Giant Multiplier Orb
        BuildScoreAmp();

        // 6. Upper-center Animated "STAR POWER!" Banner
        BuildStarPowerCallout();
    }

    private void BuildSpeedometerRockMeter()
    {
        var gaugeSprite = LoadGhSprite("gh_rock_meter.png", _fallbackGaugeSprite);
        var needleSprite = LoadGhSprite("gh_needle.png", _fallbackNeedleSprite);
        var bulbSprite = LoadGhSprite("gh_sp_bulb.png", _fallbackBulbSprite);
        _usingCustomGaugeArt = gaugeSprite != _fallbackGaugeSprite;

        var root = CreateUiChild("GhSpeedometerRockMeter", transform);
        _rockMeterRoot = root.GetComponent<RectTransform>();
        _rockMeterRoot.anchorMin = new Vector2(0.775f, 0.245f);
        _rockMeterRoot.anchorMax = new Vector2(0.775f, 0.245f);
        _rockMeterRoot.anchoredPosition = Vector2.zero;
        _rockMeterRoot.sizeDelta = new Vector2(280f, 280f);

        // 5 Iconic GH3 Vacuum-Tube Star Power Bulbs seated right behind the top steel bezel!
        float[] bulbAngles = { 134f, 112f, 90f, 68f, 46f };
        float[] bulbScales = { 0.88f, 0.96f, 1.08f, 0.96f, 0.88f };
        for (int i = 0; i < 5; i++)
        {
            float deg = bulbAngles[i];
            float rad = deg * Mathf.Deg2Rad;
            float radius = _usingCustomGaugeArt ? 116f : 96f;

            var bGo = CreateUiChild($"SpBulb_{i}", root.transform);
            var br = bGo.GetComponent<RectTransform>();
            br.anchorMin = new Vector2(0.5f, 0.43f);
            br.anchorMax = new Vector2(0.5f, 0.43f);
            br.anchoredPosition = new Vector2(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius);
            br.sizeDelta = new Vector2(48f * bulbScales[i], 64f * bulbScales[i]);
            br.localRotation = Quaternion.Euler(0f, 0f, deg - 90f);

            var bi = bGo.AddComponent<Image>();
            bi.sprite = bulbSprite;
            bi.raycastTarget = false;
            bi.color = new Color(0.45f, 0.50f, 0.54f, 0.95f);
            _spBulbs[i] = bi;
        }

        // Main speedometer gauge dial
        var gGo = CreateUiChild("GaugeDial", root.transform);
        var gr = gGo.GetComponent<RectTransform>();
        gr.anchorMin = new Vector2(0.5f, 0.43f);
        gr.anchorMax = new Vector2(0.5f, 0.43f);
        gr.anchoredPosition = Vector2.zero;
        gr.sizeDelta = _usingCustomGaugeArt ? new Vector2(246f, 246f) : new Vector2(226f, 226f);
        _gaugeImg = gGo.AddComponent<Image>();
        _gaugeImg.sprite = gaugeSprite;
        _gaugeImg.raycastTarget = false;

        if (!_usingCustomGaugeArt)
        {
            var rlGo = CreateUiChild("RockLabel", gGo.transform);
            var rlr = rlGo.GetComponent<RectTransform>();
            rlr.anchorMin = new Vector2(0.5f, 0.34f);
            rlr.anchorMax = new Vector2(0.5f, 0.34f);
            rlr.anchoredPosition = Vector2.zero;
            rlr.sizeDelta = new Vector2(140f, 44f);
            var rlTmp = rlGo.AddComponent<TextMeshProUGUI>();
            ApplyFontOrFallback(rlTmp, _rockFont);
            rlTmp.text = "ROCK";
            rlTmp.fontSize = 32f;
            rlTmp.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            rlTmp.alignment = TextAlignmentOptions.Center;
            rlTmp.textWrappingMode = TextWrappingModes.NoWrap;
            rlTmp.color = new Color(0.92f, 0.96f, 0.88f, 0.95f);
            rlTmp.outlineWidth = 0.26f;
            rlTmp.outlineColor = new Color32(10, 12, 14, 240);
            rlTmp.raycastTarget = false;
        }

        var glowGo = CreateUiChild("SpHubGlow", gGo.transform);
        var glr = glowGo.GetComponent<RectTransform>();
        glr.anchorMin = new Vector2(0.5f, 0.24f);
        glr.anchorMax = new Vector2(0.5f, 0.24f);
        glr.sizeDelta = new Vector2(120f, 120f);
        _rockLabelGlow = glowGo.AddComponent<Image>();
        _rockLabelGlow.sprite = _radialSprite;
        _rockLabelGlow.raycastTarget = false;
        _rockLabelGlow.color = new Color(_theme.SpCyan.r, _theme.SpCyan.g, _theme.SpCyan.b, 0f);

        // Rotating metallic needle pivoted directly over the bottom chrome hub!
        var nGo = CreateUiChild("Needle", gGo.transform);
        _needleRect = nGo.GetComponent<RectTransform>();
        _needleRect.anchorMin = new Vector2(0.5f, _usingCustomGaugeArt ? 0.175f : 0.23f);
        _needleRect.anchorMax = new Vector2(0.5f, _usingCustomGaugeArt ? 0.175f : 0.23f);
        _needleRect.pivot = new Vector2(0.5f, _usingCustomGaugeArt ? 0.155f : 0.14f);
        _needleRect.anchoredPosition = Vector2.zero;
        _needleRect.sizeDelta = _usingCustomGaugeArt ? new Vector2(48f, 158f) : new Vector2(26f, 108f);
        var nImg = nGo.AddComponent<Image>();
        nImg.sprite = needleSprite;
        nImg.raycastTarget = false;
    }

    private void BuildScoreAmp()
    {
        var ampSprite = LoadGhSprite("gh_score_amp.png", _fallbackAmpPanelSprite);
        _usingCustomAmpArt = ampSprite != _fallbackAmpPanelSprite;

        var root = CreateUiChild("GhScoreAmp", transform);
        _ampRoot = root.GetComponent<RectTransform>();
        _ampRoot.anchorMin = new Vector2(0.225f, 0.255f);
        _ampRoot.anchorMax = new Vector2(0.225f, 0.255f);
        _ampRoot.anchoredPosition = Vector2.zero;
        _ampRoot.sizeDelta = new Vector2(256f, 268f);

        // 5 Live Golden GH Stars neatly arched across the top of the amp
        for (int i = 0; i < 5; i++)
        {
            var sGo = CreateUiChild($"GhStar_{i}", root.transform);
            var sr = sGo.GetComponent<RectTransform>();
            sr.anchorMin = new Vector2(0.5f, 1f);
            sr.anchorMax = new Vector2(0.5f, 1f);
            sr.anchoredPosition = new Vector2((i - 2) * 38f, 6f);
            sr.sizeDelta = new Vector2(34f, 34f);
            var si = sGo.AddComponent<Image>();
            si.sprite = _starSprite;
            si.raycastTarget = false;
            si.color = new Color(0.20f, 0.22f, 0.26f, 0.65f);
            _starImgs[i] = si;
        }

        // Main Score Amp housing
        var bodyGo = CreateUiChild("AmpBody", root.transform);
        var br = bodyGo.GetComponent<RectTransform>();
        br.anchorMin = new Vector2(0.5f, 0.49f);
        br.anchorMax = new Vector2(0.5f, 0.49f);
        br.sizeDelta = _usingCustomAmpArt ? new Vector2(246f, 246f) : new Vector2(214f, 186f);
        var bImg = bodyGo.AddComponent<Image>();
        bImg.sprite = ampSprite;
        bImg.raycastTarget = false;
        bImg.color = Color.white;

        // 10-Pip Vertical Streak Light Column on the left edge (GH3 style!)
        for (int i = 0; i < 10; i++)
        {
            var pGo = CreateUiChild($"StreakPip_{i}", bodyGo.transform);
            var pr = pGo.GetComponent<RectTransform>();
            pr.anchorMin = new Vector2(0f, _usingCustomAmpArt ? 0.13f : 0.14f);
            pr.anchorMax = new Vector2(0f, _usingCustomAmpArt ? 0.13f : 0.14f);
            pr.anchoredPosition = new Vector2(_usingCustomAmpArt ? -10f : -14f, i * 16.5f);
            pr.sizeDelta = new Vector2(16f, 11f);
            var pi = pGo.AddComponent<Image>();
            pi.sprite = _circleOrbSprite;
            pi.raycastTarget = false;
            pi.color = new Color(0.16f, 0.16f, 0.20f, 0.78f);
            _streakPips[i] = pi;
        }

        // Top 7-Segment LED Score readout (authentic GH3 green-gold digital amp digits, NO commas!)
        var scGo = CreateUiChild("ScoreLed", bodyGo.transform);
        var scr = scGo.GetComponent<RectTransform>();
        scr.anchorMin = new Vector2(0.5f, _usingCustomAmpArt ? 0.735f : 0.81f);
        scr.anchorMax = new Vector2(0.5f, _usingCustomAmpArt ? 0.735f : 0.81f);
        scr.sizeDelta = _usingCustomAmpArt ? new Vector2(150f, 34f) : new Vector2(174f, 40f);
        _scoreText = scGo.AddComponent<TextMeshProUGUI>();
        ApplyFontOrFallback(_scoreText, _ledFont);
        _scoreText.text = "0";
        _scoreText.fontSize = _ledFont != null ? 24f : 27f;
        _scoreText.fontStyle = _ledFont != null ? FontStyles.Normal : FontStyles.Bold;
        _scoreText.characterSpacing = _ledFont != null ? 2.5f : 0f;
        _scoreText.alignment = TextAlignmentOptions.Right;
        _scoreText.textWrappingMode = TextWrappingModes.NoWrap;
        _scoreText.color = _theme.ScoreDigits;
        _scoreText.outlineWidth = 0.12f;
        _scoreText.outlineColor = new Color32(4, 16, 4, 220);
        _scoreText.raycastTarget = false;

        // Center-bottom Giant Glowing Multiplier Orb (heavy rock display font!)
        var orbGo = CreateUiChild("MultOrb", bodyGo.transform);
        var or = orbGo.GetComponent<RectTransform>();
        or.anchorMin = new Vector2(0.5f, _usingCustomAmpArt ? 0.370f : 0.37f);
        or.anchorMax = new Vector2(0.5f, _usingCustomAmpArt ? 0.370f : 0.37f);
        or.sizeDelta = _usingCustomAmpArt ? new Vector2(88f, 88f) : new Vector2(106f, 106f);
        _multOrb = orbGo.AddComponent<Image>();
        _multOrb.sprite = _circleOrbSprite;
        _multOrb.raycastTarget = false;
        _multOrb.color = new Color(0.28f, 0.32f, 0.38f, 0.90f);

        var mtGo = CreateUiChild("MultText", orbGo.transform);
        StretchFull(mtGo.GetComponent<RectTransform>());
        _multText = mtGo.AddComponent<TextMeshProUGUI>();
        ApplyFontOrFallback(_multText, _rockFont);
        _multText.text = "x1";
        _multText.fontSize = _rockFont != null ? 48f : 40f;
        _multText.fontStyle = FontStyles.Bold;
        _multText.alignment = TextAlignmentOptions.Center;
        _multText.textWrappingMode = TextWrappingModes.NoWrap;
        _multText.color = Color.white;
        _multText.outlineWidth = 0.24f;
        _multText.outlineColor = new Color32(10, 6, 16, 245);
        _multText.raycastTarget = false;

        // Bottom-right mechanical Note Streak counter (bold condensed mechanical font!)
        var stBgGo = CreateUiChild("StreakPlate", _usingCustomAmpArt ? bodyGo.transform : root.transform);
        var stBgRect = stBgGo.GetComponent<RectTransform>();
        stBgRect.anchorMin = _usingCustomAmpArt ? new Vector2(0.768f, 0.215f) : new Vector2(0.5f, 0.08f);
        stBgRect.anchorMax = _usingCustomAmpArt ? new Vector2(0.768f, 0.215f) : new Vector2(0.5f, 0.08f);
        stBgRect.sizeDelta = _usingCustomAmpArt ? new Vector2(68f, 24f) : new Vector2(128f, 34f);
        if (!_usingCustomAmpArt)
        {
            var stBgImg = stBgGo.AddComponent<Image>();
            stBgImg.sprite = _fallbackAmpPanelSprite;
            stBgImg.raycastTarget = false;
            stBgImg.color = new Color(0.85f, 0.85f, 0.92f, 0.95f);
        }

        var stGo = CreateUiChild("StreakText", stBgGo.transform);
        StretchFull(stGo.GetComponent<RectTransform>());
        _streakText = stGo.AddComponent<TextMeshProUGUI>();
        ApplyFontOrFallback(_streakText, _counterFont);
        _streakText.text = "0";
        _streakText.fontSize = _usingCustomAmpArt ? 20f : 23f;
        _streakText.characterSpacing = 1.5f;
        _streakText.alignment = TextAlignmentOptions.Center;
        _streakText.textWrappingMode = TextWrappingModes.NoWrap;
        _streakText.color = new Color(0.96f, 0.98f, 1f, 1f);
        _streakText.outlineWidth = 0.16f;
        _streakText.outlineColor = new Color32(6, 6, 12, 245);
        _streakText.raycastTarget = false;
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
        if (_gameManager == null)
            _gameManager = FindFirstObjectByType<GameManager>();

        // Cleanly hide entire custom GH overlay whenever paused so it NEVER covers Pause Menu options!
        bool paused = _gameManager != null && _gameManager.Paused;
        if (_canvas != null && _canvas.enabled == paused)
            _canvas.enabled = !paused;
        if (paused)
            return;

        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f || dt > 0.25f)
            dt = 0.016f;

        UpdateLiveTelemetry(dt);
        UpdateStarPowerEffects(dt);
        UpdateCalloutBanner(dt);
        UpdateSparks(dt);
    }

    private void UpdateLiveTelemetry(float dt)
    {
        if (_gameManager == null || _gameManager.EngineManager == null)
            return;

        bool singleTrack = _gameManager.Players == null || _gameManager.Players.Count <= 1;
        if (_rockMeterRoot != null && _rockMeterRoot.gameObject.activeSelf != singleTrack)
            _rockMeterRoot.gameObject.SetActive(singleTrack);
        if (_ampRoot != null && _ampRoot.gameObject.activeSelf != singleTrack)
            _ampRoot.gameObject.SetActive(singleTrack);

        // 1. Swinging Speedometer Needle driven by live Happiness (0..1)
        float hap = Mathf.Clamp01(_gameManager.EngineManager.Happiness);
        _smoothedHappiness = Mathf.Lerp(_smoothedHappiness, hap, dt * 8.5f);

        float baseAngle = Mathf.Lerp(56f, -56f, _smoothedHappiness);
        float tremble = _smoothedHappiness < 0.33f
            ? Mathf.Sin(Time.unscaledTime * 36f) * 3.2f
            : (_spActive ? Mathf.Sin(Time.unscaledTime * 20f) * 1.4f : 0f);
        if (_needleRect != null)
            _needleRect.localRotation = Quaternion.Euler(0f, 0f, baseAngle + tremble);

        if (_gaugeImg != null)
        {
            if (_spActive)
                _gaugeImg.color = Color.Lerp(Color.white, new Color(0.76f, 0.98f, 1f, 1f), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f));
            else if (_smoothedHappiness < 0.30f)
                _gaugeImg.color = Color.Lerp(Color.white, new Color(1f, 0.58f, 0.58f, 1f), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 11f));
            else
                _gaugeImg.color = Color.white;
        }

        // 2. 5 Iconic Vacuum-Tube Star Power Bulbs (fill 1..5, pulse when >= 50% ready, blaze white-cyan when active!)
        bool spReady = _spAmount >= 0.5f;
        float readyPulse = 0.72f + 0.28f * Mathf.Sin(Time.unscaledTime * 9f);
        float litExact = _spAmount * 5f;

        for (int i = 0; i < 5; i++)
        {
            var bi = _spBulbs[i];
            if (bi == null)
                continue;

            float fill = Mathf.Clamp01(litExact - i);
            if (_spActive && fill > 0.02f)
            {
                bi.color = Color.Lerp(_theme.SpCyan, Color.white, 0.52f * readyPulse);
            }
            else if (fill > 0.05f)
            {
                Color c = Color.Lerp(new Color(0.32f, 0.44f, 0.50f, 0.94f), _theme.SpCyan, fill);
                if (spReady)
                    c = Color.Lerp(c, Color.white, 0.32f * readyPulse);
                bi.color = c;
            }
            else
            {
                bi.color = new Color(0.34f, 0.38f, 0.42f, 0.88f);
            }
        }

        if (_rockLabelGlow != null)
        {
            float ga = _spActive ? (0.45f + 0.20f * readyPulse) : (spReady ? 0.16f * readyPulse : 0f);
            _rockLabelGlow.color = new Color(_theme.SpCyan.r, _theme.SpCyan.g, _theme.SpCyan.b, ga);
        }

        // 3. Score (authentic comma-free 7-segment LED digits when gh_led.ttf is loaded!), 5 Stars, Combo, 10 Pips & Multiplier Orb
        int score = _gameManager.BandScore;
        if (score != _lastDisplayedScore && _scoreText != null)
        {
            _lastDisplayedScore = score;
            _scoreText.text = _ledFont != null ? score.ToString() : score.ToString("N0");
        }

        float stars = _gameManager.BandStars;
        bool isGold = stars >= 6f;
        for (int i = 0; i < 5; i++)
        {
            var si = _starImgs[i];
            if (si == null)
                continue;

            if (isGold)
                si.color = Color.Lerp(new Color(1f, 0.84f, 0.16f, 1f), Color.white, 0.25f * readyPulse);
            else if (stars >= i + 1)
                si.color = new Color(1f, 0.86f, 0.28f, 1f);
            else if (stars > i)
                si.color = Color.Lerp(new Color(0.24f, 0.26f, 0.30f, 0.75f), new Color(1f, 0.82f, 0.25f, 0.95f), stars - i);
            else
                si.color = new Color(0.18f, 0.20f, 0.24f, 0.60f);
        }

        int combo = 0;
        int displayMult = 1;
        bool anySp = _spActive;
        if (_gameManager.Players != null && _gameManager.Players.Count > 0 && _gameManager.Players[0]?.BaseStats != null)
        {
            var st = _gameManager.Players[0].BaseStats;
            combo = st.Combo;
            displayMult = Math.Max(1, st.ScoreMultiplier);
            if (st.IsStarPowerActive)
                anySp = true;
        }

        int baseMult = anySp ? Math.Max(1, displayMult / 2) : displayMult;

        if (combo != _lastDisplayedStreak && _streakText != null)
        {
            _lastDisplayedStreak = combo;
            _streakText.text = combo.ToString();
        }

        if (displayMult != _lastDisplayedMult && _multText != null)
        {
            if (displayMult > _lastDisplayedMult && displayMult >= 2)
                _multPunchTimer = 0.22f;
            _lastDisplayedMult = displayMult;
            // Authentic GH3 format: "x4" / "x8"
            _multText.text = $"x{displayMult}";
        }

        // Multiplier Orb color + punch animation
        if (_multOrb != null)
        {
            Color orbCol = anySp
                ? _theme.SpCyan
                : baseMult switch
                {
                    <= 1 => new Color(0.22f, 0.26f, 0.32f, 0.88f),
                    2 => _theme.Mult2Color,
                    3 => _theme.Mult3Color,
                    _ => _theme.Mult4Color,
                };
            _multOrb.color = orbCol;

            if (_multPunchTimer > 0f)
            {
                _multPunchTimer = Mathf.Max(0f, _multPunchTimer - dt);
                float p = 1f - (_multPunchTimer / 0.22f);
                float sc = p < 0.3f ? Mathf.Lerp(1f, 1.32f, p / 0.3f) : Mathf.Lerp(1.32f, 1f, (p - 0.3f) / 0.7f);
                _multOrb.rectTransform.localScale = new Vector3(sc, sc, 1f);
            }
            else
            {
                _multOrb.rectTransform.localScale = Vector3.one;
            }
        }

        // 10-Dot Streak Light Column
        int litPips = baseMult >= 4 ? 10 : (combo > 0 && combo % 10 == 0 ? 10 : combo % 10);
        Color pipActiveCol = anySp ? _theme.SpCyan : _theme.StreakPip;
        for (int i = 0; i < 10; i++)
        {
            var pi = _streakPips[i];
            if (pi == null)
                continue;
            pi.color = i < litPips ? pipActiveCol : new Color(0.16f, 0.16f, 0.22f, 0.72f);
        }
    }

    private void UpdateStarPowerEffects(float dt)
    {
        bool auraEnabled = Plugin.Instance?.EnableOverdriveScreenAura.Value ?? true;

        float target = _spActive ? 1f : 0f;
        _spIntensity = Mathf.Lerp(_spIntensity, target, dt * (_spActive ? 9f : 4.5f));

        if (_deployFlash > 0f)
            _deployFlash = Mathf.Max(0f, _deployFlash - dt * 2.8f);

        // Live rail-locked crackling electric-cyan lightning along BOTH outer rails!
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

    private static void EnsureFallbackSprites()
    {
        _fallbackGaugeSprite ??= BuildSpeedometerSprite();
        _fallbackNeedleSprite ??= BuildNeedleSprite();
        _fallbackBulbSprite ??= BuildBulbSprite();
        _fallbackAmpPanelSprite ??= BuildAmpPanelSprite();
        _circleOrbSprite ??= BuildCircleOrbSprite();
        _starSprite ??= BuildStarSprite();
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

    private static Sprite BuildSpeedometerSprite()
    {
        const int sz = 256;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float cx = sz * 0.5f;
        float cy = sz * 0.24f;
        float outerR = sz * 0.455f;
        float bezelInR = sz * 0.415f;
        float arcOutR = sz * 0.395f;
        float arcInR = sz * 0.255f;
        float hubR = sz * 0.085f;

        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = x - cx;
                float dy = y - cy;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float angDeg = Mathf.Atan2(dx, dy) * Mathf.Rad2Deg;

                bool inFan = r <= outerR && Mathf.Abs(angDeg) <= 70f && dy >= -28f;
                bool inBaseHub = r <= sz * 0.145f && dy >= -28f;
                if (!inFan && !inBaseHub) { tex.SetPixel(x, y, Color.clear); continue; }

                bool onOuterBezel = r >= bezelInR || Mathf.Abs(angDeg) >= 64f || dy <= -20f;
                if (onOuterBezel)
                {
                    float sheen = 0.62f + 0.32f * Mathf.Cos((x / (float)sz) * Mathf.PI * 2f);
                    tex.SetPixel(x, y, new Color(sheen * 0.85f, sheen * 0.88f, sheen * 0.94f, 0.97f));
                    continue;
                }

                Color col = new(0.07f, 0.08f, 0.11f, 0.94f);
                if (r >= arcInR && r <= arcOutR && Mathf.Abs(angDeg) <= 60f)
                {
                    float radialShade = 0.78f + 0.22f * ((r - arcInR) / (arcOutR - arcInR));
                    if (Mathf.Abs(angDeg + 20f) < 1.6f || Mathf.Abs(angDeg - 20f) < 1.6f)
                        col = new Color(0.06f, 0.06f, 0.08f, 1f);
                    else if (angDeg < -20f)
                        col = new Color(0.95f * radialShade, 0.15f * radialShade, 0.12f * radialShade, 1f);
                    else if (angDeg <= 20f)
                        col = new Color(0.98f * radialShade, 0.82f * radialShade, 0.12f * radialShade, 1f);
                    else
                        col = new Color(0.16f * radialShade, 0.88f * radialShade, 0.24f * radialShade, 1f);
                }

                if (r <= hubR)
                {
                    float h = 1f - (r / hubR) * 0.55f;
                    col = new Color(0.75f * h, 0.78f * h, 0.85f * h, 1f);
                }

                tex.SetPixel(x, y, col);
            }
        }
        return MakeSprite(tex);
    }

    private static Sprite BuildNeedleSprite()
    {
        const int w = 32, h = 128;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        float cx = w * 0.5f;
        for (int y = 0; y < h; y++)
        {
            float ny = y / (float)(h - 1);
            float halfW = Mathf.Lerp(5.5f, 1.4f, ny);
            for (int x = 0; x < w; x++)
            {
                float d = Mathf.Abs(x - cx);
                if (y < 6 || y > h - 4 || d > halfW + 2.2f)
                    tex.SetPixel(x, y, Color.clear);
                else if (d > halfW)
                    tex.SetPixel(x, y, new Color(0.05f, 0.05f, 0.08f, 0.92f));
                else
                    tex.SetPixel(x, y, Color.Lerp(new Color(0.88f, 0.92f, 0.98f, 1f), Color.white, ny));
            }
        }
        return MakeSprite(tex);
    }

    private static Sprite BuildBulbSprite()
    {
        const int w = 48, h = 64;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        float cx = w * 0.5f, cy = h * 0.56f;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (y < 14 && Mathf.Abs(x - cx) < 11f)
                {
                    float m = 0.55f + 0.25f * (1f - Mathf.Abs(x - cx) / 11f);
                    tex.SetPixel(x, y, new Color(m, m, m * 1.05f, 0.96f));
                    continue;
                }
                float dx = (x - cx) / 15f;
                float dy = (y - cy) / 22f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > 1.08f)
                    tex.SetPixel(x, y, Color.clear);
                else if (d > 0.92f)
                    tex.SetPixel(x, y, new Color(0.10f, 0.14f, 0.18f, 0.90f));
                else
                {
                    float core = Mathf.Pow(1f - d * 0.72f, 0.8f);
                    tex.SetPixel(x, y, new Color(core, core, core, 0.96f));
                }
            }
        }
        return MakeSprite(tex);
    }

    private static Sprite BuildAmpPanelSprite()
    {
        const int w = 160, h = 140;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int bx = Mathf.Min(x, w - 1 - x);
                int by = Mathf.Min(y, h - 1 - y);
                int b = Mathf.Min(bx, by);
                if (bx + by < 10) { tex.SetPixel(x, y, Color.clear); continue; }
                if (b < 5)
                {
                    float sheen = 0.56f + 0.24f * (y / (float)h);
                    tex.SetPixel(x, y, new Color(sheen * 0.84f, sheen * 0.86f, sheen * 0.94f, 0.98f));
                }
                else if (b < 8)
                    tex.SetPixel(x, y, new Color(0.05f, 0.05f, 0.08f, 0.98f));
                else
                {
                    bool grill = ((x + y) % 6 == 0) && y < h - 42;
                    float baseV = grill ? 0.13f : 0.085f;
                    tex.SetPixel(x, y, new Color(baseV, baseV * 0.96f, baseV * 1.18f, 0.93f));
                }
            }
        }
        return MakeSprite(tex);
    }

    private static Sprite BuildCircleOrbSprite()
    {
        const int sz = 96;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = sz * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                if (d > 0.98f)
                    tex.SetPixel(x, y, Color.clear);
                else if (d > 0.86f)
                    tex.SetPixel(x, y, new Color(0.12f, 0.12f, 0.16f, 0.96f));
                else
                {
                    float shine = 0.72f + 0.28f * Mathf.Clamp01(1f - d * 0.9f);
                    tex.SetPixel(x, y, new Color(shine, shine, shine, 0.96f));
                }
            }
        }
        return MakeSprite(tex);
    }

    private static Sprite BuildStarSprite()
    {
        const int sz = 64;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = sz * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = (x - c) / (sz * 0.46f);
                float dy = (y - c) / (sz * 0.46f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx) - Mathf.PI * 0.5f;
                float sector = Mathf.Abs(((ang % (Mathf.PI * 0.4f)) + Mathf.PI * 0.4f) % (Mathf.PI * 0.4f) - Mathf.PI * 0.2f);
                float starEdge = Mathf.Lerp(0.42f, 1.0f, 1f - sector / (Mathf.PI * 0.2f));
                if (r > starEdge + 0.08f)
                    tex.SetPixel(x, y, Color.clear);
                else if (r > starEdge)
                    tex.SetPixel(x, y, new Color(0.08f, 0.06f, 0.02f, 0.90f));
                else
                {
                    float v = 0.82f + 0.18f * (1f - r / Mathf.Max(0.1f, starEdge));
                    tex.SetPixel(x, y, new Color(v, v, v, 1f));
                }
            }
        }
        return MakeSprite(tex);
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
