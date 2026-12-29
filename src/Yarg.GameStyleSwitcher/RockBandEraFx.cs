using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YARG.Gameplay;

namespace Yarg.GameStyleSwitcher;

internal sealed class RbEraTheme
{
    public string GameKey { get; set; }
    public string OverdriveCallout { get; set; }
    public string OverdriveReadyText { get; set; }
    public Color AccentGold { get; set; }
    public Color RailNormal { get; set; }
    public Color RailGroove { get; set; }
    public Color RailOverdrive { get; set; }
    public float RailEmissionBoost { get; set; }
    public Color BarMain { get; set; }
    public Color BarFlow { get; set; }
    public Color BarPulse { get; set; }
    public bool UseProgressiveMultColors { get; set; }
    public Color MultNormal { get; set; }
    public Color MultGroove { get; set; }
    public Color MultOverdrive { get; set; }
    public Color AuraColor { get; set; }
}

internal static class RbEraCatalog
{
    private static readonly Dictionary<string, RbEraTheme> Themes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["RB1"] = new RbEraTheme
        {
            GameKey = "RB1",
            OverdriveCallout = "OVERDRIVE!",
            OverdriveReadyText = "OVERDRIVE READY!",
            AccentGold = Hex(0xFF, 0xD6, 0x38),
            RailNormal = Hex(0xBC, 0xC4, 0xD2),
            RailGroove = Hex(0x2B, 0x94, 0xFF),
            RailOverdrive = Hex(0xFF, 0xD6, 0x38),
            RailEmissionBoost = 1.75f,
            BarMain = Hex(0xFF, 0xBE, 0x16),
            BarFlow = Hex(0xFF, 0xEA, 0x68),
            BarPulse = new Color(3.6f, 2.9f, 1.1f, 1f),
            UseProgressiveMultColors = false,
            MultNormal = Hex(0x14, 0x7A, 0xF0),
            MultGroove = Hex(0x32, 0xC8, 0xFF),
            MultOverdrive = Hex(0xFF, 0xD6, 0x38),
            AuraColor = Hex(0xFF, 0xCA, 0x30),
        },
        ["RB2"] = new RbEraTheme
        {
            GameKey = "RB2",
            OverdriveCallout = "OVERDRIVE!",
            OverdriveReadyText = "OVERDRIVE READY!",
            AccentGold = Hex(0xFF, 0xCC, 0x28),
            RailNormal = Hex(0xB8, 0xC2, 0xD0),
            RailGroove = Hex(0x22, 0x8A, 0xFF),
            RailOverdrive = Hex(0xFF, 0xCC, 0x28),
            RailEmissionBoost = 1.85f,
            BarMain = Hex(0xFF, 0xB4, 0x12),
            BarFlow = Hex(0xFF, 0xE4, 0x52),
            BarPulse = new Color(3.8f, 2.9f, 0.9f, 1f),
            UseProgressiveMultColors = false,
            MultNormal = Hex(0x14, 0x78, 0xEC),
            MultGroove = Hex(0x2E, 0xC4, 0xFF),
            MultOverdrive = Hex(0xFF, 0xCE, 0x2A),
            AuraColor = Hex(0xFF, 0xC0, 0x24),
        },
        ["Beatles"] = new RbEraTheme
        {
            GameKey = "Beatles",
            OverdriveCallout = "BEATLEMANIA!",
            OverdriveReadyText = "BEATLEMANIA READY!",
            AccentGold = Hex(0xFF, 0xE6, 0x90),
            RailNormal = Hex(0xCC, 0xB8, 0x8C),
            RailGroove = Hex(0x74, 0xC4, 0x98),
            RailOverdrive = Hex(0xFF, 0xE8, 0x96),
            RailEmissionBoost = 1.65f,
            BarMain = Hex(0xF5, 0xCA, 0x5C),
            BarFlow = Hex(0xFF, 0xF4, 0xBC),
            BarPulse = new Color(3.4f, 3.0f, 1.8f, 1f),
            UseProgressiveMultColors = false,
            MultNormal = Hex(0x64, 0xB4, 0x88),
            MultGroove = Hex(0x8E, 0xD8, 0xAC),
            MultOverdrive = Hex(0xFF, 0xE8, 0x96),
            AuraColor = Hex(0xFF, 0xDC, 0x78),
        },
        ["Lego"] = new RbEraTheme
        {
            GameKey = "Lego",
            OverdriveCallout = "OVERDRIVE!",
            OverdriveReadyText = "OVERDRIVE READY!",
            AccentGold = Hex(0xFF, 0xDF, 0x30),
            RailNormal = Hex(0xCE, 0xD8, 0xE8),
            RailGroove = Hex(0x2A, 0x9E, 0xFF),
            RailOverdrive = Hex(0xFF, 0xDF, 0x30),
            RailEmissionBoost = 1.85f,
            BarMain = Hex(0xFF, 0xD0, 0x18),
            BarFlow = Hex(0xFF, 0xF2, 0x78),
            BarPulse = new Color(4.0f, 3.3f, 1.1f, 1f),
            UseProgressiveMultColors = false,
            MultNormal = Hex(0x1E, 0x86, 0xFF),
            MultGroove = Hex(0x3C, 0xD2, 0xFF),
            MultOverdrive = Hex(0xFF, 0xDF, 0x30),
            AuraColor = Hex(0xFF, 0xD6, 0x28),
        },
        ["GreenDay"] = new RbEraTheme
        {
            GameKey = "GreenDay",
            OverdriveCallout = "OVERDRIVE!",
            OverdriveReadyText = "OVERDRIVE READY!",
            AccentGold = Hex(0xC8, 0xFF, 0x52),
            RailNormal = Hex(0x9A, 0xA8, 0x9E),
            RailGroove = Hex(0x38, 0xD8, 0x78),
            RailOverdrive = Hex(0xC8, 0xFF, 0x52),
            RailEmissionBoost = 1.75f,
            BarMain = Hex(0xB4, 0xFF, 0x2E),
            BarFlow = Hex(0xEC, 0xFF, 0x8A),
            BarPulse = new Color(2.8f, 3.8f, 1.0f, 1f),
            UseProgressiveMultColors = false,
            MultNormal = Hex(0x18, 0x86, 0xE8),
            MultGroove = Hex(0x38, 0xDF, 0x90),
            MultOverdrive = Hex(0xC8, 0xFF, 0x52),
            AuraColor = Hex(0xB6, 0xFF, 0x44),
        },
        ["RB3"] = new RbEraTheme
        {
            GameKey = "RB3",
            OverdriveCallout = "OVERDRIVE!",
            OverdriveReadyText = "OVERDRIVE READY!",
            AccentGold = Hex(0xFF, 0xCA, 0x28),
            RailNormal = Hex(0xB4, 0xC0, 0xD8),
            RailGroove = Hex(0x24, 0x8E, 0xFF),
            RailOverdrive = Hex(0xFF, 0xCC, 0x2E),
            RailEmissionBoost = 1.85f,
            BarMain = Hex(0xFF, 0xA8, 0x0E),
            BarFlow = Hex(0xFF, 0xE0, 0x4C),
            BarPulse = new Color(3.8f, 2.8f, 0.9f, 1f),
            UseProgressiveMultColors = true,
            MultNormal = Hex(0x1C, 0x82, 0xFF),
            MultGroove = Hex(0x22, 0xC4, 0xFF),
            MultOverdrive = Hex(0xFF, 0xD2, 0x2E),
            AuraColor = Hex(0xFF, 0xC4, 0x28),
        },
        ["RB4"] = new RbEraTheme
        {
            GameKey = "RB4",
            OverdriveCallout = "OVERDRIVE!",
            OverdriveReadyText = "OVERDRIVE READY!",
            AccentGold = Hex(0xFF, 0xD2, 0x38),
            RailNormal = Hex(0x90, 0x9C, 0xAE),
            RailGroove = Hex(0x22, 0x8E, 0xFF),
            RailOverdrive = Hex(0xFF, 0xD4, 0x38),
            RailEmissionBoost = 1.90f,
            BarMain = Hex(0xFF, 0xB2, 0x14),
            BarFlow = Hex(0xFF, 0xE6, 0x5C),
            BarPulse = new Color(4.0f, 3.1f, 1.1f, 1f),
            UseProgressiveMultColors = true,
            MultNormal = Hex(0x1E, 0x88, 0xFF),
            MultGroove = Hex(0x28, 0xCC, 0xFF),
            MultOverdrive = Hex(0xFF, 0xD6, 0x38),
            AuraColor = Hex(0xFF, 0xCC, 0x32),
        },
    };

    public static RbEraTheme Get(string gameKey)
    {
        if (string.IsNullOrEmpty(gameKey))
            return null;
        return Themes.TryGetValue(gameKey, out var t) ? t : null;
    }

    public static Color GetMultiplierColor(RbEraTheme theme, int baseMult, int displayMult, int maxBaseMult)
    {
        if (theme == null)
            return new Color(0f, 0.50f, 0.69f, 1f);

        // In YARG, displayMultiplier > multiplier whenever Overdrive doubles the multiplier (2x->4x, 4x->8x, 6x->12x)
        if (displayMult > baseMult)
            return theme.MultOverdrive;

        // Bass Groove (5x or 6x base multiplier)
        if (baseMult >= 5)
            return theme.MultGroove;

        if (!theme.UseProgressiveMultColors)
            return baseMult <= 1 ? Hex(0x52, 0x62, 0x76) : theme.MultNormal;

        // Authentic RB3 / RB4 progressive multiplier ring colors
        return baseMult switch
        {
            <= 1 => Hex(0x5A, 0x66, 0x78), // Steel gray
            2 => Hex(0xE8, 0x8C, 0x18),    // Warm amber-orange
            3 => Hex(0x1A, 0xBA, 0x72),    // Emerald-teal
            4 => theme.MultNormal,          // Electric sapphire blue
            _ => theme.MultGroove,
        };
    }

    private static Color Hex(byte r, byte g, byte b, byte a = 255) =>
        new(r / 255f, g / 255f, b / 255f, a / 255f);
}

