using System;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public class RepeatTimeline : IRepeatTimeline
{
    private float _previousElapsed;
    private float _elapsedSeconds;


    public ThreadType type;
    public TimeSpan Elapsed => TimeSpan.FromMilliseconds(ElapsedMilliseconds);
    [ShowInInspector] public float ElapsedMilliseconds => _elapsedSeconds * TimeDefine.MillisecondsPerSecond;
    [ShowInInspector] public float ElapsedSeconds => _elapsedSeconds;


    private bool _isRunning;

    [ShowInInspector]
    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (_isRunning == value) return;
            _isRunning = value;

            if (_isRunning)
            {
                U.Instance.DontDestroyUpdate += OnUpdate;
            }
            else
            {
                U.Instance.DontDestroyUpdate -= OnUpdate;
            }
        }
    }


    public void Start() => IsRunning = true;

    public void Stop() => IsRunning = false;

    public void Restart()
    {
        Reset();
        Start();
    }

    public void Reset() => _elapsedSeconds = default;


    [ShowInInspector] private TimelineEvent _event;
    public void SetEvent(TimelineEvent @event) => _event = @event;


    private void OnUpdate()
    {
        if (!IsRunning) return;

        _previousElapsed = _elapsedSeconds;
        var deltaTime = Time.deltaTime;
        _elapsedSeconds += deltaTime;


        if (_event is null) return;

        var repeatRate = _event.seconds;


        const int oneRepeat = 1;

        var repeatCycle = (int) (_elapsedSeconds / repeatRate);
        var passedRepeats = repeatCycle > oneRepeat;

        if (passedRepeats)
        {
            var surplusCycle = repeatCycle - oneRepeat;
            var surplusSeconds = surplusCycle * repeatRate;

            _previousElapsed -= surplusSeconds;
            _elapsedSeconds -= surplusSeconds;
        }


        var isRepeat = repeatRate > _previousElapsed && repeatRate <= _elapsedSeconds;

        if (isRepeat)
        {
            _event.callback?.Invoke();

            _previousElapsed -= repeatRate;
            _elapsedSeconds -= repeatRate;
        }
    }

    public void Dispose()
    {
        IsRunning = false;
        _event = null;
    }

    public void SetThreadType(ThreadType type)
    {
        this.type = type;
    }
}

[Serializable]
public class RepeatTimelineInGame : IRepeatTimeline
{
    private float _previousElapsed;
    private float _elapsedSeconds;


    public ThreadType type;
    public TimeSpan Elapsed => TimeSpan.FromMilliseconds(ElapsedMilliseconds);
    [ShowInInspector] public float ElapsedMilliseconds => _elapsedSeconds * TimeDefine.MillisecondsPerSecond;
    [ShowInInspector] public float ElapsedSeconds => _elapsedSeconds;


    private bool _isRunning;

    [ShowInInspector]
    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (_isRunning == value) return;
            _isRunning = value;

            if (_isRunning)
            {
                U.Instance.GameplayLifeCycleUpdate += OnUpdate;
            }
            else
            {
                U.Instance.GameplayLifeCycleUpdate -= OnUpdate;
            }
        }
    }


    public void Start() => IsRunning = true;

    public void Stop() => IsRunning = false;

    public void Restart()
    {
        Reset();
        Start();
    }

    public void Reset() => _elapsedSeconds = default;


    [ShowInInspector] private TimelineEvent _event;
    public void SetEvent(TimelineEvent @event) => _event = @event;


    private void OnUpdate()
    {
        if (!IsRunning) return;

        _previousElapsed = _elapsedSeconds;
        var deltaTime = Time.deltaTime;
        _elapsedSeconds += deltaTime;


        if (_event is null) return;

        var repeatRate = _event.seconds;


        const int oneRepeat = 1;

        var repeatCycle = (int) (_elapsedSeconds / repeatRate);
        var passedRepeats = repeatCycle > oneRepeat;

        if (passedRepeats)
        {
            var surplusCycle = repeatCycle - oneRepeat;
            var surplusSeconds = surplusCycle * repeatRate;

            _previousElapsed -= surplusSeconds;
            _elapsedSeconds -= surplusSeconds;
        }


        var isRepeat = repeatRate > _previousElapsed && repeatRate <= _elapsedSeconds;

        if (isRepeat)
        {
            _event.callback?.Invoke();

            _previousElapsed -= repeatRate;
            _elapsedSeconds -= repeatRate;
        }
    }

    public void Dispose()
    {
        IsRunning = false;
        _event = null;
    }

    public void SetThreadType(ThreadType type)
    {
        this.type = type;
    }
}


public interface IRepeatTimeline : IStopwatch, IRepeatEventTimeline, IDisposable, ISetThreadType
{
}

public interface IRepeatEventTimeline
{
    void SetEvent(TimelineEvent @event);
}

public interface ISetThreadType
{
    void SetThreadType(ThreadType type);
}