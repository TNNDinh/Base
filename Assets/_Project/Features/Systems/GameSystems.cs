using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Assets._Project.Core.Modules.FirebaseModule;
using Assets.Scripts._2.BUS.Features.Sound;
using Assets.Scripts._4.CORE.Extensions;
using BlackFace.Libraries.Modules.Pooling;
using Assets.Scripts._4.CORE.GameSystems;
using MergeTwo;
using Cysharp.Threading.Tasks;
using MergeTwo._Project.Core.Localize.Localization;
using Newtonsoft.Json;
using TigerForge;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using UIManager = BlackFace.Libraries.Modules.UIModule.UIManager;

namespace Assets.Scripts._2.BUS.Systems
{
    public static class GameSystems
    {
        private sealed class CheatDeviceConfig
        {
            [JsonProperty("devices")] public List<string> Devices { get; set; }
        }

        //public static GameCheatModel Cheat = new();

        public static bool isCheat = false;

        public static bool isNewOpen = false;

        public static bool IsPremium => GameConstant.PackNameAndroidPremium.Equals(Application.identifier);

        private const float TextTooltipGap = 20f;
        private const float ResourceTooltipGap = 50f;

        static GameSystems()
        {
            //UIManager.QuitGameAction = QuitGameAction;
            IsShowingSimpleNotif = false;
            isNewOpen = false;
            SimpleNotifWaitLine.Clear();
        }

        public static bool CanEnableCheatFromRemoteConfig()
        {
#if UNITY_EDITOR
            return true;
#endif
            if (!FirebaseRemoteManager.enableCheatDefault)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(FirebaseRemoteManager.enableCheatDefaultDevice))
            {
                return false;
            }

            CheatDeviceConfig cheatDeviceConfig;
            try
            {
                cheatDeviceConfig = JsonConvert.DeserializeObject<CheatDeviceConfig>(
                    FirebaseRemoteManager.enableCheatDefaultDevice);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Invalid cheat device config: {exception.Message}");
                return false;
            }

            if (cheatDeviceConfig?.Devices == null || cheatDeviceConfig.Devices.Count == 0)
            {
                return false;
            }

            return cheatDeviceConfig.Devices
                .Where(deviceId => !string.IsNullOrWhiteSpace(deviceId))
                .Select(deviceId => deviceId.Trim())
                .Any(deviceId =>
                    string.Equals(deviceId, GameConstant.DeviceId, StringComparison.OrdinalIgnoreCase));
        }

        public static void SyncCheatStateFromRemoteConfig()
        {
            isCheat = CanEnableCheatFromRemoteConfig();
            EventManager.EmitEvent(nameof(EventName.CheatChanged));
        }

        public static bool TryEnableCheat()
        {
            if (!CanEnableCheatFromRemoteConfig())
            {
                isCheat = false;
                EventManager.EmitEvent(nameof(EventName.CheatChanged));
                return false;
            }

            isCheat = true;
            EventManager.EmitEvent(nameof(EventName.CheatChanged));
            return true;
        }

        public static void DisableCheat(bool emitEvent = true)
        {
            isCheat = false;
            if (emitEvent)
            {
                EventManager.EmitEvent(nameof(EventName.CheatChanged));
            }
        }

        private static bool _isCheckingInternet;

        public static async void CheckInternet()
        {
            if (_isCheckingInternet)
            {
                return;
            }

            _isCheckingInternet = true;
            while (_isCheckingInternet)
            {
                await UniTask.Delay(5.ToMiliseconds(), true);
                if (!_isCheckingInternet)
                {
                    break;
                }

                if (!IsInternetConnection())
                {
                    UIManager.Instance.Show(EnumBase.Features.RequireInternet).Forget();
                }
                else
                {
                    UIManager.Instance.CloseFeature(EnumBase.Features.RequireInternet);
                }
            }
        }

        private static void QuitGameAction()
        {
            ShowMessage("confirm_quit_game", acceptAction: Application.Quit, focusYes: false);
        }

        public static void ChangeScene(EnumBase.Scenes scene)
        {
            InitCancelToken(scene);
        }

        public static void OpenLoading() { }

