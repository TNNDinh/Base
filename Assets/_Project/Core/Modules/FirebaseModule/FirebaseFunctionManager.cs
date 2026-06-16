using Firebase.Functions;

namespace Assets._Project.Core.Modules.FirebaseModule
{
    public static class FirebaseFunctionManager
    {
        public static FirebaseFunctions Function;
        static FirebaseFunctionManager()
        {
            Function = FirebaseFunctions.DefaultInstance;
        }
    }
}