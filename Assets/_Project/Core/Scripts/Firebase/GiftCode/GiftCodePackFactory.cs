using Game.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;

public enum OfferPackGiftCodeType
{
    NoAds = 0,
    ChapterPack = 1,
    BattlePass = 2,
    GrowFundNormal = 3,
    GrowFundHard = 4,
    GrowFundNightMare = 5,
    X2Speed = 6,
    X3Speed = 7,
    X2Gold = 8,
    X3Gold = 9,
    StarterPack = 10,
    GrowFundNormal2 = 11,
    GrowFundHard2 = 12,
    GrowFundNightMare2 = 13,
    ShopHeroPack = 14,
    AdventureHeroPack = 15,
    AdventurePass = 16,
    DailyMerchant = 17,
    WeeklyMerchant = 18,
    MonthlyMerchant = 19,
    x2RewardWheel = 20,
    BattleQuestPack = 21,
    EasterEggDicePack = 22,
}

public class GiftCodePackFactory : FactoryGeneric<OfferPackGiftCodeType, GiftCodePackBase>
{
}

[Serializable]
public class GiftCodePackBase : DataWithOption<OfferPackGiftCodeType>
{
    public int packId;

    public virtual List<Resource> ActivePack()
    {
        return new List<Resource>();
    }
}

