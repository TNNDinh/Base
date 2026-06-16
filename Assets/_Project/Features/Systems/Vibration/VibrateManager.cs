using System;
using MergeTwo;
using UnityEngine;

namespace Assets.Scripts._2.BUS.Managers
{
    public static class VibrateManager
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private static AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        private static AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        private static AndroidJavaObject vibrator =
 currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
        private static AndroidJavaClass vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
#else
        private static AndroidJavaClass unityPlayer;
        private static AndroidJavaObject currentActivity;
        private static AndroidJavaObject vibrator;
        private static AndroidJavaClass vibrationEffectClass;
#endif

        /// <summary>
        /// Tạo rung với thời gian và cường độ tùy chỉnh
        /// </summary>
        /// <param name="milliseconds">Thời gian rung (milliseconds)</param>
        /// <param name="amplitude">Cường độ rung (0-255), mặc định là 255 (mạnh nhất)</param>
        public static void Vibrate(long milliseconds = 100, int amplitude = 255)
        {
            try
            {
                if (!PlayerDataManager.Settings.GetVibrate()) return;

                if (IsAndroid())
                {
                    vibrator.Call("vibrate", milliseconds);

                    //AnhNT disable (log đỏ firebase, VibrationEffect không có sẵn trên một số dòng máy)

                    //// Kiểm tra version Android (API 26+ yêu cầu cho VibrationEffect)
                    //using (var versionClass = new AndroidJavaClass("android.os.Build$VERSION"))
                    //{
                    //    int sdkVersion = versionClass.GetStatic<int>("SDK_INT");
                    //    if (sdkVersion >= 26) // Android Oreo (8.0) trở lên
                    //    {
                    //        // Tạo VibrationEffect
                    //        AndroidJavaObject vibrationEffect = vibrationEffectClass.CallStatic<AndroidJavaObject>(
                    //            "createOneShot",
                    //            milliseconds,
                    //            Mathf.Clamp(amplitude, 0, 255)
                    //        );
                    //        vibrator.Call("vibrate", vibrationEffect);
                    //    }
                    //    else
                    //    {
                    //        // Fallback cho các phiên bản Android cũ hơn
                    //        vibrator.Call("vibrate", milliseconds);
                    //    }
                    //}
                }
                else
                {
                    // Trên iOS hoặc platform khác, chỉ có thể rung mặc định
                    Taptic.Light();
                }
            }
            catch (Exception e)
            {
                //
            }
        }

        /// <summary>
        /// Tạo mẫu rung phức tạp với pattern
        /// </summary>
        /// <param name="pattern">Mảng thời gian rung/nghỉ (milliseconds)</param>
        /// <param name="amplitudes">Mảng cường độ tương ứng (0-255)</param>
        /// <param name="repeat">Số lần lặp (-1 để lặp vô hạn)</param>
        public static void VibratePattern(long[] pattern, int[] amplitudes, int repeat = 0)
        {
            if (!PlayerDataManager.Settings.GetVibrate() || pattern == null || amplitudes == null) return;
            if (pattern.Length != amplitudes.Length) return;

            if (IsAndroid())
            {
                using (var versionClass = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    int sdkVersion = versionClass.GetStatic<int>("SDK_INT");
                    if (sdkVersion >= 26)
                    {
                        AndroidJavaObject vibrationEffect = vibrationEffectClass.CallStatic<AndroidJavaObject>(
                            "createWaveform",
                            pattern,
                            amplitudes,
                            repeat
                        );
                        vibrator.Call("vibrate", vibrationEffect);
                    }
                    else
                    {
                        vibrator.Call("vibrate", pattern, repeat);
                    }
                }
            }
            else
            {
                Handheld.Vibrate();
            }
        }

        public static void Cancel()
        {
            if (IsAndroid())
            {
                vibrator.Call("cancel");
            }
        }

        public static bool IsAndroid()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }
    }
}


//using Assets.Scripts._2.BUS.PlayerData;
//using UnityEngine;

//namespace Assets.Scripts._2.BUS.Managers
//{
//    public static class VibrateManager
//    {
//#if UNITY_ANDROID && !UNITY_EDITOR
//    public static AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
//    public static AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
//    public static AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
//#else
//        public static AndroidJavaClass unityPlayer;
//        public static AndroidJavaObject currentActivity;
//        public static AndroidJavaObject vibrator;
//#endif

//        public static void Vibrate(long miliseconds = 10)
//        {
//            if (PlayerDataManager.Settings.GetVibrate())
//            {
//                if (IsAndroid())
//                {
//                    vibrator.Call("vibrate", miliseconds);
//                }
//                else
//                {
//                    Handheld.Vibrate();
//                }
//            }
//        }


//        public static void Cancel()
//        {
//            if (IsAndroid())
//            {
//                vibrator.Call("cancel");
//            }
//        }

//        public static bool IsAndroid()
//        {
//#if UNITY_ANDROID && !UNITY_EDITOR
//        return true;
//#else
//            return false;
//#endif
//        }
//    }
//}