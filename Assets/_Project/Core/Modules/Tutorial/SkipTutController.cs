using UnityEngine;

public class SkipTutController : MonoBehaviour
{
    public bool skipTut;

    private void OnEnable()
    {
        TutorialService.IsSkipTut = skipTut;
    }
}