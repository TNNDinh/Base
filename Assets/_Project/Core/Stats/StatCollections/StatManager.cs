using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Assets.Scripts._4.CORE.Extensions;
using Assets.Scripts._4.CORE.GameSystems;
using Game.Runtime;
using MergeTwo;
using UnityEngine;


//using Assets.Scripts._4.CORE.GameSystems;

namespace Assets.Scripts._4.CORE.Stats.StatCollections
{
    public static class StatManager
    {
        #region Fields

        /// <summary>
        /// Stats mặc định của nhân vật do GD config csv
        /// </summary>
        public static RPGStatCollection StatsBaseConfig;

        /// <summary>
        /// Stat của nhân vật trong battle
        /// </summary>
        public static RPGStatCollection PlayerBattleStats;

        /// <summary>
        /// Stat của tính năng upgrade
        /// </summary>
        public static RPGStatCollection UpgradeStats;

        /// <summary>
        /// Searching stats
        /// </summary>
        public static RPGStatCollection SearchingStats;


        /// <summary>
        /// Talent stats
        /// </summary>
        public static RPGStatCollection TalentStats;

        #endregion

        #region Functions

        public static Sprite GetStatIcon(RPGStatType type) => ResLoader.Load<Sprite>(PathUtils.StatImgPath, "stat_" + ((int)type));

        public static RPGStatModifier GenerateStatModifier(CharacterStats inputData, string name = null)
        {
            RPGStatModifier mod = StatConfigs.ListStatsPercentOnly.Contains(inputData.statType)
                ? new RPGStatModTotalAdd(inputData.value)
                : inputData.valueType == EnumBase.StatModTypes.Number
                    ? new RPGStatModTotalAdd(inputData.value)
                    : new RPGStatModTotalPercent(inputData.value);
            if (!string.IsNullOrEmpty(name))
                mod._name = name;

            return mod;
        }

        public static RPGStatModifier GenerateStatModifier(RPGStatType type, EnumBase.StatModTypes modeType, float value, string name = null)
        {
            RPGStatModifier mod = StatConfigs.ListStatsPercentOnly.Contains(type)
                ? new RPGStatModTotalAdd(value)
                : modeType == EnumBase.StatModTypes.Number
                    ? new RPGStatModTotalAdd(value)
                    : new RPGStatModTotalPercent(value);
            if (!string.IsNullOrEmpty(name))
                mod._name = name;

            return mod;
        }

        public static void InitTalentStats(CharacterStats[] defaultData)
        {
            TalentStats = InitNewStatCollection(defaultData, "talent");
        }

        /// <summary>
        /// Khởi tạo stat base được config cvs
        /// </summary>
        /// <param name="defaultData"></param>
        public static void SetPlayerStatBase(Dictionary<RPGStatType, float> defaultData)
        {
            InitNewStatCollection(ref StatsBaseConfig);

            foreach (var stat in StatsBaseConfig.StatDict)
            {
                stat.Value.StatBaseValue = defaultData[stat.Key];
            }

            var a = StatsBaseConfig.GetStat(RPGStatType.InstantKill).StatValue;
        }

        public static void InitNewStatCollection(ref RPGStatCollection result)
        {
            result = new RPGStatCollection();
            foreach (RPGStatType stat in (RPGStatType[])Enum.GetValues(typeof(RPGStatType)))
            {
                RPGAttribute statInfo = null;
                switch (stat)
                {
                    case RPGStatType.Health:
                        statInfo = result.CreateOrGetStat<RPGVital>(stat);
                        statInfo.StatType = stat;
                        statInfo.StatBaseValue = 0;
                        ((RPGVital)statInfo).SetCurrentValueToMax();
                        break;
                    default:
                        statInfo = result.CreateOrGetStat<RPGAttribute>(stat);
                        statInfo.StatType = stat;
                        statInfo.StatBaseValue = 0;
                        break;
                }
            }
        }

