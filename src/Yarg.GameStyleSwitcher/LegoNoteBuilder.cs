using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using YARG.Gameplay.Visuals;
using YARG.Themes;

namespace Yarg.GameStyleSwitcher;

/// <summary>
/// Transforms YARG's rectangular notes into authentic procedural 3D satin-ABS LEGO bricks
/// (1x2 brick with 2 raised cylindrical studs, white-studded HOPOs, 1x6 studded Open bar,
/// and round 2x2 studded Cymbal dish) whenever playing LEGO Rock Band!
/// Uses a clean satin-plastic URP Lit material (zero chrome streaks!) synced live with
/// NoteGroup.SetColorWithEmission so all colors and Overdrive phrases match natively.
/// </summary>
internal static class LegoNoteBuilder
{
    private sealed class BrickBinding
    {
        public Material BodyMat;
        public Material HopoStudMat;
        public bool IsHopo;
    }

    private static readonly FieldInfo ThemeNoteField = AccessTools.Field(typeof(NoteGroup), "_themeNote");
    private static readonly ConditionalWeakTable<NoteGroup, BrickBinding> Bindings = new();

    private static readonly Dictionary<string, Mesh> BodyMeshCache = new();
    private static readonly Dictionary<string, Mesh> StudsMeshCache = new();
    private static Shader _satinShader;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int MetallicId = Shader.PropertyToID("_Metallic");
    private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
    private static readonly int EnvReflectionsId = Shader.PropertyToID("_EnvironmentReflections");
    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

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

            var bodyMat = CreateSatinLegoMaterial(new Color(0.90f, 0.90f, 0.92f, 1f), 0.24f);
            if (bodyMat == null)
                return;

            bool isHopo = noteType == ThemeNoteType.HOPO || noteType == ThemeNoteType.OpenHOPO;
            bool isOpen = noteType == ThemeNoteType.Open || noteType == ThemeNoteType.OpenHOPO;
            bool isCymbal = noteType == ThemeNoteType.Cymbal
                || noteType == ThemeNoteType.CymbalAccent
                || noteType == ThemeNoteType.CymbalGhost;

            int studCount = isOpen ? 6 : (isCymbal ? 1 : 2);
            bool splitHopoStuds = isHopo && !isCymbal;
            Material hopoStudMat = splitHopoStuds
                ? CreateSatinLegoMaterial(new Color(0.96f, 0.97f, 0.99f, 1f), 0.36f)
                : null;

            string key = $"{noteType}_{Mathf.RoundToInt(boundsSize.x * 100)}_{Mathf.RoundToInt(boundsSize.y * 100)}_{Mathf.RoundToInt(boundsSize.z * 100)}_{splitHopoStuds}";
            if (!BodyMeshCache.TryGetValue(key, out var bodyMesh) || bodyMesh == null)
            {
                BuildMeshes(boundsCenter, boundsSize, studCount, isCymbal, isHopo, splitHopoStuds, out bodyMesh, out var studsMesh);
                BodyMeshCache[key] = bodyMesh;
                if (studsMesh != null)
                    StudsMeshCache[key] = studsMesh;
            }

