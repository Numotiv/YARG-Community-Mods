using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using YARG.Gameplay.Visuals;
using YARG.Themes;

namespace Yarg.GameStyleSwitcher;

/// <summary>
/// Transforms YARG's rectangular notes into authentic LEGO Rock Band 3D notes:
/// a sleek, glossy-satin 1x2 LEGO brick plate with 2 raised cylindrical studs
/// nested INSIDE a crisp metallic silver/dark Rock Band note tray & endcap collar
/// (plus 1x6 studded Open bars, white-studded HOPOs, and round studded Cymbal dishes)!
/// Uses YARG's own Shader Graphs/RectangularNote with a custom 3D LEGO plastic shading
/// gradient texture in _BaseMap so bricks have genuine molded ABS depth and studio shine.
/// </summary>
internal static class LegoNoteBuilder
{
    private static readonly FieldInfo ThemeNoteField = AccessTools.Field(typeof(NoteGroup), "_themeNote");
    private static readonly FieldInfo ColoredCacheField = AccessTools.Field(typeof(NoteGroup), "_coloredMaterialCache");
    private static readonly FieldInfo AllColoredCacheField = AccessTools.Field(typeof(NoteGroup), "_allColoredCache");
    private static readonly FieldInfo MetalCacheField = AccessTools.Field(typeof(NoteGroup), "_coloredMetalMaterialCache");

    private static FieldInfo _matCacheField;
    private static readonly Dictionary<string, Mesh> BodyMeshCache = new();
    private static readonly Dictionary<string, Mesh> TrayMeshCache = new();
    private static readonly Dictionary<string, Mesh> StudsMeshCache = new();
    private static Texture2D _legoShadingGradTex;
    private static Texture2D _legoTrayGradTex;
    private static Texture2D _legoSubtleShineTex;

    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int ShineMapId = Shader.PropertyToID("_ShineMap");

