using Cysharp.Threading.Tasks;
using Game.Runtime;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GiftCodeAdder : MonoBehaviour
{
    // [TabGroup("reward")] public Button addReward;
    // [TabGroup("reward")] public Button clearReward;
    // [TabGroup("reward")] public Button removeReward;
    // [TabGroup("pack")] public Button addPack;
    // [TabGroup("pack")] public Button clearPack;
    // [TabGroup("reward")] public InputField resTypeText;
    // [TabGroup("reward")] public InputField resIdText;
    // [TabGroup("reward")] public InputField resNumberText;
    // [TabGroup("reward")] public InputField resRarityText;
    // [TabGroup("pack")] public InputField packTypeText;
    // [TabGroup("pack")] public InputField packIdText;
    // [TabGroup("pack")] public Text allPackText;
    // [TabGroup("pack")] public ContentSizeFitter allPackTextContentSizeFilter;
    //
    // [TabGroup("reward")] public RewardsView rewardsView;
    //
    // [TabGroup("reward")] public Text helper;
    // [TabGroup("reward")] public ContentSizeFitter rewardHelperTextContentSizeFilter;
    // [TabGroup("gift_code")] public InputField codeIdText;
    // [TabGroup("gift_code")] public InputField giftCodeTypeText;
    // [TabGroup("gift_code")] public InputField deviceIdText;
    // [TabGroup("gift_code")] public Button addGiftCode;
    //
    // private List<Reward> rewards;
    // private List<PackGiftCodeData> packs;
    //
    // private async void Awake()
    // {
    //     await TrackingService.InitFirebase();
    //     FirestoreManager.Instance.Init();
    //     await GiftCodeService.GetGiftCode();
    //     rewards = new List<Reward>();
    //     packs = new();
    //     addReward.onClick.AddListener(OnAddReward);
    //     removeReward.onClick.AddListener(OnRemoveReward);
    //     clearReward.onClick.AddListener(ClearReward);
    //     addPack.onClick.AddListener(OnAddPack);
    //     clearPack.onClick.AddListener(ClearPack);
    //     addGiftCode.onClick.AddListener(OnAddGiftCode);
    //     resTypeText.onValueChanged.AddListener(OnTypeChange);
    //     packTypeText.onValueChanged.AddListener(OnTypeChangePack);
    // }
    //
    // private async void OnEnable()
    // {
    //     //#if !UNITY_EDITOR
    //     //    gameObject.SetActive(CheatService.currentDeviceType == DeviceType.Admin);
    //     //        await UniTaskService.DelayFrame(1);
    //     //          gameObject.SetActive(CheatService.currentDeviceType == DeviceType.Admin);
    //     //#endif
    // }
    //
    // private async void OnTypeChange(string arg0)
    // {
    //     var type = (EnumBase.ResourceType)GetIntFromInputField(resTypeText);
    //     var content = "";
    //
    //     switch (type)
    //     {
    //         case EnumBase.ResourceType.MoneyType:
    //             for (int i = 0; i < EnumService.moneyTypeList.Length; i++)
    //             {
    //                 var moneyType = EnumService.moneyTypeList[i];
    //                 content += $"{moneyType} = {(int)moneyType}\n";
    //             }
    //             break;
    //
    //         case EnumBase.ResourceType.Item:
    //             for (int i = 0; i < EnumService.weaponTypes.Length; i++)
    //             {
    //                 var weaponType = EnumService.weaponTypes[i];
    //                 content += $"{weaponType} = {(int)weaponType}\n";
    //             }
    //             break;
    //
    //         case EnumBase.ResourceType.Card:
    //             break;
    //
    //         case EnumBase.ResourceType.Relic:
    //             break;
    //     }
    //     helper.text = content;
    //     rewardHelperTextContentSizeFilter.enabled = false;
    //     await UniTask.DelayFrame(1);
    //     rewardHelperTextContentSizeFilter.enabled = true;
    // }
    //
    // private async void OnTypeChangePack(string arg0)
    // {
    //     var type = (OfferPackGiftCodeType)GetIntFromInputField(resTypeText);
    //     var content = "";
    //
    //     for (int i = 0; i < EnumService.OfferPackGiftCodeTypes.Length; i++)
    //     {
    //         var moneyType = EnumService.OfferPackGiftCodeTypes[i];
    //         content += $"{moneyType} = {(int)moneyType}\n";
    //     }
    //     helper.text = content;
    //     rewardHelperTextContentSizeFilter.enabled = false;
    //     await UniTask.DelayFrame(1);
    //     rewardHelperTextContentSizeFilter.enabled = true;
    // }
    //
    // private void OnRemoveReward()
    // {
    //     var type = GetIntFromInputField(resTypeText);
    //     var id = GetIntFromInputField(resIdText);
    //     if (type != GameConstant.NULL_NUMBER && id != GameConstant.NULL_NUMBER)
    //     {
    //         try
    //         {
    //             var reward = rewards.Find(x => x.resType == type && x.resId == id);
    //             rewards.Remove(reward);
    //             rewardsView.InitOrUpdateView(rewards.ToArray());
    //         }
    //         catch
    //         {
    //             ShowNotification("something_wrong");
    //         }
    //     }
    //     else
    //     {
    //         ShowNotification("wrong_input");
    //     }
    // }
    //
    // private void ClearReward()
    // {
    //     rewards.Clear();
    //     rewardsView.InitOrUpdateView(rewards.ToArray());
    // }
    //
    // private void OnAddReward()
    // {
    //     var type = GetIntFromInputField(resTypeText);
    //     var id = GetIntFromInputField(resIdText);
    //     var number = GetIntFromInputField(resNumberText);
    //     var rarity = GetIntFromInputField(resRarityText);
    //     // var level = GetIntFromInputField(resLevelText);
    //     if (type != GameConstant.NULL_NUMBER
    //         && id != GameConstant.NULL_NUMBER
    //         && number != GameConstant.NULL_NUMBER
    //         // && level != GameConstant.NULL_NUMBER
    //         )
    //     {
    //         try
    //         {
    //             if (rarity == GameConstant.NULL_NUMBER)
    //             {
    //                 rarity = 0;
    //             }
    //             var reward = new Reward()
    //             {
    //                 resId = id,
    //                 // resLevel = 0,
    //                 resNumber = number,
    //                 resRarity = rarity,
    //                 resType = type,
    //             };
    //             rewards.Add(reward);
    //         }
    //         catch
    //         {
    //             ShowNotification("something_wrong");
    //         }
    //         rewards = RewardsService.FixDuplicateRewardsListMail(rewards);
    //         rewardsView.InitOrUpdateView(rewards.ToArray());
    //     }
    //     else
    //     {
    //         ShowNotification("wrong_input");
    //     }
    // }
    //
    // public void OnAddPack()
    // {
    //     var packType = GetIntFromInputField(packTypeText);
    //     var id = GetIntFromInputField(packIdText);
    //     if (packType != GameConstant.NULL_NUMBER
    //       && id != GameConstant.NULL_NUMBER)
    //     {
    //         var index = packs.FindIndex(x => x.packId == id && x.packType == packType);
    //         if (index == -1)
    //         {
    //             var data = new PackGiftCodeData()
    //             {
    //                 packType = packType,
    //                 packId = id,
    //             };
    //             packs.Add(data);
    //             UpdatePackText();
    //         }
    //     }
    //     else
    //     {
    //         ShowNotification("wrong_input");
    //     }
    // }
    //
    // public void ClearPack()
    // {
    //     packs.Clear();
    //     UpdatePackText();
    // }
    //
    // private async void UpdatePackText()
    // {
    //     var content = "";
    //     foreach (var item in packs)
    //     {
    //         content += $"{((OfferPackGiftCodeType)item.packType)}-{item.packId} \n";
    //     }
    //     allPackText.text = content;
    //     allPackTextContentSizeFilter.enabled = false;
    //     await UniTask.DelayFrame(1);
    //     allPackTextContentSizeFilter.enabled = true;
    // }
    //
    // private async void OnAddGiftCode()
    // {
    //     if (!TimeManager.Instance.checkGmt0)
    //     {
    //         ShowNotification("internet_require");
    //         return;
    //     }
    //     var codeType = GetIntFromInputField(giftCodeTypeText);
    //     if (codeType != GameConstant.NULL_NUMBER)
    //     {
    //         await GiftCodeService.AddGiftCode(codeIdText.text, (GiftCodeType)codeType, deviceIdText.text, rewards, packs);
    //     }
    //     else
    //     {
    //         ShowNotification("wrong_input");
    //     }
    // }
    //
    // private int GetIntFromInputField(InputField inputField)
    // {
    //     if (int.TryParse(inputField.text, out var result))
    //     {
    //         return result;
    //     }
    //     return GameConstant.NULL_NUMBER;
    // }
    //
    // public void ShowNotification(string localizeNotifi)
    // {
    //     U.ShowNotification(localizeNotifi, transform);
    // }
}