using Assets.Scripts._4.CORE.GameSystems;
using TigerForge;
using UnityEngine;

public class ItemActiveUnlockFeature : MonoBehaviour
{
    public EnumBase.Features feature;

    protected virtual void Awake()
    {
        EventManager.StartListening(EventName.UnlockFeature, Show);
    }

    private void OnEnable()
    {
        Show();
    }

    private void Show()
    {
        gameObject.SetActive(UnlockFeatureService.IsUnlockFeature(feature) && CustomCondition());
    }

    protected virtual bool CustomCondition() => true;
}