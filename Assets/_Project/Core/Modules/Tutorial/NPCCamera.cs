using TigerForge;
using UnityEngine;

public class NPCCamera : MonoBehaviour
{
    public Animator animator;
    public RuntimeAnimatorController defaultAnim;
    public RuntimeAnimatorController welcomeAnim;

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        EventManager.StartListening(nameof(EventName.ShowTutorial), CheckAnim);
    }

    private void CheckAnim()
    {
        var step = EventManager.GetData(nameof(EventName.ShowTutorial));
        if (!(step is TutorialStep tutorialStep)) return;
        if (tutorialStep == TutorialStep.GamePlay)
        {
            animator.runtimeAnimatorController = welcomeAnim;
            animator.Rebind();
        }
        else
        {
            animator.runtimeAnimatorController = defaultAnim;
            animator.Rebind();
        }
    }
}