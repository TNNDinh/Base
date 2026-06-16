using System;
using MergeTwo.CsvTools;
using MergeTwo._Project.Core.Localize.Dictionary;
using UnityEngine;
#if UNITY_EDITOR
#endif

namespace MergeTwo._Project.Core.Localize.Localization
{
    public class LanguageData : ScriptableObject, ICsvCustomData
    {
        public StringStringDictionary data;

        public void ImportData(string data)
        {
            try
            {
                var rows = CsvReader.Deserialize<RowData>(data, null, '~');

                this.data.Clear();
                foreach (var row in rows)
                {
                    this.data.Add(row.key, row.value);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"ImportData failed: {this.name}");
            }

        }
        public class RowData
        {
            public string key;
            public string value;
        }
    }
}