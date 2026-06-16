#if UNITY_EDITOR
using Assets.Scripts._4.CORE.Security;
using Cysharp.Threading.Tasks;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace Assets.Scripts._4.CORE.Modules.CsvReader
{
    public static class CsvImportManager
    {
        private static readonly string CachedFile = "FileInfo.txt";

        private static List<string> _ignoreFile = new List<string>()
        {
            "Localization.csv"
        };

        public static void ImportAllData(bool isForce = false)
        {
            //Localize
            //LoadData<LocalizationCollection>().Forget();

            if (isForce)
            {
                AssetDatabase.ImportAsset(Path.Combine(BasePostProcessor.CSV_FULL_PATH), ImportAssetOptions.ImportRecursive);
                EditorUtility.DisplayDialog("Infomation", "Load success", "OK");
            }
            else
            {
                var allCsv =
                    new DirectoryInfo(Path.Combine(BasePostProcessor.CSV_FULL_PATH)).GetFiles("*.csv",
                        SearchOption.AllDirectories);
                var allinfor = new Dictionary<string, string>();
                var allCsvEncode = File.Exists(BasePostProcessor.CSV_FULL_PATH + CachedFile)
                    ? File.ReadAllLines(BasePostProcessor.CSV_FULL_PATH + CachedFile)
                    : new string[0];
                if (allCsvEncode.Length > 0)
                {
                    allinfor = allCsvEncode.ToDictionary(x => x.Split(';')[0], x => x.Split(';')[1]);
                }

                foreach (var file in allCsv)
                {
                    if (_ignoreFile.Contains(file.Name))
                    {
                        continue;
                    }

                    var c = Directory.GetCurrentDirectory();
                    var a = Path.Combine(file.FullName);
                    var finalPath = file.FullName.Replace(c, "").Replace(@"\", "/").Remove(0, 1);

                    var encodeSaved = allinfor.GetValueOrDefault(finalPath);
                    var fileEncode = SecuritySystems.GenMD5File(finalPath);

                    if (encodeSaved != fileEncode)
                    {
                        try
                        {
                            AssetDatabase.ImportAsset(Path.Combine(finalPath), ImportAssetOptions.ImportRecursive);
                            if (encodeSaved == "")
                            {
                                allinfor.Add(finalPath, fileEncode);
                            }
                            else
                            {
                                allinfor[finalPath] = fileEncode;
                            }
                        }
                        catch (Exception e)
                        {
                            Debug.Log($"Lỗi csv {finalPath}");
                            throw;
                        }
                    }
                }

                //Tạo file mới và đẩy vào list
                using (StreamWriter file = new StreamWriter(BasePostProcessor.CSV_FULL_PATH + CachedFile))
                    foreach (var entry in allinfor)
                    {
                        var result = string.Format("{0};{1}", entry.Key, entry.Value);
                        file.WriteLine(result);
                    }

                EditorUtility.DisplayDialog("Infomation", "Load success", "OK");
            }
        }

        #region Import data Online

        public static readonly string ExportCsv = "/export?format=csv";
        private static UnityWebRequest _webRequest;

        private static readonly Dictionary<Type, string> DataLinks = new Dictionary<Type, string>
        {
            {
                typeof(LocalizationCollection),
                "https://docs.google.com/spreadsheets/d/1VI0JjZNuhu9nA2aZdJtH4sfo-OeGFMlYW30mz_HI5i0"
            },
        };

        private static async UniTask LoadData<T>(string customPath = "") where T : ScriptableObject
        {
            _webRequest = UnityWebRequest.Get(DataLinks[typeof(T)] + ExportCsv);
            _webRequest.downloadHandler = new DownloadHandlerBuffer();
            await _webRequest.SendWebRequest();

            if (!_webRequest.isDone)
            {
                return;
            }

            if (_webRequest.result is UnityWebRequest.Result.ConnectionError
                or UnityWebRequest.Result.ProtocolError)
            {
                ShowStatus<T>(false);
            }
            else
            {
                GenerateData<T>(_webRequest.downloadHandler.text);
            }

            //ShowStatus<T>();
        }

        private static void ShowStatus<T>(bool isSuccess = true, string message = "")
        {
            Debug.Log((!isSuccess ? "Failed: " : "Success: ") + typeof(T).Name +
                      (!string.IsNullOrEmpty(message) ? " - " + message : ""));
        }

        private static void GenerateData<T>(string data) where T : ScriptableObject
        {
            //var datas = CSVReaderManager.SplitCsvGrid(data);
            //var asset = CreateOrLoadAsset<T>(typeof(T).Name.Replace(BasePostProcessor.COLLECTION_SUFFIX, ""));
            //((ICsvCustomData)asset).ImportData(datas);
            //EditorUtility.SetDirty(asset);
            //AssetDatabase.SaveAssets();

            //Custom thêm lưu file localize
            // using (StreamWriter file = new StreamWriter(BasePostProcessor.CSV_FULL_PATH + "Localization.csv"))
            // {
            //     var result = CsvReader.ParseCsv(data);
            //     string a = "";
            //     for (var i = 0; i < result.Count; i++)
            //     {
            //         var lang = result[i];
            //         for (var j = 0; j < lang.Length; j++)
            //         {
            //             a += lang[j].Replace("\n", "\\n").Replace("\r", "").Replace("\"", "")
            //                 .Replace("\"\"", "\"").Replace(",", "%%") + "," + (j == lang.Length - 1 ? "\n" : "");
            //         }
            //     }
            //
            //     file.WriteLine(a);
            // }

            AssetDatabase.Refresh();
        }

        //private static T CreateOrLoadAsset<T>(string fileName) where T : ScriptableObject
        //{
        //    var path = BasePostProcessor.ASSET_PATH;
        //    var fullPathName = path + (fileName + ".asset");
        //    var result = AssetDatabase.LoadAssetAtPath<T>(fullPathName);

        //    if (result == null)
        //    {
        //        if (!Directory.Exists(path))
        //            Directory.CreateDirectory(path);

        //        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), fullPathName);
        //        AssetDatabase.SaveAssets();
        //        AssetDatabase.Refresh();
        //        return CreateOrLoadAsset<T>(fileName);
        //    }

        //    return result;
        //}

        #endregion
    }
}
#endif