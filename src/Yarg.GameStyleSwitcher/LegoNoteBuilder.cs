using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using YARG.Gameplay.Visuals;
using YARG.Themes;

namespace Yarg.GameStyleSwitcher;

/// <summary>
/// Transforms YARG's rectangular notes into authentic procedural 3D LEGO bricks
/// (glossy 1x2 brick with 2 raised cylindrical studs, 1x6 studded Open bar,
/// and round 2x2 studded Cymbal dish) whenever playing LEGO Rock Band!
/// Shares the note's live NoteGroup material so colors, Overdrive glow, and
/// highway fade work natively with zero extra shaders.
/// </summary>
internal static class LegoNoteBuilder
{
    private static readonly FieldInfo ThemeNoteField = AccessTools.Field(typeof(NoteGroup), "_themeNote");
    private static readonly FieldInfo ColoredCacheField = AccessTools.Field(typeof(NoteGroup), "_coloredMaterialCache");
    private static readonly FieldInfo AllColoredCacheField = AccessTools.Field(typeof(NoteGroup), "_allColoredCache");
    private static readonly FieldInfo MetalCacheField = AccessTools.Field(typeof(NoteGroup), "_coloredMetalMaterialCache");

    private static FieldInfo _matCacheField;
    private static readonly Dictionary<string, Mesh> BodyMeshCache = new();
    private static readonly Dictionary<string, Mesh> StudsMeshCache = new();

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
            // Skip kick bar (full-lane kick looks best crisp as-is) and 6-fret/keys specialty notes
            if (noteType == ThemeNoteType.Kick
                || noteType == ThemeNoteType.DedicatedLaneKick
                || noteType == ThemeNoteType.White
                || noteType == ThemeNoteType.Black
                || noteType == ThemeNoteType.Glissando
                || noteType == ThemeNoteType.BlackGlissando)
            {
                return;
            }

            // Don't double-build on pooled notes
            if (themeNote.transform.Find("GSS_LegoBrick") != null)
                return;

