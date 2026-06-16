// using System;
// using System.Collections;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using Assets.Scripts._4.CORE.Frameworks;
// using Firebase;
// using Firebase.Extensions;
// using Firebase.RemoteConfig;
// using TigerForge;
// using UnityEngine;
//
// public class FirebaseTracking : Singleton<FirebaseTracking>
// {
//     public void InitFirebase()
//     {
//         FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
//         {
//             //var app = FirebaseApp.DefaultInstance;
//             
//             InitRemoteConfig();
//         });
//     }
//     
//      #region Remote Config
//
//     private void InitRemoteConfig()
//     {
// #if UNITY_EDITOR
//         var configSettings = new ConfigSettings
//         {
//             MinimumFetchInternalInMilliseconds = 0
//         };
//         FirebaseRemoteConfig.DefaultInstance.SetConfigSettingsAsync(configSettings).ContinueWithOnMainThread(task1 =>
//         {
// #endif
//             Debug.Log("start InitData RemoteConfig");
//             Dictionary<string, object> defaults =
//                 new Dictionary<string, object>();
//
//             FirebaseRemoteConfig.DefaultInstance.SetDefaultsAsync(defaults)
//                 .ContinueWithOnMainThread(task => { FetchDataAsync(); });
//
// #if UNITY_EDITOR
//         });
// #endif
//     }
//
//     private void FetchDataAsync()
//     {
//         Debug.Log("Set Default finish");
//         System.Threading.Tasks.Task fetchTask =
//             Firebase.RemoteConfig.FirebaseRemoteConfig.DefaultInstance.FetchAsync(
//                 TimeSpan.Zero).ContinueWithOnMainThread(FetchComplete);
//         FirebaseRemoteConfig.DefaultInstance.FetchAndActivateAsync().ContinueWithOnMainThread(task => { });
//     }
//
//     void FetchComplete(Task fetchTask)
//     {
//         if (fetchTask.IsCanceled)
//         {
//             Debug.Log("Fetch canceled.");
//         }
//         else if (fetchTask.IsFaulted)
//         {
//             Debug.Log("Fetch encountered an error.");
//         }
//         else if (fetchTask.IsCompleted)
//         {
//             Debug.Log("Fetch completed successfully!");
//         }
//
//         var info = Firebase.RemoteConfig.FirebaseRemoteConfig.DefaultInstance.Info;
//         switch (info.LastFetchStatus)
//         {
//             case Firebase.RemoteConfig.LastFetchStatus.Success:
//                 Firebase.RemoteConfig.FirebaseRemoteConfig.DefaultInstance.ActivateAsync().ContinueWithOnMainThread(
//                     task =>
//                     {
//                         Debug.Log($"Remote data loaded and ready (last fetch time {info.FetchTime}).");
//                         var values = FirebaseRemoteConfig.DefaultInstance.AllValues;
//
//                         // if (Application.platform == RuntimePlatform.Android)
//                         // {
//                         //     appVersionRemote = GameManager.IsPremium
//                         //         ? values["app_version_premium"].StringValue
//                         //         : values["app_version"].StringValue;
//                         // }
//                         // else
//                         // {
//                         //     appVersionRemote = values["app_version_ios"].StringValue;
//                         // }
//
//                         EventManager.EmitEvent(EventName.InitFirebaseSuccess);
//                     });
//
//                 break;
//             case Firebase.RemoteConfig.LastFetchStatus.Failure:
//                 switch (info.LastFetchFailureReason)
//                 {
//                     case Firebase.RemoteConfig.FetchFailureReason.Error:
//                         Debug.Log("Fetch failed for unknown reason");
//                         break;
//                     case Firebase.RemoteConfig.FetchFailureReason.Throttled:
//                         Debug.Log("Fetch throttled until " + info.ThrottledEndTime);
//                         break;
//                 }
//
//                 break;
//             case Firebase.RemoteConfig.LastFetchStatus.Pending:
//                 Debug.Log("Latest Fetch call still pending.");
//                 break;
//         }
//     }
//
//     #endregion
// }
