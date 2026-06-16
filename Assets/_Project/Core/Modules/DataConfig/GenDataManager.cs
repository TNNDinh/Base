using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

public static class GenDataManager
{
    private const string ScriptPath = "/{0}/Core/Modules/DataConfig/";
    private const string DefaultClassName = "DataManager";

    private static List<string> ExceptionsList = new()
    {
        "Passive_",
        "Skill_",
    };

    private static string template =
        "using UnityEngine;\r\nusing System.Collections.Generic;\r\nusing Assets.Scripts._4.CORE.Extensions;\r\n\r\npublic partial class ${name}\r\n{\r\n${properties}\r\n\r\n}";

    private static string subTemplate = "\r\n     ${name},";
    private static string format = "\r\n\r\n\tpublic static ${collection} ${nameField} => Get<${collection}>();";

    private static string methodGet =
        "\tpublic static T Get<T>() where T : Object\n    " +
        "{\n        " +
        "var key =  typeof(T).Name;" +
        "\n        if (cacheConfig.TryGetValue(key, out var value))" +
        "\n        {" +
        "\n            return value as T;" +
        "\n        }" +
        "\n\n        var nameField = typeof(T).Name.ReplaceLast(\"Collection\", \"\");" +
        "\n        var field = typeof(CsvAssetDir).GetField(nameField);" +
        "\n        var path = field.GetValue(null);" +
        "\n        var config = ResLoader.Load<T>(path.ToString());" +
        "\n        cacheConfig.Add(key, config);" +
        "\n        return config;    " +
        "\n}\n" +
        "\n    public static void Clear()\n    {\n        cacheConfig = new();\n    }\n" +
        "\n";

    private static string dictionaryCache =
        "\r\n\r\n\tprivate static Dictionary<string, Object> cacheConfig = new Dictionary<string, Object>();";

    private static string Generate()
    {
        StringBuilder propertiesBuf = new StringBuilder();

        var bindingFlags = BindingFlags.Instance |
                           BindingFlags.NonPublic |
                           BindingFlags.Public;

        var myClassType = typeof(CsvAssetDir);

        var fields = myClassType.GetFields(BindingFlags.Public | BindingFlags.Static);

        propertiesBuf.Append(methodGet);
        propertiesBuf.Append(dictionaryCache);

        foreach (var field in fields)
        {
            if (ExceptionsList.Any(x => field.Name.StartsWith(x)))
                continue;

            propertiesBuf.Append(SetUpClass(field.Name));
        }

        var code = template.Replace("${name}", DefaultClassName);
        code = code.Replace("${properties}", propertiesBuf.ToString());
        return code;
    }

    private static string SetUpClass(string fieldName)
    {
        var collection = fieldName + "Collection";
        var code = format.Replace("${nameField}", fieldName).Replace("${collection}", collection);
        return code;
    }

    private static void WriteFile(string code)
    {
        // path to write code
        var writeFolder = Application.dataPath + string.Format(ScriptPath, "_Project");
        if (!Directory.Exists(writeFolder))
            Directory.CreateDirectory(writeFolder);

        File.WriteAllText(writeFolder + DefaultClassName + ".cs", code);
    }

    public static void GenFullProcess()
    {
        var code = Generate();

        WriteFile(code);
    }
}