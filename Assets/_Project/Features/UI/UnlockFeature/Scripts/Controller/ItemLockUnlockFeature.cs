using Assets.Scripts._2.BUS.Systems;
using Assets.Scripts._4.CORE.GameSystems;
using TigerForge;
using UnityEngine;
using UnityEngine.UI;

public class ItemLockUnlockFeature : MonoBehaviour
{
    [SerializeField] private EnumBase.Features feature;

    [SerializeField] private Button buttonClick;
    [SerializeField] private GameObject panelLock;
    [SerializeField] private GameObject originalButton;

    private void Awake()
    {
        EventManager.StartListening(nameof(EventName.UnlockFeature), Show);
    }

    private void Start()
    {
        buttonClick.onClick.AddListener(Toast);
    }

    private void OnEnable()
    {
        Show();
    }

    private void Show()
    {
        panelLock.SetActive(!UnlockFeatureService.IsUnlockFeature(feature));
        if (originalButton)
            originalButton?.SetActive(!panelLock.activeSelf);
    }

    private void Toast()
    {
        var message = string.Format(GameSystems.Localize("require_reach_stage"),
            UnlockFeatureService.GetUnlockValue(feature));
        GameSystems.ShowSimpleMessage(message);
    }
}