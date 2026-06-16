using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Extensions
{
    public class UI_ButtonIconExtensions : MonoBehaviour
    {
        public Image Icon;
        public Text Text;
        private Button _thisButton;
        public RebuildUILayoutHelper RebuildLayout;

        private void Awake()
        {
            _thisButton = GetComponent<Button>();
        }

        public void InitData(string text)
        {
            Text.text = text;
            Text.color = Color.white;
            Icon.gameObject.SetActive(false);
            _thisButton.interactable = true;
        }

        //public void InitData(EnumBase.MoneyTypes moneyType, long moneyValue, bool isValid = false)
        //{
        //    if (moneyType is EnumBase.MoneyTypes.None or EnumBase.MoneyTypes.Cash)
        //    {
        //        Icon.gameObject.SetActive(false);
        //    }
        //    else
        //    {
        //        Icon.sprite = GameSystems.Instance.GetImageByMoneyType(moneyType);
        //        Icon.gameObject.SetActive(true);
        //    }

        //    Text.text = moneyValue.MoneyConvert();
        //    if (isValid)
        //        Text.text.SetColor(MoneyManager.ValidMoney(moneyType, moneyValue) ? Color.white : Color.red);
        //}

        //public void InitData(EnumBase.MoneyTypes moneyType, string moneyValue)
        //{
        //    if (moneyType is EnumBase.MoneyTypes.None or EnumBase.MoneyTypes.Cash)
        //    {
        //        Icon.gameObject.SetActive(false);
        //    }
        //    else
        //    {
        //        Icon.sprite = GameSystems.Instance.GetImageByMoneyType(moneyType);
        //        Icon.gameObject.SetActive(true);
        //    }

        //    Text.text = moneyValue;
        //}

        //public void InitData(EnumBase.ItemTypes itemType, int itemId, long quantity, bool isShowCurrentQuantity = false)
        //{
        //    Icon.sprite = GameSystems.Instance.GetImageIconItem(itemType, itemId);
        //    Icon.gameObject.SetActive(true);

        //    if (isShowCurrentQuantity)
        //    {
        //        Text.text = InventoryManager.GetItemQuantity(itemId) + "/" + quantity.MoneyConvert();
        //    }
        //    else
        //    {
        //        Text.text = quantity.MoneyConvert();
        //    }
        //}
    }
}
