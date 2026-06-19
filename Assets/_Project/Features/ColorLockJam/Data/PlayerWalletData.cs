namespace ColorLockJam
{
    /// <summary>Persisted wallet: coin balance, current life, and last life-regen timestamp (epoch seconds).</summary>
    public class PlayerWalletData : DataBase
    {
        public long coin;
        public int life;
        public long lastLifeRegenTime;
    }
}
