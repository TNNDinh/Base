using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Extensions
{
    internal class UI_ToggleExtensions : MonoBehaviour
    {
        [SerializeField]
        [TabGroup("Cấu hình")]
        private Toggle _toggleButton;

        [SerializeField]
        [TabGroup("Cấu hình")]
        private GameObject _onObject;

        [SerializeField]
        [TabGroup("Cấu hình")]
        private GameObject _offObject;

        private void Awake()
        {
            _toggleButton.onValueChanged.AddListener(OnChange);
            OnChange(_toggleButton.isOn);
        }

        private void OnChange(bool isOn)
        {
            _onObject.SetActive(isOn);
            _offObject.SetActive(!isOn);
        }
    }
}