        public static MonoBehaviour OverviewCanvasController;
        public static GameObject SimpleMessageTemplate;
        public static GameObject SimpleMessageSetPosTemplate;

        /// <summary>
        /// Tự động ẩn object sau 1 khoảng time
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="delayTime"></param>
        /// <returns></returns>
        public static IEnumerator AutoHideObject(GameObject obj, float delayTime, bool isRealtime = false)
        {
            if (delayTime != 0)
                if (!isRealtime)
                {
                    yield return new WaitForSeconds(delayTime);
                }
                else
                {
                    yield return new WaitForSecondsRealtime(delayTime);
                }

            if (obj != null && obj.activeSelf)
                obj.SetActive(false);
        }

        /// <summary>
        /// Bật/tắt cho phép thao tác trong game
        /// </summary>
        /// <param name="isEnable"></param>
        public static void EnableTouch(bool isEnable)
        {
            var eventSystem = GameObject.Find("EventSystem").GetComponent<EventSystem>();
            eventSystem.enabled = isEnable;
        }

        /// <summary>
        /// Get localize
        /// </summary>
        /// <param name="key"></param>
        /// <param name="category"></param>
        /// <returns></returns>
        public static string Localize(string key, LocalizeCategory category = LocalizeCategory.Common)
        {
            var localize = Localization.Current.Get(category.ToString().ToSnakeCase(), key);
            return string.IsNullOrEmpty(localize) ? category + ": " + key : localize;
        }

        public static string FormatString(string input, float[] param)
        {
            if (param == null)
            {
                return input;
            }

            try
            {
                switch (param.Length)
                {
                    case 1:
                        return string.Format(input, param[0]);
                    case 2:
                        return string.Format(input, param[0], param[1]);
                    case 3:
                        return string.Format(input, param[0], param[1], param[2]);
                    case 4:
                        return string.Format(input, param[0], param[1], param[2], param[3]);
                    case 5:
                        return string.Format(input, param[0], param[1], param[2], param[3], param[4]);
                    default:
                        return input;
                }
            }
            catch (Exception e)
            {
                ShowSimpleMessage(input);
                return input;
            }
        }

        public static string FormatString(string input, object[] param)
        {
            if (param == null)
            {
                return input;
            }

            try
            {
                switch (param.Length)
                {
                    case 1:
                        return string.Format(input, param[0]);
                    case 2:
                        return string.Format(input, param[0], param[1]);
                    case 3:
                        return string.Format(input, param[0], param[1], param[2]);
                    case 4:
                        return string.Format(input, param[0], param[1], param[2], param[3]);
                    case 5:
                        return string.Format(input, param[0], param[1], param[2], param[3], param[4]);
                    default:
                        return input;
                }
            }
            catch (Exception e)
            {
                ShowSimpleMessage(input);
                return input;
            }
        }

        public static void ShowWaitingScreen(bool isWaiting) { }

        public static bool IsShowWaitingScreen() => false;

        //public static Sprite GetImageByMoneyType(EnumBase.MoneyTypes moneyType)
        //{
        //    return ResourcesManager.Load<Sprite>(ResourcesManager.MoneyTypeImgPath, ((int)moneyType).ToString());
        //}

        public static void ShowRewardPopup(List<Resource> rewards, Action onClose = null) { }

        public static void ShowRewardPopup(Resource reward, Action onClose = null) { }

        /// <summary>
        /// Khởi chạy lại ứng dụng trên android
        /// </summary>
        public static void RestartApplication()
        {
            SoundManager.StopMusic();
            SoundManager.StopSound();
            if (Application.isEditor)
            {
                ResetIOS();
                return;
            }
#if UNITY_IOS && !UNITY_EDITOR
            //ResetScene();
            ResetIOS();
            EventManager.EmitEvent(EventName.CloseWaiting);
#endif


#if UNITY_ANDROID && !UNITY_EDITOR
             using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
             {
                 const int kIntent_FLAG_ACTIVITY_CLEAR_TASK = 0x00008000;
                 const int kIntent_FLAG_ACTIVITY_NEW_TASK = 0x10000000;
            
                 var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                 var pm = currentActivity.Call<AndroidJavaObject>("getPackageManager");
                 var intent = pm.Call<AndroidJavaObject>("getLaunchIntentForPackage", Application.identifier);
            
                 intent.Call<AndroidJavaObject>("setFlags",
                     kIntent_FLAG_ACTIVITY_NEW_TASK | kIntent_FLAG_ACTIVITY_CLEAR_TASK);
                 currentActivity.Call("startActivity", intent);
                 currentActivity.Call("finish");
                 var process = new AndroidJavaClass("android.os.Process");
                 int pid = process.CallStatic<int>("myPid");
                 process.CallStatic("killProcess", pid);
             }
            //ResetIOS();
            //GameSystems.ShowWaitingScreen(false);
            //EventManager.EmitEvent(EventName.CloseWaiting);
#endif
        }

