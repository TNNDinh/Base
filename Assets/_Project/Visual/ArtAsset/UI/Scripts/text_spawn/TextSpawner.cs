using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class TextSpawner : MonoBehaviour
{
    public enum Alignment { Left, Center, Right }

    [SerializeField] private string text = "Well Done";
    [SerializeField] private float spacing = 0f;
    [SerializeField] private float deltaTime = 0.05f;
    [SerializeField] private GameObject template;
    [SerializeField] private Alignment alignment = Alignment.Left;

    [Header("Warp Settings")]
    [SerializeField] private AnimationCurve curveY = AnimationCurve.Linear(0, 0, 1, 0);
    [SerializeField] private float curveScale = 100f;
    [SerializeField] private bool rotateAlongCurve = true;
    [SerializeField] private float rotationScale = 0.2f;

    [Header("Color Settings")]
    [SerializeField] private Gradient gradient;

#if UNITY_EDITOR
    [Header("Editor Preview")]
    [SerializeField] private bool autoPreview = false; // Automatically preview when values change
#endif

    private List<float> charWidths = new List<float>();

#if UNITY_EDITOR
    /// <summary>
    /// Generate preview immediately in Edit Mode
    /// </summary>
    public void PreviewInEditor()
    {
        if (PrefabUtility.IsPartOfPrefabAsset(this)) return;

        // Remove old children
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        if (template == null) return;

        PrecalculateCharWidths();
        GenerateInstantPreview();
    }

    /// <summary>
    /// Internal preview generation (no coroutine)
    /// </summary>
    private void GenerateInstantPreview()
    {
        float totalWidth = CalculateTotalWidth();
        float startOffset = 0f;
        if (alignment == Alignment.Center)
            startOffset = -totalWidth / 2f;
        else if (alignment == Alignment.Right)
            startOffset = -totalWidth;

        float offsetX = startOffset;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            GameObject obj = PrefabUtility.InstantiatePrefab(template, transform) as GameObject;
            if (obj == null) continue;

            Text uiText = obj.GetComponentInChildren<Text>();
            if (uiText != null)
            {
                uiText.text = c.ToString();
                float colorT = (text.Length > 1) ? (float)i / (text.Length - 1) : 0f;
                uiText.color = gradient.Evaluate(colorT);
            }

            RectTransform rect = obj.GetComponent<RectTransform>();

            float tNorm = (offsetX - startOffset) / totalWidth;
            float yOffset = curveY.Evaluate(Mathf.Clamp01(tNorm)) * curveScale;
            Vector2 pos = new Vector2(offsetX, yOffset);

            if (rect != null)
                rect.anchoredPosition = pos;
            else
                obj.transform.localPosition = new Vector3(pos.x, pos.y, 0f);

            if (rotateAlongCurve)
            {
                float delta = 0.001f;
                float y1 = curveY.Evaluate(Mathf.Clamp01(tNorm - delta));
                float y2 = curveY.Evaluate(Mathf.Clamp01(tNorm + delta));
                float slope = (y2 - y1) / (2f * delta);

                float angle = Mathf.Atan(slope) * Mathf.Rad2Deg * rotationScale;

                if (rect != null)
                    rect.localRotation = Quaternion.Euler(0f, 0f, angle);
                else
                    obj.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            if (i < text.Length - 1)
            {
                float avgWidth = (charWidths[i] + charWidths[i + 1]) / 2f;
                offsetX += avgWidth + spacing;
            }
        }
    }

    /// <summary>
    /// Automatically refresh when inspector values change (Edit Mode only)
    /// </summary>
    private void OnValidate()
    {
        if (!autoPreview || !Application.isEditor || Application.isPlaying)
            return;

        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            PreviewInEditor();
        };
    }
#endif

    /// <summary>
    /// Runtime entry point
    /// </summary>
    private void Start()
    {
        if (Application.isPlaying && template != null)
        {
            PrecalculateCharWidths();
            StartCoroutine(SpawnText());
        }
    }

    private IEnumerator SpawnText()
    {
        float totalWidth = CalculateTotalWidth();
        float startOffset = 0f;
        if (alignment == Alignment.Center)
            startOffset = -totalWidth / 2f;
        else if (alignment == Alignment.Right)
            startOffset = -totalWidth;

        float offsetX = startOffset;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            GameObject obj = Instantiate(template, transform);

            Text uiText = obj.GetComponentInChildren<Text>();
            if (uiText != null)
            {
                uiText.text = c.ToString();
                float colorT = (text.Length > 1) ? (float)i / (text.Length - 1) : 0f;
                uiText.color = gradient.Evaluate(colorT);
            }

            RectTransform rect = obj.GetComponent<RectTransform>();
            float tNorm = (offsetX - startOffset) / totalWidth;
            float yOffset = curveY.Evaluate(Mathf.Clamp01(tNorm)) * curveScale;
            Vector2 pos = new Vector2(offsetX, yOffset);

            if (rect != null)
                rect.anchoredPosition = pos;
            else
                obj.transform.localPosition = new Vector3(pos.x, pos.y, 0f);

            if (rotateAlongCurve)
            {
                float delta = 0.001f;
                float y1 = curveY.Evaluate(Mathf.Clamp01(tNorm - delta));
                float y2 = curveY.Evaluate(Mathf.Clamp01(tNorm + delta));
                float slope = (y2 - y1) / (2f * delta);
                float angle = Mathf.Atan(slope) * Mathf.Rad2Deg * rotationScale;

                if (rect != null)
                    rect.localRotation = Quaternion.Euler(0f, 0f, angle);
                else
                    obj.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            if (i < text.Length - 1)
            {
                float avgWidth = (charWidths[i] + charWidths[i + 1]) / 2f;
                offsetX += avgWidth + spacing;
            }

            if (c != ' ')
                yield return new WaitForSeconds(deltaTime);
        }
    }

    private void PrecalculateCharWidths()
    {
        charWidths.Clear();
        foreach (char c in text)
        {
            Text uiText = template.GetComponentInChildren<Text>();
            float charWidth = 0f;
            if (uiText != null)
            {
                TextGenerationSettings settings = uiText.GetGenerationSettings(uiText.rectTransform.rect.size);
                charWidth = uiText.cachedTextGenerator.GetPreferredWidth(c.ToString(), settings) / uiText.pixelsPerUnit;
            }
            charWidths.Add(charWidth);
        }
    }

    private float CalculateTotalWidth()
    {
        float total = 0f;
        for (int i = 0; i < text.Length; i++)
        {
            if (i < text.Length - 1)
            {
                float avgWidth = (charWidths[i] + charWidths[i + 1]) / 2f;
                total += avgWidth + spacing;
            }
        }
        return total;
    }
}