        public static void InitNewStatCollection(this RPGStatCollection result)
        {
            foreach (RPGStatType stat in (RPGStatType[])Enum.GetValues(typeof(RPGStatType)))
            {
                RPGAttribute statInfo = null;
                switch (stat)
                {
                    case RPGStatType.Health:
                        statInfo = result.CreateOrGetStat<RPGVital>(stat);
                        statInfo.StatType = stat;
                        statInfo.StatBaseValue = 0;
                        ((RPGVital)statInfo).SetCurrentValueToMax();
                        break;
                    default:
                        statInfo = result.CreateOrGetStat<RPGAttribute>(stat);
                        statInfo.StatType = stat;
                        statInfo.StatBaseValue = 0;
                        break;
                }
            }
        }

        public static RPGStatCollection InitNewStatCollection()
        {
            var result = new RPGStatCollection();
            foreach (RPGStatType stat in (RPGStatType[])Enum.GetValues(typeof(RPGStatType)))
            {
                RPGAttribute statInfo = null;
                switch (stat)
                {
                    case RPGStatType.Health:
                        statInfo = result.CreateOrGetStat<RPGVital>(stat);
                        statInfo.StatType = stat;
                        statInfo.StatBaseValue = 0;
                        ((RPGVital)statInfo).SetCurrentValueToMax();
                        break;
                    default:
                        statInfo = result.CreateOrGetStat<RPGAttribute>(stat);
                        statInfo.StatType = stat;
                        statInfo.StatBaseValue = 0;
                        break;
                }
            }

            return result;
        }

        public static RPGStatCollection InitNewStatCollection(Dictionary<RPGStatType, float> defaultData)
        {
            var result = new RPGStatCollection();
            foreach (RPGStatType stat in (RPGStatType[])Enum.GetValues(typeof(RPGStatType)))
            {
                RPGAttribute statInfo = null;
                switch (stat)
                {
                    case RPGStatType.Health:
                        statInfo = result.CreateOrGetStat<RPGVital>(stat);
                        statInfo.StatType = stat;
                        statInfo.StatBaseValue = defaultData[stat];
                        ((RPGVital)statInfo).SetCurrentValueToMax();
                        break;
                    default:
                        statInfo = result.CreateOrGetStat<RPGAttribute>(stat);
                        statInfo.StatType = stat;
                        statInfo.StatBaseValue = defaultData[stat];
                        break;
                }
            }

            return result;
        }

        public static RPGStatCollection InitNewStatCollection(CharacterStats[] defaultData, string name = "")
        {
            var result = new RPGStatCollection();
            InitNewStatCollection(ref result);

            foreach (var stat in defaultData)
            {
                RPGAttribute statInfo = null;
                switch (stat.statType)
                {
                    case RPGStatType.Health:
                        statInfo = result.CreateOrGetStat<RPGVital>(stat.statType);
                        statInfo.StatType = stat.statType;
                        if (StatConfigs.ListStatsPercentOnly.Contains(stat.statType))
                        {
                            statInfo.AddModifier(new RPGStatModTotalAdd(stat.value, true, name));
                        }
                        else if (stat.valueType == GameSystems.EnumBase.StatModTypes.Number)
                        {
                            statInfo.StatBaseValue = stat.value;
                        }
                        else
                        {
                            statInfo.AddModifier(new RPGStatModTotalPercent(stat.value, true, name));
                        }

                        ((RPGVital)statInfo).SetCurrentValueToMax();
                        break;
                    default:
                        statInfo = result.CreateOrGetStat<RPGAttribute>(stat.statType);
                        statInfo.StatType = stat.statType;
                        if (StatConfigs.ListStatsPercentOnly.Contains(stat.statType))
                        {
                            statInfo.AddModifier(new RPGStatModTotalAdd(stat.value, true, name));
                        }
                        else if (stat.valueType == GameSystems.EnumBase.StatModTypes.Number)
                        {
                            statInfo.StatBaseValue = stat.value;
                        }
                        else
                        {
                            statInfo.AddModifier(new RPGStatModTotalPercent(stat.value, true, name));
                        }

                        break;
                }
            }

            //foreach (RPGStatType stat in (RPGStatType[])Enum.GetValues(typeof(RPGStatType)))
            //{
            //    RPGAttribute statInfo = null;
            //    switch (stat)
            //    {
            //        case RPGStatType.Health:
            //            var healthBaseValue = defaultData.FirstOrDefault(x => x.statType == stat);
            //            statInfo = result.CreateOrGetStat<RPGVital>(stat);
            //            statInfo.StatType = stat;
            //            statInfo.StatBaseValue = healthBaseValue != null ? healthBaseValue.value : 1;
            //            ((RPGVital)statInfo).SetCurrentValueToMax();
            //            break;
            //        default:
            //            var baseValue = defaultData.FirstOrDefault(x => x.statType == stat);
            //            statInfo = result.CreateOrGetStat<RPGAttribute>(stat);
            //            statInfo.StatType = stat;
            //            statInfo.StatBaseValue = baseValue != null ? baseValue.value : 0;
            //            break;
            //    }
            //}

            return result;
        }

