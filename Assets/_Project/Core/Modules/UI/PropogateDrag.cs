using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PropogateDrag : MonoBehaviour, IPointerUpHandler
{
    private UnityEngine.UI.ScrollRect scrollView;

    private bool isScroll;

    // Start is called before the first frame update
    void Start()
    {
        scrollView = transform.GetComponentInParent<UnityEngine.UI.ScrollRect>();
        if (scrollView == null) return;
        EventTrigger trigger = GetComponentInChildren<EventTrigger>();

        if (trigger == null) return;
        EventTrigger.Entry entryBegin = new EventTrigger.Entry(),
            entryDrag = new EventTrigger.Entry(),
            entryEnd = new EventTrigger.Entry(),
            entrypotential = new EventTrigger.Entry(),
            entryScroll = new EventTrigger.Entry();

        entryBegin.eventID = EventTriggerType.BeginDrag;
        entryBegin.callback.AddListener((data) =>
        {
            scrollView.OnBeginDrag((PointerEventData)data);
            isScroll = true;
        });
        trigger.triggers.Add(entryBegin);

        entryDrag.eventID = EventTriggerType.Drag;
        entryDrag.callback.AddListener((data) => { scrollView.OnDrag((PointerEventData)data); });
        trigger.triggers.Add(entryDrag);

        entryEnd.eventID = EventTriggerType.EndDrag;
        entryEnd.callback.AddListener((data) => { scrollView.OnEndDrag((PointerEventData)data); });
        trigger.triggers.Add(entryEnd);

        entrypotential.eventID = EventTriggerType.InitializePotentialDrag;
        entrypotential.callback.AddListener((data) =>
        {
            scrollView.OnInitializePotentialDrag((PointerEventData)data);
        });
        trigger.triggers.Add(entrypotential);

        entryScroll.eventID = EventTriggerType.Scroll;
        entryScroll.callback.AddListener((data) =>
        {
            scrollView.OnScroll((PointerEventData)data);
            isScroll = true;
        });
        trigger.triggers.Add(entryScroll);
    }

    public async void OnPointerUp(PointerEventData eventData)
    {
        if (!isScroll)
        {
            return;
        }

        if (eventData.pointerPress.TryGetComponent<Button>(out var button))
        {
            button.interactable = false;
            await UniTask.DelayFrame(5);
            button.interactable = true;
        }

        isScroll = false;
    }
}