            // Hide original rounded chrome gem renderers so ONLY the clean satin 3D LEGO brick renders
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].enabled = false;
            }

            var brickGo = new GameObject("GSS_LegoBrick");
            brickGo.transform.SetParent(themeNote.transform, false);
            brickGo.transform.localPosition = Vector3.zero;
            brickGo.transform.localRotation = Quaternion.identity;
            brickGo.transform.localScale = Vector3.one;
            brickGo.layer = themeNote.gameObject.layer;

            var brickMf = brickGo.AddComponent<MeshFilter>();
            brickMf.sharedMesh = bodyMesh;
            var brickMr = brickGo.AddComponent<MeshRenderer>();
            brickMr.sharedMaterial = bodyMat;
            brickMr.shadowCastingMode = renderers[0].shadowCastingMode;
            brickMr.receiveShadows = renderers[0].receiveShadows;

            if (splitHopoStuds && hopoStudMat != null && StudsMeshCache.TryGetValue(key, out var hopoStudMesh) && hopoStudMesh != null)
            {
                var studGo = new GameObject("GSS_LegoHopoStuds");
                studGo.transform.SetParent(themeNote.transform, false);
                studGo.transform.localPosition = Vector3.zero;
                studGo.transform.localRotation = Quaternion.identity;
                studGo.transform.localScale = Vector3.one;
                studGo.layer = themeNote.gameObject.layer;

                var studMf = studGo.AddComponent<MeshFilter>();
                studMf.sharedMesh = hopoStudMesh;
                var studMr = studGo.AddComponent<MeshRenderer>();
                studMr.sharedMaterial = hopoStudMat;
                studMr.shadowCastingMode = renderers[0].shadowCastingMode;
                studMr.receiveShadows = renderers[0].receiveShadows;
            }

            Bindings.Remove(noteGroup);
            Bindings.Add(noteGroup, new BrickBinding
            {
                BodyMat = bodyMat,
                HopoStudMat = hopoStudMat,
                IsHopo = isHopo,
            });
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"LegoNoteBuilder error: {ex.Message}");
        }
    }

    public static void SyncBrickColor(NoteGroup noteGroup, Color color)
    {
        if (noteGroup == null || !Bindings.TryGetValue(noteGroup, out var binding) || binding.BodyMat == null)
            return;

        // Clean vibrant satin LEGO plastic color (slight saturation & brightness lift, zero harsh chrome!)
        Color c = new(
            Mathf.Clamp01(color.r),
            Mathf.Clamp01(color.g),
            Mathf.Clamp01(color.b),
            1f);

        // Detect bright white/silver Overdrive notes -> soft warm luminous plastic glow
        bool isBrightWhite = c.r > 0.80f && c.g > 0.80f && c.b > 0.80f;
        float emScale = isBrightWhite ? 0.42f : 0.24f;

        ApplyColorToMaterial(binding.BodyMat, c, emScale);

        if (binding.HopoStudMat != null)
        {
            Color studCol = Color.Lerp(Color.white, c, 0.14f);
            ApplyColorToMaterial(binding.HopoStudMat, studCol, 0.36f);
        }
    }

    private static Material CreateSatinLegoMaterial(Color initialColor, float emissionScale)
    {
        if (_satinShader == null)
        {
            _satinShader = Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                ?? Shader.Find("Standard");
        }
        if (_satinShader == null)
            return null;

        var mat = new Material(_satinShader)
        {
            name = "GSS_LegoSatinPlastic",
            hideFlags = HideFlags.HideAndDontSave,
        };

        if (mat.HasProperty(BaseMapId)) mat.SetTexture(BaseMapId, Texture2D.whiteTexture);
        if (mat.HasProperty(MainTexId)) mat.SetTexture(MainTexId, Texture2D.whiteTexture);
        if (mat.HasProperty(MetallicId)) mat.SetFloat(MetallicId, 0.0f);
        if (mat.HasProperty(SmoothnessId)) mat.SetFloat(SmoothnessId, 0.32f); // Clean satin ABS plastic, NOT chrome!
        if (mat.HasProperty(EnvReflectionsId)) mat.SetFloat(EnvReflectionsId, 0.0f);
        mat.DisableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
        mat.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");

        ApplyColorToMaterial(mat, initialColor, emissionScale);
        return mat;
    }

    private static void ApplyColorToMaterial(Material mat, Color col, float emissionScale)
    {
        if (mat == null)
            return;

        if (mat.HasProperty(BaseColorId)) mat.SetColor(BaseColorId, col);
        if (mat.HasProperty(ColorId)) mat.SetColor(ColorId, col);
        if (mat.HasProperty(EmissionColorId))
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor(EmissionColorId, col * emissionScale);
        }
    }

    private static void BuildMeshes(
        Vector3 center,
        Vector3 size,
        int studCount,
        bool isRoundDish,
        bool isHopo,
        bool splitStudsToSeparateMesh,
        out Mesh bodyMesh,
        out Mesh separateStudsMesh)
    {
        var bodyVerts = new List<Vector3>();
        var bodyNorms = new List<Vector3>();
        var bodyUvs = new List<Vector2>();
        var bodyTris = new List<int>();

        var studVerts = splitStudsToSeparateMesh ? new List<Vector3>() : bodyVerts;
        var studNorms = splitStudsToSeparateMesh ? new List<Vector3>() : bodyNorms;
        var studUvs = splitStudsToSeparateMesh ? new List<Vector2>() : bodyUvs;
        var studTris = splitStudsToSeparateMesh ? new List<int>() : bodyTris;

        // Sleek, authentic LEGO Rock Band 1x2 plate-brick proportions (matches real LRB gameplay!)
        float scaleX = isHopo && studCount == 2 ? 0.85f : 0.96f;
        float scaleZ = isHopo && studCount == 2 ? 0.84f : 0.92f;
        float bw = size.x * scaleX;
        float bd = size.z * scaleZ;
        float minY = center.y - size.y * 0.5f;
        float bodyH = Mathf.Max(size.y * (isHopo ? 0.56f : 0.68f), 0.048f);
        float studH = Mathf.Max(size.y * (isHopo ? 0.34f : 0.36f), 0.034f);
        float bodyTopY = minY + bodyH;

        if (isRoundDish)
        {
            float dishR = Mathf.Min(bw, bd) * 0.50f;
            AddCylinder(bodyVerts, bodyNorms, bodyUvs, bodyTris, center.x, minY, center.z, dishR, bodyH, 20, dishR * 0.10f);
            float studR = dishR * 0.42f;
            AddCylinder(studVerts, studNorms, studUvs, studTris, center.x, bodyTopY - 0.003f, center.z, studR, studH, 16, studR * 0.14f);
        }
        else
        {
            AddBeveledBox(bodyVerts, bodyNorms, bodyUvs, bodyTris, center.x, minY, center.z, bw, bodyH, bd, Mathf.Min(bw, bd) * 0.065f);

            float studR = studCount == 2
                ? Mathf.Min(bw * 0.192f, bd * 0.32f)
                : Mathf.Min((bw / studCount) * 0.33f, bd * 0.30f);

            for (int i = 0; i < studCount; i++)
            {
                float frac = studCount == 1 ? 0f : ((i + 0.5f) / studCount - 0.5f);
                float sx = center.x + frac * bw * (studCount == 2 ? 0.92f : 0.90f);
                AddCylinder(studVerts, studNorms, studUvs, studTris, sx, bodyTopY - 0.003f, center.z, studR, studH, 16, studR * 0.14f);
            }
        }

        bodyMesh = FinalizeMesh("GSS_LegoBrickMesh", bodyVerts, bodyNorms, bodyUvs, bodyTris);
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

    private static void AddQuad(
        List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
    {
        int i = verts.Count;
        verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
        norms.Add(normal); norms.Add(normal); norms.Add(normal); norms.Add(normal);
        uvs.Add(new Vector2(0, 0)); uvs.Add(new Vector2(0, 1));
        uvs.Add(new Vector2(1, 1)); uvs.Add(new Vector2(1, 0));
        tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
        tris.Add(i); tris.Add(i + 2); tris.Add(i + 3);
    }

    private static void AddBeveledBox(
        List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
        float cx, float minY, float cz, float w, float h, float d, float bevel)
    {
        float bev = Mathf.Min(bevel, h * 0.25f, w * 0.15f, d * 0.15f);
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

        AddQuad(verts, norms, uvs, tris, b0, m0, m1, b1, Vector3.back);
        AddQuad(verts, norms, uvs, tris, b2, m2, m3, b3, Vector3.forward);
        AddQuad(verts, norms, uvs, tris, b3, m3, m0, b0, Vector3.left);
        AddQuad(verts, norms, uvs, tris, b1, m1, m2, b2, Vector3.right);

        AddQuad(verts, norms, uvs, tris, m0, t0, t1, m1, new Vector3(0f, 0.707f, -0.707f));
        AddQuad(verts, norms, uvs, tris, m2, t2, t3, m3, new Vector3(0f, 0.707f, 0.707f));
        AddQuad(verts, norms, uvs, tris, m3, t3, t0, m0, new Vector3(-0.707f, 0.707f, 0f));
        AddQuad(verts, norms, uvs, tris, m1, t1, t2, m2, new Vector3(0.707f, 0.707f, 0f));

        AddQuad(verts, norms, uvs, tris, t0, t3, t2, t1, Vector3.up);
        AddQuad(verts, norms, uvs, tris, b0, b1, b2, b3, Vector3.down);
    }

    private static void AddCylinder(
        List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
        float cx, float minY, float cz, float radius, float height, int segs, float topBevel)
    {
        float bev = Mathf.Min(topBevel, height * 0.28f, radius * 0.25f);
        float rTop = radius - bev;
        float y0 = minY;
        float yMid = minY + height - bev;
        float yTop = minY + height;

        int sideStart = verts.Count;
        for (int i = 0; i <= segs; i++)
        {
            float t = i / (float)segs;
            float ang = t * Mathf.PI * 2f;
            float ca = Mathf.Cos(ang);
            float sa = Mathf.Sin(ang);
            Vector3 n = new(ca, 0f, sa);

            verts.Add(new Vector3(cx + ca * radius, y0, cz + sa * radius));
            norms.Add(n);
            uvs.Add(new Vector2(t, 0f));

            verts.Add(new Vector3(cx + ca * radius, yMid, cz + sa * radius));
            norms.Add(n);
            uvs.Add(new Vector2(t, 0.8f));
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
            float t = i / (float)segs;
            float ang = t * Mathf.PI * 2f;
            float ca = Mathf.Cos(ang);
            float sa = Mathf.Sin(ang);
            Vector3 n = new(ca * 0.707f, 0.707f, sa * 0.707f);

            verts.Add(new Vector3(cx + ca * radius, yMid, cz + sa * radius));
            norms.Add(n);
            uvs.Add(new Vector2(t, 0.8f));

            verts.Add(new Vector3(cx + ca * rTop, yTop, cz + sa * rTop));
            norms.Add(n);
            uvs.Add(new Vector2(t, 1f));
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
        uvs.Add(new Vector2(0.5f, 0.5f));

        for (int i = 0; i <= segs; i++)
        {
            float ang = (i / (float)segs) * Mathf.PI * 2f;
            float ca = Mathf.Cos(ang);
            float sa = Mathf.Sin(ang);
            verts.Add(new Vector3(cx + ca * rTop, yTop, cz + sa * rTop));
            norms.Add(Vector3.up);
            uvs.Add(new Vector2(0.5f + ca * 0.5f, 0.5f + sa * 0.5f));
        }
        for (int i = 0; i < segs; i++)
        {
            tris.Add(centerIdx);
            tris.Add(centerIdx + 1 + i + 1);
            tris.Add(centerIdx + 1 + i);
        }
    }
}
