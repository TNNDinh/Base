using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Runtime;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using MergeTwo;
using TigerForge;
using Unity.VisualScripting;
using UnityEngine;
using Action = System.Action;

public enum TutorialStatus
{
    Lock = 0,
    Open = 1,
    Passed = 2,
}

public enum TutorialStep
{
    None,
    GamePlay,
    Tut1_1,
    Tut1_2,
    Tut1_3,
    Tut1_4,
    Tut1_5,
    Tut1_6,
    Tut2_1,
    Tut2_2,
    Tut2_3,
    Tut2_4,
    Tut3_1,
    Tut3_2,
    Tut3_3,
    Tut3_4,
    Tut3_5,
    Tut3_6,
    Tut3_7,
    Tut4_1,
    Tut5_1,
    Tut5_2,
    Tut5_3,
    Tut5_4,
    Tut6_1,
    Tut7_1,
    Tut7_2,
    Tut7_3,
    Tut7_4,
    Tut8_1,
    Tut9_0,
    Tut9_1,
    Tut9_2,
    Tut9_3,
    Tut9_4,
    Tut9_5,
    Tut10_1,
    Tut10_2,
    Tut11_1,
    Tut11_2,
    Tut12_1,
    Tut12_2,
    Tut13_1,
    Tut14_1,
    Home38,
    Home39,
    Home40,
    Home41,
    Home42,
    Home43,
    Home44,
    Home45,
    Home46,
    Home47,
    Home48,
    Home49,
    Home50,
    GamePlay_Merge_D_2021,
    GamePlay_Done_Order_D2021,
    GamePlay_Merge_F_1011,
    GamePlay_Done_Order_F1011,
    BuyCurrencyFreeEnergy,
    ExpandF1015,
    ToolJ10033,
    ToolJ10033_1011,
    CardBonusToolJ10033,
    MergeItemToolJ10033,
    ClickInfoNewEquipment,
    ShopDailyGift,
    ShopGetDailyGift,
    UnlockLevelPass,
    TutBoosterPlus,
    TutBubble,
    TutChefsBook,
    TutCharging,
    ToolG10013,


    UpgradeBuild
}

public static class TutorialContainer
{
    public static Location location;

    public static Transform RootUI;

    public static GameObject gameObject;
    public static TutorialFocus tutFocus;
    private static TutorialSkip skip;
    private static TutorialFinger finger;
    private static TutorialStep currentStep;
    private static PlayerTutorial tutorial => DataPlayer.GetModule<PlayerTutorial>();

    private static CancellationTokenSource cancelSource = new CancellationTokenSource();
    public static Dictionary<Location, List<TutorialData>> locationDict = new();
    public static bool isCompletedTut;
    public static bool isRunning;
    public const string TutorialPath = "Tutorial/";

    public static bool isFingerActionRunning;

    public enum PosType
    {
        World,
        UI,
    }

    public static void Init()
    {
        isFingerActionRunning = false;
        ResetData();

        currentStep = TutorialStep.Tut1_1;
        SetTutFocus();
        SetTutorialFinger();
        SetTutSkip();
        tutorial.SynchroTutorial();
        if (!isCompletedTut)
        {
            EventManager.StartListening(nameof(EventName.ShowTutorial), ShowTutorial);
            EventManager.StartListening(nameof(EventName.CompleteTutorial), CompleteTutorial);
        }

        TutorialSpecial.Init();
    }

    private static void ResetData()
    {
        // location = default;
        // RootUI = null;
        //
        // gameObject = null;
        // tutFocus = null;
        // skip = null;
        // finger = null;
        //
        currentStep = TutorialStep.None;
        // isCompletedTut = false;
        isRunning = false;

        cancelSource?.Cancel();
        cancelSource?.Dispose();
        cancelSource = new CancellationTokenSource();

        locationDict.Clear();
        //        Debug.Log("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
    }

    private static void CompleteTutorial()
    {
    }

    public static void ClearData()
    {
        isCompletedTut = false;
        locationDict.Clear();
    }

    public static async void SetSkipAction(Action skipAction)
    {
        try
        {
            void Success()
            {
                skipAction?.Invoke();
            }

            skip.SetAction(Success);
            skip.SetInteract(false);
            skip.gameObject.SetActive(true);
            await DelayFrame(10);
            skip.SetInteract(true);
        }
        catch
        {
            SeekExceptionAndHideTutorial();
        }
    }

    public static void SetCurrentStep(TutorialStep step)
    {
        currentStep = step;
    }