        private static void ResetIOS()
        {
            GameInitialize.ClearStatic();

            // Tear down the persistent sync singleton so its Awake/OnEnable re-fire
            // on the next access — without this, OnEnable's StartListening calls
            // never run again on iOS soft restart and the singleton keeps any
            // stale references it accumulated during the previous session.
            // Object.Destroy (not DestroyImmediate) lets in-flight UniTasks finish
            // before the GameObject is removed at end of frame.
            var syncManager = UnityEngine.Object.FindObjectOfType<PlayerDataSyncManager>();
            if (syncManager != null)
            {
                UnityEngine.Object.Destroy(syncManager.gameObject);
            }

            ChangeScene(EnumBase.Scenes.SplashScene);
        }

        public static void ResetRuntimeState()
        {
            _isCheckingInternet = false;
            IsShowingSimpleNotif = false;
            SimpleNotifWaitLine.Clear();
            DisableCheat(false);
            isNewOpen = false;

            if (_battleCancelToken is { IsCancellationRequested: false })
            {
                _battleCancelToken.Cancel();
            }

            _battleCancelToken?.Dispose();
            _battleCancelToken = null;

            if (HomeCancelToken is { IsCancellationRequested: false })
            {
                HomeCancelToken.Cancel();
            }

            HomeCancelToken?.Dispose();
            HomeCancelToken = null;
        }


        public static bool IsInstallFromStore()
        {
            if (Application.isEditor)
            {
                return true;
            }

#if PLATFORM_ANDROID
            return Application.installerName == "com.android.vending";
#else
            return Application.installMode == ApplicationInstallMode.Store;
#endif
        }

        public static IEnumerator AnimMove(Transform trans, Vector3 targetPos, float duration, AnimationCurve animCurve,
            Action actionComplete = null, bool isLocalMove = false)
        {
            var startPos = isLocalMove ? trans.localPosition : trans.position;
            float time = 0;
            var rate = 1 / duration;

            while (time < 1)
            {
                time += rate * Time.deltaTime;
                if (trans.gameObject == null)
                    yield break;

                if (isLocalMove)
                {
                    trans.localPosition = Vector3.Lerp(startPos, targetPos, animCurve.Evaluate(time));
                }
                else
                {
                    trans.position = Vector3.Lerp(startPos, targetPos, animCurve.Evaluate(time));
                }

                yield return null;
            }

            //Gán lại tọa độ sau khi move xong
            if (isLocalMove)
            {
                trans.localPosition = targetPos;
            }
            else
            {
                trans.position = targetPos;
            }

            //Thực thi actionComplete nếu có truyền vào
            if (actionComplete != null)
                actionComplete();
        }

        /// <summary>
        /// Tạo các thứ mặc định nếu là tài khoản mới
        /// </summary>
        public static async void SetupNewAccount()
        {
            if (DataPlayer.IsNewPlayer)
            {
                RewardsService.ReceiveRewards(DataManager.DefaultResource.GetAll().GenerateReward(), PurchaseType.Free,
                    SourceTracking.NewAccount, isShowPopup: false);
                DataPlayer.IsNewPlayer = false;
                DataPlayer.SaveAllData();

                var systemLang = Application.systemLanguage;
                PlayerDataManager.Settings.SetLanguage(systemLang);
                EventManager.EmitEvent(EventName.SettingLanguageChanged);
            }
        }

