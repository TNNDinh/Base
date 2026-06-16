using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeTwo._Project.Core.Localize.Localization
{
    public class LocalizeProvider
    {
        private readonly MergeTwo._Project.Core.Localize.Localization.Localization localization;
        
        private readonly Dictionary<string, LanguageData> data;
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="localization"></param>
        public LocalizeProvider(MergeTwo._Project.Core.Localize.Localization.Localization localization)
        {
            this.localization = localization;
            
            data = new Dictionary<string, LanguageData>();
        }
        
        /// <summary>
        /// 
        /// </summary>
        public void ClearData()
        {
            data.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private LanguageData Load(string category)
        {
            if (string.IsNullOrEmpty(category))
            {
                throw new Exception("category is empty");
            }
            
            if (IsContain(category))
            {
                throw new Exception("category is exist: " + category);
            }

            var name = localization.localCultureInfo.Name.ToLower().Replace("-",string.Empty);
            var path = $"LocalizationData/{name}/{category}";
            
            return Resources.Load<LanguageData>(path);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="category"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public string Get(string category, string key)
        {
            if (IsContain(category) == false)
            {
                var categoryData = Load(category);
                data.Add(category, categoryData);
            }
            
            try
            {
                return data[category].data[key];
            }
            catch (Exception e)
            {
                Debug.Log($"Key is not exist: {category}-{key} {e}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Check need load or not
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        private bool IsContain(string category)
        {
            return data.ContainsKey(category);
        }
    }
}