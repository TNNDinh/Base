namespace Assets.Scripts._4.CORE.GameSystems
{
    public class EnumBase
    {
        /// <summary>
        /// Kiểu kết thúc map
        /// </summary>
        public enum BattleResultTypes
        {
            Wave,
            Map,
        }

        /// <summary>
        /// Tác dụng của stat cho các loại skill
        /// </summary>
        public enum SkillForgeTypes
        {
            Base,
            Evo,
            BaseEvo,
            All,
        }

        public enum HeroUnlockTypes
        {
            Free,
            Currency,
            Adventure,
            Event,
            LuckyDraw
        }

        public enum BattleModes
        {
            Campaign,
            RaidBoss,
            Adventure,
            Trial,
            SwordSpin,
            Dungeon,
            Arena,
        }

        public enum CampaignModes
        {
            Normal,
            Hard,
            //Nightmare,
        }

        public enum BonusMechanicTypes
        {
            None,
            Stat,
            StatAll,
            Skill,
            Passive,
        }

        public enum AnimTypes
        {
            Animation,
            Spine,
        }

        public enum HeroClass
        {
            None,
            One,
            Two,
            Three,
            Four,
            Five,
        }

        public enum Features
        {
            none = 0,
            [BundleName("features__settings")]         Settings = 1,
            [BundleName("features__reward_popup")]     RewardPopup = 2,
            [BundleName("features__overview_canvas")]  OverviewCanvas = 3,
            Battle = 4,
            BattleResultWin = 5,
            BattleResultLose = 6,
            TimeUp = 7,
            [BundleName("features__home_scene")]       HomeScreen = 8,
            [BundleName("features__shop")]             Shop = 9,
            RemoveAdsPack = 10,
            [BundleName("packages__piggy_bank")]       PiggyBank = 11,
            [BundleName("packages__battle_pass")]      BattlePass = 12,
            [BundleName("packages__battle_pass_package")] BattlePassPackage = 13,
            ChainPack = 14,
            LevelSelect = 15,
            BoosterFreeze = 16,
            BoosterMagnet = 17,
            BoosterCancelOrder = 18,
            BoosterVipOrder = 19,
            [BundleName("features__unlock_feature")]   UnlockFeature = 20,
            [BundleName("features__daily_reward")]     DailyReward = 21,
            LuckySpin = 22,
            [BundleName("features__rating")]           Rating = 23,
            MapEditor = 24,
            //BattleRoyale = 25,
            LevelOverview = 26,
            [BundleName("tutorial__tutorials")]        Tutorial = 27,
            [BundleName("packages__energy_trilogy")]   GameCheat = 28,
            Revive = 29,
            BuyBooster = 30,
            [BundleName("features__avatar_select")]    AvatarSelect = 31,
            LostStreak = 32,
            [BundleName("features__require_internet")] RequireInternet = 33,
            [BundleName("packages__piggy_bank")]       PiggyBankIngame = 34,
            HeartRefill = 35,
            PreBattle = 36,
            [BundleName("features__popup_next_theme")] QuickBreak = 37,
            HeartRemove = 38,
            StreakInfo = 39,
            TutPopup = 40,
            [BundleName("packages__energy_trilogy")]   Gameplay = 41,
            [BundleName("features__open_zone_build_up_goal")] OpenZoneBuildUpGoal = 42,
            [BundleName("features__popup_confirm")]    PopupConfirm = 43,
            [BundleName("features__select_theme")]     SelectTheme = 44,
            [BundleName("features__popup_next_theme")] PopupNextTheme = 45,
            [BundleName("features__buy_currency")]     BuyCurrency = 46,
            [BundleName("features__not_enough_currency")] NotEnoughCurrency = 47,
            SoftTut = 48,
            [BundleName("features__item_info")]        ItemInfo = 49,
            [BundleName("features__inventory")]        Inventory = 50,
            [BundleName("features__order_mania")]      OrderMania = 51,
            [BundleName("features__chefs_book")]       ChefsBook = 52,
            [BundleName("features__new_equipment")]    NewEquipment = 53,
            [BundleName("features__open_star_chest")]  OpenStarChest = 54,
            [BundleName("features__select_language")]  SelectLanguage = 55,
            [BundleName("features__choice_chest")]     ChoiceChest = 56,
            [BundleName("features__change_name")]      ChangeName = 57,
            [BundleName("features__confirm_sell_rare_item")] ConfirmSellRareItem = 58,
            Waiting = 59,
            ItemBubble = 60,
            [BundleName("features__order_mania_reward")] OrderManiaReward = 61,
            [BundleName("features__shop")]             WeeklyPassInfo = 62,
            [BundleName("packages__energy_pack")]      EnergyPack = 63,
            [BundleName("packages__video_bonuses")]    VideoBonuses = 64,
            [BundleName("packages__piggy_bank")]       PiggyBankConfirm = 65,
            [BundleName("features__save_found")]       SaveFound = 66,
            [BundleName("features__account")]          ConfirmAccount = 67,
            [BundleName("features__account")]          ConfirmAccountServer = 68,
            [BundleName("packages__energy_trilogy")]   EnergyTrilogy = 69,
            [BundleName("features__renovation_completed")] RenovationCompleted = 70,
            [BundleName("features__screen_mask_change_scene")] MaskChangeScene = 71,

            [BundleName("features__video_intro")]      WatchRateItemGen = 74,
            [BundleName("packages__starter_pack")]     StarterPack = 75,
            [BundleName("packages__openning_pack")]    OpenningPack = 76,
            [BundleName("packages__happiness_express")]  HappinessExpress = 77,
            [BundleName("packages__discount_gem_raw")] DiscountGemRaw = 78,
            [BundleName("packages__infinity_pack")]    InfinityPack = 79,
            [BundleName("features__video_intro")]      VideoIntro = 80,
                                                            LevelUp = 81,
                                                            CheatGetData = 82,
                                                            ConfirmExpandItem = 83,

            [BundleName("features__home_scene")]       CurrencyBar = 500,
            [BundleName("features__home_scene")]       LevelAccount = 501,

            BugLogger = 999,
            [BundleName("tutorial__tutorials")] Tut1_1 = 1000,
            [BundleName("tutorial__tutorials")] Tut1_2 = 1001,
            [BundleName("tutorial__tutorials")] Tut1_3 = 1002,
            [BundleName("tutorial__tutorials")] Tut1_4 = 1003,
            [BundleName("tutorial__tutorials")] Tut1_5 = 1004,
            [BundleName("tutorial__tutorials")] Tut1_6 = 1005,
            [BundleName("tutorial__tutorials")] Tut2_1 = 1006,
            [BundleName("tutorial__tutorials")] Tut2_2 = 1007,
            [BundleName("tutorial__tutorials")] Tut2_3 = 1008,
            [BundleName("tutorial__tutorials")] Tut2_4 = 1009,
            [BundleName("tutorial__tutorials")] Tut3_1 = 1010,
            [BundleName("tutorial__tutorials")] Tut3_2 = 1011,
            [BundleName("tutorial__tutorials")] Tut3_3 = 1012,
            [BundleName("tutorial__tutorials")] Tut3_4 = 1013,
            [BundleName("tutorial__tutorials")] Tut3_5 = 1014,
            [BundleName("tutorial__tutorials")] Tut3_6 = 1015,
            [BundleName("tutorial__tutorials")] Tut4_1 = 1016,
            [BundleName("tutorial__tutorials")] Tut5_1 = 1017,
            [BundleName("tutorial__tutorials")] Tut5_2 = 1018,
            [BundleName("tutorial__tutorials")] Tut5_3 = 1019,
            [BundleName("tutorial__tutorials")] Tut5_4 = 1020,
            [BundleName("tutorial__tutorials")] Tut6_1 = 1021,
            [BundleName("tutorial__tutorials")] Tut7_1 = 1022,
            [BundleName("tutorial__tutorials")] Tut8_1 = 1023,
            [BundleName("tutorial__tutorials")] Tut9_1 = 1024,
            [BundleName("tutorial__tutorials")] Tut9_2 = 1025,
            [BundleName("tutorial__tutorials")] Tut9_3 = 1026,
            [BundleName("tutorial__tutorials")] Tut9_4 = 1027,
            [BundleName("tutorial__tutorials")] Tut9_5 = 1028,
            [BundleName("tutorial__tutorials")] Tut10_1 = 1029,
            [BundleName("tutorial__tutorials")] Tut10_2 = 1030,
            [BundleName("tutorial__tutorials")] Tut11_1 = 1031,
            [BundleName("tutorial__tutorials")] Tut11_2 = 1032,
            [BundleName("tutorial__tutorials")] Tut12_1 = 1033,
            [BundleName("tutorial__tutorials")] Tut12_2 = 1034,
            [BundleName("tutorial__tutorials")] Tut13_1 = 1035,
            [BundleName("tutorial__tutorials")] Tut14_1 = 1036,
            [BundleName("tutorial__tutorials")] TutHome38 = 1037,
            [BundleName("tutorial__tutorials")] Tut3_7 = 1038,
            [BundleName("tutorial__tutorials")] Tut7_2 = 1039,
            [BundleName("tutorial__tutorials")] Tut9_0 = 1040,
            [BundleName("tutorial__tutorials")] Tut7_3 = 1041,
            [BundleName("tutorial__tutorials")] Tut7_4 = 1042,


            [BundleName("tutorial__tutorials")] TutGamePlayMergeD2021 = 2000,
            [BundleName("tutorial__tutorials")] TutGamePlayDoneOrderD2021 = 2001,
            [BundleName("tutorial__tutorials")] TutGamePlayMergeF1011 = 2002,
            [BundleName("tutorial__tutorials")] TutGamePlayDoneOrderF2021 = 2003,
            [BundleName("tutorial__tutorials")] TutBuyCurrencyEnergy = 2004,
            [BundleName("tutorial__tutorials")] TutExpandF1015 = 2005,
            [BundleName("tutorial__tutorials")] TutItemToolJ10033 = 2006,
            [BundleName("tutorial__tutorials")] TutItemToolJ10033_1011 = 2007,
            [BundleName("tutorial__tutorials")] TutCardBonusToolJ10033 = 2008,
            [BundleName("tutorial__tutorials")] TutMergeItemToolJ10033 = 2009,
            [BundleName("tutorial__tutorials")] TutItemToolG10013 = 2010,

            [BundleName("tutorial__tutorials")] TutUpgradeBuild = 3000,
            [BundleName("tutorial__tutorials")] TutClickInfoNewEquipment = 3001,
            [BundleName("tutorial__tutorials")] TutShopDailyGift = 3002,
            [BundleName("tutorial__tutorials")] TutShopGetDailyGift = 3003,
            [BundleName("tutorial__tutorials")] TutUnlockLevelPass = 3004,
            [BundleName("tutorial__tutorials")] TutBoosterPlus = 3005,
            [BundleName("tutorial__tutorials")] TutBubble = 3006,
            [BundleName("tutorial__tutorials")] TutChefsBook = 3007,
            [BundleName("tutorial__tutorials")] TutCharging = 3008,

            [BundleName("events__petal_plate_party")]  PetalPlateParty = 5000,
            [BundleName("events__petal_plate_party")]  PetalPlatePartyPreview = 5001,
            [BundleName("events__speed_feast_race")]   SpeedFeastRace = 5002,
            [BundleName("events__speed_feast_race")]   SpeedFeastRacePreview = 5003,
            [BundleName("features__require_internet")] RewardEventPopup = 5004,
            [BundleName("events__pizza_tower_race")]   PizzaTowerRace = 5005,
            [BundleName("events__pizza_tower_race")]   PizzaTowerRacePreview = 5006,
            [BundleName("packages__energy_trilogy")]   FortuneMeetsCookie = 5007,
            [BundleName("packages__energy_trilogy")]   FortuneMeetsCookiePreview = 5008,
            [BundleName("packages__battle_pass_package")] BattleRoyale = 5009,
            [BundleName("packages__battle_pass_package")] BattleRoyalePreview = 5010,
        }

        /// <summary>
        /// Bộ đếm thời gian xuôi ngược trong trò chơi
        /// </summary>
        public enum BattleCounterTypes
        {
            TimeIncrement, //Thời gian tăng dần
            TimeDecrement, //Giảm dần
            EnemyIncrement, //Đếm quái tăng dần
            EnemyDecrement, //Giảm dần
        }

        public enum Languages
        {
            //Sắp xếp thứ tự đúng với file localize csv
            Vietnamese,
            English,
            Chinese,
            Korean,
            Japanese,
            Portuguese,
            German,
            Thailand,
            Italian,
            Spanish,
            Indonesian,
            Russian,
            French,
            Dutch,
            Turkish,
            Polish,
        }

        public enum SettingTypes
        {
            None,
            Notifications,
            Vibrate,
            Music,
            Sound,
            Language,
            Screen,
            Control,
            SyncData
        }

        public enum ResourceTypes
        {
            None = 0,
            Money = 1,
            Item = 2,
            Hero = 3,
            Skill = 4,
            Book = 5,
            Feature = 6,
            Package = 7,
            Pet = 8,
            Exp = 9,
            Level = 10,
        }

        public enum BattleWarningTypes
        {
            MiniBoss,
            Boss,
            CoinRush,
            BigWave,
            Wave,
            EndSpawn,
            Win,
            Lose
        }

        public enum MoneyTypes
        {
            None = 0,
            Gold = 1,
            Diamonds = 2,
            Energy = 3,
            InfinityEnergy = 4,
            Exp = 5,
            SkipTime = 6,
            Star = 7,
            Exchange = 8,
            AddSlotInventory = 9,
            CurrencyInfinityPack = 10,


            Ads = 1000,
            Cash = 1001,

            TokenSpeedFeastRace = 2000,
            TokenPizzaTowerRace = 2001,
            HammerPetalPlateParty = 2002,
            HatFortuneMeetsCookie = 2003,
            TextFortuneMeetsCookie = 2004,
            ChopsTicksFortuneMeetsCookie = 2005,

            Level = 55555,

        }

        public enum ItemTypes
        {
            None = 0,
            Equipment = 1,
            Booster = 10,
            PowerUp = 11,
            Gacha = 12,
            Pack = 13,
            Relic = 14,
            Skill = 15,
            Jewel = 16,
            Misc = 20,
        }

        public enum ItemRarities
        {
            None = 0,
            Common = 1,
            Uncommon = 2,
            Rare = 3,
            Epic = 4,
            Legend = 5,
            Divine = 6,
        }

        public enum EquipmentTypes
        {
            None,
            Helmet,
            Armor,
            Boots,
            Gloves,
            Amulet,
            Ring
        }

        public enum PlayerDataTypes
        {
            None,
            Settings,
            BattleData,
            AnalyzeData,
        }

        public enum LayerSorting
        {
            Main,
            Modal,
            UI,
            CurrencyBar,
            Overlays,
            Tutorial,
            Toast
        }

        public enum DurationTypes
        {
            time = 0,
            numberAttack = 1,
        }

        public enum Anims
        {
            Idle = 0,
            Move = 1,
            Attack = 2,
            Die = 3,

            Skill1 = 100,
            Skill1_1 = 101,
            Skill1_2 = 102,
            Skill1_3 = 103,
            Skill1_4 = 104,
            Skill1_5 = 105,
            Skill1_6 = 106,
            Skill1_7 = 107,
            Skill1_8 = 108,
            Skill1_9 = 109,
            Skill1_10 = 110,

            Skill2 = 200,
            Skill2_1 = 201,
            Skill2_2 = 202,
            Skill2_3 = 203,
            Skill2_4 = 204,
            Skill2_5 = 205,
            Skill2_6 = 206,
            Skill2_7 = 207,
            Skill2_8 = 208,
            Skill2_9 = 209,
            Skill2_10 = 210,

            Skill3 = 300,
            Skill3_1 = 301,
            Skill3_2 = 302,
            Skill3_3 = 303,
            Skill3_4 = 304,
            Skill3_5 = 305,
            Skill3_6 = 306,
            Skill3_7 = 307,
            Skill3_8 = 308,
            Skill3_9 = 309,
            Skill3_10 = 310,

            Skill4 = 400,
            Skill4_1 = 401,
            Skill4_2 = 402,
            Skill4_3 = 403,
            Skill4_4 = 404,
            Skill4_5 = 405,
            Skill4_6 = 406,
            Skill4_7 = 407,
            Skill4_8 = 408,
            Skill4_9 = 409,
            Skill4_10 = 410,
        }

        public enum Directions
        {
            None = 0,
            Auto = 1,
            Custom = 2,
            Random = 3,
            RandomAngleInDirection = 4,
        }

        /// <summary>
        /// Loại skill
        /// </summary>
        public enum SkillTypes
        {
            Magic, //Magic
            Physic, //Physics
            Passive,
        }

        public enum GameTags
        {
            MainHero,
            Enemy,
            AttackHero,
            AttackEnemy,
            ItemDropExp,
            ScreenLine,
            MapRange, //Vùng giới hạn của map
            NotTarget,
        }

        public enum TargetFrom
        {
            Self = 0,
            RandomEnemy = 1,
            NearestEnemy = 2,
            RandomLocation = 3,
            MainTower = 4,
            RandomOutCam = 5,
            RandomOutCamTop = 6,
            Custom = 7,
            Pet,
        }

        public enum TargetTo
        {
            Self = 0,
            RandomEnemy = 1,
            NearestEnemy = 2,
            RandomLocation = 3,
            TargetFrom = 4,
            Custom = 5,
            FollowJoystick = 6,
        }

        public enum GameLayers
        {
            Map = 6,
            MapObject = 7,
            Attack = 8,
            Magnet = 9,
            Character = 10,
            OutScreen = 11,
        }

        public enum Scenes
        {
            HomeScene,
            BattleScene,
            SplashScene,
            Scene_test_01_QuickOutline
        }

        /// <summary>
        /// Kiểu stat modifiable
        /// </summary>
        public enum StatModTypes
        {
            None = 0,
            Number = 1,
            Percent = 2,
            NumberTotal = 3,
            PercentTotal = 4,
        }

        public enum HealChangeTypes
        {
            Normal,
            CritDamage,
            Regend,
            InstantKill,
        }

        public enum EnemyTypes
        {
            Enemy,
            MiniBoss,
            Boss,
        }

        public enum BattleLevelDifficult
        {
            Easy = 0,
            Normal = 1,
            Hard = 2,
            Crazy = 3,
            Insane = 4,
        }

        public enum DamageTypes
        {
            None,
            Normal,
            DOT,
        }

        public enum AttackTypes
        {
            Physic = 0,
            Magic = 1,
        }

        public enum EnemyAppearTypes
        {
            Normal = 0, //Random ngoài camera
            TopLeft = 1,
            TopMid = 2,
            TopRight = 3,
            Right = 4,
            BotRight = 5,
            BotMid = 6,
            BotLeft = 7,
            Left = 8,
            Circle = 9, //Xuất hiện bao vây xung quanh nhân vật
            TopRandom = 10,
            LeftRandom = 11,
            RightRandom = 12,
            BotRandom = 13,
        }

        public enum EffectTypes
        {
            None = 0,
            KnockBack = 1,
            Freeze = 2,
            Poison = 3,
            Bleed = 4,
            Burn = 5,
            Healing = 6,
            LifeSteal = 7,
            Reflect = 8,
            Block = 9,
            Dispel = 10,
            Ricochet = 11,
            Bouncing = 12,
            Explode = 13,
            Split = 14,
            Grow = 15,
            Pierce = 16,
            Shield = 17,
            Immortal = 18,
            Immune = 19,
            Slow = 20,
            Stun = 21,
        }

        /// <summary>
        /// Kiểu show skill định hướng
        /// </summary>
        public enum SkillViewTypes
        {
            None = 0,
            Circle = 1,
            Arrow = 2,
        }

        public enum BattleControlTypes
        {
            LockPosition,
            DragPosition,
        }

        public enum EnemyMoveTypes
        {
            None = 0,
            Normal = 1, //Tar get player
            Fly = 1, //Đi thẳng xuyên qua player khi xuất hiện
            Charge = 3, //Đi thẳng xuyên qua player khi xuất hiện
        }

        public enum MapWaveTypes
        {
            None,
            Normal,
            Boss,
            CoinBonus,
        }

        public enum ItemDropTypes
        {
            None,
            Exp1,
            Exp2,
            Exp3,
            Exp4,
            Exp5,
            Exp6,
            Exp7,
            Exp8,
            Gold1,
            Gold2,
            Gold3,
            Gold4,
            Gold5,
            Gold6,
            Health,
            Explode,
            Magnet,
            Freeze,
            BossChest,
        }

        public enum PowerUpTypes
        {
            None,
            Shockwave,
            Magnet,
            Shield,
            IcePotion,
            GoldRush,
            DragonPet,
            Rage,
            InstantUltimate,
        }

        public enum MechanicTypes
        {
            none,

            direction,
            duration,
            target_from,
            target_to,
            range,
            detect_range,
            damage,
            fire_rate,
            rotate_speed,
            cooldown,
            cooldown_after_projectile,
            cooldown_after_duration,
            projectile_number,
            projectile_speed,
            projectile_size,
            target_radius,

            effect_1,
            effect_2,
            effect_3,
            effect_4,
            effect_5,
            effect_6,
            effect_7,
            effect_8,
            effect_9,
            effect_10,

            stats_1,
            stats_2,
            stats_3,
            stats_4,
            stats_5,
            stats_6,
            stats_7,
            stats_8,
            stats_9,
            stats_10,

            skill_stats_1,
            skill_stats_2,
            skill_stats_3,
            skill_stats_4,
            skill_stats_5,
            skill_stats_6,
            skill_stats_7,
            skill_stats_8,
            skill_stats_9,
            skill_stats_10,

            custom_values_1,
            custom_values_2,
            custom_values_3,
            custom_values_4,
            custom_values_5,

            stat_limit_1,
            stat_limit_2,
            stat_limit_3,
            stat_limit_4,
            stat_limit_5,
            stat_limit_6,
            stat_limit_7,
            stat_limit_8,
            stat_limit_9,
            stat_limit_10,

            summon_1,
            summon_2,
            summon_3,
            summon_4,
            summon_5,

            custom_values_6,
            custom_values_7,
            custom_values_8,
            custom_values_9,
            custom_values_10,
        }

        public enum Sounds
        {
            none,
            sfx_cannon_4_shot_1,
            sfx_cannon_4_shot_2,
            sfx_cannon_4_shot_3,
            sfx_cannon_4_shot_4,
            sfx_cannon_4_hit_1,
            sfx_cannon_4_hit_2,
            sfx_cannon_4_hit_3,
            sfx_cannon_4_hit_4,
        }

        public enum QuestBonusTypes
        {
            Bonus,
            Set,
        }

        public enum QuestStyles
        {
            Daily,
            Weekly,
        }

        public enum QuestTypes
        {
            None = 0,
            UpgradeTalent = 1,
            CompleteRun = 2,
            HealWithAds = 3,
            OpenPremium = 4,
            Revive = 5,
            DefeatEnemies = 6,
            DefeatEnemiesBySkill = 7,
            DefeatEnemiesByHero = 8,
            CompleteRunByHero = 9,
            WatchAds = 10,
            PurchaseInShop = 11,
            FinishDailyQuest = 12,
            Login = 13,
            SpendGem = 14,
            CraftJewel = 15,
            MergeEquipment = 16,
            UpgradeHero = 17,
            OpenNormal = 18,
            ClaimLoginStreak = 19,
            WatchAdsDaily = 20,
            WatchAdsWeekly = 21,
            HavePet = 22,
            Travel = 23,
            CompleteRunHavePet = 24,
            EventWatchAds = 25,
        }

        public enum QuestContidions
        {
            Milestone,
            SkillId,
            HeroId,
        }

        public enum OpenType
        {
            X1,
            X10
        }
    }
}