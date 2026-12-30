using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using YARG.Gameplay.Visuals;
using YARG.Themes;

namespace Yarg.GameStyleSwitcher;

/// <summary>
/// Zero-dependency Wavefront .obj 3D mesh loader & official per-game strikeline renderer.
/// Reads optional local user-extracted .obj files from Meshes/&lt;Game&gt;/ and cropped fret
/// textures from HUD/&lt;Game&gt;/fret_0..4.png (guitar) or drum_fret_0..3.png (4-lane drums).
/// Always reuses YARG's live NoteGroup materials (Shader Graphs/RectangularNote) or Unity's
/// built-in SpriteRenderer so visuals are 100% guaranteed visible inside YARG's Highway Camera.
/// </summary>
internal static class OfficialMeshLoader
{
    private static readonly FieldInfo ThemeNoteField = AccessTools.Field(typeof(NoteGroup), "_themeNote");
    private static readonly FieldInfo ColoredCacheField = AccessTools.Field(typeof(NoteGroup), "_coloredMaterialCache");
    private static readonly FieldInfo AllColoredCacheField = AccessTools.Field(typeof(NoteGroup), "_allColoredCache");
    private static readonly FieldInfo MetalCacheField = AccessTools.Field(typeof(NoteGroup), "_coloredMetalMaterialCache");
    private static readonly FieldInfo FretArrayFretsField = AccessTools.Field(typeof(FretArray), "_frets");

    private static FieldInfo _matCacheField;

    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int ShineMapId = Shader.PropertyToID("_ShineMap");

    private static readonly string[] MeshSubfolders =
    {
        "RB1", "RB2", "RB3", "RB4", "Beatles", "Lego", "GreenDay",
        "GH1", "GH2", "GH80s", "GH3", "GHA", "GHWT", "GHM", "GHSH", "GH5", "BH", "GHVH", "GHWoR"
    };

    private sealed class RawObjData
    {
        public Vector3[] Verts;
        public Vector3[] Normals;
        public int[] Triangles;
        public Vector3 Min;
        public Vector3 Max;
    }

    private static readonly Dictionary<string, RawObjData> RawObjCache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Mesh> FittedMeshCache = new(StringComparer.OrdinalIgnoreCase);
    private static Texture2D _glossyGemGradTex;
    private static Texture2D _satinLegoGradTex;
    private static Texture2D _darkTrayGradTex;
    private static Texture2D _subtleShineTex;

