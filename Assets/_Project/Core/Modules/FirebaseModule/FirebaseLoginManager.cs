using Cysharp.Threading.Tasks;
using Firebase.Auth;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._Project.Core.Modules.FirebaseModule
{
    /// <summary>
    /// Static facade for Firebase Authentication and third-party login providers.
    /// </summary>
    public static class FirebaseLoginManager
    {
        private const float SIGN_IN_TIMEOUT_SECONDS = 30f;

        private static FirebaseAuth _firebaseAuth;
        private static FirebaseUser _firebaseUser;

        static FirebaseLoginManager()
        {
            _firebaseAuth = FirebaseAuth.DefaultInstance;
            _firebaseUser = FirebaseAuth.DefaultInstance.CurrentUser;
        }

        internal static FirebaseAuth Auth => _firebaseAuth;
        /// <summary>
        /// Gets the currently authenticated Firebase user.
        /// </summary>
        /// <returns>The FirebaseUser object if authenticated, otherwise null.</returns>
        public static FirebaseUser GetUserData() => _firebaseUser;

        internal static void RefreshCurrentUser()
        {
            Debug.Log("[LoginFlow][FirebaseLoginManager] RefreshCurrentUser.");
            _firebaseAuth = FirebaseAuth.DefaultInstance;
            _firebaseUser = FirebaseAuth.DefaultInstance.CurrentUser;
            Debug.Log($"[LoginFlow][FirebaseLoginManager] CurrentUser after refresh: {(_firebaseUser != null ? _firebaseUser.UserId : "null")}");
        }

        public static UniTask SignInWithGoogle(UnityAction onSuccess, UnityAction onFail, float timeoutSeconds = SIGN_IN_TIMEOUT_SECONDS)
        {
            Debug.Log($"[LoginFlow][FirebaseLoginManager] SignInWithGoogle called. timeoutSeconds={timeoutSeconds}");
            return FirebaseGoogleLoginProvider.SignIn(onSuccess, onFail, timeoutSeconds);
        }

        public static void OnGoogleLogout(UnityAction successAction)
        {
            Debug.Log("[LoginFlow][FirebaseLoginManager] OnGoogleLogout called.");
            FirebaseGoogleLoginProvider.Logout(successAction);
        }

#if UNITY_IOS
        public static UniTask SignInWithGameCenter(UnityAction onSuccess, UnityAction onFail, float timeoutSeconds = SIGN_IN_TIMEOUT_SECONDS)
            => FirebaseGameCenterLoginProvider.SignIn(onSuccess, onFail, timeoutSeconds);

        public static void InitAppleAuthManager()
            => FirebaseAppleLoginProvider.Initialize();

        public static void TickAppleAuthManager()
            => FirebaseAppleLoginProvider.Tick();

        public static void CheckInitApple()
            => FirebaseAppleLoginProvider.CheckInit();

        public static UniTask SignInWithApple(UnityAction onSuccess, UnityAction onFail, float timeoutSeconds = SIGN_IN_TIMEOUT_SECONDS)
            => FirebaseAppleLoginProvider.SignIn(onSuccess, onFail, timeoutSeconds);

        public static void OnAppleLogout(UnityAction successAction)
            => FirebaseAppleLoginProvider.Logout(successAction);
#endif
    }
}