        public static bool IsInternetConnection()
        {
            return Application.internetReachability != NetworkReachability.NotReachable;
        }

        public static IEnumerator LerpFloat(this float value, float targetValue, float duration)
        {
            float time = 0;
            var rate = 1 / duration;
            while (time < 1)
            {
                time += rate * Time.deltaTime;
                value = Mathf.Lerp(value, targetValue, time);
                yield return null;
            }
        }

        public static async Task<GameObject> SpawnObjStar(Transform parent)
        {
            var prefab = await ResLoader.LoadAsync<GameObject>(PathUtils.RoleItemImageStar);

            return Object.Instantiate(prefab, parent);
        }

        #region SimpleMessage

        private static bool IsShowingSimpleNotif;
        public static Queue<string> SimpleNotifWaitLine { get; set; } = new Queue<string>();

        /// <summary>
        /// Show thông báo nhỏ trong game
        /// </summary>
        /// <returns></returns>
        private static async UniTask StartShowSimpleMessage()
        {
            IsShowingSimpleNotif = true;
            Begin:

            var msgTemp = MonoBehaviour.Instantiate(SimpleMessageTemplate, Vector3.zero, Quaternion.identity.normalized,
                null).GetComponent<SimpleMessageController>();
            msgTemp.gameObject.SetActive(false);

            //var msgTemp = PoolingManager.Instance.ShowLst<SimpleMessageController>(SimpleMessageTemplate,
            //    new Vector3(0, 0, 0), isShowObject: false);
            //if (msgTemp.IsNewCreate)
            //    msgTemp.GObject.transform.SetParent(OverviewCanvasController.ParentSimpleMessage, false);
            msgTemp.InitData(SimpleNotifWaitLine.Dequeue());
            msgTemp.gameObject.SetActive(true);

            await UniTask.Delay(130, true);
            if (SimpleNotifWaitLine.Count <= 0)
                IsShowingSimpleNotif = false;
            else
                goto Begin;
        }

        private static async UniTask StartShowSimpleMessageSetPos(RectTransform posRect, Transform parent = null)
        {
            IsShowingSimpleNotif = true;

            Begin:
            Transform parentTransform = parent != null
                ? parent
                : null;

            var msgTemp = MonoBehaviour.Instantiate(SimpleMessageSetPosTemplate, parentTransform)
                .GetComponent<SimpleMessageSetPosController>();

            msgTemp.gameObject.SetActive(false);

            RectTransform msgRect = msgTemp.GetComponent<RectTransform>();
            RectTransform parentRect = parentTransform as RectTransform;

            Vector2 localPos = Vector2.zero;
            Camera cam = null;

            if (parentRect != null && posRect != null)
            {
                // ✅ Lấy screen position chuẩn từ RectTransform
                Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, posRect.position);

                // ✅ Xác định camera chính xác
                Canvas canvas = parentRect.GetComponent<Canvas>();
                if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
                    cam = canvas.worldCamera;

                // ✅ Convert tọa độ màn hình sang tọa độ local trong canvas
                RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, cam, out localPos);

