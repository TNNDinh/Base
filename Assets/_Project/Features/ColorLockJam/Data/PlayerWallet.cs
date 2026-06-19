namespace ColorLockJam
{
    /// <summary>DataPlayer module for coin + life. Access via <c>PlayerDataManager.Wallet</c>.</summary>
    public class PlayerWallet : DataPlayerBaseGeneric<PlayerWalletData>
    {
        protected override void SetupDefaultData()
        {
            dataBase.coin = CljConstants.START_COIN;
            dataBase.life = CljConstants.START_LIFE;
            dataBase.lastLifeRegenTime = 0;
        }

        public long Coin => dataBase?.coin ?? 0;
        public int Life => dataBase?.life ?? 0;
    }
}
