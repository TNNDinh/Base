using Assets.Scripts._2.BUS.Systems;
using Assets.Scripts._4.CORE.Extensions;
using Assets.Scripts._4.CORE.GameSystems;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using BlackFace.Libraries.Modules.Colors;
using MergeTwo;
using TigerForge;

public enum PurchaseType
{
    None = -1,
    Free = 0,
    Ads = 1,
    Currency = 2,
    IAP = 3,
    Event = 4,
}

public static class RewardsService
{
    [Serializable]
    public class CostRequire
    {
        public EnumBase.ResourceTypes costType;

        public int costId;

        public long costNumber;

        public Resource GetResource()
        {
            return new Resource()
            {
                resType = costType,
                resId = costId,
                resNumber = costNumber
            };
        }
    }
    // public static List<Resource> GetRequireCost(List<CostRequire> requireCosts)
    // {
    //     var resources = new List<Resource>();
    //     foreach (var cost in requireCosts)
    //     {
    //         resources.Add(cost.GetResource());
    //     }
    //
    //     return resources;
    // }

    /// <summary>
    /// Có item jewel nào được nhận hay ko
    /// </summary>
    private static bool _haveJewelItemReceiver;

    public static List<Resource> GetRequireCost(CostRequire[] requireCosts)
    {
        var resources = new List<Resource>();
        foreach (var cost in requireCosts)
        {
            resources.Add(cost.GetResource());
        }

        return resources;
    }

    private static void ReceiveAReward(Resource reward, PurchaseType purchaseType, bool updateResource = true, bool isRunAnimation = false)
    {
        switch (reward.resType)
        {
            case EnumBase.ResourceTypes.Money:
                PlayerDataManager.PlayerResource.AddCurrency((EnumBase.MoneyTypes)reward.resId, reward.resNumber, updateResource, isRunAnimation);
                //DataAnalyticsManager.MoneyEarn((EnumBase.MoneyTypes)reward.resId, reward.resNumber);
                break;
            //case EnumBase.ResourceTypes.Pet:
            //    if (PlayerDataManager.Pet.dataBase.PetOwned.Contains(reward.resId))
            //    {
            //        var resource = DataManager.PetConvert.GetResourceByPetId(reward.resId);
            //        if (resource == null) return;
            //        ReceiveRewards(resource.ToArray(), purchaseType);
            //    }
            //    else
            //    {
            //        PlayerDataManager.Pet.dataBase.PetOwned.Add(reward.resId);
            //        PlayerDataManager.Pet.Save();
            //    }
            //    QuestManager.ActiveQuest(EnumBase.QuestTypes.HavePet);
            //    break;
            case EnumBase.ResourceTypes.Item:
                break;

            case EnumBase.ResourceTypes.Skill:
                //PlayerDataManager.PlayerResource.AddSkillOwned(reward.resId);
                break;

            case EnumBase.ResourceTypes.Book:
                //PlayerDataManager.PlayerResource.AddPassiveOwned(reward.resId);
                break;
            
            case EnumBase.ResourceTypes.Exp:
                break;

            case EnumBase.ResourceTypes.Package:
                //ItemPackageManager.ActiveItemPackage(reward.resId);
                break;
        }
        PlayerDataManager.PlayerResource.Save();
    }

    public static Resource[] ReceiveReward(Resource reward, PurchaseType purchasedType = PurchaseType.Free,
        string source = "",
        string sourceId = "",
        string placement = "", bool isShowPopup = true, string productId = null, bool updateResource = true, Action onClose = null,bool isSpawnCurrency = false)
    {
        _haveJewelItemReceiver = false;
        if (reward == null) return null;
        

        var rewards = ExtractResource(new List<Resource>() { reward });
        if (isSpawnCurrency)
        {
            onClose += () =>
            {
                SpawnCurrencyManager.SpawnCurrency(rewards.ToArray());
            };
        }
        else
        {
            EventManager.EmitEvent(nameof(EventName.RunIncreaseCurrency));
        }
        foreach (var res in rewards)
        {
            ReceiveAReward(res, purchasedType, updateResource, isSpawnCurrency);
        }

        ShowToast(rewards, isShowPopup, onClose);

        //PlayerDataManager.PlayerResource.Save();
        // if (updateResource)
        //     EventManager.EmitEvent(nameof(EventName.UpdateResource));
        Tracking(rewards, source, sourceId, placement, purchasedType, productId);
        if (_haveJewelItemReceiver)
        {
            //JewelPackManager.ReInit();
        }
        //DataAnalyticsManager.Save();
        return rewards;
    }

