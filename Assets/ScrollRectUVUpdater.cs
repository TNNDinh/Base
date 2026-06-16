using UnityEngine;
using UnityEngine.UI;

public class ScrollRectUVUpdater : MonoBehaviour
{
    public ScrollRect scrollRect;
    public RawImage rawImage;
    public float uvOffsetMultiplier = 1.0f; // Adjust this value to control UV Rect movement speed

    private void Start()
    {
        if (scrollRect == null || rawImage == null)
        {
            Debug.LogError("Please assign both Scroll Rect and RawImage components in the inspector!");
            return;
        }

        // Add listener to the Scroll Rect's onValueChanged event
        scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
    }

    private void OnScrollRectValueChanged(Vector2 normalizedPosition)
    {
        // Access the desired UV components from the Rect
        Vector2 newUVRect = new Vector2(rawImage.uvRect.x, rawImage.uvRect.y);

        // Apply the offset with wrapping logic
        newUVRect.y += normalizedPosition.y * uvOffsetMultiplier;
        newUVRect.y = Mathf.Repeat(newUVRect.y, 1.0f); // Wrap y value between 0 and 1

        // Clamp x component (optional)
        newUVRect.x = Mathf.Clamp01(newUVRect.x);

        // Update the RawImage's uvRect with the modified Vector2
        rawImage.uvRect = new Rect(newUVRect.x, newUVRect.y, rawImage.uvRect.width, rawImage.uvRect.height);
    }
}