                msgRect.anchoredPosition = localPos;
            }

            // ✅ Reset transform state
            msgRect.localScale = Vector3.one;
            msgRect.localRotation = Quaternion.identity;

            //Debug.Log($"✅ Final localPos={localPos}, parentRect={parentRect.name}, cam={cam?.name ?? "none"}");

            msgTemp.InitData(SimpleNotifWaitLine.Dequeue(), posRect.position);
            msgTemp.gameObject.SetActive(true);

            // ✅ Force update layout sau khi bật object
            LayoutRebuilder.ForceRebuildLayoutImmediate(msgRect);

            await UniTask.Delay(130, true);

            if (SimpleNotifWaitLine.Count <= 0)
                IsShowingSimpleNotif = false;
            else
                goto Begin;
        }


        /// <summary>
        /// Hiển thị thông báo nổi trong game
        /// </summary>
        /// <param name="text"></param>
        /// <param name="category"></param>
        public static async void ShowSimpleMessage(string text, LocalizeCategory category = LocalizeCategory.Common)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            text = text.Contains("_") ? Localize(text, category) : text;

            SimpleNotifWaitLine.Enqueue(text);
            if (!IsShowingSimpleNotif)
                await StartShowSimpleMessage();
        }

        public static async void ShowSimpleMessageWithPos(string text, RectTransform pos, Transform parent,
            LocalizeCategory category = LocalizeCategory.Common)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            text = text.Contains("_") ? Localize(text, category) : text;

            SimpleNotifWaitLine.Enqueue(text);
            if (!IsShowingSimpleNotif)
                await StartShowSimpleMessageSetPos(pos, parent);
        }

        public static async void ShowMessageNotEnoughResource(Resource resource)
        {
            var text = Localize("not_enough_resource");
            var final = string.Format(text, PlayerResource.GetItemName(resource));
            SimpleNotifWaitLine.Enqueue(final);
            if (!IsShowingSimpleNotif)
                await StartShowSimpleMessage();
        }

        public static void ShowMessage(string text, string title = null) { }

        public static void ShowMessage(string text, string title = null, UnityAction acceptAction = null,
            UnityAction cancelAction = null, EnumBase.MoneyTypes moneyType = EnumBase.MoneyTypes.None, long value = -1,
            bool focusYes = true, bool showCancelButton = true) { }

        public static async UniTask SetupMessage()
        {
            //await UniTask.Delay(Random.Range(120, 300).ToMiliseconds(), DelayType.Realtime);
            //if (ProfileManager.IsLogon() && (PlayerDataManager.Account.Email.Contains("deviloper.vn") || PlayerDataManager.Account.Email.Contains("deviloper.")))
            //{

            //}
            //else
            //{
            //    Application.Quit();
            //}
        }

        #endregion

        #region CancelToken for UniTask

        //Các Task sử dụng canceltoken cần được gọi bằng UniTask.Create() hoặc Task.Run() để tạo luồng mới, gọi từ await sẽ bị lỗi

        /// <summary>
        /// CancelToken for battle scene
        /// </summary>
        private static CancellationTokenSource _battleCancelToken;

        public static CancellationTokenSource BattleCancelToken
        {
            get
            {
                if (_battleCancelToken == null)
                    BattleCancelToken = new CancellationTokenSource();
                return _battleCancelToken;
            }
            set => _battleCancelToken = value;
        }

        /// <summary>
        /// CancelToken for battle scene
        /// </summary>
        public static CancellationTokenSource HomeCancelToken { get; set; }

        /// <summary>
        /// Khởi tạo và đặt lại canceltoken cho các scene
        /// </summary>
        public static void InitCancelToken(EnumBase.Scenes sceneType)
        {
            switch (sceneType)
            {
                case EnumBase.Scenes.BattleScene:
                    if (BattleCancelToken is { IsCancellationRequested: false })
                    {
                        BattleCancelToken?.Cancel();
                        BattleCancelToken?.Dispose();
                    }

                    if (HomeCancelToken is { IsCancellationRequested: false })
                    {
                        HomeCancelToken?.Cancel();
                        HomeCancelToken?.Dispose();
                    }

                    BattleCancelToken = new CancellationTokenSource();
                    break;
                case EnumBase.Scenes.HomeScene:
                    if (BattleCancelToken is { IsCancellationRequested: false })
                    {
                        BattleCancelToken?.Cancel();
                        BattleCancelToken?.Dispose();
                    }

                    if (HomeCancelToken is { IsCancellationRequested: false })
                    {
                        HomeCancelToken?.Cancel();
                        HomeCancelToken?.Dispose();
                    }

                    HomeCancelToken = new CancellationTokenSource();
                    break;
                default: break;
            }
        }

        public static void OnQuitGame()
        {
            if (BattleCancelToken != null && !BattleCancelToken.IsCancellationRequested)
                BattleCancelToken?.Cancel();
            if (HomeCancelToken != null && !HomeCancelToken.IsCancellationRequested)
                HomeCancelToken?.Cancel();

            FirebaseEvent.quit_game.Send(new FirebaseEventConfig()
            {
                energy_current = PlayerResource.GetCurrencyValue(EnumBase.MoneyTypes.Energy),
            });
        }

        #endregion
    }
}