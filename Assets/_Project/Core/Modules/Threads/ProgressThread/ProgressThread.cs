using Game.Runtime;
using Sirenix.OdinInspector;
using System;



public enum ThreadType
{
    ChangeTimeScale = 0,
    IgnoreTimeScale = 1,
}

public static class ProgressThreadLocation
{
    public const string LimitedPackHero = "LimitedPackHero";
    public const string LimitedPack = "LimitedPack";
    public const string LimitedPackLogin = "LimitedPackLogin";
    public const string LimitedPackWatchAds = "LimitedPackWatchAds";
    public const string LimitedPackGacha = "LimitedPackGacha";
    public const string LimitedPackOwnedCard = "LimitedPackOwnedCard";
    public const string TimeToNextDay = "TimeToNextDay";
    public const string TimeToNextWeek = "TimeToNextWeek";
    public const string TimeToNextMonth = "TimeToNextMonth";
}

[ShowInInspector]
public class ProgressThread
{
    [ShowInInspector] private IRepeatTimeline _spawnThread;
    private TimelineEvent _spawnEvent = new();
    [ShowInInspector] public ObservableFloat CooldownMax { get; } = new();
    [ShowInInspector] public ObservableFloat CooldownCurrent { get; } = new();

    public IProgress Adapter;

    [ShowInInspector] public object source;

    public float duration;
    private bool isInBattle;
    private Action callBackForLoop;

    public Action CallBackForLoop
    {
        set => callBackForLoop = value;
        get => callBackForLoop;
    }

    private Action callBackForMono;

    public Action CallBackForMono
    {
        set => callBackForMono = value;
        get => callBackForMono;
    }

    private Action callBackPerFrame;

    public Action CallBackPerFrame
    {
        set => callBackPerFrame = value;
        get => callBackPerFrame;
    }

    public ThreadType type;

    private Action callBack;

    public Action CallBack
    {
        set => callBack = value;
        get => callBack;
    }

    public ProgressThread()
    {
        _spawnEvent.callback += CallBack;

        Adapter = new AdaptedProgress
        {
            Current = CooldownCurrent,
            Max = CooldownMax,
        };

        InitEvent();
    }

    private void InitEvent()
    {
        if (isInBattle)
        {
            U.Instance.GameplayLifeCycleUpdate += UpdateObservable;
            U.Instance.GameplayLifeNextSceneClear += _ThreadDisposeForService;
        }
        else
            U.Instance.DontDestroyUpdate += UpdateObservable;
    }

    private void RemoveEvent()
    {
        if (isInBattle)
        {
            U.Instance.GameplayLifeCycleUpdate -= UpdateObservable;
            U.Instance.GameplayLifeCycleUpdate -= UpdateObservable;
        }
        else
            U.Instance.DontDestroyUpdate -= UpdateObservable;
    }

    public void LoadConfig(float seconds, float maxCoolDown, string source, bool isInBattle,
        ThreadType type = ThreadType.ChangeTimeScale,
        long startTime = -1, long endTime = -1)
    {
        this.isInBattle = isInBattle;
        this.source = source;
        this.type = type;
        duration = maxCoolDown;
        if (_spawnThread == null)
            if (isInBattle) _spawnThread = new RepeatTimelineInGame();
            else
            {
                _spawnThread = new RepeatTimeline();
            }

        _spawnThread.SetThreadType(type);
        _spawnEvent.seconds = seconds;

        CooldownMax.Value = duration;
        Adapter.StartTime = startTime;
        Adapter.EndTime = endTime;
    }


    public bool IsRunning()
    {
        return _spawnThread.IsRunning;
    }

    public void _ThreadStartForService()
    {
        if (duration < 0) return;

        _spawnThread.Start();
    }

    public void _ThreadRestartForService()
    {
        if (duration < 0) return;

        _spawnThread.Restart();
    }

    public void _ThreadStopForService()
    {
        _spawnThread.Stop();
    }

    public void _ThreadDisposeForService()
    {
        _spawnThread.Dispose();
        RemoveEvent();

#if UNITY_EDITOR
        ThreadService.threads?.Remove(this);
#endif
    }

    public void Reset()
    {
        _ThreadStopForService();
        _spawnThread.Reset();
    }

    public float GetTimeRemaining()
    {
        return CooldownMax.Value - CooldownCurrent.Value;
    }

    private void UpdateObservable()
    {
        if (_spawnThread.IsRunning)
        {
            CooldownCurrent.Value = _spawnThread.ElapsedSeconds;

            CallBackPerFrame?.Invoke();
            CallBackForMono?.Invoke();
            if (CooldownCurrent.Value >= CooldownMax.Value)
            {
                CallBack?.Invoke();
                CallBackForLoop?.Invoke();
            }
        }
    }

    public void SetMaxCooldown(float value)
    {
        CooldownMax.Value = value;
    }
}