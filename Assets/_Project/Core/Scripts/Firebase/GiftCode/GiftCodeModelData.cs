using Firebase.Firestore;
using System;
using System.Collections.Generic;

public enum GiftCodeType
{
    AllUser,
    SingleUser
}

[FirestoreData]
public class AllGiftCode
{
    [FirestoreProperty]
    public Dictionary<string, GiftCodeModelData> giftCodes { get; set; }
}

[FirestoreData]
[Serializable]
public class GiftCodeModelData
{
    [FirestoreProperty]
    public GiftCodeType giftCodeType { get; set; }

    [FirestoreProperty]
    public string deviceId { get; set; }

    [FirestoreProperty]
    public string code { get; set; }

    [FirestoreProperty]
    public List<RewardGiftCode> rewards { get; set; }

    [FirestoreProperty]
    public List<PackGiftCodeData> packs { get; set; }
}

[Serializable]
public class GiftCodeModelDataConfig
{
    public GiftCodeType giftCodeType;
    public string deviceId;
    public string code;
    public List<Resource> rewards;
    public List<PackGiftCodeConfig> packs;

    // public GiftCodeModelData Convert()
    // {
    //     var data = new GiftCodeModelData();
    //     data.code = code;
    //     data.giftCodeType = giftCodeType;
    //     data.deviceId = deviceId;
    //     data.rewards = U.GetRewardGiftCodes(rewards);
    //     data.packs = U.GetPackGiftCodeData(packs);
    //     return data;
    // }
}

[FirestoreData]
[Serializable]
public class RewardGiftCode
{
    [FirestoreProperty]
    public int resType { get; set; }

    [FirestoreProperty]
    public int resId { get; set; }

    [FirestoreProperty]
    public float resNumber { get; set; }

    [FirestoreProperty]
    public int resRarity { get; set; }

    [FirestoreProperty]
    public int resLevel { get; set; }

    // public Reward GetReward()
    // {
    //     var reward = new Reward();
    //     reward.resType = resType;
    //     reward.resId = resId;
    //     reward.resNumber = resNumber;
    //     reward.resRarity = resRarity;
    //     reward.resLevel = resLevel;
    //     return reward;
    // }
}

[FirestoreData]
[Serializable]
public class PackGiftCodeData
{
    [FirestoreProperty]
    public int packType { get; set; }

    [FirestoreProperty]
    public int packId { get; set; }
}

[Serializable]
public class PackGiftCodeConfig
{
    public int packType;
    public int packId;
}