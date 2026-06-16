using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Assets.Scripts._4.CORE.Modules.CsvReader
{
    public static class AssetPathGenerate
    {
        /// <summary>
        /// Link tạo file .cs
        /// </summary>
        private const string ScriptPath = @"/Assets/_Project/Core/Modules/CsvReader/";

        /// <summary>
        /// Class name
        /// </summary>
        private const string DefaultClassName = "CsvAssetDir";

        private const string format = "\npublic const string {0} = \"{1}\";";
        private const string template = "public static class ${name}\r\n{${format}\n}";

        public static void Generate(string folderPath)
        {
            var files = Directory.EnumerateFiles("Assets/" + folderPath, "*.asset", SearchOption.AllDirectories)
                .ToArray();
            StringBuilder propertiesBuf = new StringBuilder();
            foreach (var file in files)
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                propertiesBuf.Append(string.Format(format, fileName,
                    Path.GetDirectoryName(file).Replace(@"\", "/").Replace("Assets/_Project/Resources/", "") + "/" +
                    fileName));
            }

            var code = template.Replace("${name}", DefaultClassName);
            code = code.Replace("${format}", propertiesBuf.ToString());

            WriteFile(code);
        }

        private static void WriteFile(string code)
        {
            // path to write code
            var writeFolder = Environment.CurrentDirectory + ScriptPath;
            if (!Directory.Exists(writeFolder))
                Directory.CreateDirectory(writeFolder);

            File.WriteAllText(writeFolder + DefaultClassName + ".cs", code);
        }
    }
}