    public static void SeekExceptionAndHideTutorial()
    {
        if (gameObject != null)
        {
            // gameObject.SetActive(false);
            // EventManager.StopListening(EventName.Tutorial.ShowTutorial, ShowTutorial);
        }

        HideFinger();
        HideTutFocus();
    }

    public static UniTask Delay(int second)
    {
        if (cancelSource.Token.CanBeCanceled)
        {
            return UniTask.Delay(second);
        }

        if (cancelSource.Token.IsCancellationRequested)
        {
            return UniTask.Delay(second);
        }

        var uniTask = UniTask.Delay(second, cancellationToken: cancelSource.Token);
        return uniTask;
    }

    public static UniTask DelayFrame(int frame)
    {
        if (cancelSource.Token.CanBeCanceled)
        {
            return UniTask.DelayFrame(frame);
        }

        if (cancelSource.Token.IsCancellationRequested)
        {
            return UniTask.DelayFrame(frame);
        }

        var uniTask = UniTask.DelayFrame(frame, cancellationToken: cancelSource.Token);
        return uniTask;
    }

    public static void CancelUniTask()
    {
        cancelSource?.Cancel();
    }

    public static void UpdateStatusAll()
    {
        tutorial.UpdateTutorial();
    }

    public static bool CheckTutorial(Location _location, bool isShow = true)
    {
#if UNITY_EDITOR
        // if (FarmServices.skipTut)
        // {
        //     return false;
        // }

#endif
        location = _location;
        var isHasTutorial = tutorial.CheckTutorial(isShow);
        return isHasTutorial;
    }

    public static TutorialData GetTutorial(Location _location)
    {
        if (locationDict.ContainsKey(_location))
        {
            foreach (var data in locationDict[_location])
            {
                var value = data;
                value.UpdateStatus();
                if (value.status == TutorialStatus.Open)
                {
                    if (value.location == _location)
                    {
                        return value;
                    }
                }
            }
        }

        return null;
    }

    public static bool IsOtherLocationTutorialRunning(List<Location> _locations)
    {
        if (!isRunning) return false;

        foreach (var pair in locationDict)
        {
            if (_locations.Contains(pair.Key)) continue;

            foreach (var data in pair.Value)
            {
                if (data.type == currentStep && data.status == TutorialStatus.Open)
                {
                    return true;
                }
                // if(data.status == TutorialStatus.Open) 
                // {
                //     return true;
                // }
            }
        }

        return false;
    }

    public static bool IsCurrentTutCanSwap()
    {
        //return (isRunning && !tutorial.GetTutorialData(currentStep).isNotSwapItem) || !isRunning;
        return true;
    }

    public static bool IsCurrentTutCanMoveToEmptyCell()
    {
        //return (isRunning && !tutorial.GetTutorialData(currentStep).isNotMoveItemToCell) || ! isRunning;
        return true;
    }

    private static void SetTutorialFinger()
    {
        if (finger == null)
        {
            var tut = GameObject.Find("finger");
            if (tut != null)
            {
                finger = tut.GetComponent<TutorialFinger>();
            }
        }

        if (finger != null) finger.gameObject.SetActive(false);
    }

    public static void HideSkip()
    {
        if (skip != null)
            skip.gameObject.SetActive(false);
    }

    public static void ShowSkip()
    {
        skip.gameObject.SetActive(true);
    }

    public static void ShowSkip(bool nextStep, bool skipAll)
    {
        ShowSkip();
        skip.ShowSkip(nextStep, skipAll);
    }

    private static void SetTutFocus()
    {
        if (tutFocus == null)
        {
            var tut = GameObject.Find("tut_focus_ui");
            tutFocus = tut.GetComponent<TutorialFocus>();
            if (tutFocus != null)
            {
                // tutFocus.transform.SetParent(GetRoot());
                // tutFocus.myRect.sizeDelta = ModalContainer.Main.RectTransform.sizeDelta;
                // tutFocus.transform.SetAsFirstSibling();
            }
        }

        if (tutFocus != null) tutFocus.gameObject.SetActive(false);
    }

    private static void SetTutSkip()
    {
        if (skip == null)
        {
            var tut = GameObject.Find("skip");
            if (tut == null) return;
            skip = tut.GetComponent<TutorialSkip>();
        }

        if (skip == null) return;
        skip.gameObject.SetActive(false);
    }

