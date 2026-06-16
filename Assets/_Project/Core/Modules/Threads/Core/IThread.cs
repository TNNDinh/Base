using System;

namespace Game.Runtime
{
    /// <summary>
    /// Khi khởi tạo 1 thread hãy khởi tạo theo thứ tự của [INDEXER] từ SetDuration -> OnKill
    /// </summary>
    public interface IThread
    {
        float Elapsed { get; }
        int ID { get; }
        bool Initialized { get; }

        #region INDEXER
        IThread SetDuration(float sec);
        IThread SetId(int value);
        event Action<IThread> OnStart;
        event Action<IThread> OnPlay;
        event Action<IThread> OnUpdate;
        event Action<IThread> OnComplete;
        event Action<IThread> OnPause;
        event Action<IThread> OnKill;

        #endregion


        void Play();
        void Pause();
        void Replay();
        //
        void Kill();
        void ResetData();

    }
    
    
    
  
}