using MergeTwo._Project.Core.Localize.Localization;
using TigerForge;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class ThaiChecker : MonoBehaviour
{
    private Font normalFont;
    private Font thaiFont;
    private Text _textComponent;

    private void Awake()
    {
        if (_textComponent == null)
        {
            _textComponent = transform.GetComponent<Text>();
        }
        thaiFont = ResLoader.Load<Font>("NotoSans/NotoSans_Thai");
        normalFont = ResLoader.Load<Font>("PoetsenOne-Regular");
        EventManager.StartListening(EventName.SettingLanguageChanged, OnEnable);
    }

    private void OnEnable()
    {
        var isThai = Localization.Current.localCultureInfo.Name == "th";
        _textComponent.font = isThai ? thaiFont : normalFont;
        // if (isThai)
        // {
        //     _textComponent.font = thaiFont;
        // }
    }
}