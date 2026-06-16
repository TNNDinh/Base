using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class CanvasLayerAdjuster : MonoBehaviour
{
    private Canvas canvas;

    [SerializeField]
    private string sortingLayerName; // Exposed in Inspector

    public string SortingLayerName // Public getter for the editor script
    {
        get => sortingLayerName;
        set => sortingLayerName = value;
    }

    void Start()
    {
        canvas = GetComponent<Canvas>();
        canvas.sortingLayerName = sortingLayerName;
    }
}