// [Serializable]
// public class ChapterPackCode : GiftCodePackBase
// {
//     public ChapterPackCode()
//     {
//         type = OfferPackGiftCodeType.ChapterPack;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//
//         var configs = ResLoader.GetShopWithType<ChapterPackCollection>().GetTemplateConfig();
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerChapterPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class NoAdsCode : GiftCodePackBase
// {
//     public NoAdsCode()
//     {
//         type = OfferPackGiftCodeType.NoAds;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         var config = ResLoader.GetShopWithType<NoAdsPackCollection>().GetTemplateConfig()[0];
//         ShopService.PurchasePack<PlayerNoAdsPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class BattlePassQuestPack : GiftCodePackBase
// {
//     public BattlePassQuestPack()
//     {
//         type = OfferPackGiftCodeType.BattleQuestPack;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         QuestGrowthFundService.SetIsPurchasePack(true);
//         return new List<Reward>() { new Reward(0, (int)EnumBase.MoneyType.PremiumCardSlot, 1) };
//     }
// }
//
// [Serializable]
// public class BattlePassPack : GiftCodePackBase
// {
//     public BattlePassPack()
//     {
//         type = OfferPackGiftCodeType.BattlePass;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         QuestGrowthFundService.SetIsPurchasePack(true);
//         return new List<Reward>() { new Reward(0, (int)EnumBase.MoneyType.PremiumCardSlot, 1) };
//     }
// }
//
// [Serializable]
// public class GrowFundNormalGiftCode : GiftCodePackBase
// {
//     public GrowFundNormalGiftCode()
//     {
//         type = OfferPackGiftCodeType.GrowFundNormal;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         GrowthFundService.SetIsPurchasePack(true);
//         return new List<Reward>();
//     }
// }
//
// [Serializable]
// public class GrowFundNormal2GiftCode : GiftCodePackBase
// {
//     public GrowFundNormal2GiftCode()
//     {
//         type = OfferPackGiftCodeType.GrowFundNormal2;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         GrowthFundWorld2Service.SetIsPurchasePack(true);
//         return new List<Reward>();
//     }
// }
//
//
// [Serializable]
// public class GrowFundHardGiftCode : GiftCodePackBase
// {
//     public GrowFundHardGiftCode()
//     {
//         type = OfferPackGiftCodeType.GrowFundHard;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         GrowthFundHardService.SetIsPurchasePack(true);
//         return new List<Reward>();
//     }
// }
//
// [Serializable]
// public class GrowFundHard2GiftCode : GiftCodePackBase
// {
//     public GrowFundHard2GiftCode()
//     {
//         type = OfferPackGiftCodeType.GrowFundHard2;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         GrowthFundHardWorld2Service.SetIsPurchasePack(true);
//         return new List<Reward>();
//     }
// }
//
// [Serializable]
// public class GrowFundNightMareGiftCode : GiftCodePackBase
// {
//     public GrowFundNightMareGiftCode()
//     {
//         type = OfferPackGiftCodeType.GrowFundNightMare;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         GrowthFundNightMareService.SetIsPurchasePack(true);
//         return new List<Reward>();
//     }
// }
//
// [Serializable]
// public class GrowFundNightMare2GiftCode : GiftCodePackBase
// {
//     public GrowFundNightMare2GiftCode()
//     {
//         type = OfferPackGiftCodeType.GrowFundNightMare2;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         GrowthFundNightMareWorld2Service.SetIsPurchasePack(true);
//         return new List<Reward>();
//     }
// }
//
// [Serializable]
// public class X2SpeedGiftCode : GiftCodePackBase
// {
//     public X2SpeedGiftCode()
//     {
//         type = OfferPackGiftCodeType.X2Speed;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         var config = ResLoader.GetShopWithType<GameSpeedPackX2Collection>().GetTemplateConfig()[0];
//         ShopService.PurchasePack<PlayerGameSpeedPackX2>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class X3SpeedGiftCode : GiftCodePackBase
// {
//     public X3SpeedGiftCode()
//     {
//         type = OfferPackGiftCodeType.X3Speed;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         var config = ResLoader.GetShopWithType<GameSpeedPackX3Collection>().GetTemplateConfig()[0];
//         ShopService.PurchasePack<PlayerGameSpeedPackX3>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class X2GoldGiftCode : GiftCodePackBase
// {
//     public X2GoldGiftCode()
//     {
//         type = OfferPackGiftCodeType.X2Gold;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         var config = ResLoader.GetShopWithType<CoinX2PackCollection>().GetTemplateConfig()[0];
//         ShopService.PurchasePack<PlayerCoinX2Pack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class X3GoldGiftCode : GiftCodePackBase
// {
//     public X3GoldGiftCode()
//     {
//         type = OfferPackGiftCodeType.X3Gold;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         var config = ResLoader.GetShopWithType<CoinX3PackCollection>().GetTemplateConfig()[0];
//         ShopService.PurchasePack<PlayerCoinX3Pack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
//
// [Serializable]
// public class StarterPackGiftCode : GiftCodePackBase
// {
//     public StarterPackGiftCode()
//     {
//         type = OfferPackGiftCodeType.StarterPack;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//
//         var configs = ResLoader.GetShopWithType<StarterPackCollection>().GetTemplateConfig();
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerStarterPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class AdventurePackGiftCode : GiftCodePackBase
// {
//     public AdventurePackGiftCode()
//     {
//         type = OfferPackGiftCodeType.AdventureHeroPack;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//
//         var configs = ResLoader.GetShopWithType<AdventureHeroPackCollection>().dataGroups;
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerAdventureHeroPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class ShopHeroPackGiftCode : GiftCodePackBase
// {
//     public ShopHeroPackGiftCode()
//     {
//         type = OfferPackGiftCodeType.ShopHeroPack;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//         var configs = ResLoader.GetShopWithType<HeroShopCollection>().GetTemplateConfig();
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerHeroShopPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class AdventurePassGiftCode : GiftCodePackBase
// {
//     public AdventurePassGiftCode()
//     {
//         type = OfferPackGiftCodeType.AdventurePass;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//         var configs = ResLoader.GetShopWithType<AdventurePassPackCollection>().GetTemplateConfig();
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerAdventurePassPack>(config.id, PurchaseType.IAP);
//         AdventureService.OnPurchaseAdventurePack(config.id, new List<RewardWithBonus>());
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class DailyMerchantGiftCode : GiftCodePackBase
// {
//     public DailyMerchantGiftCode()
//     {
//         type = OfferPackGiftCodeType.DailyMerchant;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//         var configs = ResLoader.GetShopWithType<DailyPackCollection>().GetTemplateConfig();
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerDailyPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class WeeklyMerchantGiftCode : GiftCodePackBase
// {
//     public WeeklyMerchantGiftCode()
//     {
//         type = OfferPackGiftCodeType.WeeklyMerchant;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//         var configs = ResLoader.GetShopWithType<WeeklyPackCollection>().GetTemplateConfig();
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerWeeklyPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class MonthMerchantGiftCode : GiftCodePackBase
// {
//     public MonthMerchantGiftCode()
//     {
//         type = OfferPackGiftCodeType.MonthlyMerchant;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//         var configs = ResLoader.GetShopWithType<MonthlyPackCollection>().GetTemplateConfig();
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerMonthlyPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class x2RewardGiftCode : GiftCodePackBase
// {
//     public x2RewardGiftCode()
//     {
//         type = OfferPackGiftCodeType.x2RewardWheel;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         PackTemplateConfig config = null;
//         var configs = ResLoader.GetShopWithType<PlayRewardPackCollection>().GetTemplateConfig();
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//
//         if (config == null) return new List<Reward>();
//         ShopService.PurchasePack<PlayerPlayRewardPack>(config.id, PurchaseType.IAP);
//         return config.Rewards.ToList();
//     }
// }
//
// [Serializable]
// public class GiftCodeEasterEggDicePack : GiftCodePackBase
// {
//     public GiftCodeEasterEggDicePack()
//     {
//         type = OfferPackGiftCodeType.EasterEggDicePack;
//     }
//
//     public override List<Reward> ActivePack()
//     {
//         var isPurchasedPack = EasterEggDicePackService.IsNotAbleToActiveGiftCode();
//
//         if (isPurchasedPack) return new List<Reward>();
//         
//         PackTemplateConfig config = null;
//         var configs = ResLoader.GetShopWithType<EasterEggDicePackCollection>().GetTemplateConfig();
//
//         foreach (var pack in configs)
//         {
//             if (pack.id == packId)
//             {
//                 config = pack;
//                 break;
//             }
//         }
//         if (config == null) return new List<Reward>();
//         
//         ShopService.PurchasePack<PlayerEasterEggDicePack>(config.id, PurchaseType.IAP);
//         
//         var dayPass = EasterEggDicePackService.GetEventDayPassCache();
//         var purchaseReward = EasterEggDicePackService.GetPurchaseReward(config,dayPass);
//
//         EasterEggDicePackService.CheckEasterEggBenefitBeforeClaim(purchaseReward.ToArray());
//         
//         return purchaseReward;
//     }
// }




