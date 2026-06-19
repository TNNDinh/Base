using Assets.Scripts._4.CORE.GameSystems;
using TigerForge;

namespace ColorLockJam
{
    /// <summary>
    /// Coin + life economy. Life regenerates 1 per <see cref="CljConstants.LIFE_REGEN_SECONDS"/> up to MAX_LIFE,
    /// computed lazily from <see cref="PlayerWalletData.lastLifeRegenTime"/> using TimeManager (not DateTime.Now).
    /// </summary>
    public static class CurrencyService
    {
        private static PlayerWallet Wallet => DataPlayer.GetModule<PlayerWallet>();

        #region Coin

        public static long GetCoin()
        {
            return Wallet.dataBase.coin;
        }

        public static bool IsEnoughCoin(long amount)
        {
            return Wallet.dataBase.coin >= amount;
        }

        public static void AddCoin(long amount)
        {
            if (amount <= 0) return;
            Wallet.dataBase.coin += amount;
            Wallet.Save();
            EventManager.EmitEvent(EventName.CljCoinChanged);
        }

        /// <summary>Spend coin. Returns false (no change) if insufficient.</summary>
        public static bool SpendCoin(long amount)
        {
            if (amount <= 0) return true;
            if (Wallet.dataBase.coin < amount) return false;
            Wallet.dataBase.coin -= amount;
            Wallet.Save();
            EventManager.EmitEvent(EventName.CljCoinChanged);
            return true;
        }

        #endregion

        #region Life

        /// <summary>Current life after applying any pending regeneration.</summary>
        public static int GetLife()
        {
            ApplyRegenInternal();
            return Wallet.dataBase.life;
        }

        public static bool IsMaxLife()
        {
            return GetLife() >= CljConstants.MAX_LIFE;
        }

        /// <summary>Seconds until the next life regenerates, or 0 if life is full.</summary>
        public static long SecondsToNextLife()
        {
            ApplyRegenInternal();
            if (Wallet.dataBase.life >= CljConstants.MAX_LIFE) return 0;
            var elapsed = TimeManager.GetNow() - Wallet.dataBase.lastLifeRegenTime;
            var remaining = CljConstants.LIFE_REGEN_SECONDS - elapsed;
            return remaining < 0 ? 0 : remaining;
        }

        public static bool TrySpendLife()
        {
            ApplyRegenInternal();
            if (Wallet.dataBase.life <= 0) return false;

            // Starting the regen timer the moment we drop below max.
            if (Wallet.dataBase.life == CljConstants.MAX_LIFE)
            {
                Wallet.dataBase.lastLifeRegenTime = TimeManager.GetNow();
            }

            Wallet.dataBase.life--;
            Wallet.Save();
            EventManager.EmitEvent(EventName.CljLifeChanged);
            return true;
        }

        public static void AddLife(int amount)
        {
            if (amount <= 0) return;
            Wallet.dataBase.life = System.Math.Min(CljConstants.MAX_LIFE, Wallet.dataBase.life + amount);
            Wallet.Save();
            EventManager.EmitEvent(EventName.CljLifeChanged);
        }

        /// <summary>Reward coin for clearing a level.</summary>
        public static void RewardLevelClear()
        {
            AddCoin(CljConstants.COIN_PER_LEVEL);
        }

        private static void ApplyRegenInternal()
        {
            var data = Wallet.dataBase;
            if (data.life >= CljConstants.MAX_LIFE) return;

            var now = TimeManager.GetNow();
            if (data.lastLifeRegenTime <= 0)
            {
                data.lastLifeRegenTime = now;
                return;
            }

            var elapsed = now - data.lastLifeRegenTime;
            if (elapsed < CljConstants.LIFE_REGEN_SECONDS) return;

            var regened = (int)(elapsed / CljConstants.LIFE_REGEN_SECONDS);
            var newLife = data.life + regened;
            if (newLife >= CljConstants.MAX_LIFE)
            {
                data.life = CljConstants.MAX_LIFE;
                data.lastLifeRegenTime = 0;
            }
            else
            {
                data.life = newLife;
                data.lastLifeRegenTime += (long)regened * CljConstants.LIFE_REGEN_SECONDS;
            }

            Wallet.Save();
            EventManager.EmitEvent(EventName.CljLifeChanged);
        }

        #endregion
    }
}
