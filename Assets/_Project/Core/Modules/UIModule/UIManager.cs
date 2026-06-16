﻿using Assets.Scripts._4.CORE.Extensions;
using Assets.Scripts._4.CORE.Frameworks;
using Assets.Scripts._4.CORE.GameSystems;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts._2.BUS.Systems;
using Castle.Core.Internal;
using MergeTwo;
using TigerForge;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace BlackFace.Libraries.Modules.UIModule
{
    public class UIManager : Singleton<UIManager>
    {
        private readonly string FEATURE_PATH = "{0}";
        private readonly string _thisName = "screen_init";
        public static bool IsEnableTouch;
        public static bool IsShowMessageBox;
        public static bool IsShowLoading => GameSystems.IsShowWaitingScreen();
        public static UnityAction CloseMessageBoxAction;
        public static UnityAction QuitGameAction;
        public static UnityAction CloseAnyFeatureAction;
        private static EnumBase.Features _featuresLatestClosed;

        public FeatureBaseController currencyBar;

        // Cache feature paths to avoid string allocation every Show call
        private static readonly Dictionary<EnumBase.Features, (string path, string bundleName)> _featurePathCache =
            new();

        public enum UIGroupName
        {
            Main_Container,
            Modal_Container,
            CurrencyBar_Container, // Currency bar dùng chung, hiển thị trên Modal
            Overlay_Container, // Sales, event, mini game — đè lên currency bar
            Tutorial_Container,
            Toast_Container // System alerts (mất mạng...) — đè lên tất cả
        };

        private List<UIGroupName> _clearWhenChangeScene = new()
        {
            UIGroupName.Main_Container,
            UIGroupName.Modal_Container,
            UIGroupName.Overlay_Container,
            UIGroupName.CurrencyBar_Container,
        };

        public static void RegisterCloseAnyFeature(UnityAction action)
        {
            CloseAnyFeatureAction -= action;
            CloseAnyFeatureAction += action;
        }

        /// <summary>
        /// Các tính năng đang được kích hoạt và hiển thị, sẽ bị loại bỏ sau khi chuyển scene
        /// </summary>
        private Dictionary<EnumBase.Features, GameObject> _featuresActiving =
            new Dictionary<EnumBase.Features, GameObject>(50);

        private Dictionary<EnumBase.Features, UnityAction> _actionCloseFeature = new();

        /// <summary>
        /// Các tính năng đang được kích hoạt và hiển thị, ko bị loại bỏ sau khi chuyển scene
        /// </summary>
        private Dictionary<EnumBase.Features, GameObject> _outFeaturesActiving =
            new Dictionary<EnumBase.Features, GameObject>(50);

        private EnumBase.Scenes _currentScene;
        private Dictionary<UIGroupName, Transform> _groupTransform;

        public Transform GetContainerByGrpName(UIGroupName grp) => _groupTransform[grp];

        /// <summary>
        /// Trả về group mà controller đang thuộc về, dựa trên parent transform.
        /// Trả về null nếu không tìm thấy.
        /// </summary>
        public UIGroupName? GetGroupOf(FeatureBaseController controller)
        {
            if (controller == null) return null;
            var parent = controller.transform.parent;
            foreach (var kvp in _groupTransform)
            {
                if (kvp.Value == parent)
                    return kvp.Key;
            }

            return null;
        }

        public Dictionary<EnumBase.Features, ScreenDontDestroyController> _cacheFeatureDontDestroy = new();

        /// <summary>
        /// Layer bắt đầu
        /// </summary>
        private int _startLayerOrder = 10;

        /// <summary>
        /// Layer order hiện tại của UI mới nhất
        /// </summary>
        private int _currentLayerOrder;

        public int CurrentLayerOrder => _currentLayerOrder;

        /// <summary>
        /// Hàng chờ các tính năng cần bật lên — lưu kèm group để giữ đúng layer khi dequeue
        /// </summary>
        private Dictionary<EnumBase.Scenes, Queue<(EnumBase.Features feature, UIGroupName grp)>> _featureSequense;


        private static EventSystem _eventSystem;

        public static EventSystem EventSystem
        {
            get
            {
                if (_eventSystem == null)
                {
                    _eventSystem = GameObject.Find("EventSystem").GetComponent<EventSystem>();
                }

                return _eventSystem;
            }
        }

        public void InitUI()
        {
            if (_groupTransform is { Count: > 0 })
            {
                return;
            }

            _groupTransform = new();
            gameObject.name = _thisName;
            foreach (UIGroupName grp in (UIGroupName[])Enum.GetValues(typeof(UIGroupName)))
            {
                var obj = new GameObject(grp.ToString());
                obj.transform.SetParent(transform);
                _groupTransform.Add(grp, obj.transform);
            }

            _featureSequense = new();
            foreach (EnumBase.Scenes scene in (EnumBase.Scenes[])Enum.GetValues(typeof(EnumBase.Scenes)))
            {
                _featureSequense.Add(scene, new Queue<(EnumBase.Features, UIGroupName)>());
            }
        }

        public async UniTask InitScreenDontDestroy()
        {
            foreach (var uiDontDestroyModel in DataManager.UIDontDestroy.dataGroups)
            {
                var model = await Show(uiDontDestroyModel.feature, uiDontDestroyModel.group);
                var uiDontDestroyModelController = model.GetComponent<ScreenDontDestroyController>();
                uiDontDestroyModelController.Hide(true);
                if (!_cacheFeatureDontDestroy.TryGetValue(uiDontDestroyModel.feature, out var existingController))
                {
                    _cacheFeatureDontDestroy.Add(uiDontDestroyModel.feature, uiDontDestroyModelController);
                }
            }
        }

        public int GetCurrentLayer() => _currentLayerOrder;

        public void SetCurrentScene(EnumBase.Scenes scene)
        {
            _currentScene = scene;
        }

        public EnumBase.Scenes GetCurrentScene() => _currentScene;

        private void SetFeatureLatestClosed(EnumBase.Features feature)
        {
            _featuresLatestClosed = feature;
        }

        public EnumBase.Features GetFeatureLatestClosed() => _featuresLatestClosed;

        /// <summary>
        /// Đăng ký khi chuyển scene
        /// </summary>
        public void ResetDataWhenChangeScene()
        {
            SetLayerOrder(_startLayerOrder);
            foreach (var item in _clearWhenChangeScene)
            {
                foreach (Transform trans in _groupTransform[item])
                {
                    GameObject.Destroy(trans.gameObject);
                }
            }
        }

        public void BonusLayerOrder()
        {
            _currentLayerOrder++;
        }

        public void SetLayerOrder(int value) => _currentLayerOrder = value;

        // Cache prefabs to avoid loading from Resources/AssetBundle every time
        private static readonly Dictionary<EnumBase.Features, GameObject> _prefabCache = new();

        public async UniTask<GameObject> Show(EnumBase.Features featureType,
            UIGroupName grp = UIGroupName.Overlay_Container, bool isAsync = true, object data = null,
            string bundleName = "")
        {
            if (_outFeaturesActiving.TryGetValue(featureType, out var featureFilter))
            {
                return featureFilter;
            }

            if (featureType != EnumBase.Features.Tutorial)
            {
                //Debug.Log(featureType + " aaaaaaaaaaaaaaabbbbbbbbbbbb" + _currentLayerOrder);
                BonusLayerOrder();
            }

            //Debug.Log(featureType + " aaaaaaaaaaaaaaa" + _currentLayerOrder);

            GameObject resultObject = null;

            // 1. Check local cache first
            if (_prefabCache.TryGetValue(featureType, out var cachedPrefab))
            {
                resultObject = cachedPrefab;
            }
            else
            {
                // 2. Load from Resources/AssetBundle if not cached

                // Sử dụng cache path để tránh string allocation mỗi lần Show
                if (!_featurePathCache.TryGetValue(featureType, out var pathInfo))
                {
                    var finalName = $"screen_{featureType.ToString().ToSnakeCase()}";
                    var resPath = string.Format(FEATURE_PATH, finalName);
                    string name = "";
                    if (!bundleName.IsNullOrEmpty())
                    {
                        name = bundleName;
                    }
                    else
                    {
                        name = featureType.ToString().ToLower();
                    }

                    pathInfo = (resPath, name);
                    _featurePathCache[featureType] = pathInfo;
                }

                // Load động - mặc định async để tránh block main thread
                if (isAsync)
                {
                    resultObject = await ResLoader.LoadAsync<GameObject>(pathInfo.path, pathInfo.bundleName);
                }
                else
                {
                    resultObject = ResLoader.Load<GameObject>(pathInfo.path, pathInfo.bundleName);
                }

                // Cache result for next time
                if (resultObject != null)
                {
                    _prefabCache[featureType] = resultObject;
                }
            }

            if (resultObject == null)
            {
                GameSystems.ShowSimpleMessage(GameSystems.Localize("coming_soon"));
                return null;
            }

            // Clean up null references in _featuresActiving
            for (var i = _featuresActiving.Count - 1; i >= 0; i--)
            {
                if (_featuresActiving.ElementAt(i).Value == null)
                    _featuresActiving.Remove(_featuresActiving.ElementAt(i).Key);
            }

            // Yield removed to prevent initialization race condition
            // await UniTask.Yield();

            if (!_featuresActiving.ContainsKey(featureType))
            {
                var uiInstantiate = MonoBehaviour.Instantiate(resultObject, Vector3.zero, Quaternion.identity);

                var controller = uiInstantiate.GetComponent<FeatureBaseController>();

                if (featureType == EnumBase.Features.CurrencyBar)
                {
                    currencyBar = controller;
                }

                if (_clearWhenChangeScene.Contains(grp))
                {
                    _featuresActiving.TryAdd(featureType, uiInstantiate);
                    _featuresActiving[featureType].transform.SetParent(_groupTransform[grp]);
                    controller?.ApplySortingLayer(grp);
                }
                else
                {
                    _outFeaturesActiving.TryAdd(featureType, uiInstantiate);
                    uiInstantiate.transform.SetParent(_groupTransform[grp]);
                    controller?.ApplySortingLayer(grp);

                    if (data != null)
                    {
                        controller?.LoadData(data);
                    }

                    return uiInstantiate;
                }
            }

            if (data != null)
            {
                _featuresActiving[featureType].GetComponent<FeatureBaseController>().LoadData(data);
            }

            //EventManager.EmitEvent(nameof(EventName.OnShowFeature));
            return _featuresActiving[featureType];
        }

        /// <summary>
        /// Đóng UI function controller và giải phóng bộ nhớ
        /// </summary>
        public void CloseFeature(EnumBase.Features feature)
        {
            if (_featuresActiving.TryGetValue(feature, out var featureResult))
            {
                MonoBehaviour.Destroy(featureResult);
                _featuresActiving.Remove(feature);
                SetFeatureLatestClosed(feature);
                EventManager.EmitEvent(nameof(EventName.OnCloseFeature));
                ActiveFeatureSequense();
                ActiveActionCloseFeature(feature);
            }
            else
            {
                if (_outFeaturesActiving.TryGetValue(feature, out var featureResult2))
                {
                    MonoBehaviour.Destroy(featureResult2);
                    _outFeaturesActiving.Remove(feature);
                    SetFeatureLatestClosed(feature);
                    EventManager.EmitEvent(nameof(EventName.OnCloseFeature));
                    ActiveFeatureSequense();
                    ActiveActionCloseFeature(feature);
                }
            }
        }

        /// <summary>
        /// Chuyển một feature đang active sang group khác tại runtime.
        /// Cập nhật lại dictionary tương ứng nếu group mới thay đổi trạng thái clear-on-scene.
        /// </summary>
        public void MoveToGroup(EnumBase.Features feature, UIGroupName newGroup)
        {
            GameObject featureObj = null;
            var wasInActiving = false;

            if (_featuresActiving.TryGetValue(feature, out var obj1))
            {
                featureObj = obj1;
                wasInActiving = true;
            }
            else if (_outFeaturesActiving.TryGetValue(feature, out var obj2))
            {
                featureObj = obj2;
            }

            if (featureObj == null) return;

            featureObj.transform.SetParent(_groupTransform[newGroup]);
            featureObj.GetComponent<FeatureBaseController>()?.ApplySortingLayer(newGroup);

            var nowInActiving = _clearWhenChangeScene.Contains(newGroup);

            if (wasInActiving && !nowInActiving)
            {
                _featuresActiving.Remove(feature);
                _outFeaturesActiving.TryAdd(feature, featureObj);
            }
            else if (!wasInActiving && nowInActiving)
            {
                _outFeaturesActiving.Remove(feature);
                _featuresActiving.TryAdd(feature, featureObj);
            }
        }

        public void MoveToGroup(EnumBase.Features feature, UIGroupName newGroup, int sortingLayerOrder)
        {
            GameObject featureObj = null;
            var wasInActiving = false;

            if (_featuresActiving.TryGetValue(feature, out var obj1))
            {
                featureObj = obj1;
                wasInActiving = true;
            }
            else if (_outFeaturesActiving.TryGetValue(feature, out var obj2))
            {
                featureObj = obj2;
            }

            if (featureObj == null) return;

            featureObj.transform.SetParent(_groupTransform[newGroup]);
            var controller = featureObj.GetComponent<FeatureBaseController>();

            if (controller != null)
            {
                controller.ApplySortingLayer(newGroup, sortingLayerOrder);
            }
            else
            {
                Debug.Log("CONTROLLER NULL " + feature);
            }

            var nowInActiving = _clearWhenChangeScene.Contains(newGroup);

            if (wasInActiving && !nowInActiving)
            {
                _featuresActiving.Remove(feature);
                _outFeaturesActiving.TryAdd(feature, featureObj);
            }
            else if (!wasInActiving && nowInActiving)
            {
                _outFeaturesActiving.Remove(feature);
                _featuresActiving.TryAdd(feature, featureObj);
            }
        }

        public EnumBase.Features GetLastFeature()
        {
            if (_featuresActiving.Count <= 0)
            {
                return _outFeaturesActiving.ElementAt(_outFeaturesActiving.Count - 1).Key;
            }

            return _featuresActiving.ElementAt(_featuresActiving.Count - 1).Key;
        }

        public FeatureBaseController GetLastFeatureController()
        {
            if (_featuresActiving.Count <= 0)
            {
                var key = _outFeaturesActiving.ElementAt(_outFeaturesActiving.Count - 1).Key;
                _outFeaturesActiving.TryGetValue(key, out var featureResult);
                return featureResult.GetComponent<FeatureBaseController>();
            }

            var key2 = _featuresActiving.ElementAt(_featuresActiving.Count - 1).Key;
            _featuresActiving.TryGetValue(key2, out var featureResult2);
            return featureResult2.GetComponent<FeatureBaseController>();
        }

        public FeatureBaseController GetLastFeatureNotClose()
        {
            var listFeature = _featuresActiving.ToList();
            for (int i = listFeature.Count - 1; i >= 0; i--)
            {
                if (listFeature[i].Value != null)
                {
                    if (listFeature[i].Value.GetComponent<FeatureBaseController>() is ScreenCurrencyBarController)
                        continue;
                    if (!listFeature[i].Value.GetComponent<FeatureBaseController>().isClose)
                    {
                        return listFeature[i].Value.GetComponent<FeatureBaseController>();
                    }
                }
            }

            // foreach (var feature in listFeature)
            // {
            //     if (feature.Value != null)
            //     {
            //         if (!feature.Value.GetComponent<FeatureBaseController>().isClose)
            //         {
            //             return feature.Value.GetComponent<FeatureBaseController>();
            //         }
            //     }
            // }
            return null;
        }

        public bool IsFeatureActiving(EnumBase.Features feature)
        {
            if (_featuresActiving.TryGetValue(feature, out var featureResult))
            {
                return featureResult != null;
            }

            if (_outFeaturesActiving.TryGetValue(feature, out var featureResult2))
            {
                return featureResult2 != null;
            }

            return false;
        }

        public string GetSortingLayerFeature(FeatureBaseController controller)
        {
            var canvas = controller.GetComponent<Canvas>();
            if (canvas != null)
            {
                return canvas.sortingLayerName;
            }
            return null;
        }

        public Dictionary<EnumBase.Features, GameObject> GetAllFeatureActivating() => _featuresActiving;

        /// <summary>
        /// Đóng UI cuối cùng được mở
        /// </summary>
        public void CloseLastestUI(bool closeWithBackKey = false)
        {
            if (_featuresActiving.Count > 0)
            {
                var key = _featuresActiving.ElementAt(_featuresActiving.Count - 1).Key;
                _featuresActiving.TryGetValue(key, out var featureResult);
                if (featureResult != null)
                {
                    if (closeWithBackKey)
                    {
                        var result = featureResult.GetComponent<FeatureBaseController>().CloseWithBackKey();
                        if (result)
                        {
                            SetFeatureLatestClosed(key);
                            ActiveActionCloseFeature(key);

                            EventManager.EmitEvent(nameof(EventName.OnCloseFeature));
                            ActiveFeatureSequense();
                        }
                    }
                    else
                    {
                        featureResult.GetComponent<FeatureBaseController>().CloseMe();

                        SetFeatureLatestClosed(key);
                        ActiveActionCloseFeature(key);

                        EventManager.EmitEvent(nameof(EventName.OnCloseFeature));
                        ActiveFeatureSequense();
                    }
                }
            }
        }

        /// <summary>
        /// Thêm tính năng sẽ xuất hiện vào hàng chờ, kèm group để giữ đúng layer khi dequeue
        /// </summary>
        public void AddFeatureSequense(EnumBase.Scenes scene, EnumBase.Features feature,
            UIGroupName grp = UIGroupName.Overlay_Container)
        {
            _featureSequense[scene].Enqueue((feature, grp));
        }

        /// <summary>
        /// Kích hoạt sequence nếu hiện tại không có popup overlay/modal nào đang thực sự mở.
        /// Bỏ qua các screen pre-load đang ẩn (isClose = true).
        /// Gọi sau khi tất cả services đã enqueue xong khi vào scene.
        /// </summary>
        public void TryStartSequence()
        {
            foreach (var grp in new[] { UIGroupName.Overlay_Container, UIGroupName.Modal_Container })
            {
                foreach (Transform child in _groupTransform[grp])
                {
                    var ctrl = child.GetComponent<FeatureBaseController>();
                    if (ctrl != null && !ctrl.isClose)
                        return;
                }
            }

            ActiveFeatureSequense();
        }

        /// <summary>
        /// Mở các tính năng trong hàng chờ
        /// </summary>
        private void ActiveFeatureSequense()
        {
            if (_featureSequense[_currentScene].Count <= 0)
                return;

            var (feature, grp) = _featureSequense[_currentScene].Dequeue();
            if (feature != EnumBase.Features.none)
            {
                Show(feature, grp).Forget();
            }
        }

        /// <summary>
        /// Đăng ký sự kiện đóng tính năng sẽ thực hiện việc gì đó
        /// </summary>
        /// <param name="feature"></param>
        /// <param name="action"></param>
        public void AddActionCloseFeature(EnumBase.Features feature, UnityAction action)
        {
            if (action == null)
            {
                return;
            }

            if (!_actionCloseFeature.TryAdd(feature, action))
            {
                _actionCloseFeature[feature] -= action;
                _actionCloseFeature[feature] += action;
            }
        }

        private void ActiveActionCloseFeature(EnumBase.Features feature)
        {
            if (_actionCloseFeature.ContainsKey(feature))
            {
                _actionCloseFeature[feature]?.Invoke();
                _actionCloseFeature.Remove(feature);
            }

            CloseAnyFeatureAction?.Invoke();
        }

        /// <summary>
        /// Bật/tắt cho phép thao tác trong game
        /// </summary>
        /// <param name="isEnable"></param>
        public static void EnableTouch(bool isEnable)
        {
            //Debug.Log("aaaaaaaaaaaaaaaaa" + isEnable);
            EventSystem.enabled = isEnable;
            IsEnableTouch = isEnable;
            EventManager.EmitEvent(isEnable ? nameof(EventName.OnEnableTouch) : nameof(EventName.OnDisableTouch));
        }

        public int GetChildCountGroup(UIGroupName uiGroupName)
        {
            if (_groupTransform.ContainsKey(uiGroupName))
            {
                return _groupTransform[uiGroupName].childCount;
            }

            return 0;
        }

        private void Update()
        {
            if (Application.platform == RuntimePlatform.Android || Application.isEditor)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    if (IsShowMessageBox || IsShowLoading)
                    {
                        return;
                    }

                    if (_featuresActiving.Count > 0)
                    {
                        CloseLastestUI(true);
                    }
                }
            }
        }
    }
}