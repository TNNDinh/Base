#if UNITY_IOS
using Cysharp.Threading.Tasks;
using Firebase.Auth;
using Firebase.Extensions;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._Project.Core.Modules.FirebaseModule
{
    internal static class FirebaseGameCenterLoginProvider
    {
        private static UnityAction _onSuccess;
        private static UnityAction _onFail;
        private static UniTaskCompletionSource<bool> _signInCompletionSource;

        internal static async UniTask SignIn(UnityAction onSuccess, UnityAction onFail, float timeoutSeconds)
        {
            if (FirebaseAuth.DefaultInstance.CurrentUser != null)
            {
                Debug.Log("User already signed in");
                onFail?.Invoke();
                return;
            }

            _onSuccess = onSuccess;
            _onFail = onFail;
            _signInCompletionSource = new UniTaskCompletionSource<bool>();

            Social.localUser.Authenticate(success =>
            {
                if (!success)
                {
                    Debug.LogWarning("Game Center authentication failed or canceled.");
                    _onFail?.Invoke();
                    _signInCompletionSource?.TrySetResult(false);
                    return;
                }

                GameCenterAuthProvider.GetCredentialAsync().ContinueWithOnMainThread(credentialTask =>
                {
                    if (credentialTask.IsFaulted || credentialTask.IsCanceled)
                    {
                        Debug.LogWarning("Game Center credential error: " + credentialTask.Exception);
                        _onFail?.Invoke();
                        _signInCompletionSource?.TrySetResult(false);
                        return;
                    }

                    FirebaseLoginManager.Auth.SignInWithCredentialAsync(credentialTask.Result)
                        .ContinueWithOnMainThread(OnFirebaseLogin);
                });
            });

            await FirebaseLoginProviderUtility.AwaitSignInWithTimeout(
                _signInCompletionSource,
                _onFail,
                timeoutSeconds,
                $"Game Center Sign-In timeout after {timeoutSeconds} seconds");
        }

        private static void OnFirebaseLogin(System.Threading.Tasks.Task<FirebaseUser> task)
        {
            FirebaseLoginProviderUtility.HandleFirebaseLoginResult(
                task,
                _onSuccess,
                _onFail,
                _signInCompletionSource,
                "Firebase login cancel",
                "Firebase login failed",
                "Firebase login success");
        }
    }
}
#endif
