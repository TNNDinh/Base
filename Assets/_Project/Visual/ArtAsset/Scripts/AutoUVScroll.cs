using UnityEngine;
using System.Collections;

public class UVAutoScroll : MonoBehaviour
{
    public int materialIndex = 0;
    public Vector2 fromOffset = Vector2.zero;
    public Vector2 toOffset = Vector2.one;
    public float scrollDuration = 1f;
    public bool loop = false;

    private Material targetMat;
    private Coroutine scrollRoutine;

    void Start()
    {
        if (TryGetComponent<Renderer>(out Renderer renderer))
        {
            if (materialIndex >= 0 && materialIndex < renderer.materials.Length)
            {
                targetMat = renderer.materials[materialIndex]; // Get specific material instance
                StartScroll();
            }
            else
            {
                Debug.LogWarning("Invalid material index.");
            }
        }
    }

    public void StopScroll()
    {
        if (scrollRoutine != null)
        {
            StopCoroutine(scrollRoutine);
            scrollRoutine = null;
        }
    }

    public void StartScroll()
    {
        StopScroll();
        scrollRoutine = StartCoroutine(ScrollUV());
    }

    IEnumerator ScrollUV()
    {
        do
        {
            float elapsedTime = 0f;
            while (elapsedTime < scrollDuration)
            {
                float t = elapsedTime / scrollDuration;
                targetMat.mainTextureOffset = Vector2.Lerp(fromOffset, toOffset, t);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            targetMat.mainTextureOffset = toOffset;
        } while (loop);
    }
}
