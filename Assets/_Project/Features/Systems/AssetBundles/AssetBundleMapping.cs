using System.Collections.Generic;
using Game.Runtime;

namespace Game.Runtime
{
    /// <summary>
    /// Class tự động mapping từ Screen Key (constants) sang Bundle Name (constants).
    /// Sử dụng constants từ ScreenKey.cs và AssetBundleName để tránh typo.
    /// </summary>
    public static class AssetBundleMapping
    {
        private static readonly Dictionary<string, string> screenToBundle = new Dictionary<string, string>
        {
        };

        /// <summary>
        /// Lấy bundle name từ screen key constant
        /// </summary>
        public static string GetBundleName(string screenKey)
        {
            return screenToBundle.TryGetValue(screenKey, out var bundleName) ? bundleName : null;
        }

        public static bool HasMapping(string screenKey)
        {
            return screenToBundle.ContainsKey(screenKey);
        }
    }
}
