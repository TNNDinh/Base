using System;
using DG.Tweening;
using UnityEngine;

namespace Game.Runtime
{
    public class Stopwatch : IStopwatch<Stopwatch>
    {
        private Action<Stopwatch> _actionOnStart;
        private Action<Stopwatch> _actionOnComplete;
        private Action<Stopwatch> _actionOnInterval;
        private Action<Stopwatch> _actionOnStop;
        private Action<Stopwatch> _actionOnKill;

        private Sequence _sequence;
        private bool _initialized;
        private int id;
        private float duration;
        private float interval;
        private float t;

        public Stopwatch()
        {
            ResetData();
            _sequence = DOTween.Sequence();
            _sequence.SetAutoKill(false);
            //  ThreadSpawner.Instance.AddStopWatch(this);
        }

        void InitActions()
        {
            _initialized = true;
            _actionOnStart = OnStart;
            _actionOnComplete = OnComplete;
            _actionOnInterval = OnInterval;
            _actionOnStop = OnStop;
            _actionOnKill = OnKill;

            _sequence.OnPlay(() => { _actionOnStart?.Invoke(this); })
                .OnComplete(() => { _actionOnComplete?.Invoke(this); })
                .OnPause(() => { _actionOnStop?.Invoke(this); })
                .OnUpdate(() =>
                {
                    if (t > 0) t -= Time.deltaTime;
                    else
                    {
                        t = interval;
                        _actionOnInterval?.Invoke(this);
                    }
                })
                .OnKill(() =>
                {
                    _actionOnKill?.Invoke(this);
                    ResetData();
                });
        }


        public Stopwatch SetDuration(float second)
        {
            duration = second;
            _sequence.PrependInterval(duration);
            return this;
        }

        public Stopwatch SetInterval(float second = 1)
        {
            if (second <= 0) second = 1;
            interval = second;
            return this;
        }


        public void Start()
        {
            if (!_initialized) InitActions();
            _sequence.Play();
        }

        public void Stop()
        {
            _sequence.Pause();
        }

        public void Restart()
        {
            if (!_initialized)Start();
            else
            {
                _sequence.Restart();
            }
        }

        public void Reset()
        {
            bool isplaying = IsRunning;
            Restart();
            if (!isplaying) Stop();
        }

        private void ResetData()
        {
            duration = 3;
            interval = 1;
            _initialized = false;
            _actionOnStart = null;
            _actionOnComplete = null;
            _actionOnInterval = null;
            _actionOnStop = null;
            _actionOnKill = null;
        }


        public int ID
        {
            get => id;
            set
            {
                id = value;
                _sequence.SetId(value);
            }
        }

        public bool IsRunning => _sequence.IsPlaying();
        public float Elapsed => _sequence.Elapsed();
        public event Action<Stopwatch> OnStart;
        public event Action<Stopwatch> OnComplete;
        public event Action<Stopwatch> OnInterval;
        public event Action<Stopwatch> OnStop;
        public event Action<Stopwatch> OnKill;
    }
}