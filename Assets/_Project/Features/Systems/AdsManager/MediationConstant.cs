public class MediationConstant
{
    public static class IronSource
    {
        private const string AndroidKey = "24fa0a24d";
        private const string IosKey = "24fd2f94d";

        private const string AndroidRewardedVideoAdUnitId = "fnx7lp3nivrz3a7i";
        private const string IosRewardedVideoAdUnitId = "xzzszkwbahrqk26q";
        
        public static string GetSdkKey()
        {
#if UNITY_IPHONE || UNITY_IOS 
            return IosKey;
#endif
            return AndroidKey;
        }

        public static string GetRewardedVideoAdUnitId()
        {
#if UNITY_IPHONE || UNITY_IOS 
            return IosRewardedVideoAdUnitId;
#endif
            return AndroidRewardedVideoAdUnitId;
        }
    }

    public static class Max
    {
        public const string SdkKey = "T9TX5hxd0rHDp1g2ap_AfrQBBCRsQllol44sxD3u3zS5S2R8WclbfCvmVH0PRrL9tDb54oKUWA1D1q5ccTcaP";
        public const string BannerStringId = "";
        public const string InterstitialStringId = "";
        public const string RewardedStringId = "37b36cabf0be97e4";
    }
}