    public static Resource[] ReceiveRewards(Resource[] rewards, PurchaseType purchasedType = PurchaseType.Free,
        string source = "",
        string sourceId = "",
        string placement = "",
        bool isShowPopup = true,
        string productId = null,
        bool updateResource = true,
        Action onClose = null,
        bool isSpawnCurrency = false)
    {
        _haveJewelItemReceiver = false;
        if (rewards is not { Length: > 0 }) return null;

        rewards = ExtractResource(rewards.ToList());

        foreach (var reward in rewards)
        {
            ReceiveAReward(reward, purchasedType, updateResource, isSpawnCurrency);
        }
        if (isSpawnCurrency)
        {
            onClose += () =>
            {
                SpawnCurrencyManager.SpawnCurrency(rewards.ToArray());
            };
        }
        else
        {
            EventManager.EmitEvent(nameof(EventName.RunIncreaseCurrency));
        }
        ShowToast(rewards, isShowPopup, onClose);

        PlayerDataManager.PlayerResource.Save();
        // if (updateResource)
        //     EventManager.EmitEvent(nameof(EventName.UpdateResource));
        if (_haveJewelItemReceiver)
        {
            //JewelPackManager.ReInit();
        }
        Tracking(rewards, source, sourceId, placement, purchasedType, productId);
        //DataAnalyticsManager.Save();
        return rewards;
    }

    public static Resource[] ReceiveReward(List<Resource> rewards, PurchaseType purchasedType = PurchaseType.Free,
        string source = "",
        string sourceId = "",
        string placement = "", bool isShowPopup = true, string productId = null,bool isSpawnCurrency = false,Action onClose = null)
    {
        if (rewards is not { Count: > 0 }) return null;

        return ReceiveRewards(rewards.ToArray(), purchasedType, source, sourceId, placement, isShowPopup, productId,onClose: onClose,isSpawnCurrency: isSpawnCurrency);
    }