internal sealed class RockBandOverlayFx : MonoBehaviour
{
    public static RockBandOverlayFx Active { get; private set; }
    public static TMP_FontAsset CachedGameFont { get; set; }

    private static Sprite _fallbackSparkle;
    private static Sprite _fallbackAura;
    private static Sprite _fallbackRadial;
    private static Sprite _fallbackMedallion;

    private RbEraTheme _theme;
    private GameManager _gameManager;
    private Canvas _canvas;
    private Image _auraImage;

    // Center-upper Overdrive / Beatlemania callout
    private RectTransform _calloutRoot;
    private CanvasGroup _calloutGroup;
    private Image _calloutRadial;
    private Image _calloutRibbon;
    private TextMeshProUGUI _calloutText;
    private float _calloutTimer;
    private float _calloutDuration;

    // Top-right Gold Stars / Star pop callout
    private RectTransform _starFxRoot;
    private CanvasGroup _starFxGroup;
    private Image _starFxSunburst;
    private TextMeshProUGUI _starFxText;
    private float _starFxTimer;
    private float _starFxDuration;

    // Overdrive state & edge aura
    private bool _overdriveActive;
    private bool _songEnded;
    private float _auraAlpha;
    private float _deployFlash;

    // Pre-allocated sparkle particle pool (zero GC allocations during gameplay)
    private sealed class SparkleSlot
    {
        public RectTransform Rect;
        public Image Img;
        public float Life;
        public float MaxLife;
        public Vector2 Velocity;
        public float BaseScale;
        public float SpinSpeed;
        public bool Alive;
    }

