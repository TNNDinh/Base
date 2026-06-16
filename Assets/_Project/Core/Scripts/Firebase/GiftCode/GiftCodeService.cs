using Cysharp.Threading.Tasks;
using Game.Runtime;
using System;
using System.Collections.Generic;
using UnityEngine;

public static class GiftCodeService
{
    public static AllGiftCode allGiftCodeAvailable = new AllGiftCode();

    private static string DeviceId => SystemInfo.deviceUniqueIdentifier;

    public static async UniTask GetGiftCode()
    {
        // if (FirebaseUtility.IsFirestoreInit())
        // {
        //     allGiftCodeAvailable.giftCodes = new();
        //     var data = await FirebaseUtility.FirestoreGetData<AllGiftCode>(nameof(FirestoreCollectionType.game_config),
        //         "gift_code");
        //     if (data != null)
        //     {
        //         foreach (var item in data.giftCodes)
        //         {
        //             allGiftCodeAvailable.giftCodes.Add(item.Key, item.Value);
        //         }
        //     }
        // }
    }

    public static async UniTask ClaimCode(string code)
    {
        // var giftCode = GetGiftCode(code);
        //
        // if (giftCode == null)
        // {
        //     var content = Localization.Current.Get("setting", "gift_code_wrong");
        //     UILoader.ShowNotification(content);
        //     return;
        // }
        //
        // switch (giftCode.giftCodeType)
        // {
        //     case GiftCodeType.AllUser:
        //         await Claim();
        //         break;
        //
        //     case GiftCodeType.SingleUser:
        //         if (DeviceId.Equals(giftCode.deviceId))
        //         {
        //             await Claim();
        //         }
        //         else
        //         {
        //             var content = Localization.Current.Get("setting", "gift_code_wrong");
        //             UILoader.ShowNotification(content);
        //         }
        //         break;
        //
        //     default:
        //
        //         throw new ArgumentOutOfRangeException();
        // }
        //
        // async UniTask Claim()
        // {
        //     string content = "";
        //     var source = nameof(LocationTracking.GiftCode);
        //     if (DataPlayer.GetModule<PlayerGiftCode>().IsClaimedGiftCode(code))
        //     {
        //         content = Localization.Current.Get("setting", "gift_code_already_use");
        //         UILoader.ShowNotification(content);
        //         return;
        //     }
        //
        //     DataPlayer.GetModule<PlayerGiftCode>().ClaimGiftCode(code);
        //     var cloneReward = ActivePack(giftCode.packs);
        //     foreach (var packGiftCodeData in giftCode.rewards)
        //     {
        //         cloneReward.Add(packGiftCodeData.GetReward());
        //     }
        //     content = Localization.Current.Get("setting", "gift_code_success");
        //     UILoader.ShowNotification(content);
        //     await RewardsService.RecieveManyRewards(cloneReward.ToArray(), PurchaseType.Free, source, code, true);
        // }
    }

    private static List<Resource> ActivePack(List<PackGiftCodeData> packs)
    {
        var rewards = new List<Resource>();
        if (packs.Count <= 0) return rewards;
        foreach (var pack in packs)
        {
            var offerType = (OfferPackGiftCodeType)pack.packType;
            var offer = GiftCodePackFactory.Get(offerType);
            offer.packId = pack.packId;
            rewards.AddRange(offer.ActivePack());
        }
        return rewards;
    }

    public static bool CheckGiftCodeAvailable(string code)
    {
        return allGiftCodeAvailable.giftCodes.ContainsKey(code);
    }

    public static GiftCodeModelData GetGiftCode(string code)
    {
        return allGiftCodeAvailable.giftCodes.GetValueOrDefault(code);
    }

    public static async UniTask AddGiftCode(string text, GiftCodeType giftCodeType, string deviceId, List<Resource> rewards, List<PackGiftCodeData> packs)
    {
        // var data = new GiftCodeModelData();
        // data.code = text;
        // data.giftCodeType = giftCodeType;
        // data.deviceId = deviceId;
        // data.rewards = U.GetRewardGiftCodes(rewards);
        // data.packs = packs;
        // AddNewGiftCode(data.code, data);
    }

    #region GiftCode

    private static void AddNewGiftCode(string name, GiftCodeModelData giftCodeModelData)
    {
        // var allGiftCode = GiftCodeService.allGiftCodeAvailable;
        // allGiftCode.giftCodes.Add(name, giftCodeModelData);
        // FirebaseUtility.FirestoreSetData(nameof(FirestoreCollectionType.game_config), $"gift_code", allGiftCode);
    }

    private static void ClearGiftCode()
    {
        // var allGiftCode = GiftCodeService.allGiftCodeAvailable;
        // allGiftCode.giftCodes.Clear();
        // FirebaseUtility.FirestoreSetData(nameof(FirestoreCollectionType.game_config), $"gift_code", allGiftCode);
    }

    #endregion GiftCode
}