using UnityEngine;

namespace Assets.Scripts._4.CORE.Languages
{
    public static class LanguageConfig
    {
        /// <summary>
        /// Gán biến này mỗi lần thay đổi ngôn ngữ
        /// </summary>
        public static int LanguageSelected;

        private static string LocalFileLanguage = "Collection/";

        public static LocalizationCollection _localization;

        public static LocalizationCollection Localization
        {
            get
            {
                if (!_localization)
                    LoadLocalizationDefault();
                return _localization;
            }
            set => _localization = value;
        }

        public static void LoadLocalizationDefault()
        {
            Localization = Resources.Load<LocalizationCollection>(LocalFileLanguage + nameof(Localization));
        }
    }
}