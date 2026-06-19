using TigerForge;

namespace ColorLockJam
{
    /// <summary>
    /// Booster inventory, 3-state resolution (Locked/Usable/NeedBuy), and purchase.
    /// Freeze/Unlock gate on progression feature unlock (ids 5/6); Magnet is always unlocked.
    /// </summary>
    public static class BoosterService
    {
        private static PlayerBooster Inventory => DataPlayer.GetModule<PlayerBooster>();

        public static int GetCount(BoosterType type) => Inventory.GetCount((int)type);

        public static long GetPrice(BoosterType type) => DataManager.BoosterPrice.GetPrice((int)type);

        public static bool IsUnlocked(BoosterType type)
        {
            // Magnet has no unlock gate; Freeze/Unlock map to feature ids 5/6.
            if (type == BoosterType.Magnet) return true;
            return ProgressionService.IsFeatureUnlocked((int)type);
        }

        public static BoosterState GetState(BoosterType type)
        {
            if (!IsUnlocked(type)) return BoosterState.Locked;
            return GetCount(type) > 0 ? BoosterState.Usable : BoosterState.NeedBuy;
        }

        /// <summary>Consume one booster. Returns false if none owned.</summary>
        public static bool TryConsume(BoosterType type)
        {
            int id = (int)type;
            int count = Inventory.GetCount(id);
            if (count <= 0) return false;
            Inventory.dataBase.counts[id] = count - 1;
            Inventory.Save();
            EventManager.EmitEvent(EventName.CljBoosterChanged);
            return true;
        }

        public static void Add(BoosterType type, int amount = 1)
        {
            if (amount <= 0) return;
            int id = (int)type;
            Inventory.dataBase.counts[id] = Inventory.GetCount(id) + amount;
            Inventory.Save();
            EventManager.EmitEvent(EventName.CljBoosterChanged);
        }

        /// <summary>Buy one booster with coin. Returns false if not enough coin.</summary>
        public static bool Buy(BoosterType type)
        {
            long price = GetPrice(type);
            if (!CurrencyService.SpendCoin(price)) return false;
            Add(type, 1);
            return true;
        }
    }
}
