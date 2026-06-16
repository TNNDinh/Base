#if UNITY_IOS
using AppleAuth;
using AppleAuth.Enums;
using AppleAuth.Extensions;
using AppleAuth.Interfaces;
using AppleAuth.Native;
using Cysharp.Threading.Tasks;
using Firebase.Auth;
using Firebase.Extensions;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._Project.Core.Modules.FirebaseModule
{
    internal static class FirebaseAppleLoginProvider
    {
        private const string APPLE_USER_ID_KEY = "AppleUserId";

        private static IAppleAuthManager _appleAuthManager;
        private static UniTaskCompletionSource<bool> _appleSignInCompletionSource;
        private static UnityAction _appleOnSuccess;
        private static UnityAction _appleOnFail;

        internal static void Initialize()
        {
            if (_appleAuthManager != null)
            {
                Debug.LogWarning("AppleAuthManager already initialized.");
                return;
            }

            if (!AppleAuthManager.IsCurrentPlatformSupported)
            {
                Debug.LogWarning("Sign In With Apple is not supported on this platform.");
                return;
            }

            var deserializer = new PayloadDeserializer();
            _appleAuthManager = new AppleAuthManager(deserializer);
            Debug.Log("AppleAuthManager initialized successfully.");
        }

        internal static void Tick()
        {
            _appleAuthManager?.Update();
        }

        internal static void CheckInit()
        {
            Debug.LogWarning("Checking Apple initialization.");
            if (_appleAuthManager == null)
            {
                Debug.LogWarning("_appleAuthManager is null. Call InitAppleAuthManager() first.");
                return;
            }

            _appleAuthManager.SetCredentialsRevokedCallback(result =>
            {
                Debug.LogWarning("Received revoked callback: " + result);
                PlayerPrefs.DeleteKey(APPLE_USER_ID_KEY);
            });

            if (PlayerPrefs.HasKey(APPLE_USER_ID_KEY))
            {
                var storedAppleUserId = PlayerPrefs.GetString(APPLE_USER_ID_KEY);
                CheckCredentialStatusForUserId(storedAppleUserId);
            }
        }

        internal static async UniTask SignIn(UnityAction onSuccess, UnityAction onFail, float timeoutSeconds)
        {
            if (FirebaseAuth.DefaultInstance.CurrentUser != null)
            {
                Debug.Log("User already signed in");
                onFail?.Invoke();
                return;
            }

            if (_appleAuthManager == null)
            {
                Debug.LogWarning("Apple Auth Manager is null. Call InitAppleAuthManager() first.");
                onFail?.Invoke();
                return;
            }

            _appleOnSuccess = onSuccess;
            _appleOnFail = onFail;
            _appleSignInCompletionSource = new UniTaskCompletionSource<bool>();

            var loginArgs = new AppleAuthLoginArgs(LoginOptions.IncludeEmail | LoginOptions.IncludeFullName);
            _appleAuthManager.LoginWithAppleId(
                loginArgs,
                credential =>
                {
                    PlayerPrefs.SetString(APPLE_USER_ID_KEY, credential.User);
                    SetupAppleDataSync(credential.User, credential);
                },
                error =>
                {
                    var authorizationErrorCode = error.GetAuthorizationErrorCode();
                    Debug.LogWarning("Sign in with Apple failed: " + authorizationErrorCode + " " + error);
                    _appleOnFail?.Invoke();
                    _appleSignInCompletionSource?.TrySetResult(false);
                });

            await FirebaseLoginProviderUtility.AwaitSignInWithTimeout(
                _appleSignInCompletionSource,
                _appleOnFail,
                timeoutSeconds,
                $"Apple Sign-In timeout after {timeoutSeconds} seconds");
        }

        internal static void Logout(UnityAction successAction)
        {
            FirebaseLoginProviderUtility.Logout(successAction);
        }

        private static void CheckCredentialStatusForUserId(string appleUserId)
        {
            _appleAuthManager.GetCredentialState(
                appleUserId,
                state =>
                {
                    switch (state)
                    {
                        case CredentialState.Authorized:
                            return;

                        case CredentialState.Revoked:
                            Debug.LogWarning("Apple credential revoked.");
                            break;

                        case CredentialState.NotFound:
                            Debug.LogWarning("Apple credential not found.");
                            PlayerPrefs.DeleteKey(APPLE_USER_ID_KEY);
                            return;
                    }
                },
                error =>
                {
                    var authorizationErrorCode = error.GetAuthorizationErrorCode();
                    Debug.LogWarning("Error getting Apple credential state: " + authorizationErrorCode + " " + error);
                });
        }

        private static void SetupAppleDataSync(string appleUserId, ICredential receivedCredential)
        {
            if (receivedCredential == null)
            {
                Debug.Log("No credentials received for Apple user: " + appleUserId);
                _appleOnFail?.Invoke();
                _appleSignInCompletionSource?.TrySetResult(false);
                return;
            }

            if (receivedCredential is IAppleIDCredential appleID)
            {
                var identityToken = Encoding.UTF8.GetString(appleID.IdentityToken, 0, appleID.IdentityToken.Length);
                SignInAppleFirebaseSync(identityToken, Nonce.GenerateNonce(256));
            }
            else
            {
                _appleOnFail?.Invoke();
                _appleSignInCompletionSource?.TrySetResult(false);
                Debug.LogWarning("Credential is not an IAppleIDCredential.");
            }
        }

        private static void SignInAppleFirebaseSync(string appleIdToken, string rawNonce)
        {
            Credential credential = OAuthProvider.GetCredential("apple.com", appleIdToken, rawNonce, null);
            FirebaseLoginManager.Auth.SignInWithCredentialAsync(credential)
                .ContinueWithOnMainThread(OnAppleFirebaseLogin);
        }

        private static void OnAppleFirebaseLogin(System.Threading.Tasks.Task<FirebaseUser> task)
        {
            FirebaseLoginProviderUtility.HandleFirebaseLoginResult(
                task,
                _appleOnSuccess,
                _appleOnFail,
                _appleSignInCompletionSource,
                "Apple Firebase login canceled.",
                "Apple Firebase login failed",
                "Apple Firebase login success.");
        }
    }
}
#endif