        //public static RPGStatCollection InitNewStatCollection(StatsPowerModelLevel statData, int level)
        //{
        //    var result = new RPGStatCollection();
        //    InitNewStatCollection(ref result);

        //    foreach (var stat in statData.stats)
        //    {
        //        var formulaValue = new Dictionary<string, float>();
        //        formulaValue.Add("a", stat.value);
        //        formulaValue.Add("b", stat.bonusValue);
        //        formulaValue.Add("c", level);

        //        var resultValue = stat.formula.GetValueByFormular(formulaValue);

        //        RPGAttribute statInfo = null;
        //        switch (stat.statType)
        //        {
        //            case RPGStatType.Health:
        //                statInfo = result.CreateOrGetStat<RPGVital>(stat.statType);
        //                statInfo.StatType = stat.statType;
        //                if (StatConfigs.ListStatsPercentOnly.Contains(stat.statType))
        //                {
        //                    statInfo.AddModifier(new RPGStatModTotalAdd(resultValue));
        //                }
        //                else if (stat.valueType == GameSystems.EnumBase.StatModTypes.Number)
        //                {
        //                    statInfo.StatBaseValue = resultValue;
        //                }
        //                else
        //                {
        //                    statInfo.AddModifier(new RPGStatModTotalPercent(resultValue));
        //                }

        //                ((RPGVital)statInfo).SetCurrentValueToMax();
        //                break;
        //            default:
        //                statInfo = result.CreateOrGetStat<RPGAttribute>(stat.statType);
        //                statInfo.StatType = stat.statType;
        //                if (StatConfigs.ListStatsPercentOnly.Contains(stat.statType))
        //                {
        //                    statInfo.AddModifier(new RPGStatModTotalAdd(resultValue));
        //                }
        //                else if (stat.valueType == GameSystems.EnumBase.StatModTypes.Number)
        //                {
        //                    statInfo.StatBaseValue = resultValue;
        //                }
        //                else
        //                {
        //                    statInfo.AddModifier(new RPGStatModTotalPercent(resultValue));
        //                }

        //                break;
        //        }
        //    }

        //    return result;
        //}

        ///// <summary>
        ///// Khởi tạo stat cho battle
        ///// </summary>
        //public static void InitBattleStat()
        //{
        //    PlayerBattleStats = StatsBaseConfig.Clone() as RPGStatCollection;

        //    foreach (var stat in PlayerBattleStats.StatDict)
        //    {
        //        stat.Value.StatBaseValue += UpgradeStats.StatDict[stat.Key].StatBaseValue;
        //        //stat.Value.StatBaseValue += SearchingStats.StatDict[stat.Key].StatBaseValue;

        //        //Cộng thêm modifiers của các tính năng khác
        //        PlayerBattleStats.AddStatModifier(stat.Key, UpgradeStats.GetStatModifiers(stat.Key), true);
        //        //PlayerBattleStats.AddStatModifier(stat.Key, SearchingStats.GetStatModifiers(stat.Key), true);
        //    }

        //    PlayerBattleStats.CreateOrGetStat<RPGVital>(RPGStatType.Health).SetCurrentValueToMax();
        //}