    private static async void ShowTutorial()
    {
        try
        {
            var step = EventManager.GetData(nameof(EventName.ShowTutorial));
            if (!(step is TutorialStep tutorialStep)) return;

            if (currentStep == tutorialStep && !TutorialSpecial.IsTutorialSpecial(currentStep) &&
                currentStep != TutorialStep.Tut1_1) return;

            var data = tutorial.GetTutorialData(tutorialStep);
            if (data == null || data.status == TutorialStatus.Passed || data.status == TutorialStatus.Lock) return;

            isRunning = true;
            if (tutorialStep != TutorialStep.UpgradeBuild && tutorialStep != TutorialStep.ClickInfoNewEquipment)
            {
                currentStep = tutorialStep;
            }
            //currentStep = tutorialStep;

            var isSuccess = await data.OnExecute();
            if (isSuccess) return;

            currentStep = TutorialStep.Tut1_1;
            isRunning = false;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            currentStep = TutorialStep.Tut1_1;
            isRunning = false;
            SeekExceptionAndHideTutorial();
            TutorialService.TurnOnEventSystem();
        }
    }

    public static TutorialStatus GetTutorialStatus(TutorialStep step)
    {
        //if (GameLaunch.instance.isIgnoreTutorial) return TutorialStatus.Passed;

        var tutorialData = tutorial.GetTutorialData(step);
        if (tutorialData == null)
        {
            SetTutorialStatus(step, TutorialStatus.Passed);
            Debug.LogError(" !!!   TutorialStep error :" + step);
            return TutorialStatus.Passed;
        }

        return tutorialData.status;
    }

    public static void SetTutorialStatus(TutorialStep step, TutorialStatus status)
    {
        tutorial.SetTutorialData(step, status);

        if (status == TutorialStatus.Passed)
        {
            // TrackingManagerExtension.PushEvent(EventTracking.tutorial, step);
            // Logger.Info("tutorial_" + (int)step);
            //TrackingManager.TrackingTut(step);
            //currentStep = TutorialStep.None;
            isRunning = false;
            EventManager.EmitEvent(nameof(EventName.CompleteATutorial));
        }
    }

    public static void SetTutorialDoneInLocation(Location location)
    {
        if (!locationDict.ContainsKey(location)) return;

        var list = locationDict[location];
        foreach (var data in list)
        {
            SetTutorialStatus(data.type, TutorialStatus.Passed);
        }
    }

    public static T GetTutorialView<T>(TutorialStep step)
    {
        var spawner = GameObject.Instantiate(ResLoader.Load<GameObject>(TutorialPath, "tutorial_" + step), gameObject.transform);

        if (spawner == null) return default;

        var component = spawner.GetComponent<T>();
        // spawner.transform.SetParent(gameObject.transform);
        // spawner.transform.SetAsLastSibling();
        // spawner.transform.localScale = Vector3.one;

        //AnhNT disable
        // var rectTransformView = spawner.GetComponent<RectTransform>();
        // rectTransformView.sizeDelta = ModalContainer.Main.RectTransform.sizeDelta;
        return component;
    }

    public static bool ShowTut<T>(TutorialStep step) where T : TutorialBaseView
    {
        var view = GetTutorialView<T>(step);
        DelayFrame(1).Forget();
        if (view == null) return false;
        view.transform.localPosition = Vector3.zero;
        view.Run();
        SetForFirst();
        return true;
    }

    public static void ShowTut(TutorialStep step)
    {
        UIAdapter.Show(TutorialPath + "tutorial_" + step);
    }

    public static Transform GetRoot()
    {
        return RootUI;
    }

    public static void ShowFinger(RectTransform pos, Finger fingerType = Finger.Down)
    {
        if (finger != null)
        {
            //var _pos = tutFocus.GetComponent<RectTransform>();
            finger.SetData(pos, fingerType);
            finger.transform.SetAsLastSibling();
            isFingerActionRunning = true;
            EventManager.EmitEvent(EventName.StopSuggestMerge);
        }
    }

    public static void DoAnimDrag(Transform target1, Transform target2, PosType posType = PosType.UI)
    {
        isFingerActionRunning = true;
        EventManager.EmitEvent(EventName.StopSuggestMerge);

        finger.DoAnimDrag(target1, target2, posType);
    }

    public static void DisableDoAnimDrag()
    {
        finger.DisableDoAnimDrag();
    }

    public static void ResetFingerInGamePlay()
    {
        if (finger != null)
        {
            finger.gameObject.SetActive(false);
            finger.transform.SetParent(RootUI);
        }
    }