    public static void ApplyToNoteGroup(NoteGroup noteGroup)
    {
        if (noteGroup == null)
            return;

        try
        {
            var themeNote = ThemeNoteField?.GetValue(noteGroup) as ThemeNote;
            if (themeNote == null)
                return;

            var noteType = themeNote.NoteType;
            if (noteType == ThemeNoteType.Kick
                || noteType == ThemeNoteType.DedicatedLaneKick
                || noteType == ThemeNoteType.White
                || noteType == ThemeNoteType.Black
                || noteType == ThemeNoteType.Glissando
                || noteType == ThemeNoteType.BlackGlissando)
            {
                return;
            }

            if (themeNote.transform.Find("GSS_LegoBrick") != null)
                return;

            var renderers = themeNote.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers == null || renderers.Length == 0)
                return;

            // Measure exact upright note bounds in themeNote local space (+X across lane, +Y up, +Z forward)
            bool hasBounds = false;
            Vector3 minPt = Vector3.zero;
            Vector3 maxPt = Vector3.zero;

            for (int i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (r == null)
                    continue;
                var mf = r.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null)
                    continue;

                var b = mf.sharedMesh.bounds;
                Vector3 c = b.center;
                Vector3 e = b.extents;
                for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Vector3 localCorner = c + new Vector3(e.x * sx, e.y * sy, e.z * sz);
                    Vector3 worldCorner = mf.transform.TransformPoint(localCorner);
                    Vector3 tnLocal = themeNote.transform.InverseTransformPoint(worldCorner);
                    if (!hasBounds)
                    {
                        minPt = tnLocal;
                        maxPt = tnLocal;
                        hasBounds = true;
                    }
                    else
                    {
                        minPt = Vector3.Min(minPt, tnLocal);
                        maxPt = Vector3.Max(maxPt, tnLocal);
                    }
                }
            }

            if (!hasBounds)
                return;

            Vector3 boundsCenter = (minPt + maxPt) * 0.5f;
            Vector3 boundsSize = maxPt - minPt;
            if (boundsSize.x < 0.02f || boundsSize.z < 0.02f)
                return;
            if (boundsSize.y < 0.03f)
                boundsSize.y = 0.09f;

            // Use YARG's OWN live NoteGroup materials (100% guaranteed visible in HighwayCamera!)
            Material bodyMat = ExtractFirstMaterial(ColoredCacheField?.GetValue(noteGroup))
                ?? ExtractFirstMaterial(AllColoredCacheField?.GetValue(noteGroup))
                ?? renderers[0].sharedMaterial;
            if (bodyMat == null)
                return;

            ApplyLegoPlasticShading(bodyMat);

            Material metalMat = ExtractFirstMaterial(MetalCacheField?.GetValue(noteGroup));

            bool isHopo = noteType == ThemeNoteType.HOPO || noteType == ThemeNoteType.OpenHOPO;
            bool isOpen = noteType == ThemeNoteType.Open || noteType == ThemeNoteType.OpenHOPO;
            bool isCymbal = noteType == ThemeNoteType.Cymbal
                || noteType == ThemeNoteType.CymbalAccent
                || noteType == ThemeNoteType.CymbalGhost;

            int studCount = isOpen ? 6 : (isCymbal ? 1 : 2);
            bool splitHopoStuds = isHopo && !isCymbal && metalMat != null;
            bool buildTray = !isCymbal && metalMat != null;

            string key = $"{noteType}_{Mathf.RoundToInt(boundsSize.x * 100)}_{Mathf.RoundToInt(boundsSize.y * 100)}_{Mathf.RoundToInt(boundsSize.z * 100)}_{splitHopoStuds}_{buildTray}";
            if (!BodyMeshCache.TryGetValue(key, out var bodyMesh) || bodyMesh == null)
            {
                BuildMeshes(
                    boundsCenter, boundsSize, studCount, isCymbal, isHopo, splitHopoStuds, buildTray,
                    out bodyMesh, out var trayMesh, out var studsMesh);
                BodyMeshCache[key] = bodyMesh;
                if (trayMesh != null) TrayMeshCache[key] = trayMesh;
                if (studsMesh != null) StudsMeshCache[key] = studsMesh;
            }

            // Hide original rounded-cap gem renderers so ONLY our authentic framed 3D LEGO note renders
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].enabled = false;
            }

            // 1. Sleek colored 1x2 LEGO plate + 2 cylindrical studs
            var brickGo = CreateChildMesh("GSS_LegoBrick", themeNote.transform, bodyMesh, bodyMat, renderers[0]);

            // 2. Iconic dark-chrome Rock Band note tray & slim silver side endcap collar cradling the LEGO brick!
            if (buildTray && TrayMeshCache.TryGetValue(key, out var cachedTray) && cachedTray != null)
            {
                var trayMat = new Material(metalMat) { hideFlags = HideFlags.HideAndDontSave };
                EnsureShadingTextures();
                if (trayMat.HasProperty(BaseMapId)) trayMat.SetTexture(BaseMapId, _legoTrayGradTex);
                if (trayMat.HasProperty(ShineMapId)) trayMat.SetTexture(ShineMapId, _legoSubtleShineTex);
                CreateChildMesh("GSS_LegoTray", themeNote.transform, cachedTray, trayMat, renderers[0]);
            }

            // 3. Crisp bright white/silver studs on HOPO LEGO bricks for instant readability
            if (splitHopoStuds && StudsMeshCache.TryGetValue(key, out var hopoStudMesh) && hopoStudMesh != null)
            {
                CreateChildMesh("GSS_LegoHopoStuds", themeNote.transform, hopoStudMesh, metalMat, renderers[0]);
            }

            _ = brickGo;
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"LegoNoteBuilder error: {ex.Message}");
        }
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

    private static void ApplyLegoPlasticShading(Material mat)
    {
        if (mat == null)
            return;

        EnsureShadingTextures();
        if (mat.HasProperty(BaseMapId))
            mat.SetTexture(BaseMapId, _legoShadingGradTex);
        if (mat.HasProperty(ShineMapId))
            mat.SetTexture(ShineMapId, _legoSubtleShineTex);
    }

    private static void EnsureShadingTextures()
    {
        if (_legoShadingGradTex == null)
        {
            // 1D vertical shading LUT (V = 0..1) encoded cleanly into a 16x64 texture:
            //   V = 0.08 -> dark shaded brick front/side base (0.50)
            //   V = 0.25 -> crisp mid-shaded brick sidewall (0.72)
            //   V = 0.45 -> stud base contact shadow / ambient occlusion (0.56)
            //   V = 0.62 -> stud cylindrical side wall (0.86)
            //   V = 0.78 -> glossy brick top plate face (0.94)
            //   V = 0.90 -> crisp bright plastic edge bevel & stud top highlight (1.00)
            const int w = 8;
            const int h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.hideFlags = HideFlags.HideAndDontSave;

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                float lum;
                if (v < 0.35f)
                    lum = Mathf.Lerp(0.46f, 0.74f, v / 0.35f);            // Brick sidewalls (darker bottom -> lighter upper wall)
                else if (v < 0.50f)
                    lum = Mathf.Lerp(0.50f, 0.62f, (v - 0.35f) / 0.15f);  // Stud collar ambient occlusion shadow
                else if (v < 0.70f)
                    lum = Mathf.Lerp(0.76f, 0.92f, (v - 0.50f) / 0.20f);  // Cylindrical stud wall gradient
                else if (v < 0.85f)
                    lum = Mathf.Lerp(0.90f, 0.96f, (v - 0.70f) / 0.15f);  // Glossy brick top face
                else
                    lum = Mathf.Lerp(0.96f, 1.00f, (v - 0.85f) / 0.15f);  // Crisp specular bevel & stud top rim highlight!

                var col = new Color(lum, lum, lum, 1f);
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, col);
            }
            tex.Apply();
            _legoShadingGradTex = tex;
        }

        if (_legoTrayGradTex == null)
        {
            // Sleek dark-gunmetal / brushed-silver collar LUT (so the note tray frames the brick cleanly instead of glaring pure white!)
            var ttex = new Texture2D(8, 32, TextureFormat.RGBA32, false);
            ttex.wrapMode = TextureWrapMode.Clamp;
            ttex.filterMode = FilterMode.Bilinear;
            ttex.hideFlags = HideFlags.HideAndDontSave;
            for (int y = 0; y < 32; y++)
            {
                float v = y / 31f;
                float lum = Mathf.Lerp(0.14f, 0.56f, v);
                var col = new Color(lum, lum, lum * 1.04f, 1f);
                for (int x = 0; x < 8; x++)
                    ttex.SetPixel(x, y, col);
            }
            ttex.Apply();
            _legoTrayGradTex = ttex;
        }

        if (_legoSubtleShineTex == null)
        {
            // Very soft uniform satin plastic specular map (removes harsh black chrome streaks while keeping gentle ABS shine!)
            var stex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            stex.wrapMode = TextureWrapMode.Clamp;
            stex.hideFlags = HideFlags.HideAndDontSave;
            var sc = new Color(0.22f, 0.22f, 0.22f, 1f);
            for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
                stex.SetPixel(x, y, sc);
            stex.Apply();
            _legoSubtleShineTex = stex;
        }
    }

    private static Material ExtractFirstMaterial(object cacheObj)
    {
        if (cacheObj is not Array arr || arr.Length == 0)
            return null;

        object first = arr.GetValue(0);
        if (first == null)
            return null;

        _matCacheField ??= AccessTools.Field(first.GetType(), "MaterialCache");
        return _matCacheField?.GetValue(first) as Material;
    }

    private static void BuildMeshes(
        Vector3 center,
        Vector3 size,
        int studCount,
        bool isRoundDish,
        bool isHopo,
        bool splitStudsToSeparateMesh,
        bool buildTray,
        out Mesh bodyMesh,
        out Mesh trayMesh,
        out Mesh separateStudsMesh)
    {
        var bodyVerts = new List<Vector3>();
        var bodyNorms = new List<Vector3>();
        var bodyUvs = new List<Vector2>();
        var bodyTris = new List<int>();

        var trayVerts = new List<Vector3>();
        var trayNorms = new List<Vector3>();
        var trayUvs = new List<Vector2>();
        var trayTris = new List<int>();

        var studVerts = splitStudsToSeparateMesh ? new List<Vector3>() : bodyVerts;
        var studNorms = splitStudsToSeparateMesh ? new List<Vector3>() : bodyNorms;
        var studUvs = splitStudsToSeparateMesh ? new List<Vector2>() : bodyUvs;
        var studTris = splitStudsToSeparateMesh ? new List<int>() : bodyTris;

        // Authentic LEGO Rock Band sleek low-profile 1x2 LEGO plate nested inside metallic tray!
        float fullW = size.x * (isHopo && studCount == 2 ? 0.86f : 0.98f);
        float fullD = size.z * (isHopo && studCount == 2 ? 0.84f : 0.92f);
        float minY = center.y - size.y * 0.5f;

        if (isRoundDish)
        {
            float bodyH = Mathf.Max(size.y * 0.52f, 0.042f);
            float studH = Mathf.Max(size.y * 0.28f, 0.028f);
            float dishR = Mathf.Min(fullW, fullD) * 0.50f;
            AddShadedCylinder(bodyVerts, bodyNorms, bodyUvs, bodyTris, center.x, minY, center.z, dishR, bodyH, 20, dishR * 0.12f, isStud: false);
            float studR = dishR * 0.42f;
            AddShadedCylinder(studVerts, studNorms, studUvs, studTris, center.x, minY + bodyH - 0.002f, center.z, studR, studH, 16, studR * 0.16f, isStud: true);
        }
        else
        {
            // Slim dark-chrome base rim + brushed-silver left/right endcap bumpers cradling the LEGO brick!
            float trayBaseH = Mathf.Max(size.y * 0.16f, 0.014f);
            float bumperW = studCount == 2 ? fullW * 0.060f : fullW * 0.025f;
            float bumperH = Mathf.Max(size.y * 0.44f, 0.036f);

            float bw = buildTray ? (fullW - bumperW * 1.75f) : fullW;
            float bd = buildTray ? (fullD * 0.92f) : fullD;
            float brickBaseY = buildTray ? (minY + trayBaseH * 0.45f) : minY;
            float bodyH = Mathf.Max(size.y * (isHopo ? 0.42f : 0.50f), 0.038f);
            float studH = Mathf.Max(size.y * (isHopo ? 0.27f : 0.29f), 0.028f);
            float bodyTopY = brickBaseY + bodyH;

            if (buildTray)
            {
                // Thin dark gunmetal base plate rim underneath the LEGO brick
                AddShadedBeveledBox(trayVerts, trayNorms, trayUvs, trayTris, center.x, minY, center.z, fullW, trayBaseH, fullD, fullD * 0.06f, vSideBot: 0.10f, vSideTop: 0.35f, vTop: 0.45f, vBevel: 0.65f);
                // Slim brushed-silver left & right endcap bumpers hugging both sides of the brick!
                float sideX = fullW * 0.5f - bumperW * 0.5f;
                AddShadedBeveledBox(trayVerts, trayNorms, trayUvs, trayTris, center.x - sideX, minY, center.z, bumperW, bumperH, fullD * 0.96f, bumperW * 0.28f, vSideBot: 0.18f, vSideTop: 0.58f, vTop: 0.85f, vBevel: 0.95f);
                AddShadedBeveledBox(trayVerts, trayNorms, trayUvs, trayTris, center.x + sideX, minY, center.z, bumperW, bumperH, fullD * 0.96f, bumperW * 0.28f, vSideBot: 0.18f, vSideTop: 0.58f, vTop: 0.85f, vBevel: 0.95f);
            }

            // Sleek glossy-satin 1x2 LEGO plate nested cleanly inside the metallic tray
            AddShadedBeveledBox(bodyVerts, bodyNorms, bodyUvs, bodyTris, center.x, brickBaseY, center.z, bw, bodyH, bd, Mathf.Min(bw, bd) * 0.08f, vSideBot: 0.08f, vSideTop: 0.30f, vTop: 0.78f, vBevel: 0.95f);

            // Prominent glossy cylindrical LEGO studs on top with contact-shadow collar!
            float studR = studCount == 2
                ? Mathf.Min(bw * 0.195f, bd * 0.33f)
                : Mathf.Min((bw / studCount) * 0.32f, bd * 0.30f);

            for (int i = 0; i < studCount; i++)
            {
                float frac = studCount == 1 ? 0f : ((i + 0.5f) / studCount - 0.5f);
                float sx = center.x + frac * bw * (studCount == 2 ? 0.92f : 0.90f);
                AddShadedCylinder(studVerts, studNorms, studUvs, studTris, sx, bodyTopY - 0.002f, center.z, studR, studH, 16, studR * 0.16f, isStud: true);
            }
        }

        bodyMesh = FinalizeMesh("GSS_LegoBrickMesh", bodyVerts, bodyNorms, bodyUvs, bodyTris);
        trayMesh = trayVerts.Count > 0 ? FinalizeMesh("GSS_LegoTrayMesh", trayVerts, trayNorms, trayUvs, trayTris) : null;
        separateStudsMesh = splitStudsToSeparateMesh
            ? FinalizeMesh("GSS_LegoStudsMesh", studVerts, studNorms, studUvs, studTris)
            : null;
    }

    private static Mesh FinalizeMesh(string name, List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris)
    {
        var m = new Mesh { name = name };
        m.SetVertices(verts);
        m.SetNormals(norms);
        m.SetUVs(0, uvs);
        m.SetTriangles(tris, 0);
        m.RecalculateBounds();
        m.hideFlags = HideFlags.HideAndDontSave;
        return m;
    }

    private static void AddShadedQuad(
        List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal,
        float vBot, float vTop)
    {
        int i = verts.Count;
        verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
        norms.Add(normal); norms.Add(normal); norms.Add(normal); norms.Add(normal);
        uvs.Add(new Vector2(0.5f, vBot));
        uvs.Add(new Vector2(0.5f, vTop));
        uvs.Add(new Vector2(0.5f, vTop));
        uvs.Add(new Vector2(0.5f, vBot));
        tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
        tris.Add(i); tris.Add(i + 2); tris.Add(i + 3);
    }

    private static void AddShadedBeveledBox(
        List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
        float cx, float minY, float cz, float w, float h, float d, float bevel,
        float vSideBot, float vSideTop, float vTop, float vBevel)
    {
        float bev = Mathf.Min(bevel, h * 0.30f, w * 0.16f, d * 0.16f);
        float hx = w * 0.5f;
        float hz = d * 0.5f;
        float ihx = hx - bev;
        float ihz = hz - bev;
        float y0 = minY;
        float yMid = minY + h - bev;
        float yTop = minY + h;

        Vector3 b0 = new(cx - hx, y0, cz - hz);
        Vector3 b1 = new(cx + hx, y0, cz - hz);
        Vector3 b2 = new(cx + hx, y0, cz + hz);
        Vector3 b3 = new(cx - hx, y0, cz + hz);

        Vector3 m0 = new(cx - hx, yMid, cz - hz);
        Vector3 m1 = new(cx + hx, yMid, cz - hz);
        Vector3 m2 = new(cx + hx, yMid, cz + hz);
        Vector3 m3 = new(cx - hx, yMid, cz + hz);

        Vector3 t0 = new(cx - ihx, yTop, cz - ihz);
        Vector3 t1 = new(cx + ihx, yTop, cz - ihz);
        Vector3 t2 = new(cx + ihx, yTop, cz + ihz);
        Vector3 t3 = new(cx - ihx, yTop, cz + ihz);

        // Front wall (-Z facing player) slightly darker at base -> crisp plastic contrast against bright top!
        AddShadedQuad(verts, norms, uvs, tris, b0, m0, m1, b1, Vector3.back, vSideBot, vSideTop);
        AddShadedQuad(verts, norms, uvs, tris, b2, m2, m3, b3, Vector3.forward, vSideBot, vSideTop);
        AddShadedQuad(verts, norms, uvs, tris, b3, m3, m0, b0, Vector3.left, vSideBot + 0.04f, vSideTop + 0.04f);
        AddShadedQuad(verts, norms, uvs, tris, b1, m1, m2, b2, Vector3.right, vSideBot + 0.04f, vSideTop + 0.04f);

        // Bright glossy specular bevel rim around all 4 top edges!
        AddShadedQuad(verts, norms, uvs, tris, m0, t0, t1, m1, new Vector3(0f, 0.707f, -0.707f), vBevel, vBevel);
        AddShadedQuad(verts, norms, uvs, tris, m2, t2, t3, m3, new Vector3(0f, 0.707f, 0.707f), vBevel - 0.04f, vBevel - 0.04f);
        AddShadedQuad(verts, norms, uvs, tris, m3, t3, t0, m0, new Vector3(-0.707f, 0.707f, 0f), vBevel - 0.02f, vBevel - 0.02f);
        AddShadedQuad(verts, norms, uvs, tris, m1, t1, t2, m2, new Vector3(0.707f, 0.707f, 0f), vBevel - 0.02f, vBevel - 0.02f);

        // Glossy brick top face
        AddShadedQuad(verts, norms, uvs, tris, t0, t3, t2, t1, Vector3.up, vTop, vTop);
        // Bottom cap
        AddShadedQuad(verts, norms, uvs, tris, b0, b1, b2, b3, Vector3.down, vSideBot, vSideBot);
    }

    private static void AddShadedCylinder(
        List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
        float cx, float minY, float cz, float radius, float height, int segs, float topBevel, bool isStud)
    {
        float bev = Mathf.Min(topBevel, height * 0.30f, radius * 0.25f);
        float rTop = radius - bev;
        float y0 = minY;
        float yMid = minY + height - bev;
        float yTop = minY + height;

        // Contact-shadow base (V=0.40) -> bright glossy stud wall (V=0.66) -> bright rim bevel (V=0.96) -> crisp top (V=0.90)
        float vWallBot = isStud ? 0.38f : 0.08f;
        float vWallTop = isStud ? 0.66f : 0.30f;
        float vBevCol = 0.96f;
        float vCapCol = isStud ? 0.92f : 0.80f;

        int sideStart = verts.Count;
        for (int i = 0; i <= segs; i++)
        {
            float ang = (i / (float)segs) * Mathf.PI * 2f;
            float ca = Mathf.Cos(ang);
            float sa = Mathf.Sin(ang);
            Vector3 n = new(ca, 0f, sa);
            // Subtle directional light wrap around cylinder so studs look genuinely round in 3D!
            float wrap = Mathf.Clamp01(0.5f + 0.5f * (-sa * 0.65f + ca * 0.35f));
            float vTopWrap = Mathf.Lerp(vWallBot + 0.08f, vWallTop, wrap);

            verts.Add(new Vector3(cx + ca * radius, y0, cz + sa * radius));
            norms.Add(n);
            uvs.Add(new Vector2(0.5f, vWallBot));

            verts.Add(new Vector3(cx + ca * radius, yMid, cz + sa * radius));
            norms.Add(n);
            uvs.Add(new Vector2(0.5f, vTopWrap));
        }
        for (int i = 0; i < segs; i++)
        {
            int a = sideStart + i * 2;
            int b = a + 1;
            int c = a + 2;
            int d = a + 3;
            tris.Add(a); tris.Add(b); tris.Add(d);
            tris.Add(a); tris.Add(d); tris.Add(c);
        }

        int bevStart = verts.Count;
        for (int i = 0; i <= segs; i++)
        {
            float ang = (i / (float)segs) * Mathf.PI * 2f;
            float ca = Mathf.Cos(ang);
            float sa = Mathf.Sin(ang);
            Vector3 n = new(ca * 0.707f, 0.707f, sa * 0.707f);

            verts.Add(new Vector3(cx + ca * radius, yMid, cz + sa * radius));
            norms.Add(n);
            uvs.Add(new Vector2(0.5f, vBevCol));

            verts.Add(new Vector3(cx + ca * rTop, yTop, cz + sa * rTop));
            norms.Add(n);
            uvs.Add(new Vector2(0.5f, vBevCol));
        }
        for (int i = 0; i < segs; i++)
        {
            int a = bevStart + i * 2;
            int b = a + 1;
            int c = a + 2;
            int d = a + 3;
            tris.Add(a); tris.Add(b); tris.Add(d);
            tris.Add(a); tris.Add(d); tris.Add(c);
        }

        int centerIdx = verts.Count;
        verts.Add(new Vector3(cx, yTop, cz));
        norms.Add(Vector3.up);
        uvs.Add(new Vector2(0.5f, vCapCol + 0.04f));

        for (int i = 0; i <= segs; i++)
        {
            float ang = (i / (float)segs) * Mathf.PI * 2f;
            float ca = Mathf.Cos(ang);
            float sa = Mathf.Sin(ang);
            verts.Add(new Vector3(cx + ca * rTop, yTop, cz + sa * rTop));
            norms.Add(Vector3.up);
            uvs.Add(new Vector2(0.5f, vCapCol));
        }
        for (int i = 0; i < segs; i++)
        {
            tris.Add(centerIdx);
            tris.Add(centerIdx + 1 + i + 1);
            tris.Add(centerIdx + 1 + i);
        }
    }
}