            var renderers = themeNote.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers == null || renderers.Length == 0)
                return;

            // Compute exact upright note bounds in themeNote's local space (+X width, +Y up, +Z forward)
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

            // Grab the live colored material managed by NoteGroup.SetColorWithEmission
            Material bodyMat = ExtractFirstMaterial(ColoredCacheField?.GetValue(noteGroup))
                ?? ExtractFirstMaterial(AllColoredCacheField?.GetValue(noteGroup))
                ?? renderers[0].sharedMaterial;
            if (bodyMat == null)
                return;

            Material metalMat = ExtractFirstMaterial(MetalCacheField?.GetValue(noteGroup));

            bool isHopo = noteType == ThemeNoteType.HOPO || noteType == ThemeNoteType.OpenHOPO;
            bool isOpen = noteType == ThemeNoteType.Open || noteType == ThemeNoteType.OpenHOPO;
            bool isCymbal = noteType == ThemeNoteType.Cymbal
                || noteType == ThemeNoteType.CymbalAccent
                || noteType == ThemeNoteType.CymbalGhost;

            int studCount = isOpen ? 6 : (isCymbal ? 1 : 2);
            bool splitHopoStuds = isHopo && !isCymbal && metalMat != null;

            string key = $"{noteType}_{Mathf.RoundToInt(boundsSize.x * 100)}_{Mathf.RoundToInt(boundsSize.y * 100)}_{Mathf.RoundToInt(boundsSize.z * 100)}_{splitHopoStuds}";
            if (!BodyMeshCache.TryGetValue(key, out var bodyMesh) || bodyMesh == null)
            {
                BuildMeshes(boundsCenter, boundsSize, studCount, isCymbal, isHopo, splitHopoStuds, out bodyMesh, out var studsMesh);
                BodyMeshCache[key] = bodyMesh;
                if (studsMesh != null)
                    StudsMeshCache[key] = studsMesh;
            }

            // Hide original rounded-cap gem renderers so ONLY the crisp 3D LEGO brick shows
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].enabled = false;
            }

            // Create 3D LEGO Brick body (+ studs if not split)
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

            // Optional crisp white/silver LEGO studs on HOPO bricks for unmistakable readability!
            if (splitHopoStuds && StudsMeshCache.TryGetValue(key, out var hopoStudMesh) && hopoStudMesh != null)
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
                studMr.sharedMaterial = metalMat;
                studMr.shadowCastingMode = renderers[0].shadowCastingMode;
                studMr.receiveShadows = renderers[0].receiveShadows;
            }
        }
        catch (Exception ex)
        {
            Plugin.Log?.LogWarning($"LegoNoteBuilder error: {ex.Message}");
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

        float scaleX = isHopo && studCount == 2 ? 0.86f : 0.98f;
        float scaleZ = isHopo && studCount == 2 ? 0.88f : 0.96f;
        float bw = size.x * scaleX;
        float bd = size.z * scaleZ;
        float minY = center.y - size.y * 0.5f;
        float bodyH = Mathf.Max(size.y * (isHopo ? 0.66f : 0.78f), 0.055f);
        float studH = Mathf.Max(size.y * (isHopo ? 0.44f : 0.46f), 0.042f);
        float bodyTopY = minY + bodyH;

        if (isRoundDish)
        {
            // Round LEGO 2x2 dish for Pro Drum cymbals
            float dishR = Mathf.Min(bw, bd) * 0.50f;
            AddCylinder(bodyVerts, bodyNorms, bodyUvs, bodyTris, center.x, minY, center.z, dishR, bodyH, 20, dishR * 0.10f);
            float studR = dishR * 0.42f;
            AddCylinder(studVerts, studNorms, studUvs, studTris, center.x, bodyTopY - 0.004f, center.z, studR, studH, 16, studR * 0.14f);
        }
        else
        {
            // Crisp beveled rectangular LEGO brick body (glossy ABS plastic silhouette!)
            AddBeveledBox(bodyVerts, bodyNorms, bodyUvs, bodyTris, center.x, minY, center.z, bw, bodyH, bd, Mathf.Min(bw, bd) * 0.06f);

            // Prominent raised cylindrical LEGO studs on top!
            float studR = studCount == 2
                ? Mathf.Min(bw * 0.175f, bd * 0.31f)
                : Mathf.Min((bw / studCount) * 0.33f, bd * 0.30f);

            for (int i = 0; i < studCount; i++)
            {
                float frac = studCount == 1 ? 0f : ((i + 0.5f) / studCount - 0.5f);
                float sx = center.x + frac * bw * (studCount == 2 ? 0.94f : 0.92f);
                AddCylinder(studVerts, studNorms, studUvs, studTris, sx, bodyTopY - 0.004f, center.z, studR, studH, 16, studR * 0.14f);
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

        // Bottom ring corners
        Vector3 b0 = new(cx - hx, y0, cz - hz);
        Vector3 b1 = new(cx + hx, y0, cz - hz);
        Vector3 b2 = new(cx + hx, y0, cz + hz);
        Vector3 b3 = new(cx - hx, y0, cz + hz);

        // Upper-side ring corners
        Vector3 m0 = new(cx - hx, yMid, cz - hz);
        Vector3 m1 = new(cx + hx, yMid, cz - hz);
        Vector3 m2 = new(cx + hx, yMid, cz + hz);
        Vector3 m3 = new(cx - hx, yMid, cz + hz);

        // Beveled top inset corners
        Vector3 t0 = new(cx - ihx, yTop, cz - ihz);
        Vector3 t1 = new(cx + ihx, yTop, cz - ihz);
        Vector3 t2 = new(cx + ihx, yTop, cz + ihz);
        Vector3 t3 = new(cx - ihx, yTop, cz + ihz);

        // 4 crisp vertical brick walls
        AddQuad(verts, norms, uvs, tris, b0, m0, m1, b1, Vector3.back);    // Front (-Z facing player!)
        AddQuad(verts, norms, uvs, tris, b2, m2, m3, b3, Vector3.forward); // Back (+Z)
        AddQuad(verts, norms, uvs, tris, b3, m3, m0, b0, Vector3.left);    // Left (-X)
        AddQuad(verts, norms, uvs, tris, b1, m1, m2, b2, Vector3.right);   // Right (+X)

        // 4 angled top bevel chamfers (catch bright glossy plastic highlights!)
        AddQuad(verts, norms, uvs, tris, m0, t0, t1, m1, new Vector3(0f, 0.707f, -0.707f));
        AddQuad(verts, norms, uvs, tris, m2, t2, t3, m3, new Vector3(0f, 0.707f, 0.707f));
        AddQuad(verts, norms, uvs, tris, m3, t3, t0, m0, new Vector3(-0.707f, 0.707f, 0f));
        AddQuad(verts, norms, uvs, tris, m1, t1, t2, m2, new Vector3(0.707f, 0.707f, 0f));

        // Flat glossy brick top
        AddQuad(verts, norms, uvs, tris, t0, t3, t2, t1, Vector3.up);
        // Bottom cap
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

        // Smooth cylindrical side wall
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

        // Crisp 45-degree specular rim bevel around top of LEGO stud!
        int bevStart = verts.Count;
        for (int i = 0; i <= segs; i++)
        {
            float t = i / (float)segs;
            float ang = t * Mathf.PI * 2f;
            float ca = Mathf.Cos(ang);
            float sa = Mathf.Sin(ang);
            Vector3 n = new Vector3(ca * 0.707f, 0.707f, sa * 0.707f);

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

        // Flat glossy circular stud top cap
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
            // Counter-clockwise viewed from +Y -> facing +Y up!
            tris.Add(centerIdx);
            tris.Add(centerIdx + 1 + i + 1);
            tris.Add(centerIdx + 1 + i);
        }
    }
}
