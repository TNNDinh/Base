using Cysharp.Threading.Tasks;
using Firebase.Auth;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._Project.Core.Modules.FirebaseModule
{
    internal static class FirebaseLoginProviderUtility
    {
        internal static void HandleFirebaseLoginResult(
            Task<FirebaseUser> task,
            UnityAction onSuccess,
            UnityAction onFail,
            UniTaskCompletionSource<bool> completionSource,
            string canceledLog,
            string failedLog,
            string successLog)
        {
            Debug.Log("[LoginFlow][FirebaseLoginProviderUtility.HandleFirebaseLoginResult] Evaluating Firebase auth task result.");
            if (task.IsCanceled)
            {
                Debug.Log(canceledLog);
                if (completionSource == null || completionSource.TrySetResult(false))
                    onFail?.Invoke();
                return;
            }

            if (task.IsFaulted)
            {
                Debug.Log(task.Exception == null ? failedLog : $"{failedLog}: {task.Exception}");
                if (completionSource == null || completionSource.TrySetResult(false))
                    onFail?.Invoke();
                return;
            }

            Debug.Log(successLog);
            if (completionSource == null || completionSource.TrySetResult(true))
            {
                Debug.Log("[LoginFlow][FirebaseLoginProviderUtility.HandleFirebaseLoginResult] Refresh current user and invoke success callback.");
                FirebaseLoginManager.RefreshCurrentUser();
                onSuccess?.Invoke();
            }
        }

        internal static async UniTask AwaitSignInWithTimeout(
            UniTaskCompletionSource<bool> completionSource,
            UnityAction onFail,
            float timeoutSeconds,
            string timeoutLog)
        {
            Debug.Log("[LoginFlow][FirebaseLoginProviderUtility.AwaitSignInWithTimeout] Waiting for sign-in or timeout.");
            var timeoutTask = UniTask.Delay(System.TimeSpan.FromSeconds(timeoutSeconds));
            var signInTask = completionSource.Task;
            var (hasSignInCompleted, _) = await UniTask.WhenAny(signInTask, timeoutTask);

            if (!hasSignInCompleted)
            {
                Debug.LogWarning(timeoutLog);
                if (completionSource == null || completionSource.TrySetResult(false))
                    onFail?.Invoke();
                return;
            }

            Debug.Log("[LoginFlow][FirebaseLoginProviderUtility.AwaitSignInWithTimeout] Sign-in completed before timeout.");
        }

        internal static void Logout(UnityAction successAction)
        {
            Debug.Log("[LoginFlow][FirebaseLoginProviderUtility.Logout] Sign out current Firebase user.");
            FirebaseLoginManager.Auth.SignOut();
            FirebaseLoginManager.RefreshCurrentUser();
            successAction?.Invoke();
        }
    }
}