    public static void EnsureMeshFoldersExist(string rootDir)
    {
        try
        {
            Directory.CreateDirectory(rootDir);
            foreach (string sub in MeshSubfolders)
                Directory.CreateDirectory(Path.Combine(rootDir, sub));

            string readme = Path.Combine(rootDir, "README.txt");
            if (!File.Exists(readme))
            {
                File.WriteAllText(readme,
@"YARG Game Style Switcher — Custom Per-Game 3D Note Meshes (.obj)
================================================================

Drop Wavefront .obj 3D meshes into Meshes/<Game>/ (e.g. Meshes/Lego/, Meshes/RB1/,
Meshes/RB2/, Meshes/RB3/, Meshes/GreenDay/) to automatically swap YARG's 3D note
geometry per game!

Supported filenames (all optional — omitted files fall back to YARG's default):
  Standard games (RB1, RB2, RB3, GreenDay, etc.):
    - gem_normal.obj       (standard strum/guitar gem)
    - gem_hopo.obj         (HOPO / tap gem)
    - gem_drum.obj         (drum pad gem)
    - gem_cymbal.obj       (pro drums cymbal gem)

  LEGO Rock Band composite brick (Meshes/Lego/):
    - gem_base.obj         (outer stepped note cradle)
    - gem_body.obj         (inner rectangular LEGO brick block; 2 studs mounted on top)
    - gem_hopo_base.obj    (HOPO cradle)
    - gem_hopo_body.obj    (HOPO brick block)
    - gem_drum_base.obj    (drum cradle)
    - gem_drum_body.obj    (drum brick block)

All meshes are auto-centered, auto-scaled to YARG's exact lane bounds, and shaded
with YARG's native highway note shader.
");
            }
        }
        catch
        {
            // Ignore read-only plugin directory
        }
    }

    public static bool HasAnyMeshesForGame(string gameKey)
    {
        if (string.IsNullOrEmpty(gameKey) || string.IsNullOrEmpty(Plugin.MeshesRootDir))
            return false;
        string dir = Path.Combine(Plugin.MeshesRootDir, gameKey);
        if (!Directory.Exists(dir))
            return false;
        try
        {
            foreach (var _ in Directory.EnumerateFiles(dir, "*.obj"))
                return true;
        }
        catch { }
        return false;
    }

    /// <summary>
    /// Attempts to apply official extracted 3D .obj gem meshes to a NoteGroup.
    /// Returns true if an official mesh was applied (so caller does not run procedural fallback).
    /// </summary>
    public static bool TryApplyOfficialGems(NoteGroup noteGroup, string gameKey)
    {
        if (noteGroup == null || string.IsNullOrEmpty(gameKey) || string.IsNullOrEmpty(Plugin.MeshesRootDir))
            return false;

        try
        {
            var themeNote = ThemeNoteField?.GetValue(noteGroup) as ThemeNote;
            if (themeNote == null)
                return false;

            var noteType = themeNote.NoteType;
            if (noteType == ThemeNoteType.Kick
                || noteType == ThemeNoteType.DedicatedLaneKick
                || noteType == ThemeNoteType.White
                || noteType == ThemeNoteType.Black
                || noteType == ThemeNoteType.Glissando
                || noteType == ThemeNoteType.BlackGlissando)
            {
                return false;
            }

            if (themeNote.transform.Find("GSS_OfficialGem") != null
                || themeNote.transform.Find("GSS_LegoBrick") != null)
            {
                return true;
            }

            var renderers = themeNote.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers == null || renderers.Length == 0)
                return false;

            if (!MeasureThemeNoteBounds(themeNote.transform, renderers, out var boundsCenter, out var boundsSize))
                return false;

            Material bodyMat = ExtractFirstMaterial(ColoredCacheField?.GetValue(noteGroup))
                ?? ExtractFirstMaterial(AllColoredCacheField?.GetValue(noteGroup))
                ?? renderers[0].sharedMaterial;
            if (bodyMat == null)
                return false;

            Material metalMat = ExtractFirstMaterial(MetalCacheField?.GetValue(noteGroup));

            bool isHopo = noteType == ThemeNoteType.HOPO
                || noteType == ThemeNoteType.Tap
                || noteType == ThemeNoteType.OpenHOPO;
            bool isOpen = noteType == ThemeNoteType.Open || noteType == ThemeNoteType.OpenHOPO;
            bool isCymbal = noteType == ThemeNoteType.Cymbal
                || noteType == ThemeNoteType.CymbalAccent
                || noteType == ThemeNoteType.CymbalGhost;
            bool isDrum = noteType == ThemeNoteType.Accent
                || noteType == ThemeNoteType.Ghost;

            // Special composite mode for LEGO Rock Band: official Milo cradle (gem_base.obj) +
            // official Milo LEGO block (gem_body.obj) + 2 precision-mounted cylindrical LEGO studs!
            if (string.Equals(gameKey, "Lego", StringComparison.OrdinalIgnoreCase) && !isOpen && !isCymbal)
            {
                string baseFile = isHopo ? "gem_hopo_base.obj" : (isDrum ? "gem_drum_base.obj" : "gem_base.obj");
                string bodyFile = isHopo ? "gem_hopo_body.obj" : (isDrum ? "gem_drum_body.obj" : "gem_body.obj");

                var rawBase = TryLoadRawObj("Lego", baseFile) ?? TryLoadRawObj("Lego", "gem_base.obj");
                var rawBody = TryLoadRawObj("Lego", bodyFile) ?? TryLoadRawObj("Lego", "gem_body.obj");
                if (rawBase != null && rawBody != null)
                {
                    ApplyOfficialLegoComposite(
                        themeNote.transform, renderers, bodyMat, metalMat,
                        boundsCenter, boundsSize, isHopo, rawBase, rawBody);
                    return true;
                }
                return false;
            }

            // Standard official 3D gem replacement (RB1, RB2, RB3, GreenDay, etc.)
            string objFile;
            if (isCymbal)
                objFile = "gem_cymbal.obj";
            else if (isHopo)
                objFile = "gem_hopo.obj";
            else if (isDrum)
                objFile = "gem_drum.obj";
            else if (isOpen)
                return false; // Keep YARG's full-width Open bar cleanly readable
            else
                objFile = "gem_normal.obj";

            var raw = TryLoadRawObj(gameKey, objFile);
            if (raw == null && !isCymbal)
                raw = TryLoadRawObj(gameKey, "gem_normal.obj");
            if (raw == null)
                return false;

            EnsureShadingTextures();
            ApplyMaterialLut(bodyMat, _glossyGemGradTex);

            string fitKey = $"{gameKey}|{objFile}|{Mathf.RoundToInt(boundsSize.x * 100)}|{Mathf.RoundToInt(boundsSize.y * 100)}|{Mathf.RoundToInt(boundsSize.z * 100)}";
            if (!FittedMeshCache.TryGetValue(fitKey, out var fittedMesh) || fittedMesh == null)
            {
                fittedMesh = BuildFittedMesh(raw, boundsCenter, boundsSize, isCymbal ? 1.04f : 1.0f, isCymbal ? 1.08f : 1.02f, isCymbal ? 1.04f : 1.0f, isLego: false);
                FittedMeshCache[fitKey] = fittedMesh;
            }

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].enabled = false;
            }

            CreateChildMesh("GSS_OfficialGem", themeNote.transform, fittedMesh, bodyMat, renderers[0]);

            // On HOPO notes, add a crisp bright top cap accent using YARG's white/silver metal material so HOPOs pop cleanly!
            if (isHopo && !isCymbal && metalMat != null)
            {
                string capKey = $"hopocap|{Mathf.RoundToInt(boundsSize.x * 100)}|{Mathf.RoundToInt(boundsSize.y * 100)}|{Mathf.RoundToInt(boundsSize.z * 100)}";
                if (!FittedMeshCache.TryGetValue(capKey, out var capMesh) || capMesh == null)
                {
                    capMesh = BuildHopoTopStrip(boundsCenter, boundsSize);
                    FittedMeshCache[capKey] = capMesh;
                }
                CreateChildMesh("GSS_OfficialHopoCap", themeNote.transform, capMesh, metalMat, renderers[0]);
            }

            return true;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"OfficialMeshLoader error ({gameKey}): {ex.Message}");
            return false;
        }
    }

    private static void ApplyOfficialLegoComposite(
        Transform parent,
        MeshRenderer[] origRenderers,
        Material bodyMat,
        Material metalMat,
        Vector3 boundsCenter,
        Vector3 boundsSize,
        bool isHopo,
        RawObjData rawBase,
        RawObjData rawBody)
    {
        EnsureShadingTextures();
        ApplyMaterialLut(bodyMat, _satinLegoGradTex);

        bool splitHopoStuds = isHopo && metalMat != null;
        string sizeKey = $"LegoComp|{isHopo}|{Mathf.RoundToInt(boundsSize.x * 100)}|{Mathf.RoundToInt(boundsSize.y * 100)}|{Mathf.RoundToInt(boundsSize.z * 100)}";

        if (!FittedMeshCache.TryGetValue(sizeKey + "|base", out var baseMesh) || baseMesh == null)
        {
            // 1. Official Milo stepped note cradle (outer metallic border rim cradling the brick)
            var baseCenter = new Vector3(boundsCenter.x, boundsCenter.y - boundsSize.y * 0.14f, boundsCenter.z);
            var baseSize = new Vector3(boundsSize.x * 1.03f, boundsSize.y * 0.62f, boundsSize.z * 1.02f);
            baseMesh = BuildFittedMesh(rawBase, baseCenter, baseSize, 1f, 1f, 1f, isLego: true);
            FittedMeshCache[sizeKey + "|base"] = baseMesh;

            // 2. Official Milo LEGO brick body sitting snugly inside the cradle
            var brickCenter = new Vector3(boundsCenter.x, boundsCenter.y + boundsSize.y * 0.04f, boundsCenter.z);
            var brickSize = new Vector3(boundsSize.x * 0.84f, boundsSize.y * 0.66f, boundsSize.z * 0.78f);
            var bodyMesh = BuildFittedMesh(rawBody, brickCenter, brickSize, 1f, 1f, 1f, isLego: true);

            // 3. Two authentic molded cylindrical LEGO studs flush on top of the official brick top!
            float studBaseY = brickCenter.y + brickSize.y * 0.48f;
            float studH = Mathf.Clamp(boundsSize.y * 0.42f, 0.022f, 0.056f);
            float studR = Mathf.Min(brickSize.x * 0.165f, brickSize.z * 0.30f);
            float studOffsetX = brickSize.x * 0.24f;
            var studsMesh = BuildTwoLegoStudsMesh(boundsCenter.x, studBaseY, boundsCenter.z, studOffsetX, studR, studH);

            if (splitHopoStuds)
            {
                FittedMeshCache[sizeKey + "|body"] = bodyMesh;
                FittedMeshCache[sizeKey + "|studs"] = studsMesh;
            }
            else
            {
                FittedMeshCache[sizeKey + "|body"] = CombineTwoMeshes(bodyMesh, studsMesh);
                UnityEngine.Object.Destroy(bodyMesh);
                UnityEngine.Object.Destroy(studsMesh);
            }
        }

        for (int i = 0; i < origRenderers.Length; i++)
        {
            if (origRenderers[i] != null)
                origRenderers[i].enabled = false;
        }

        // Outer official dark-gunmetal / silver stepped note cradle
        if (metalMat != null)
        {
            var trayMat = new Material(metalMat) { hideFlags = HideFlags.HideAndDontSave };
            ApplyMaterialLut(trayMat, _darkTrayGradTex);
            CreateChildMesh("GSS_OfficialGemBase", parent, baseMesh, trayMat, origRenderers[0]);
        }

        // Inner official colored LEGO brick body (+ colored studs for strum notes)
        if (FittedMeshCache.TryGetValue(sizeKey + "|body", out var cachedBody) && cachedBody != null)
            CreateChildMesh("GSS_OfficialGem", parent, cachedBody, bodyMat, origRenderers[0]);

        // White/silver raised LEGO studs for HOPOs
        if (splitHopoStuds && FittedMeshCache.TryGetValue(sizeKey + "|studs", out var cachedStuds) && cachedStuds != null)
            CreateChildMesh("GSS_OfficialHopoStuds", parent, cachedStuds, metalMat, origRenderers[0]);
    }

    /// <summary>
    /// Applies official cropped per-game strikeline textures (HUD/&lt;Game&gt;/fret_0..4.png or
    /// drum_fret_0..3.png) directly onto each 3D Fret button in a FretArray using SpriteRenderer
    /// (guaranteed visible inside YARG's Highway Camera and animates with every press/hit!).
    /// </summary>
    public static void TryApplyOfficialStrikelines(FretArray fretArray, string gameKey)
    {
        if (fretArray == null || string.IsNullOrEmpty(gameKey))
            return;

        try
        {
            if (FretArrayFretsField?.GetValue(fretArray) is not Dictionary<int, Fret> frets || frets.Count == 0)
                return;

            // Sort all frets cleanly left-to-right by localPosition.x so lane 0..4 ALWAYS maps
            // Green -> Red -> Yellow -> Blue -> Orange (and 0..3 -> Red -> Yellow -> Blue -> Green on drums),
            // completely independent of YARG's internal _frets dictionary key numbering!
            var orderedFrets = new List<Fret>(frets.Count);
            foreach (var kv in frets)
            {
                if (kv.Value != null)
                    orderedFrets.Add(kv.Value);
            }
            orderedFrets.Sort((a, b) => a.transform.localPosition.x.CompareTo(b.transform.localPosition.x));

            bool isFourLane = orderedFrets.Count == 4;
            int applied = 0;

            for (int lane = 0; lane < orderedFrets.Count; lane++)
            {
                var fret = orderedFrets[lane];
                if (fret == null)
                    continue;
                if (fret.transform.Find("GSS_OfficialStrikeline") != null)
                    continue;

                string fileName = isFourLane ? $"drum_fret_{lane}.png" : $"fret_{lane}.png";
                var sprite = HudSkinManager.TryLoadSprite(gameKey, fileName, Vector4.zero);
                if (sprite == null)
                    continue;

                var renderers = fret.GetComponentsInChildren<MeshRenderer>(true);
                if (renderers == null || renderers.Length == 0)
                    continue;

                if (!MeasureThemeNoteBounds(fret.transform, renderers, out var center, out var size))
                    continue;

                var decalGo = new GameObject("GSS_OfficialStrikeline");
                decalGo.transform.SetParent(fret.transform, false);
                decalGo.layer = fret.gameObject.layer;

                // Sit flush across the FULL top face of the 3D fret button (edge-to-edge covering YARG's inner frame!)
                float topY = center.y + size.y * 0.50f + 0.012f;
                decalGo.transform.localPosition = new Vector3(center.x, topY, center.z);
                decalGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

                var sr = decalGo.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.color = Color.white;
                sr.sortingOrder = 10;

                Vector2 spriteSize = sprite.bounds.size;
                if (spriteSize.x > 0.0001f && spriteSize.y > 0.0001f)
                {
                    float sx = (size.x * 1.05f) / spriteSize.x;
                    float sy = (size.z * 1.12f) / spriteSize.y;
                    decalGo.transform.localScale = new Vector3(sx, sy, 1f);
                    if (lane == 0 && Plugin.Instance?.LogStyleChanges.Value == true)
                    {
                        Plugin.Log?.LogInfo($"[Strikeline] Fret0 bounds=({size.x:F3},{size.y:F3},{size.z:F3}) sprite=({spriteSize.x:F3},{spriteSize.y:F3}) scale=({sx:F3},{sy:F3})");
                    }
                }

                applied++;
            }

            if (applied > 0 && Plugin.Instance?.LogStyleChanges.Value == true)
            {
                Plugin.Log?.LogInfo($"[Strikeline] Applied {applied} official '{gameKey}' {(isFourLane ? "drum" : "guitar")} strikeline fret overlays.");
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"OfficialStrikeline error ({gameKey}): {ex.Message}");
        }
    }

    private static RawObjData TryLoadRawObj(string gameKey, string fileName)
    {
        string path = Path.Combine(Plugin.MeshesRootDir, gameKey, fileName);
        if (RawObjCache.TryGetValue(path, out var cached))
            return cached;

        if (!File.Exists(path))
        {
            RawObjCache[path] = null;
            return null;
        }

        try
        {
            var verts = new List<Vector3>(256);
            var fileNormals = new List<Vector3>(256);
            var outVerts = new List<Vector3>(256);
            var outNormals = new List<Vector3>(256);
            var tris = new List<int>(512);
            var vertMap = new Dictionary<(int v, int vn), int>();
            var inv = CultureInfo.InvariantCulture;

            foreach (string rawLine in File.ReadLines(path))
            {
                if (string.IsNullOrWhiteSpace(rawLine))
                    continue;
                string line = rawLine.Trim();
                if (line.Length < 3 || line[0] == '#')
                    continue;

                if (line.StartsWith("v ", StringComparison.Ordinal))
                {
                    var p = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length >= 4
                        && float.TryParse(p[1], NumberStyles.Float, inv, out float x)
                        && float.TryParse(p[2], NumberStyles.Float, inv, out float y)
                        && float.TryParse(p[3], NumberStyles.Float, inv, out float z))
                    {
                        verts.Add(new Vector3(x, y, z));
                    }
                }
                else if (line.StartsWith("vn ", StringComparison.Ordinal))
                {
                    var p = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length >= 4
                        && float.TryParse(p[1], NumberStyles.Float, inv, out float nx)
                        && float.TryParse(p[2], NumberStyles.Float, inv, out float ny)
                        && float.TryParse(p[3], NumberStyles.Float, inv, out float nz))
                    {
                        fileNormals.Add(new Vector3(nx, ny, nz).normalized);
                    }
                }
                else if (line.StartsWith("f ", StringComparison.Ordinal))
                {
                    var p = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length < 4)
                        continue;

                    int count = p.Length - 1;
                    int[] poly = new int[count];
                    bool valid = true;
                    for (int i = 0; i < count; i++)
                    {
                        var segs = p[i + 1].Split('/');
                        if (!int.TryParse(segs[0], NumberStyles.Integer, inv, out int vi))
                        {
                            valid = false;
                            break;
                        }
                        vi = vi < 0 ? verts.Count + vi : vi - 1;
                        if (vi < 0 || vi >= verts.Count)
                        {
                            valid = false;
                            break;
                        }

                        int vni = -1;
                        if (segs.Length >= 3 && int.TryParse(segs[2], NumberStyles.Integer, inv, out int parsedVn))
                        {
                            vni = parsedVn < 0 ? fileNormals.Count + parsedVn : parsedVn - 1;
                            if (vni < 0 || vni >= fileNormals.Count)
                                vni = -1;
                        }

                        var key = (vi, vni);
                        if (!vertMap.TryGetValue(key, out int mapped))
                        {
                            mapped = outVerts.Count;
                            vertMap[key] = mapped;
                            outVerts.Add(verts[vi]);
                            outNormals.Add(vni >= 0 ? fileNormals[vni] : Vector3.zero);
                        }
                        poly[i] = mapped;
                    }

                    if (!valid)
                        continue;

                    for (int i = 1; i < count - 1; i++)
                    {
                        tris.Add(poly[0]);
                        tris.Add(poly[i]);
                        tris.Add(poly[i + 1]);
                    }
                }
            }

            if (outVerts.Count == 0 || tris.Count < 3)
            {
                RawObjCache[path] = null;
                return null;
            }

            Vector3 min = outVerts[0];
            Vector3 max = outVerts[0];
            for (int i = 1; i < outVerts.Count; i++)
            {
                min = Vector3.Min(min, outVerts[i]);
                max = Vector3.Max(max, outVerts[i]);
            }

            var data = new RawObjData
            {
                Verts = outVerts.ToArray(),
                Normals = outNormals.ToArray(),
                Triangles = tris.ToArray(),
                Min = min,
                Max = max,
            };
            RawObjCache[path] = data;
            return data;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"Failed to parse OBJ '{path}': {ex.Message}");
            RawObjCache[path] = null;
            return null;
        }
    }

    private static Mesh BuildFittedMesh(
        RawObjData raw,
        Vector3 targetCenter,
        Vector3 targetSize,
        float scaleX,
        float scaleY,
        float scaleZ,
        bool isLego)
    {
        Vector3 srcCenter = (raw.Min + raw.Max) * 0.5f;
        Vector3 srcSize = raw.Max - raw.Min;
        float sx = srcSize.x > 0.0001f ? (targetSize.x * scaleX) / srcSize.x : 1f;
        float sy = srcSize.y > 0.0001f ? (targetSize.y * scaleY) / srcSize.y : 1f;
        float sz = srcSize.z > 0.0001f ? (targetSize.z * scaleZ) / srcSize.z : 1f;

        int n = raw.Verts.Length;
        var verts = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            Vector3 p = raw.Verts[i] - srcCenter;
            verts[i] = new Vector3(
                targetCenter.x + p.x * sx,
                targetCenter.y + p.y * sy,
                targetCenter.z + p.z * sz);
        }

        var mesh = new Mesh { name = "GSS_OfficialMesh", hideFlags = HideFlags.HideAndDontSave };
        mesh.vertices = verts;
        mesh.triangles = raw.Triangles;
        mesh.RecalculateNormals();

        // Map crisp directional + height shading cleanly onto our 1D studio shading LUT!
        var norms = mesh.normals;
        var uvs = new Vector2[n];
        float minY = targetCenter.y - targetSize.y * scaleY * 0.5f;
        float invH = 1f / Mathf.Max(0.0001f, targetSize.y * scaleY);
        Vector3 lightDir = new Vector3(0.18f, 0.88f, -0.44f).normalized;

        for (int i = 0; i < n; i++)
        {
            float ndl = Mathf.Clamp01(Vector3.Dot(norms[i], lightDir) * 0.65f + 0.35f);
            float hFrac = Mathf.Clamp01((verts[i].y - minY) * invH);
            float shadeV = isLego
                ? Mathf.Clamp(ndl * 0.72f + hFrac * 0.24f, 0.06f, 0.96f)
                : Mathf.Clamp(ndl * 0.68f + hFrac * 0.30f, 0.06f, 0.98f);
            uvs[i] = new Vector2(0.5f, shadeV);
        }

        mesh.uv = uvs;
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildTwoLegoStudsMesh(float cx, float baseY, float cz, float offsetX, float radius, float height)
    {
        var verts = new List<Vector3>(160);
        var uvs = new List<Vector2>(160);
        var tris = new List<int>(320);

        AddStud(verts, uvs, tris, new Vector3(cx - offsetX, baseY, cz), radius, height, 18);
        AddStud(verts, uvs, tris, new Vector3(cx + offsetX, baseY, cz), radius, height, 18);

        var m = new Mesh { name = "GSS_LegoStuds", hideFlags = HideFlags.HideAndDontSave };
        m.SetVertices(verts);
        m.SetUVs(0, uvs);
        m.SetTriangles(tris, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    private static void AddStud(List<Vector3> verts, List<Vector2> uvs, List<int> tris, Vector3 centerBase, float r, float h, int segs)
    {
        float y0 = centerBase.y;
        float y1 = centerBase.y + h * 0.84f;
        float y2 = centerBase.y + h;
        float rTop = r * 0.91f;

        // Cylindrical wall
        for (int i = 0; i < segs; i++)
        {
            float a0 = (i / (float)segs) * Mathf.PI * 2f;
            float a1 = ((i + 1) / (float)segs) * Mathf.PI * 2f;
            float c0 = Mathf.Cos(a0), s0 = Mathf.Sin(a0);
            float c1 = Mathf.Cos(a1), s1 = Mathf.Sin(a1);

            Vector3 p00 = new(centerBase.x + c0 * r, y0, centerBase.z + s0 * r);
            Vector3 p10 = new(centerBase.x + c1 * r, y0, centerBase.z + s1 * r);
            Vector3 p11 = new(centerBase.x + c1 * r, y1, centerBase.z + s1 * r);
            Vector3 p01 = new(centerBase.x + c0 * r, y1, centerBase.z + s0 * r);

            float light0 = Mathf.Clamp01((-s0 * 0.45f + c0 * 0.25f) * 0.5f + 0.55f);
            float light1 = Mathf.Clamp01((-s1 * 0.45f + c1 * 0.25f) * 0.5f + 0.55f);
            AddQuad(verts, uvs, tris, p00, p10, p11, p01, 0.36f + light0 * 0.16f, 0.68f + light1 * 0.18f);

            // Crisp beveled upper rim
            Vector3 b1 = new(centerBase.x + c1 * rTop, y2, centerBase.z + s1 * rTop);
            Vector3 b0 = new(centerBase.x + c0 * rTop, y2, centerBase.z + s0 * rTop);
            AddQuad(verts, uvs, tris, p01, p11, b1, b0, 0.86f, 0.96f);
        }

        // Flat glossy stud top disc
        int centerIdx = verts.Count;
        verts.Add(new Vector3(centerBase.x, y2, centerBase.z));
        uvs.Add(new Vector2(0.5f, 0.94f));
        for (int i = 0; i < segs; i++)
        {
            float a = (i / (float)segs) * Mathf.PI * 2f;
            verts.Add(new Vector3(centerBase.x + Mathf.Cos(a) * rTop, y2, centerBase.z + Mathf.Sin(a) * rTop));
            uvs.Add(new Vector2(0.5f, 0.91f));
        }
        for (int i = 0; i < segs; i++)
        {
            int cur = centerIdx + 1 + i;
            int nxt = centerIdx + 1 + ((i + 1) % segs);
            tris.Add(centerIdx);
            tris.Add(nxt);
            tris.Add(cur);
        }
    }

    private static void AddQuad(List<Vector3> verts, List<Vector2> uvs, List<int> tris, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float vBot, float vTop)
    {
        int s = verts.Count;
        verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
        uvs.Add(new Vector2(0.5f, vBot));
        uvs.Add(new Vector2(0.5f, vBot));
        uvs.Add(new Vector2(0.5f, vTop));
        uvs.Add(new Vector2(0.5f, vTop));
        tris.Add(s); tris.Add(s + 2); tris.Add(s + 1);
        tris.Add(s); tris.Add(s + 3); tris.Add(s + 2);
    }

    private static Mesh BuildHopoTopStrip(Vector3 boundsCenter, Vector3 boundsSize)
    {
        float hx = boundsSize.x * 0.34f;
        float hz = boundsSize.z * 0.24f;
        float y = boundsCenter.y + boundsSize.y * 0.51f;

        var m = new Mesh { name = "GSS_HopoCap", hideFlags = HideFlags.HideAndDontSave };
        m.vertices = new[]
        {
            new Vector3(boundsCenter.x - hx, y, boundsCenter.z - hz),
            new Vector3(boundsCenter.x + hx, y, boundsCenter.z - hz),
            new Vector3(boundsCenter.x + hx, y, boundsCenter.z + hz),
            new Vector3(boundsCenter.x - hx, y, boundsCenter.z + hz),
        };
        m.uv = new[] { new Vector2(0.5f, 0.95f), new Vector2(0.5f, 0.95f), new Vector2(0.5f, 0.95f), new Vector2(0.5f, 0.95f) };
        m.triangles = new[] { 0, 2, 1, 0, 3, 2 };
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    private static Mesh CombineTwoMeshes(Mesh a, Mesh b)
    {
        var verts = new List<Vector3>(a.vertexCount + b.vertexCount);
        var uvs = new List<Vector2>(a.vertexCount + b.vertexCount);
        var tris = new List<int>(a.triangles.Length + b.triangles.Length);

        verts.AddRange(a.vertices);
        uvs.AddRange(a.uv);
        tris.AddRange(a.triangles);

        int off = a.vertexCount;
        verts.AddRange(b.vertices);
        uvs.AddRange(b.uv);
        var bTris = b.triangles;
        for (int i = 0; i < bTris.Length; i++)
            tris.Add(bTris[i] + off);

        var combined = new Mesh { name = "GSS_CombinedLego", hideFlags = HideFlags.HideAndDontSave };
        combined.SetVertices(verts);
        combined.SetUVs(0, uvs);
        combined.SetTriangles(tris, 0);
        combined.RecalculateNormals();
        combined.RecalculateBounds();
        return combined;
    }

    private static bool MeasureThemeNoteBounds(Transform root, MeshRenderer[] renderers, out Vector3 center, out Vector3 size)
    {
        bool hasBounds = false;
        Vector3 minPt = Vector3.zero;
        Vector3 maxPt = Vector3.zero;

        for (int i = 0; i < renderers.Length; i++)
        {
            var r = renderers[i];
            if (r == null) continue;
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) continue;

            var b = mf.sharedMesh.bounds;
            Vector3 c = b.center;
            Vector3 e = b.extents;
            for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                Vector3 localCorner = c + new Vector3(e.x * sx, e.y * sy, e.z * sz);
                Vector3 worldCorner = mf.transform.TransformPoint(localCorner);
                Vector3 rootLocal = root.InverseTransformPoint(worldCorner);
                if (!hasBounds)
                {
                    minPt = rootLocal;
                    maxPt = rootLocal;
                    hasBounds = true;
                }
                else
                {
                    minPt = Vector3.Min(minPt, rootLocal);
                    maxPt = Vector3.Max(maxPt, rootLocal);
                }
            }
        }

        if (!hasBounds)
        {
            center = Vector3.zero;
            size = Vector3.zero;
            return false;
        }

        center = (minPt + maxPt) * 0.5f;
        size = maxPt - minPt;
        if (size.x < 0.02f || size.z < 0.02f)
            return false;
        if (size.y < 0.03f)
            size.y = 0.09f;
        return true;
    }

    private static GameObject CreateChildMesh(string name, Transform parent, Mesh mesh, Material mat, MeshRenderer template)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        go.layer = parent.gameObject.layer;

        var mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = template.shadowCastingMode;
        mr.receiveShadows = template.receiveShadows;
        return go;
    }

    private static void ApplyMaterialLut(Material mat, Texture2D lut)
    {
        if (mat == null) return;
        if (mat.HasProperty(BaseMapId)) mat.SetTexture(BaseMapId, lut);
        if (mat.HasProperty(ShineMapId)) mat.SetTexture(ShineMapId, _subtleShineTex);
    }

    private static void EnsureShadingTextures()
    {
        if (_glossyGemGradTex == null)
        {
            // Glossy Rock Band enameled gem shading LUT (rich lower bevel -> bright specular top ridge)
            _glossyGemGradTex = BuildLut(v =>
            {
                if (v < 0.30f) return Mathf.Lerp(0.42f, 0.70f, v / 0.30f);
                if (v < 0.72f) return Mathf.Lerp(0.70f, 0.94f, (v - 0.30f) / 0.42f);
                return Mathf.Lerp(0.94f, 1.00f, (v - 0.72f) / 0.28f);
            });
        }
        if (_satinLegoGradTex == null)
        {
            // Molded ABS satin LEGO plastic shading LUT (clean matte-satin sides + crisp stud rim)
            _satinLegoGradTex = BuildLut(v =>
            {
                if (v < 0.35f) return Mathf.Lerp(0.48f, 0.74f, v / 0.35f);
                if (v < 0.75f) return Mathf.Lerp(0.74f, 0.92f, (v - 0.35f) / 0.40f);
                return Mathf.Lerp(0.92f, 1.00f, (v - 0.75f) / 0.25f);
            });
        }
        if (_darkTrayGradTex == null)
        {
            // Sleek dark-gunmetal / brushed silver Rock Band outer note cradle LUT
            _darkTrayGradTex = BuildLut(v =>
            {
                if (v < 0.50f) return Mathf.Lerp(0.16f, 0.30f, v / 0.50f);
                if (v < 0.85f) return Mathf.Lerp(0.30f, 0.52f, (v - 0.50f) / 0.35f);
                return Mathf.Lerp(0.52f, 0.68f, (v - 0.85f) / 0.15f);
            });
        }
        if (_subtleShineTex == null)
        {
            var shine = new Texture2D(4, 4, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave,
            };
            var c = new Color(0.12f, 0.12f, 0.12f, 1f);
            for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
                shine.SetPixel(x, y, c);
            shine.Apply();
            _subtleShineTex = shine;
        }
    }

    private static Texture2D BuildLut(Func<float, float> lumFn)
    {
        const int w = 8, h = 64;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave,
        };
        for (int y = 0; y < h; y++)
        {
            float lum = lumFn(y / (float)(h - 1));
            var col = new Color(lum, lum, lum, 1f);
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, col);
        }
        tex.Apply();
        return tex;
    }

    private static Material ExtractFirstMaterial(object cacheObj)
    {
        if (cacheObj is not Array arr || arr.Length == 0)
            return null;

        object first = arr.GetValue(0);
        if (first == null)
            return null;

        if (first is Material m)
            return m;

        _matCacheField ??= AccessTools.Field(first.GetType(), "MaterialCache")
            ?? AccessTools.Field(first.GetType(), "Material")
            ?? AccessTools.Field(first.GetType(), "_material");
        return _matCacheField?.GetValue(first) as Material;
    }
}