    private const int SparklePoolSize = 26;
    private readonly SparkleSlot[] _sparkles = new SparkleSlot[SparklePoolSize];
    private float _sparkleSpawnAccum;
    private readonly System.Random _rng = new();

    // Exploding LEGO brick hit particle pool (LEGO Rock Band signature hit explosion!)
    private sealed class LegoHitSlot
    {
        public RectTransform Rect;
        public Image Img;
        public float Life;
        public float MaxLife;
        public Vector2 Velocity;
        public float SpinSpeed;
        public float BaseScale;
        public Color BaseColor;
        public bool Alive;
    }

    private const int LegoPoolSize = 64;
    private readonly LegoHitSlot[] _legoBits = new LegoHitSlot[LegoPoolSize];
    private Sprite _legoBrickSprite;
    private Sprite _legoStudSprite;
    private bool _hasLegoPool;

    // Scale-pop trackers for multiplier text punches (no DOTween dependency needed!)
    private sealed class PopTracker
    {
        public Transform Target;
        public Vector3 BaseScale;
        public float Timer;
        public float Duration;
        public float PeakMultiplier;
    }

    private readonly List<PopTracker> _popTrackers = new();

    public static RockBandOverlayFx EnsureForCurrentSong(RbEraTheme theme)
    {
        if (theme == null)
            return null;

        if (Active != null)
        {
            if (Active._theme?.GameKey == theme.GameKey)
                return Active;
            DestroyActive();
        }

        try
        {
            var go = new GameObject("YARG_GameStyleSwitcher_RbOverlayFx");
            var fx = go.AddComponent<RockBandOverlayFx>();
            fx.Initialize(theme);
            Active = fx;
            return fx;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Could not initialize RockBandOverlayFx: {ex.Message}");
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
                // Ignore if already destroyed by scene unload
            }
            Active = null;
        }
    }

    public static Sprite GetMedallionSprite(string gameKey)
    {
        var disk = HudSkinManager.TryLoadSprite(gameKey, "inst_badge_ring.png", Vector4.zero);
        if (disk != null)
            return disk;
        return _fallbackMedallion ??= CreateProceduralMedallion();
    }

    private void Initialize(RbEraTheme theme)
    {
        _theme = theme;

        _canvas = gameObject.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 1; // Below Pause Menu & ConfigurationManager!

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // 1. Screen-edge golden Overdrive aura (100% transparent center so highway & notes stay crisp)
        var auraSprite = HudSkinManager.TryLoadSprite(theme.GameKey, "aura_edge.png", Vector4.zero)
            ?? (_fallbackAura ??= CreateProceduralAura());

        var auraGo = CreateUiChild("OverdriveAura", transform);
        var auraRect = auraGo.GetComponent<RectTransform>();
        auraRect.anchorMin = Vector2.zero;
        auraRect.anchorMax = Vector2.one;
        auraRect.offsetMin = Vector2.zero;
        auraRect.offsetMax = Vector2.zero;
        _auraImage = auraGo.AddComponent<Image>();
        _auraImage.sprite = auraSprite;
        _auraImage.raycastTarget = false;
        _auraImage.color = new Color(theme.AuraColor.r, theme.AuraColor.g, theme.AuraColor.b, 0f);

        // 2. Pre-allocated rising golden Overdrive sparkle pool
        var sparkleSprite = HudSkinManager.TryLoadSprite(theme.GameKey, "sparkle_particle.png", Vector4.zero)
            ?? (_fallbackSparkle ??= CreateProceduralSparkle());

        var sparkContainer = CreateUiChild("SparklePool", transform);
        var sparkContRect = sparkContainer.GetComponent<RectTransform>();
        sparkContRect.anchorMin = Vector2.zero;
        sparkContRect.anchorMax = Vector2.one;
        sparkContRect.offsetMin = Vector2.zero;
        sparkContRect.offsetMax = Vector2.zero;

        for (int i = 0; i < SparklePoolSize; i++)
        {
            var spGo = CreateUiChild($"Spark_{i}", sparkContainer.transform);
            var spRect = spGo.GetComponent<RectTransform>();
            spRect.anchorMin = new Vector2(0f, 0f);
            spRect.anchorMax = new Vector2(0f, 0f);
            spRect.sizeDelta = new Vector2(36f, 36f);
            var img = spGo.AddComponent<Image>();
            img.sprite = sparkleSprite;
            img.raycastTarget = false;
            img.color = new Color(theme.AccentGold.r, theme.AccentGold.g, theme.AccentGold.b, 0f);
            spGo.SetActive(false);

            _sparkles[i] = new SparkleSlot
            {
                Rect = spRect,
                Img = img,
                Alive = false,
            };
        }

        // 2b. Exploding miniature LEGO brick & stud particle pool (LEGO Rock Band only!)
        if (string.Equals(theme.GameKey, "Lego", StringComparison.OrdinalIgnoreCase))
        {
            _legoBrickSprite = HudSkinManager.TryLoadSprite("Lego", "lego_brick_particle.png", Vector4.zero);
            _legoStudSprite = HudSkinManager.TryLoadSprite("Lego", "lego_stud_particle.png", Vector4.zero);
            if (_legoBrickSprite != null || _legoStudSprite != null)
            {
                var legoContainer = CreateUiChild("LegoExplosionPool", transform);
                var legoContRect = legoContainer.GetComponent<RectTransform>();
                legoContRect.anchorMin = Vector2.zero;
                legoContRect.anchorMax = Vector2.one;
                legoContRect.offsetMin = Vector2.zero;
                legoContRect.offsetMax = Vector2.zero;

                for (int i = 0; i < LegoPoolSize; i++)
                {
                    var lg = CreateUiChild($"LegoBit_{i}", legoContainer.transform);
                    var lr = lg.GetComponent<RectTransform>();
                    lr.anchorMin = Vector2.zero;
                    lr.anchorMax = Vector2.zero;
                    lr.sizeDelta = new Vector2(30f, 30f);
                    var li = lg.AddComponent<Image>();
                    li.sprite = (i % 2 == 0 ? _legoBrickSprite : _legoStudSprite) ?? _legoBrickSprite ?? _legoStudSprite;
                    li.preserveAspect = true;
                    li.raycastTarget = false;
                    lg.SetActive(false);

                    _legoBits[i] = new LegoHitSlot
                    {
                        Rect = lr,
                        Img = li,
                        Alive = false,
                    };
                }
                _hasLegoPool = true;
            }
        }

        // 3. Animated OVERDRIVE! / BEATLEMANIA! Callout Banner (upper-center above highway fade)
        var radialSprite = HudSkinManager.TryLoadSprite(theme.GameKey, "radial_sunburst.png", Vector4.zero)
            ?? (_fallbackRadial ??= CreateProceduralRadial());
        var ribbonSprite = HudSkinManager.TryLoadSprite(theme.GameKey, "overdrive_sunburst.png", Vector4.zero);

        var callGo = CreateUiChild("OverdriveCallout", transform);
        _calloutRoot = callGo.GetComponent<RectTransform>();
        _calloutRoot.anchorMin = new Vector2(0.5f, 0.78f);
        _calloutRoot.anchorMax = new Vector2(0.5f, 0.78f);
        _calloutRoot.anchoredPosition = Vector2.zero;
        _calloutRoot.sizeDelta = new Vector2(720f, 180f);
        _calloutGroup = callGo.AddComponent<CanvasGroup>();
        _calloutGroup.alpha = 0f;
        _calloutGroup.blocksRaycasts = false;
        _calloutGroup.interactable = false;

        // Spinning radial golden starburst behind banner
        var radGo = CreateUiChild("RadialBurst", callGo.transform);
        var radRect = radGo.GetComponent<RectTransform>();
        radRect.anchorMin = new Vector2(0.5f, 0.5f);
        radRect.anchorMax = new Vector2(0.5f, 0.5f);
        radRect.sizeDelta = new Vector2(460f, 460f);
        _calloutRadial = radGo.AddComponent<Image>();
        _calloutRadial.sprite = radialSprite;
        _calloutRadial.raycastTarget = false;
        _calloutRadial.color = new Color(theme.AccentGold.r, theme.AccentGold.g, theme.AccentGold.b, 0.58f);

        // Authentic Harmonix horizontal filigree ribbon behind text (if present)
        if (ribbonSprite != null)
        {
            var ribGo = CreateUiChild("FiligreeRibbon", callGo.transform);
            var ribRect = ribGo.GetComponent<RectTransform>();
            ribRect.anchorMin = new Vector2(0.5f, 0.5f);
            ribRect.anchorMax = new Vector2(0.5f, 0.5f);
            ribRect.sizeDelta = new Vector2(680f, 165f);
            _calloutRibbon = ribGo.AddComponent<Image>();
            _calloutRibbon.sprite = ribbonSprite;
            _calloutRibbon.raycastTarget = false;
            _calloutRibbon.color = new Color(theme.AccentGold.r, theme.AccentGold.g, theme.AccentGold.b, 0.55f);
        }

        // Bold glowing callout title
        var txtGo = CreateUiChild("CalloutText", callGo.transform);
        var txtRect = txtGo.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;
        _calloutText = txtGo.AddComponent<TextMeshProUGUI>();
        ApplyBestFont(_calloutText);
        _calloutText.text = theme.OverdriveCallout;
        _calloutText.fontSize = 64f;
        _calloutText.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        _calloutText.alignment = TextAlignmentOptions.Center;
        _calloutText.textWrappingMode = TextWrappingModes.NoWrap;
        _calloutText.characterSpacing = 5f;
        _calloutText.color = Color.Lerp(Color.white, theme.AccentGold, 0.25f);
        _calloutText.outlineWidth = 0.28f;
        _calloutText.outlineColor = new Color32(14, 10, 0, 245);
        _calloutText.raycastTarget = false;

        // 4. Top-Right Star / Gold Stars celebration callout
        var starGo = CreateUiChild("StarCelebration", transform);
        _starFxRoot = starGo.GetComponent<RectTransform>();
        _starFxRoot.anchorMin = new Vector2(0.87f, 0.79f);
        _starFxRoot.anchorMax = new Vector2(0.87f, 0.79f);
        _starFxRoot.anchoredPosition = Vector2.zero;
        _starFxRoot.sizeDelta = new Vector2(360f, 110f);
        _starFxGroup = starGo.AddComponent<CanvasGroup>();
        _starFxGroup.alpha = 0f;
        _starFxGroup.blocksRaycasts = false;
        _starFxGroup.interactable = false;

        var sRadGo = CreateUiChild("StarSunburst", starGo.transform);
        var sRadRect = sRadGo.GetComponent<RectTransform>();
        sRadRect.anchorMin = new Vector2(0.5f, 0.5f);
        sRadRect.anchorMax = new Vector2(0.5f, 0.5f);
        sRadRect.sizeDelta = new Vector2(280f, 280f);
        _starFxSunburst = sRadGo.AddComponent<Image>();
        _starFxSunburst.sprite = radialSprite;
        _starFxSunburst.raycastTarget = false;
        _starFxSunburst.color = new Color(1f, 0.84f, 0.20f, 0.85f);

        var sTxtGo = CreateUiChild("StarText", starGo.transform);
        var sTxtRect = sTxtGo.GetComponent<RectTransform>();
        sTxtRect.anchorMin = Vector2.zero;
        sTxtRect.anchorMax = Vector2.one;
        sTxtRect.offsetMin = Vector2.zero;
        sTxtRect.offsetMax = Vector2.zero;
        _starFxText = sTxtGo.AddComponent<TextMeshProUGUI>();
        ApplyBestFont(_starFxText);
        _starFxText.text = "GOLD STARS!";
        _starFxText.fontSize = 38f;
        _starFxText.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        _starFxText.alignment = TextAlignmentOptions.Center;
        _starFxText.textWrappingMode = TextWrappingModes.NoWrap;
        _starFxText.characterSpacing = 4f;
        _starFxText.color = new Color(1f, 0.92f, 0.42f, 1f);
        _starFxText.outlineWidth = 0.24f;
        _starFxText.outlineColor = new Color32(25, 15, 0, 235);
        _starFxText.raycastTarget = false;
    }

    public void ForceStopEffects(bool permanent = true)
    {
        if (permanent)
            _songEnded = true;

        _overdriveActive = false;
        _auraAlpha = 0f;
        _deployFlash = 0f;
        _calloutTimer = 0f;
        _starFxTimer = 0f;
        _sparkleSpawnAccum = 0f;

        if (_calloutGroup != null)
            _calloutGroup.alpha = 0f;

        if (_starFxGroup != null)
            _starFxGroup.alpha = 0f;

        if (_auraImage != null && _theme != null)
            _auraImage.color = new Color(_theme.AuraColor.r, _theme.AuraColor.g, _theme.AuraColor.b, 0f);

        for (int i = 0; i < SparklePoolSize; i++)
        {
            var s = _sparkles[i];
            if (s == null)
                continue;
            s.Alive = false;
            if (s.Img != null && s.Img.gameObject.activeSelf)
                s.Img.gameObject.SetActive(false);
        }

        if (_hasLegoPool)
        {
            for (int i = 0; i < LegoPoolSize; i++)
            {
                var lb = _legoBits[i];
                if (lb == null)
                    continue;
                lb.Alive = false;
                if (lb.Img != null && lb.Img.gameObject.activeSelf)
                    lb.Img.gameObject.SetActive(false);
            }
        }

        if (permanent && _canvas != null)
            _canvas.enabled = false;
    }

    public void BurstLegoHit(float normLaneX, Color fretColor)
    {
        if (!_hasLegoPool || _songEnded)
            return;

        // Exact strikeline coordinate in 1920x1080 reference space
        float originX = 960f + Mathf.Clamp(normLaneX, -1.1f, 1.1f) * 246f;
        float originY = 154f;

        int spawned = 0;
        for (int i = 0; i < LegoPoolSize && spawned < 6; i++)
        {
            var lb = _legoBits[i];
            if (lb == null || lb.Alive)
                continue;

            lb.Alive = true;
            lb.MaxLife = 0.42f + (float)_rng.NextDouble() * 0.24f;
            lb.Life = lb.MaxLife;
            lb.BaseScale = 0.68f + (float)_rng.NextDouble() * 0.56f;

            // Mix fret color with bright LEGO gold studs during Overdrive!
            bool goldBit = _overdriveActive && (spawned == 0 || spawned == 3);
            lb.BaseColor = goldBit
                ? new Color(1f, 0.86f, 0.18f, 1f)
                : new Color(Mathf.Clamp01(fretColor.r * 1.15f), Mathf.Clamp01(fretColor.g * 1.15f), Mathf.Clamp01(fretColor.b * 1.15f), 1f);

            float vx = ((float)_rng.NextDouble() * 2f - 1f) * 320f;
            float vy = 260f + (float)_rng.NextDouble() * 340f;
            lb.Velocity = new Vector2(vx, vy);
            lb.SpinSpeed = ((float)_rng.NextDouble() < 0.5 ? -1f : 1f) * (240f + (float)_rng.NextDouble() * 380f);
            lb.Rect.anchoredPosition = new Vector2(originX + ((float)_rng.NextDouble() - 0.5f) * 44f, originY + ((float)_rng.NextDouble() - 0.5f) * 18f);
            lb.Rect.localRotation = Quaternion.Euler(0f, 0f, (float)_rng.NextDouble() * 360f);
            lb.Rect.localScale = new Vector3(lb.BaseScale, lb.BaseScale, 1f);
            lb.Img.color = lb.BaseColor;
            lb.Img.gameObject.SetActive(true);
            spawned++;
        }
    }

    public void SetOverdriveActive(bool active)
    {
        if (_songEnded)
            return;

        if (active && !_overdriveActive)
        {
            _overdriveActive = true;
            _deployFlash = 1.0f;
            Patches.ClearActiveReadyNotifications();
            TriggerOverdriveBanner();
            BurstSparkles(10);
        }
        else if (!active && _overdriveActive)
        {
            _overdriveActive = false;
        }
    }

    public void TriggerOverdriveBanner()
    {
        if (_calloutText == null || _theme == null)
            return;

        ApplyBestFont(_calloutText);
        _calloutText.text = _theme.OverdriveCallout;
        _calloutDuration = 1.30f;
        _calloutTimer = _calloutDuration;
    }

    public void TriggerGoldStarsCelebration()
    {
        if (_starFxText == null)
            return;

        ApplyBestFont(_starFxText);
        _starFxText.text = "GOLD STARS!";
        _starFxDuration = 1.65f;
        _starFxTimer = _starFxDuration;

        // Burst sparkles near the top-right star meter
        for (int i = 0; i < 6; i++)
            SpawnSparkleAt(1560f + (float)_rng.NextDouble() * 300f, 830f + (float)_rng.NextDouble() * 140f, 1.35f);
    }

    public void TriggerStarGainShimmer()
    {
        for (int i = 0; i < 3; i++)
            SpawnSparkleAt(1580f + (float)_rng.NextDouble() * 280f, 860f + (float)_rng.NextDouble() * 110f, 1.05f);
    }

    public void PunchTransform(Transform target, float peakMultiplier = 1.34f, float duration = 0.22f)
    {
        if (target == null)
            return;

        for (int i = 0; i < _popTrackers.Count; i++)
        {
            if (_popTrackers[i].Target == target)
            {
                _popTrackers[i].Timer = duration;
                _popTrackers[i].Duration = duration;
                _popTrackers[i].PeakMultiplier = peakMultiplier;
                return;
            }
        }

        _popTrackers.Add(new PopTracker
        {
            Target = target,
            BaseScale = target.localScale,
            Timer = duration,
            Duration = duration,
            PeakMultiplier = peakMultiplier,
        });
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

        UpdateAura(dt);
        UpdateOverdriveBanner(dt);
        UpdateStarCelebration(dt);
        UpdateSparkles(dt);
        UpdateLegoBits(dt);
        UpdatePopTrackers(dt);
    }

    private void UpdateLegoBits(float dt)
    {
        if (!_hasLegoPool)
            return;

        for (int i = 0; i < LegoPoolSize; i++)
        {
            var lb = _legoBits[i];
            if (lb == null || !lb.Alive)
                continue;

            lb.Life -= dt;
            if (lb.Life <= 0f)
            {
                lb.Alive = false;
                lb.Img.gameObject.SetActive(false);
                continue;
            }

            float p = 1f - (lb.Life / lb.MaxLife);
            lb.Velocity.y -= 1520f * dt; // Snappy arcade LEGO brick gravity arc!
            lb.Rect.anchoredPosition += lb.Velocity * dt;
            lb.Rect.Rotate(0f, 0f, lb.SpinSpeed * dt);

            float fade = p < 0.65f ? 1f : Mathf.Clamp01(1f - (p - 0.65f) / 0.35f);
            float sc = lb.BaseScale * (1.05f - 0.40f * p);
            lb.Rect.localScale = new Vector3(sc, sc, 1f);
            lb.Img.color = new Color(lb.BaseColor.r, lb.BaseColor.g, lb.BaseColor.b, fade);
        }
    }

    private void UpdateAura(float dt)
    {
        if (_auraImage == null || _theme == null)
            return;

        bool auraEnabled = Plugin.Instance?.EnableOverdriveScreenAura.Value ?? true;
        if (!auraEnabled)
        {
            _auraAlpha = 0f;
            _deployFlash = 0f;
            _auraImage.color = new Color(_theme.AuraColor.r, _theme.AuraColor.g, _theme.AuraColor.b, 0f);
            return;
        }

        if (_deployFlash > 0f)
            _deployFlash = Mathf.Max(0f, _deployFlash - dt * 2.6f);

        float targetAlpha = _overdriveActive
            ? 0.22f + 0.07f * Mathf.Sin(Time.unscaledTime * 5.2f)
            : 0f;
        float speed = _overdriveActive ? 5.5f : 3.2f;
        _auraAlpha = Mathf.Lerp(_auraAlpha, targetAlpha, dt * speed);

        float combined = Mathf.Clamp01(_auraAlpha + _deployFlash * 0.34f);
        _auraImage.color = new Color(_theme.AuraColor.r, _theme.AuraColor.g, _theme.AuraColor.b, combined);
    }

    private void UpdateOverdriveBanner(float dt)
    {
        if (_calloutTimer <= 0f)
        {
            if (_calloutGroup != null && _calloutGroup.alpha > 0f)
                _calloutGroup.alpha = 0f;
            return;
        }

        _calloutTimer = Mathf.Max(0f, _calloutTimer - dt);
        float p = 1f - (_calloutTimer / Mathf.Max(0.01f, _calloutDuration));

        // Punchy scale in (0..0.16), settle (0.16..0.72), float up & fade out (0.72..1.0)
        float scale;
        float alpha;
        if (p < 0.14f)
        {
            float t = p / 0.14f;
            scale = Mathf.Lerp(0.45f, 1.16f, 1f - Mathf.Pow(1f - t, 3f));
            alpha = Mathf.Clamp01(t * 1.4f);
        }
        else if (p < 0.28f)
        {
            float t = (p - 0.14f) / 0.14f;
            scale = Mathf.Lerp(1.16f, 1.0f, t);
            alpha = 1f;
        }
        else if (p < 0.72f)
        {
            float t = (p - 0.28f) / 0.44f;
            scale = Mathf.Lerp(1.0f, 1.05f, t);
            alpha = 1f;
        }
        else
        {
            float t = (p - 0.72f) / 0.28f;
            scale = Mathf.Lerp(1.05f, 1.16f, t);
            alpha = 1f - t * t;
        }

        _calloutGroup.alpha = alpha;
        _calloutRoot.localScale = new Vector3(scale, scale, 1f);
        _calloutRoot.anchoredPosition = new Vector2(0f, p * 42f);

        if (_calloutRadial != null)
            _calloutRadial.rectTransform.Rotate(0f, 0f, -dt * 52f);
    }

    private void UpdateStarCelebration(float dt)
    {
        if (_starFxTimer <= 0f)
        {
            if (_starFxGroup != null && _starFxGroup.alpha > 0f)
                _starFxGroup.alpha = 0f;
            return;
        }

        _starFxTimer = Mathf.Max(0f, _starFxTimer - dt);
        float p = 1f - (_starFxTimer / Mathf.Max(0.01f, _starFxDuration));

        float scale = p < 0.16f
            ? Mathf.Lerp(0.4f, 1.15f, p / 0.16f)
            : (p < 0.30f ? Mathf.Lerp(1.15f, 1.0f, (p - 0.16f) / 0.14f) : 1.0f + (p - 0.30f) * 0.08f);
        float alpha = p < 0.12f ? p / 0.12f : (p > 0.72f ? 1f - ((p - 0.72f) / 0.28f) : 1f);

        _starFxGroup.alpha = Mathf.Clamp01(alpha);
        _starFxRoot.localScale = new Vector3(scale, scale, 1f);
        _starFxRoot.anchoredPosition = new Vector2(0f, p * 26f);
        if (_starFxSunburst != null)
            _starFxSunburst.rectTransform.Rotate(0f, 0f, dt * 45f);
    }

    private void UpdateSparkles(float dt)
    {
        if (_overdriveActive && (Plugin.Instance?.EnableOverdriveScreenAura.Value ?? true))
        {
            _sparkleSpawnAccum += dt * 11f;
            while (_sparkleSpawnAccum >= 1f)
            {
                _sparkleSpawnAccum -= 1f;
                SpawnOverdriveAmbientSparkle();
            }
        }

        for (int i = 0; i < SparklePoolSize; i++)
        {
            var s = _sparkles[i];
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
            s.Rect.Rotate(0f, 0f, s.SpinSpeed * dt);

            float fade = p < 0.20f ? (p / 0.20f) : (1f - (p - 0.20f) / 0.80f);
            float twinkle = 0.72f + 0.28f * Mathf.Sin(Time.unscaledTime * 14f + i * 1.9f);
            float sc = s.BaseScale * (0.75f + 0.35f * Mathf.Sin(p * Mathf.PI));
            s.Rect.localScale = new Vector3(sc, sc, 1f);
            var c = _theme?.AccentGold ?? Color.yellow;
            s.Img.color = new Color(
                Mathf.Lerp(c.r, 1f, 0.35f),
                Mathf.Lerp(c.g, 1f, 0.35f),
                Mathf.Lerp(c.b, 1f, 0.35f),
                Mathf.Clamp01(fade * twinkle * 0.90f));
        }
    }

    private void UpdatePopTrackers(float dt)
    {
        for (int i = _popTrackers.Count - 1; i >= 0; i--)
        {
            var pt = _popTrackers[i];
            if (pt.Target == null)
            {
                _popTrackers.RemoveAt(i);
                continue;
            }

            pt.Timer -= dt;
            if (pt.Timer <= 0f)
            {
                pt.Target.localScale = pt.BaseScale;
                _popTrackers.RemoveAt(i);
                continue;
            }

            float p = 1f - (pt.Timer / pt.Duration);
            float m = p < 0.28f
                ? Mathf.Lerp(1f, pt.PeakMultiplier, p / 0.28f)
                : Mathf.Lerp(pt.PeakMultiplier, 1f, (p - 0.28f) / 0.72f);
            pt.Target.localScale = pt.BaseScale * m;
        }
    }

    private void BurstSparkles(int count)
    {
        for (int i = 0; i < count; i++)
            SpawnOverdriveAmbientSparkle();
    }

    private void SpawnOverdriveAmbientSparkle()
    {
        // 55% along left Crowd Meter (authentic RB1/RB2 sparkle column!), 45% along bottom highway flanks
        double pick = _rng.NextDouble();
        float x, y;
        if (pick < 0.55)
        {
            x = 45f + (float)_rng.NextDouble() * 115f;
            y = 320f + (float)_rng.NextDouble() * 380f;
        }
        else if (pick < 0.775)
        {
            x = 430f + (float)_rng.NextDouble() * 150f;
            y = 40f + (float)_rng.NextDouble() * 260f;
        }
        else
        {
            x = 1340f + (float)_rng.NextDouble() * 150f;
            y = 40f + (float)_rng.NextDouble() * 260f;
        }

        SpawnSparkleAt(x, y, 0.75f + (float)_rng.NextDouble() * 0.65f);
    }

    private void SpawnSparkleAt(float x, float y, float scale)
    {
        for (int i = 0; i < SparklePoolSize; i++)
        {
            var s = _sparkles[i];
            if (s.Alive)
                continue;

            s.Alive = true;
            s.MaxLife = 0.85f + (float)_rng.NextDouble() * 0.85f;
            s.Life = s.MaxLife;
            s.BaseScale = scale;
            s.Velocity = new Vector2(((float)_rng.NextDouble() - 0.5f) * 32f, 68f + (float)_rng.NextDouble() * 88f);
            s.SpinSpeed = ((float)_rng.NextDouble() - 0.5f) * 90f;
            s.Rect.anchoredPosition = new Vector2(x, y);
            s.Rect.localScale = new Vector3(scale, scale, 1f);
            s.Img.gameObject.SetActive(true);
            return;
        }
    }

    public static bool IsValidAlphaFont(TMP_FontAsset font)
    {
        if (font == null)
            return false;

        try
        {
            // Reject digits-only scoreboard fonts and icon-only fonts!
            return font.HasCharacter('O', true, true)
                && font.HasCharacter('V', true, true)
                && font.HasCharacter('E', true, true)
                && font.HasCharacter('R', true, true)
                && font.HasCharacter('D', true, true)
                && font.HasCharacter('B', true, true)
                && font.HasCharacter('A', true, true);
        }
        catch
        {
            return false;
        }
    }

    public static void TryRegisterFont(TMP_FontAsset font)
    {
        if (CachedGameFont == null && IsValidAlphaFont(font))
            CachedGameFont = font;
    }

    private static void ApplyBestFont(TextMeshProUGUI tmp)
    {
        if (tmp == null)
            return;

        if (!IsValidAlphaFont(CachedGameFont))
            CachedGameFont = null;

        if (CachedGameFont == null)
        {
            // 1. Prefer TMP_Settings.defaultFontAsset if it has full alphabet
            if (IsValidAlphaFont(TMP_Settings.defaultFontAsset))
            {
                CachedGameFont = TMP_Settings.defaultFontAsset;
            }
            else
            {
                // 2. Scan live scene TMP texts for a valid alphabetic font (skipping digits-only ScoreBox font)
                var all = FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] != null && all[i] != tmp && IsValidAlphaFont(all[i].font))
                    {
                        CachedGameFont = all[i].font;
                        break;
                    }
                }
            }
        }

        if (CachedGameFont != null)
            tmp.font = CachedGameFont;
    }

    private static GameObject CreateUiChild(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static Sprite CreateProceduralSparkle()
    {
        const int sz = 48;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = sz * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = Mathf.Abs(x - c) / c;
                float dy = Mathf.Abs(y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float core = Mathf.Pow(Mathf.Clamp01(1f - d * 1.4f), 2.2f);
                float sx = Mathf.Clamp01(1f - dy * 7f) * Mathf.Pow(Mathf.Clamp01(1f - dx), 1.6f);
                float sy = Mathf.Clamp01(1f - dx * 7f) * Mathf.Pow(Mathf.Clamp01(1f - dy), 1.6f);
                float a = Mathf.Clamp01(core + Mathf.Max(sx, sy) * 0.9f);
                tex.SetPixel(x, y, new Color(1f, 0.98f, 0.9f, a));
            }
        }
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        var sp = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
        sp.hideFlags = HideFlags.HideAndDontSave;
        return sp;
    }

    private static Sprite CreateProceduralAura()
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
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        var sp = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
        sp.hideFlags = HideFlags.HideAndDontSave;
        return sp;
    }

    private static Sprite CreateProceduralRadial()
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
                if (d >= 1f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }
                float ang = Mathf.Atan2(dy, dx);
                float rays = 0.5f + 0.5f * Mathf.Cos(ang * 14f);
                float fall = Mathf.Pow(1f - d, 1.7f);
                float core = Mathf.Pow(Mathf.Clamp01(1f - d * 2f), 2f);
                float a = Mathf.Clamp01(fall * (0.25f + 0.75f * rays * rays) + core * 0.8f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        var sp = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
        sp.hideFlags = HideFlags.HideAndDontSave;
        return sp;
    }

    private static Sprite CreateProceduralMedallion()
    {
        const int sz = 96;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = sz * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            float dy = (y - c) / c;
            for (int x = 0; x < sz; x++)
            {
                float dx = (x - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > 0.96f)
                    tex.SetPixel(x, y, Color.clear);
                else if (d > 0.88f)
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0.6f));
                else if (d > 0.75f)
                    tex.SetPixel(x, y, new Color(0.96f, 0.98f, 1f, 0.96f));
                else
                    tex.SetPixel(x, y, new Color(0.05f, 0.06f, 0.08f, 0.86f));
            }
        }
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        var sp = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
        sp.hideFlags = HideFlags.HideAndDontSave;
        return sp;
    }
}
