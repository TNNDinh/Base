using System;
using DG.Tweening;

namespace Game.Runtime
{
    /// <summary>
    /// - 25.07.2022
    /// - Class này chịu trách nhiệm chạy các task song song với main thread của Unity
    /// - Hiện tại do thời gian của dự án có hạn(đây chưa phải cách tốt nhất) nên mình dùng tạm Sequence của Dotween(thứ mà Dotween dùng để chạy các Tween song song)
    /// - Vì thế nên class này kế thừa IThread, có thể sau này ta sẽ dùng 1 cách khác, nhưng cơ bản vẫn cần phải có những APIs mà IThread đang cung cấp
    /// </summary>
    public class ThreadBase : IThread
    {
        protected int id;
        protected float duration;
        protected bool initialized;
        protected Sequence _sequence;

        public IThread SetId(int value)
        {
            id = value;
            _sequence.SetId(id);
            return this;
        }

        public event Action<IThread> OnStart;
        public event Action<IThread> OnPlay;
        public event Action<IThread> OnUpdate;
        public event Action<IThread> OnComplete;
        public event Action<IThread> OnPause;
        public event Action<IThread> OnKill;


        private Action<IThread> onStart;
        private Action<IThread> onPlay;
        private Action<IThread> onUpdate;
        private Action<IThread> onComplete;
        private Action<IThread> onPause;
        private Action<IThread> onKill;

        public ThreadBase()
        {
            _sequence = null;
            _sequence = DOTween.Sequence();
            initialized = false;
            // _sequence.SetRelative();
            _sequence.SetAutoKill(false);
            _sequence.OnRewind(() => { OnStart?.Invoke(this); });
        }


        public float Elapsed => _sequence.Elapsed();
        public int ID => id;
        public bool Initialized => initialized;

        private void InitNew()
        {
            onStart = OnStart;
            onPlay = OnPlay;
            onUpdate = OnUpdate;
            onComplete = OnComplete;
            onPause = OnPause;
            onKill = OnKill;
            _sequence.OnStart(() => { onStart?.Invoke(this); })
                .OnPlay(() => { onPlay?.Invoke(this); })
                .OnUpdate(() => { onUpdate?.Invoke(this); })
                .OnComplete(() => { onComplete?.Invoke(this); })
                .OnPause(() => { onPause?.Invoke(this); })
                .OnKill(() =>
                {
                    onKill?.Invoke(this);
                    ResetActions();
                });

            initialized = true;
        }

        public IThread SetDuration(float sec)
        {
            duration = sec;
            _sequence.PrependInterval(duration);
            return this;
        }

        public void Play()
        {
            if (!initialized) InitNew();
            _sequence.Play();
        }

        public void Kill()
        {
            DOTween.Kill(ID);
            // _sequence.Kill();
        }

        public void Pause()
        {
            _sequence.Pause();
        }

        public void Replay()
        {
            _sequence.Restart();
        }

        public void ResetData()
        {
            if (_sequence.IsPlaying()) _sequence.Kill();
            ResetActions();
            InitNew();
        }

        private void ResetActions()
        {
            duration = 0;
            onStart = null;
            onPlay = null;
            onUpdate = null;
            onComplete = null;
            onPause = null;
            onKill = null;
        }
    }
}