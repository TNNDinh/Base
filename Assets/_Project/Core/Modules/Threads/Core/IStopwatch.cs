using System;

namespace Game.Runtime
{
    public interface IStopwatch<T> : IEventStopwatch<T>
    {
        int ID { get; set; }
        T SetDuration(float second);

        void Start();

        void Stop();

        void Restart();

        /// <summary>
        ///  chỉ reset thời gian
        /// - nếu đang stop thì ko chạy tiếp
        /// - nếu đang chạy thì chạy tiếp
        /// </summary>
        void Reset();

        T SetInterval(float second = 1);

        bool IsRunning { get; }


        float Elapsed { get; }
    }
}