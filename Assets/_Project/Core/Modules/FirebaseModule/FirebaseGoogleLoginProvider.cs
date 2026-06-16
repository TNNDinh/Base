using Cysharp.Threading.Tasks;
using Firebase.Auth;
using Firebase.Extensions;
#if GPG_LOGIN
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._Project.Core.Modules.FirebaseModule
{
    internal static class FirebaseGoogleLoginProvider
    {
#if GPG_LOGIN
        private static UnityAction _onSuccess;
        private static UnityAction _onFail;
        private static UniTaskCompletionSource<bool> _signInCompletionSource;
#endif

        internal static async UniTask SignIn(UnityAction onSuccess, UnityAction onFail, float timeoutSeconds)
        {
#if GPG_LOGIN
            Debug.Log("[LoginFlow][FirebaseGoogleLoginProvider.SignIn] Start.");
            if (FirebaseAuth.DefaultInstance.CurrentUser != null)
            {
                Debug.Log($"[LoginFlow][FirebaseGoogleLoginProvider.SignIn] Already signed in as {FirebaseAuth.DefaultInstance.CurrentUser.DisplayName}.");
                onFail?.Invoke();
                return;
            }

            _onSuccess = onSuccess;
            _onFail = onFail;
            _signInCompletionSource = new UniTaskCompletionSource<bool>();

            Debug.Log("[LoginFlow][FirebaseGoogleLoginProvider.SignIn] CurrentUser is null. Starting Play Games authentication.");
            PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);

            await FirebaseLoginProviderUtility.AwaitSignInWithTimeout(
                _signInCompletionSource,
                _onFail,
                timeoutSeconds,
                $"[LoginFlow][FirebaseGoogleLoginProvider.SignIn] Google Sign-In timeout after {timeoutSeconds} seconds");
#else
            Debug.LogWarning("[LoginFlow][FirebaseGoogleLoginProvider.SignIn] GPG_LOGIN is disabled. Sign-in will complete immediately.");
            await UniTask.CompletedTask;
#endif
        }

        internal static void Logout(UnityAction successAction)
        {
            FirebaseLoginProviderUtility.Logout(successAction);
        }

#if GPG_LOGIN
        private static void ProcessAuthentication(SignInStatus status)
        {
            Debug.Log($"[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Status={status}");
            if (status == SignInStatus.Success)
            {
                Debug.Log("[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Play Games sign-in success.");
                PlayGamesPlatform.Instance.RequestServerSideAccess(
                    false,
                    authCode =>
                    {
                        Debug.Log("[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Received server side access callback.");
                        if (string.IsNullOrEmpty(authCode))
                        {
                            Debug.LogWarning("[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Play Games server auth code is null or empty.");
                            TryFail();
                            return;
                        }

                        try
                        {
                            Debug.Log("[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Play Games auth code received.");
                            Credential credential = PlayGamesAuthProvider.GetCredential(authCode);
                            Debug.Log("[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Signing in to Firebase with credential.");
                            FirebaseLoginManager.Auth.SignInWithCredentialAsync(credential)
                                .ContinueWithOnMainThread(OnFirebaseLogin);
                        }
                        catch (Exception ex)
                        {
                            Debug.LogWarning("[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Failed to build Firebase credential from Play Games auth code: " + ex);
                            TryFail();
                        }
                    });
                return;
            }

            Debug.LogError($"[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Play Games sign-in failed. Status={status}");
            if (status == SignInStatus.Canceled)
                Debug.LogWarning("[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] User canceled or not signed in to Google Play.");
            else if (status == SignInStatus.InternalError)
                Debug.LogWarning("[LoginFlow][FirebaseGoogleLoginProvider.ProcessAuthentication] Internal error - check SHA-1/OAuth configuration.");

            TryFail();
        }

        private static void OnFirebaseLogin(System.Threading.Tasks.Task<FirebaseUser> task)
        {
            Debug.Log("[LoginFlow][FirebaseGoogleLoginProvider.OnFirebaseLogin] Firebase credential task completed.");
            FirebaseLoginProviderUtility.HandleFirebaseLoginResult(
                task,
                _onSuccess,
                _onFail,
                _signInCompletionSource,
                "[LoginFlow][FirebaseGoogleLoginProvider.OnFirebaseLogin] Firebase login canceled.",
                "[LoginFlow][FirebaseGoogleLoginProvider.OnFirebaseLogin] Firebase login failed",
                "[LoginFlow][FirebaseGoogleLoginProvider.OnFirebaseLogin] Firebase login success");
        }

        private static void TryFail()
        {
            Debug.LogWarning("[LoginFlow][FirebaseGoogleLoginProvider.TryFail] Triggering login failure path.");
            if (_signInCompletionSource == null || _signInCompletionSource.TrySetResult(false))
                _onFail?.Invoke();
        }
#endif
    }
}
