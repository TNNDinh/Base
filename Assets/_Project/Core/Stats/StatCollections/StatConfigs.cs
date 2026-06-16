using System.Collections.Generic;


namespace Assets.Scripts._4.CORE.Stats.StatCollections
{
    /// <summary>
    /// Cấu hình mở rộng cho hệ thống stats
    /// </summary>
    public static class StatConfigs
    {
        #region Fields

        public static List<RPGStatType> ListStatsPercentOnly = new();

        /// <summary>
        /// Ràng buộc giới hạn chỉ số theo config hay không
        /// </summary>
        private static bool _isForceLimitStat = true;

        /// <summary>
        /// Sử dụng cơ chế rút gọn %. 1 = 100%
        /// </summary>
        public static bool IsCompactPercent = true;

        /// <summary>
        /// Stat limit data
        /// </summary>
        public static Dictionary<RPGStatType, StatLimitModel> StatLimitData;

        #endregion

        #region Functions

        /// <summary>
        /// Kích hoạt trạng thái giới hạn stats
        /// </summary>
        /// <param name="state"></param>
        public static void EnableStatsLimit(bool state)
        {
            _isForceLimitStat = state;
        }

        /// <summary>
        /// Khởi tạo các giá trị giới hạn cho stats
        /// </summary>
        /// <param name="data"></param>
        public static void InitStatLimit(StatLimitModel[] data)
        {
            EnableStatsLimit(true);
            StatLimitData = new Dictionary<RPGStatType, StatLimitModel>();
            foreach (var da in data)
            {
                StatLimitData.Add(da.type, da);
            }
        }

        /// <summary>
        /// Ràng buộc giới hạn trước khi trả về stats
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static float ValidStat(RPGStatType type, float value)
        {
            if (!_isForceLimitStat || StatLimitData == null || StatLimitData.Count == 0)
                return value;

            if (!StatLimitData.TryGetValue(type, out var result))
                return value;

            return value < result.minValue ? result.minValue : value > result.maxValue ? result.maxValue : value;
        }

        #endregion
    }
}