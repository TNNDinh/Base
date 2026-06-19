using System.Reflection;

namespace MergeTwo
{
    public static class PlayerDataManager
    {
        private static PlayerAccount _account;

        public static PlayerAccount Account
        {
            get { return _account ??= DataPlayer.GetModule<PlayerAccount>(); }
            set => _account = value;
        }

        private static PlayerCampaign _campaign;

        public static PlayerCampaign Campaign
        {
            get { return _campaign ??= DataPlayer.GetModule<PlayerCampaign>(); }
            set => _campaign = value;
        }

        private static PlayerSetting _setting;

        public static PlayerSetting Settings
        {
            get { return _setting ??= DataPlayer.GetModule<PlayerSetting>(); }
            set => _setting = value;
        }

        private static PlayerResource _resource;

        public static PlayerResource PlayerResource
        {
            get { return _resource ??= DataPlayer.GetModule<PlayerResource>(); }
            set => _resource = value;
        }

        private static PlayerUnlockFeature _unlockFeature;

        public static PlayerUnlockFeature UnlockFeature
        {
            get { return _unlockFeature ??= DataPlayer.GetModule<PlayerUnlockFeature>(); }
            set => _unlockFeature = value;
        }

        private static ColorLockJam.PlayerWallet _wallet;

        public static ColorLockJam.PlayerWallet Wallet
        {
            get { return _wallet ??= DataPlayer.GetModule<ColorLockJam.PlayerWallet>(); }
            set => _wallet = value;
        }

        private static ColorLockJam.PlayerProgression _progression;

        public static ColorLockJam.PlayerProgression Progression
        {
            get { return _progression ??= DataPlayer.GetModule<ColorLockJam.PlayerProgression>(); }
            set => _progression = value;
        }

        private static ColorLockJam.PlayerBooster _booster;

        public static ColorLockJam.PlayerBooster Booster
        {
            get { return _booster ??= DataPlayer.GetModule<ColorLockJam.PlayerBooster>(); }
            set => _booster = value;
        }

        public static void ClearCachedModules()
        {
            const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (var field in typeof(PlayerDataManager).GetFields(flags))
            {
                if (!typeof(DataPlayerBase).IsAssignableFrom(field.FieldType))
                {
                    continue;
                }

                field.SetValue(null, null);
            }
        }
    }
}
