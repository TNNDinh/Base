using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

    [Serializable]
    public class LinearTimeline : ILinearTimeline
    {
        private float _previousElapsed;
        private float _elapsedSeconds;

        private ThreadType type;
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

                if (_isRunning) U.Instance.DontDestroyUpdate += OnUpdate;
                else U.Instance.DontDestroyUpdate -= OnUpdate;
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


        [ShowInInspector] private readonly List<TimelineEvent> _events = new();

        public bool AddEvent(TimelineEvent @event)
        {
            if (_events.Contains(@event)) return false;

            _events.Add(@event);
            return true;
        }

        public bool RemoveEvent(TimelineEvent @event)
        {
            return _events.Remove(@event);
        }


        private void OnUpdate()
        {
            if (!IsRunning) return;

            _previousElapsed = _elapsedSeconds;
            var deltaTime = Time.deltaTime;
            _elapsedSeconds += deltaTime;

            try
            {
                foreach (var @event in _events)
                {
                    var atSeconds = @event.seconds;

                    var isComplete = atSeconds > _previousElapsed && atSeconds <= _elapsedSeconds;
                    if (isComplete) @event.callback?.Invoke();
                }
            }
            catch (InvalidOperationException)
            {
                Debug.LogWarning("Invalid Operation Exception: Events was destroy when running");
            }
        }

        public void Dispose()
        {
            IsRunning = false;
            _events.Clear();
        }

        public void SetThreadType(ThreadType type)
        {
            this.type = type;
        }
    }

    [Serializable]
    public class TimelineEvent
    {
        public float seconds;
        public Action callback;
    }

    public interface IStopwatch
    {
        TimeSpan Elapsed { get; }
        float ElapsedSeconds { get; }
        float ElapsedMilliseconds { get; }
        bool IsRunning { get; }

        void Start();
        void Stop();
        void Restart();
        void Reset();
    }

    public interface IMultiEventTimeline
    {
        bool AddEvent(TimelineEvent @event);
        bool RemoveEvent(TimelineEvent @event);
    }

    public interface ILinearTimeline : IStopwatch, IMultiEventTimeline, IDisposable, ISetThreadType
    {
    }

    public static class TimeDefine
    {
        public const int MillisecondsPerSecond = 1000;
    }