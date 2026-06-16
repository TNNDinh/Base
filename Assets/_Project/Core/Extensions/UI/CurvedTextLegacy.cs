using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(Text))]
public class CurvedTextLegacy : BaseMeshEffect
{
    [Header("Curve (x: 0..1 across text, y: offset)")]
    public AnimationCurve curve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(1, 0));
    public float curveScale = 20f;

    [Header("Advanced")]
    [Range(0f, 1f)] public float baselineAnchor = 0.5f;
    [Tooltip("Rotate each character to follow the curve tangent (like Photoshop Arc)")]
    public bool rotateWithTangent = true;
    [Range(0f, 1f)] public float rotateAmount = 1f;

    const int VERTS_PER_CHAR = 6; // 2 triangles per quad in triangle stream

    RectTransform _rt;

    void OnEnable()
    {
        _rt = GetComponent<RectTransform>();
        graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0) return;

        var verts = new List<UIVertex>();
        vh.GetUIVertexStream(verts);

        // Find global text bounds
        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;
        for (int i = 0; i < verts.Count; i++)
        {
            var v = verts[i].position;
            if (v.x < minX) minX = v.x;
            if (v.x > maxX) maxX = v.x;
            if (v.y < minY) minY = v.y;
            if (v.y > maxY) maxY = v.y;
        }

        float width = Mathf.Max(0.0001f, maxX - minX);
        float anchorY = Mathf.Lerp(minY, maxY, baselineAnchor);

        // Process each character (6 verts per quad)
        int charCount = verts.Count / VERTS_PER_CHAR;
        for (int c = 0; c < charCount; c++)
        {
            int startIdx = c * VERTS_PER_CHAR;

            // Find character center X
            float charMinX = float.MaxValue, charMaxX = float.MinValue;
            float charMinY = float.MaxValue, charMaxY = float.MinValue;
            for (int j = 0; j < VERTS_PER_CHAR; j++)
            {
                var p = verts[startIdx + j].position;
                if (p.x < charMinX) charMinX = p.x;
                if (p.x > charMaxX) charMaxX = p.x;
                if (p.y < charMinY) charMinY = p.y;
                if (p.y > charMaxY) charMaxY = p.y;
            }

            float charCenterX = (charMinX + charMaxX) * 0.5f;
            float charCenterY = (charMinY + charMaxY) * 0.5f;

            // Evaluate curve at character center
            float t = Mathf.Clamp01((charCenterX - minX) / width);
            float yOffset = curve.Evaluate(t) * curveScale;

            // Calculate rotation angle from tangent
            float angle = 0f;
            if (rotateWithTangent)
            {
                float sampleDelta = 0.001f;
                float t0 = Mathf.Clamp01(t - sampleDelta);
                float t1 = Mathf.Clamp01(t + sampleDelta);
                float dy = (curve.Evaluate(t1) - curve.Evaluate(t0)) * curveScale;
                float dx = Mathf.Max(0.0001f, (t1 - t0) * width);
                angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg * rotateAmount;
            }

            float rad = angle * Mathf.Deg2Rad;
            float cosA = Mathf.Cos(rad);
            float sinA = Mathf.Sin(rad);

            // Apply offset + rotation to each vertex of this character
            for (int j = 0; j < VERTS_PER_CHAR; j++)
            {
                var uiV = verts[startIdx + j];
                var p = uiV.position;

                // Translate to character center
                float lx = p.x - charCenterX;
                float ly = p.y - charCenterY;

                // Rotate around character center
                float rx = lx * cosA - ly * sinA;
                float ry = lx * sinA + ly * cosA;

                // Translate back + apply curve offset
                p.x = charCenterX + rx;
                p.y = charCenterY + ry + yOffset;

                uiV.position = p;
                verts[startIdx + j] = uiV;
            }
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(verts);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        curve.postWrapMode = WrapMode.ClampForever;
        curve.preWrapMode = WrapMode.ClampForever;
        if (graphic) graphic.SetVerticesDirty();
    }
#endif
}