    public static Resource[] ExtractResource(List<Resource> resources)
    {
        //Tạo list item mới
        var newResult = new List<Resource>();
        foreach (var item in resources) newResult.Add(item.Clone());
        


        var listItemToExtract = newResult.Where(x =>
            DataManager.ResourceExchange.GetAll().Any(y => y.sourceId == x.resId && y.sourceType == x.resType));

        var itemToExtract = listItemToExtract as Resource[] ?? listItemToExtract.ToArray();
        if (itemToExtract.Any())
        {
            foreach (var res in itemToExtract)
            {
                var dataExtract = DataManager.ResourceExchange.GetResourceExchange(res.resId, res.resType);
                var resToAdd = new List<ResourceExchangeDetailModel>();
                if (dataExtract.isGacha)
                {
                    for (var i = 0; i < res.resNumber; i++)
                    {
                        resToAdd.Add(dataExtract.rewards[dataExtract.rewards.Select(x => x.rate).GetIndexInRate()]);
                    }
                }
                else
                    resToAdd.AddRange(dataExtract.rewards.CloneJson()/*.ForEach(x => x.resNumber *= res.resNumber)*/);

                foreach (var resAdd in resToAdd)
                {
                    switch (resAdd.resType)
                    {
                        case EnumBase.ResourceTypes.None:
                            break;
                        case EnumBase.ResourceTypes.Money:
                            // for (int i = 0; i < resAdd.resNumber; i++)
                            // {
                            //     newResult.Add(new MoneyResouces()
                            //     {
                            //         resType = resAdd.resType,
                            //         resId = resAdd.resId,
                            //         resNumber = resAdd.resNumber
                            //     });
                            // }
                            newResult.Add(new MoneyResouces()
                            {
                                resType = resAdd.resType,
                                resId = resAdd.resId,
                                resNumber = resAdd.resNumber
                            });

                            break;
                        case EnumBase.ResourceTypes.Item:
                            newResult.Add(new Resource()
                            {
                                resType = resAdd.resType,
                                resId = resAdd.resId,
                                resNumber = resAdd.resNumber,
                                customValue = resAdd.customValue
                            });
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                newResult.Remove(res);
            }

            return newResult.ToArray();
        }
        


        return resources.ToArray();
    }


    /// <summary>
    /// Extract resource với dạng chuyển đổi
    /// </summary>
    private static Resource[] ExchangeResource(Resource[] resources)
    {
        if (DataManager.ResourceExchange.GetAll()
            .Any(x => resources.Any(y => y.resId == x.sourceId && y.resType == x.sourceType)))
        {
            //Tạo list item mới
            var newResult = new List<Resource>();
            foreach (var item in resources)
            {
                newResult.Add(item.Clone());
            }

            for (int i = 0; i < resources.Length; i++)
            {
                newResult.RemoveAt(i);
                newResult.AddRange(ExchangeResource(resources[i]));
            }

            return newResult.ToArray();
        }

        return resources;
    }

    private static Resource[] ExchangeResource(Resource resources)
    {
        if (DataManager.ResourceExchange.GetAll()
            .Any(x => resources.resId == x.sourceId && resources.resType == x.sourceType))
        {
            var newResult = new List<Resource>();

            var resToAdd = new List<ResourceExchangeDetailModel>();
            var data = DataManager.ResourceExchange.GetResourceExchange(resources.resId, resources.resType);
            if (data.isGacha)
            {
                resToAdd.Add(data.rewards[data.rewards.Select(x => x.rate).GetIndexInRate()]);
            }
            else
            {
                resToAdd.AddRange(data.rewards);
            }

            foreach (var res in resToAdd)
            {
                switch (res.resType)
                {
                    case EnumBase.ResourceTypes.None:
                        break;
                    case EnumBase.ResourceTypes.Money:
                        for (int i = 0; i < res.resNumber; i++)
                        {
                            newResult.Add(new MoneyResouces()
                            {
                                resType = res.resType,
                                resId = res.resId,
                                resNumber = res.resNumber
                            });
                        }

                        break;
                    case EnumBase.ResourceTypes.Item:
                        for (int i = 0; i < res.resNumber; i++)
                        {
                            if (res.isEquipment)
                            {
                                newResult.Add(new ItemEquipmentResource()
                                {
                                    resType = res.resType,
                                    resId = res.resId,
                                    resNumber = 1,
                                    Rarity = res.rarity,
                                });
                            }
                            else
                            {
                                newResult.Add(new ItemResource()
                                {
                                    resType = res.resType,
                                    resId = res.resId,
                                    resNumber = 1,
                                    Rarity = res.rarity,
                                });
                            }
                        }

                        break;
                    case EnumBase.ResourceTypes.Skill:
                        break;
                    case EnumBase.ResourceTypes.Book:
                        break;
                    case EnumBase.ResourceTypes.Feature:
                        break;
                    case EnumBase.ResourceTypes.Package:
                        break;
                    case EnumBase.ResourceTypes.Pet:
                        //if (PlayerDataManager.Pet.dataBase.PetOwned.Contains(res.resId))
                        //{
                        //    newResult.AddRange(DataManager.PetConvert.GetResourceByPetId(res.resId));
                        //}
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return newResult.ToArray();
        }

        return new[] { resources };
    }

    public static void Tracking(Resource[] resources, string source = "",
        string sourceId = "",
        string placement = "", PurchaseType purchasedType = PurchaseType.Free, string productId = null)
    {
        var resTemp = resources.Select(x => x.Clone()).ToArray();
        resTemp = resTemp.CompileRewardsForTracking().ToArray();

        if (purchasedType == PurchaseType.IAP)
        {
            if (resTemp is { Length: > 0 })
            {
                resTemp.ForEach(x =>
                {
                    FirebaseEvent.buy_resource.Send(new FirebaseEventConfig()
                    {
                        event_id = Guid.NewGuid().ToString(),
                        source = source,
                        source_detail = sourceId,
                        product_id = productId,
                        item_buy = x.GetName(),
                        value = x.resNumber,
                        remaining_value = x.resType == EnumBase.ResourceTypes.Money ? PlayerResource.GetCurrencyValue((EnumBase.MoneyTypes)x.resId) : PlayerDataManager.PlayerResource.dataBase.Items.Count(y => y.resId == x.resId),
                        item_id = x.resId,
                    }).Forget();
                });
            }
        }
        else if (purchasedType == PurchaseType.Ads)
        {
            var index = 0;
            // FirebaseEvent.ads_reward.Send(new FirebaseEventConfig()
            // {
            //     source = source,
            //     source_detail = sourceId,
            //     placement = placement,
            //     item_archieve = JsonConvert.SerializeObject(resTemp.ToDictionary(x => (index++ + ".") + (x.resType == EnumBase.ResourceTypes.Money ? ((EnumBase.MoneyTypes)x.resId).ToString() : "item_" + x.resId), x => x.resNumber)),
            // }).Forget();
        }
        else
        {
            if (resTemp is { Length: > 0 })
            {
                resTemp.ForEach(x =>
                {
                    FirebaseEvent.earn_resource.Send(new FirebaseEventConfig()
                    {
                        source = source,
                        source_detail = sourceId != "" ? sourceId : null,
                        placement = placement != "" ? placement : null,
                        item_earn = x.GetName(),
                        value = x.resNumber,
                        remaining_value = x.resType == EnumBase.ResourceTypes.Money
                            ? PlayerResource.GetCurrencyValue((EnumBase.MoneyTypes)x.resId)
                            : PlayerDataManager.PlayerResource.dataBase.Items.Count(y => y.resId == x.resId),
                        item_id = x.resId,
                    }).Forget();
                });

            }
        }
    }

    public static async void ShowToast(Resource[] rewards, bool isShowPopup = true, Action onClose = null)
    {
        if (isShowPopup)
        {
            GameSystems.ShowRewardPopup(rewards.CompileRewards(), onClose);
        }
    }

    public static List<Resource> CompileRewards(this Resource[] resources)
    {
        List<Resource> result = new();
        foreach (var item in resources)
        {
            if (item.resType == EnumBase.ResourceTypes.Item)
            {
                if (PlayerResource.GetItemTypeById(item.resId) == EnumBase.ItemTypes.Equipment)
                {
                    result.Add(item);
                }
                else
                {
                    var itemFilter = result.FirstOrDefault(x => x.resType == item.resType && x.resId == item.resId);
                    if (itemFilter != null)
                    {
                        itemFilter.resNumber += item.resNumber;
                    }
                    else
                    {
                        result.Add(item);
                    }
                }
            }
            else
            {
                var itemFilter = result.FirstOrDefault(x => x.resType == item.resType && x.resId == item.resId);
                if (itemFilter != null)
                {
                    itemFilter.resNumber += item.resNumber;
                }
                else
                {
                    result.Add(item.Clone());
                }
            }
        }

        return result;
    }

    public static List<Resource> CompileRewards(this List<Resource> resources)
    {
        List<Resource> result = new();
        foreach (var item in resources)
        {
            if (item.resType == EnumBase.ResourceTypes.Item)
            {
                switch (PlayerResource.GetItemTypeById(item.resId))
                {
                    case EnumBase.ItemTypes.Equipment:
                        result.Add(item);
                        break;
                    default:
                        var itemFilter = result.FirstOrDefault(x => x.resType == item.resType && x.resId == item.resId);
                        if (itemFilter != null)
                        {
                            itemFilter.resNumber += item.resNumber;
                        }
                        else
                        {
                            result.Add(item);
                        }
                        break;
                }
            }
            else
            {
                var itemFilter = result.FirstOrDefault(x => x.resType == item.resType && x.resId == item.resId);
                if (itemFilter != null)
                {
                    itemFilter.resNumber += item.resNumber;
                }
                else
                {
                    result.Add(item);
                }
            }
        }

        return result;
    }

    private static List<Resource> CompileRewardsForTracking(this Resource[] resources)
    {
        List<Resource> result = new();
        foreach (var item in resources)
        {
            if (item.resType == EnumBase.ResourceTypes.Item)
            {
                result.Add(item);
            }
            else
            {
                var itemFilter = result.FirstOrDefault(x => x.resType == item.resType && x.resId == item.resId);
                if (itemFilter != null)
                {
                    itemFilter.resNumber += item.resNumber;
                }
                else
                {
                    result.Add(item);
                }
            }
        }

        return result;
    }


    public static async void ShowToast(List<Resource> rewards, bool isShowPopup = true, Action onClose = null)
    {
        if (isShowPopup)
        {
            GameSystems.ShowRewardPopup(rewards.CompileRewards(), onClose);
        }
    }

    public static Resource[] FixDuplicateRewards(List<Resource> rewardList)
    {
        List<Resource> rewards = new List<Resource>();

        for (int i = 0; i < rewardList.Count; i++)
        {
            var rewardData = rewardList[i];
            for (int j = rewardList.Count - 1; j >= 0 && i != j; j--)
            {
                if (rewardData.resType == rewardList[j].resType && rewardData.resId == rewardList[j].resId)
                {
                    rewardData.resNumber += rewardList[j].resNumber;
                    rewardList.Remove(rewardList[j]);
                }
            }

            if (rewardData.resNumber == 0) continue;

            rewards.Add(rewardData);
        }

        return rewards.ToArray();
    }

    // public static string ValidResource(this long value, EnumBase.MoneyTypes type, bool useMoneyConvert = false)
    // {
    //     return (useMoneyConvert ? value.MoneyConvert() : value.ToString("n0")).SetColor(PlayerResource.IsEnough(type, value)
    //         ? DataManager.GeneralAssets.CurrencyEnough
    //         : DataManager.GeneralAssets.CurrencyNotEnough);
    // }

    public static Resource[] GenerateReward(this Resource[] rewards)
    {
        var newResult = new List<Resource>();
        rewards.ForEach(x =>
        {
            switch (x.resType)
            {
                case EnumBase.ResourceTypes.None:
                case EnumBase.ResourceTypes.Money:
                case EnumBase.ResourceTypes.Hero:
                case EnumBase.ResourceTypes.Skill:
                case EnumBase.ResourceTypes.Book:
                case EnumBase.ResourceTypes.Feature:
                case EnumBase.ResourceTypes.Package:
                case EnumBase.ResourceTypes.Item:
                case EnumBase.ResourceTypes.Pet:
                    newResult.Add(x);
                    break;
            }
        });
        return newResult.ToArray();
    }

    public static List<Resource> GenerateReward(this List<Resource> rewards)
    {
        var newResult = new List<Resource>();
        rewards.ForEach(x =>
        {
            switch (x.resType)
            {
                case EnumBase.ResourceTypes.None:
                case EnumBase.ResourceTypes.Money:
                case EnumBase.ResourceTypes.Hero:
                case EnumBase.ResourceTypes.Skill:
                case EnumBase.ResourceTypes.Book:
                case EnumBase.ResourceTypes.Feature:
                case EnumBase.ResourceTypes.Package:
                case EnumBase.ResourceTypes.Pet:
                    newResult.Add(x);
                    break;
            }
        });
        return newResult;
    }

    public static Resource GenerateReward(this Resource reward)
    {
        switch (reward.resType)
        {
            case EnumBase.ResourceTypes.None:
            case EnumBase.ResourceTypes.Money:
            case EnumBase.ResourceTypes.Hero:
            case EnumBase.ResourceTypes.Skill:
            case EnumBase.ResourceTypes.Book:
            case EnumBase.ResourceTypes.Feature:
            case EnumBase.ResourceTypes.Package:
            case EnumBase.ResourceTypes.Pet:
                return reward;
        }

        return reward;
    }

    public static string ValidResource(this long value, EnumBase.MoneyTypes type, bool useMoneyConvert = false)
    {
        return (useMoneyConvert ? value.MoneyConvert() : value.ToString("n0")).SetColor(PlayerResource.IsEnough(type, value)
            ? DataManager.GeneralAssets.CurrencyEnough
            : DataManager.GeneralAssets.CurrencyNotEnough);
    }
    /// <summary>
    /// Lấy rewards bonus từ các gói bán được bonus theo stage
    /// </summary>
    /// <returns></returns>
    public static Resource[] GetFinalRewardsBonus(this PackRewards[] rewards)
    {
        var result = rewards.CloneJson();
        result.ForEach(x =>
            x.resNumber = (long)(x.bonus > 0
                ? x.resNumber + (x.stageBonus == 0 ? 0 : x.bonus * (int)(PlayerDataManager.Campaign.HighestLevel / x.stageBonus))
                : x.resNumber));

        var result2 = GenerateReward(result);
        //result.ForEach(x =>
        //{
        //    result2.Add(x.resType == EnumBase.ResourceTypes.Item && DataManager.Items.GetTypeById(x.resId) == EnumBase.ItemTypes.Jewel ? new ItemJewelResource()
        //    {
        //        resId = x.resId,
        //        resType = x.resType,
        //        resNumber = x.resNumber,
        //        Level = (int)x.customValue[0]
        //    } : x.resType == EnumBase.ResourceTypes.Item ? new ItemResource()
        //    {
        //        resId = x.resId,
        //        resType = x.resType,
        //        resNumber = x.resNumber,
        //    } :
        //        new Resource()
        //        {
        //            resId = x.resId,
        //            resType = x.resType,
        //            resNumber = x.resNumber,
        //        });
        //});

        return result2.ToArray();
    }

    public static Resource GetFinalRewardsBonus(this PackRewards rewards)
    {
        var result = rewards.CloneJson();
        result.resNumber = (long)(result.bonus > 0
            ? result.resNumber + (result.stageBonus == 0
                ? 0
                : result.bonus * (int)(PlayerDataManager.Campaign.HighestLevel /
                                       result.stageBonus))
            : result.resNumber);

        var result2 = GenerateReward(result);

        return result2;
    }
}