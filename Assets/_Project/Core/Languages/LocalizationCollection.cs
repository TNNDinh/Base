using Assets.Scripts._4.CORE.Languages;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LocalizationCollection : ScriptableObject, ICsvCustomData
{
    public List<LocalizationModel> Localizes;

    public void ImportData(string data)
    {
        var datas = CSVReaderManager.SplitCsvGrid(data);
        
        var columnName = CSVReaderManager.GetColumnNameIndex(datas);

        var result = new List<LocalizationModel>();

        //Khởi tạo các ngôn ngữ khác nhau
        var col = datas.GetLength(0);

        for (int i = 1; i < col; i++)
        {
            if (!string.IsNullOrEmpty(datas[i, 0]))
                result.Add(new LocalizationModel
                {
                    Language = (LanguageTypes)Enum.Parse(typeof(LanguageTypes), datas[i, 0]),
                    Contents = new List<LocalizationContentModel>()
                });
        }

        //Nhập dữ liệu ngôn ngữ
        var row = datas.GetLength(1);
        for (int y = 1; y < row; y++)
        {
            var key = datas[columnName["Key"], y];
            if (key == null)
                return;

            if (!key.StartsWith("//") && !string.IsNullOrEmpty(key))
            {
                var count = result.Count;
                for (int i = 0; i < count; i++)
                {
                    result[i].Contents.Add(new LocalizationContentModel
                    {
                        Key = key,
                        Content = datas[i + 1, y].Replace("%%", ",")
                    });
                }
            }
            Localizes = result;
        }
    }

    /// <summary>
    /// Lấy dữ liệu ngôn ngữ
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public string GetContent(string key)
    {
        try
        {
            return Localizes[LanguageConfig.LanguageSelected].Contents.FirstOrDefault(x => x.Key == key).Content.Replace("\\n", "\n");
        }
        catch
        {
            return "err: " + key;
        }
    }
}