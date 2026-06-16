public static class AdsPlacement
{
    public const string DailyReward = "daily_reward";
    public const string BuyCurrency = "buy_currency";
    public const string LuckySpin = "lucky_spin";
    public const string VideoBonuses = "video_bonuses";

    // Shop rewarded ads — placement = ShopPrefix + packName
    public const string ShopPrefix = "shop_";

    public static string Shop(string packName) => ShopPrefix + packName;
}
