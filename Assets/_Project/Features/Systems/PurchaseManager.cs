using Assets.Scripts._2.BUS.Systems;
using Assets.Scripts._4.CORE.GameSystems;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using BlackFace.Libraries.Modules.UIModule;
using UnityEngine;
using UnityEngine.Events;

namespace MergeTwo.Assets._Project.Features.Systems
{
    public static class PurchaseManager
    {
        //public static bool PurchaseOffline(Resource resource, UnityAction successAction = null,
        //    UnityAction unSuccessAction = null,
        //    bool isShowMes = true,
        //    string source = "",
        //    string sourceId = "",
        //    string placement = "")
        //=> PurchaseOffline(new List<Resource>() { resource }, successAction, unSuccessAction, isShowMes, source,
        //    sourceId, placement);

        public static bool PurchaseOffline(List<Resource> resource, UnityAction successAction = null,
            UnityAction unSuccessAction = null,
            bool isShowMes = true,
            string source = "",
            string sourceId = "",
            string placement = "")
        {
            if (PlayerResource.IsEnough(resource))
            {
                PlayerResource.RemoveResource(resource, source: source, sourceId: sourceId, placement: placement);
                successAction?.Invoke();
                PlayerDataManager.PlayerResource.Save();
                return true;
            }

            if (isShowMes)
            {
                GameSystems.ShowSimpleMessage("not_enough_resource");
            }

            unSuccessAction?.Invoke();
            return false;
        }

        public static bool PurchaseOffline(Resource resource, UnityAction successAction = null,
            UnityAction unSuccessAction = null,
            bool isShowMes = true,
            string source = "",
            string sourceId = "",
            string placement = "",
            bool isOpenShop = true, UIManager.UIGroupName groupName = UIManager.UIGroupName.Main_Container)
        {
            if (PlayerResource.IsEnough(resource))
            {
                PlayerResource.RemoveResource(resource, source: source, sourceId: sourceId, placement: placement);
                successAction?.Invoke();
                PlayerDataManager.PlayerResource.Save();
                return true;
            }

            if (isShowMes)
            {
                GameSystems.ShowSimpleMessage("not_enough_resource");
            }

            if (isOpenShop && resource.resId == (int)EnumBase.MoneyTypes.Diamonds)
            {
                if (!UIManager.Instance.IsFeatureActiving(EnumBase.Features.Shop))
                {
                    HomeSceneManager.OpenShopAndSnapTo(6, groupName);
                }
            }

            unSuccessAction?.Invoke();
            return false;
        }

        public static bool PurchaseOffline(EnumBase.MoneyTypes moneyType, long price,
            Action successAction = null,
            Action unSuccessAction = null,
            bool isShowMes = true,
            string source = "",
            string sourceId = "",
            string placement = "",
            List<Resource> rewardsTracking = null,
            bool notifyResourceUi = true,
            bool isOpenShop = true, UIManager.UIGroupName groupName = UIManager.UIGroupName.Main_Container)
        {
            if (moneyType == EnumBase.MoneyTypes.Ads)
            {
                successAction += () =>
                {
                    if (rewardsTracking != null)
                    {
                        var index = 0;
                        FirebaseEvent.ads_reward.Send(new FirebaseEventConfig()
                        {
                            source = source,
                            source_detail = sourceId,
                            placement = placement,
                            item_archieve = JsonConvert.SerializeObject(rewardsTracking.ToDictionary(
                                x => (index++ + ".") + (x.resType == EnumBase.ResourceTypes.Money
                                    ? ((EnumBase.MoneyTypes)x.resId).ToString()
                                    : "item_" + x.resId), x => x.resNumber)),
                        }).Forget();
                    }
                };

                AdsManager.Instance.ShowRewardedVideo(placement, successAction, unSuccessAction);
                //return AdsManager.ShowRewardVideo(ads, successAction);
                return true;
            }

            if (PlayerResource.IsEnough(moneyType, price))
            {
                //if (moneyType == EnumBase.MoneyTypes.Currency)
                //{
                //    AntihackSystems.StartListeningGem();
                //}

                PlayerResource.RemoveCurrency(moneyType, price, source: source, sourceId: sourceId,
                    placement: placement, notifyResourceUi: notifyResourceUi);
                successAction?.Invoke();
                PlayerDataManager.PlayerResource.Save();
                //CollectionUseMoney(moneyType, price);

                //if (moneyType == EnumBase.MoneyTypes.Currency)
                //{
                //    AntihackSystems.EndListeningGem();
                //}
                return true;
            }

            if (isOpenShop && moneyType == EnumBase.MoneyTypes.Diamonds)
            {
                if (!UIManager.Instance.IsFeatureActiving(EnumBase.Features.Shop))
                {
                    HomeSceneManager.OpenShopAndSnapTo(6, groupName);
                }
            }

            //ShopManager.CustomShopType = moneyType;
            //if (ShopManager.CustomShopType != EnumBase.MoneyTypes.Energy &&
            //    ShopManager.CustomShopType != EnumBase.MoneyTypes.Currency &&
            //    ShopManager.CustomShopType != EnumBase.MoneyTypes.Gold)
            //{
            if (isShowMes)
            {
                GameSystems.ShowSimpleMessage("not_enough_resource");
            }


            //}
            //else
            //{
            //    GameSystems.Instance.InitFeature(EnumBase.Features.ShopCustom);
            //}

            unSuccessAction?.Invoke();
            return false;
        }

        public static void PurchaseOnline(string productId, Action callback, string source = "", string sourceId = "")
        {
            //TrackingUtils.FirebasePurchaseClick(productId);
            InAppManager.Instance.Buy(productId, callback, source, sourceId);
        }
    }
}