        ///// <summary>
        ///// Tạo stats cho view, show toàn bộ stat được stack từ các tính năng khác
        ///// </summary>
        //public static void InitViewStats()
        //{
        //    PlayerBattleStats = StatsBaseConfig.Clone() as RPGStatCollection;

        //    foreach (var stat in PlayerBattleStats.StatDict)
        //    {
        //        stat.Value.StatBaseValue += UpgradeStats.StatDict[stat.Key].StatBaseValue;
        //        stat.Value.StatBaseValue += SearchingStats.StatDict[stat.Key].StatBaseValue;

        //        //Cộng thêm modifiers của các tính năng khác
        //        PlayerBattleStats.AddStatModifier(stat.Key, UpgradeStats.GetStatModifiers(stat.Key), true);
        //        PlayerBattleStats.AddStatModifier(stat.Key, SearchingStats.GetStatModifiers(stat.Key), true);
        //    }
        //}

        ///// <summary>
        ///// Tạo các stat từ upgrade
        ///// </summary>
        ///// <param name="values"></param>
        //public static void InitUpgradeStat(Dictionary<RPGStatType, float[]> values)
        //{
        //    InitNewStatCollection(ref UpgradeStats);
        //    if (values == null)
        //        return;

        //    foreach (var stat in values)
        //    {
        //        UpgradeStats.AddStatModifier(stat.Key, stat.Value[0] == (int)EnumBase.StatTypes.Number
        //            ? new RPGStatModTotalAdd(stat.Value[1])
        //            : new RPGStatModTotalPercent(stat.Value[1]));
        //    }
        //}

        ///// <summary>
        ///// Tạo các stat từ lab cards
        ///// </summary>
        ///// <param name="values"></param>
        //public static void InitSearchingLabStat(Dictionary<RPGStatType, float[]> values)
        //{
        //    InitNewStatCollection(ref SearchingStats);
        //    if (values == null)
        //        return;

        //    foreach (var stat in values)
        //    {
        //        SearchingStats.AddStatModifier(stat.Key, stat.Value[0] == (int)EnumBase.StatTypes.Number
        //            ? new RPGStatModTotalAdd(stat.Value[1])
        //            : new RPGStatModTotalPercent(stat.Value[1]));
        //    }
        //}

        //public static void InitSearchingLabStat(List<Dictionary<RPGStatType, RPGStatModifier>> values)
        //{
        //    InitNewStatCollection(ref SearchingStats);
        //    if (values == null)
        //        return;

        //    foreach (var val in values.SelectMany(value => value))
        //    {
        //        SearchingStats.AddStatModifier(val.Key, val.Value);
        //    }
        //}

        //public static float GetSearchingLabStat(RPGStatType statType)
        //{
        //    return SearchingStats.GetStat(statType).StatValue;
        //}

        //public static float GetBattleStat(RPGStatType statType)
        //{
        //    return PlayerBattleStats.GetStat(statType).StatValue;
        //}

        public static void MergeStats(this RPGStatCollection source, RPGStatCollection dest, bool isUpdate = true)
        {
            if (dest == null)
            {
                return;
            }

            foreach (var item in dest.StatDict)
            {
                source.GetStat(item.Key).StatBaseValue += dest.GetStat(item.Key).StatBaseValue;
                source.AddStatModifier(item.Key, dest.GetStatModifiers(item.Key), false);
            }

            if (isUpdate)
            {
                source.UpdateStatModifiers();
            }
        }

        /// <summary>
        /// Tính toán và trả về các chỉ số bằng công thức trong csv
        /// </summary>
        /// <param name="formula"></param>
        /// <param name="valueInFormula"></param>
        /// <returns></returns>
        public static float CalculatorStatByFormula(string formula, Dictionary<string, float> valueInFormula)
        {
            if (string.IsNullOrEmpty(formula))
            {
                return valueInFormula.ElementAt(0).Value;
            }

            foreach (var value in valueInFormula)
            {
                formula = Regex.Replace(formula, value.Key, value.Value.ToString(CultureInfo.InvariantCulture));
            }

            return Convert.ToSingle(new DataTable().Compute(formula, null));
        }

        #endregion
    }
}