    public static void HideFinger()
    {
        if (finger != null)
        {
            isFingerActionRunning = false;
            finger.DisableDoAnimDrag();
            finger.gameObject.SetActive(false);
            foreach (Transform child in finger.transform)
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    public static void ShowTutFocus(RectTransform target, bool isOpenDark = true, float scale = 1, Sprite sprite = null,
        bool changeParent = false, bool canRaycastAndDeactive = false)
    {
        if (tutFocus == null) return;
        tutFocus.gameObject.SetActive(true);
        tutFocus.UpdatePosition(target, isOpenDark, scale, sprite, changeParent,
            canRaycastAndDeactive: canRaycastAndDeactive);
    }

    public static void HideTutFocus()
    {
        HideSkip();

        if (tutFocus == null) return;
        tutFocus.gameObject.SetActive(false);
    }

    public static void FadeOut(Action callback = null)
    {
        tutFocus.FadeOutAndHide(callback);
    }

    private static Vector2 defaultSizeDelta = new Vector2(200, 130);

    public static T GetCopyOf<T>(this T comp, T other) where T : Component
    {
        Type type = comp.GetType();
        Type othersType = other.GetType();
        if (type != othersType)
        {
            Debug.LogError(
                $"The type \"{type.AssemblyQualifiedName}\" of \"{comp}\" does not match the type \"{othersType.AssemblyQualifiedName}\" of \"{other}\"!");
            return null;
        }

        BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                             BindingFlags.Default;
        PropertyInfo[] pinfos = type.GetProperties(flags);

        foreach (var pinfo in pinfos)
        {
            if (pinfo.CanWrite)
            {
                try
                {
                    pinfo.SetValue(comp, pinfo.GetValue(other, null), null);
                }
                catch
                {
                    /*
                     * In case of NotImplementedException being thrown.
                     * For some reason specifying that exception didn't seem to catch it,
                     * so I didn't catch anything specific.
                     */
                }
            }
        }

        FieldInfo[] finfos = type.GetFields(flags);

        foreach (var finfo in finfos)
        {
            finfo.SetValue(comp, finfo.GetValue(other));
        }

        return comp as T;
    }

    public static async void ChangeRect(RectTransform myRect, RectTransform target, float scale = 1,
        bool changeParent = false)
    {
        var size = target.sizeDelta * scale;
        if (target.sizeDelta.x <= 0 || target.sizeDelta.y <= 0)
        {
            size = defaultSizeDelta;
        }

        myRect.anchorMin = target.anchorMin;
        myRect.anchorMax = target.anchorMax;
        myRect.pivot = target.pivot;

        var originalMyParent = myRect.GetComponentInParent<Canvas>();

        if (changeParent)
        {
            var targetParent = target.GetComponentInParent<Canvas>();
            tutFocus.transform.SetParent(targetParent.transform);
            tutFocus.transform.localScale = Vector3.one;
            tutFocus.transform.localPosition = Vector3.zero;
        }

        await UniTask.DelayFrame(1);

        // Nếu target đang di chuyển hoặc cần follow, DOMove có thể không đủ.
        // Tuy nhiên TutFocus hiện tại chưa có LateUpdate follow.
        // Tạm thời để DOMove nhưng tăng tốc độ hoặc cho nó set trực tiếp nếu cần.

        myRect.DOMove(target.position, 0.3f).SetUpdate(true).OnComplete(() =>
        {
            if (target == null) return;
            myRect.position = target.position;

            if (changeParent && tutFocus != null && originalMyParent != null)
            {
                tutFocus.transform.SetParent(originalMyParent.transform);
                tutFocus.transform.localScale = Vector3.one;
                tutFocus.transform.localPosition = Vector3.zero;
            }
        });
        myRect.DOSizeDelta(size, 0.3f).SetUpdate(true);
    }

    public static void SetForFirst()
    {
        if (tutFocus == null) return;
        tutFocus.gameObject.SetActive(true);
        tutFocus.UpdatePositionDefault();

        var myRect = tutFocus.myRect;
        myRect.DOSizeDelta(Vector3.zero, 0.3f).SetUpdate(true);
        ;
    }

    public static void SetRectDefault()
    {
        var myRect = tutFocus.myRect;
        myRect.DOSizeDelta(Vector3.zero, 0.3f).SetUpdate(true);
        ;
    }

    public static void HideAll()
    {
        //Debug.Log("aaaaaaaaaaaaaaaa hide");
        HideFinger();
        HideTutFocus();
        //gameObject.SetActive(false);//AnhNT disable
    }

    public static void DoneAllTutorial()
    {
        foreach (var step in TutorialService.TutorialStepList)
        {
            SetTutorialStatus(step, TutorialStatus.Passed);
        }

        EventManager.EmitEvent(EventName.CheatDoneTut);
    }
}

public abstract class TutorialFactory : FactoryGeneric<TutorialStep, TutorialData>
{
    public static void Init()
    {
    }
}