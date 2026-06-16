using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public class CSVReaderManager
{
    public TextAsset csvFile;
    
    static string SPLIT_RE = ",";
    static string SPLIT_TSV = "\t";
    //static string SPLIT_RE = @",(?=(?:[^""]*""[^""]*"")*(?![^""]*""))";
    static string LINE_SPLIT_RE = @"\r\n|\n\r|\n|\r";
    //static string LINE_SPLIT_RE = @"\n|\r";
    static char[] TRIM_CHARS = { '\"' };
    static string comma = "|";


    /// <summary>
    /// Get dữ liệu index các cột
    /// </summary>
    /// <param name="datas"></param>
    /// <returns></returns>
    public static Dictionary<string, int> GetColumnNameIndex(string[,] datas)
    {
        var result = new Dictionary<string, int>();
        var column = datas.GetLength(0);
        for (int i = 0; i < column; i++)
        {
            if (string.IsNullOrEmpty(datas[i, 0]))
                return result;
            result.Add(datas[i, 0], i);
        }

        return result;
    }

    public void Start()
    {
        string[,] grid = SplitCsvGrid(csvFile.text);
        Debug.Log("size = " + (1 + grid.GetUpperBound(0)) + "," + (1 + grid.GetUpperBound(1)));

        DebugOutputGrid(grid);
    }

    // outputs the content of a 2D array, useful for checking the importer
    static public void DebugOutputGrid(string[,] grid)
    {
        string textOutput = "";
        for (int y = 0; y < grid.GetUpperBound(1); y++)
        {
            for (int x = 0; x < grid.GetUpperBound(0); x++)
            {

                textOutput += grid[x, y];
                textOutput += "|";
            }

            textOutput += "\n";
        }

        Debug.Log(textOutput);
    }

    // splits a CSV file into a 2D string array
    public static string[,] SplitCsvGrid(string csvText)
    {
        string[] lines = csvText.Split("\n"[0]);

        // finds the max width of row
        int width = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            string[] row = SplitCsvLine(lines[i]);
            width = Mathf.Max(width, row.Length);
        }

        // creates new 2D string grid to output to
        string[,] outputGrid = new string[width, lines.Length];
        for (int y = 0; y < lines.Length; y++)
        {
            string[] row = SplitCsvLine(lines[y]);
            for (int x = 0; x < row.Length; x++)
            {
                outputGrid[x, y] = row[x];

                // This line was to replace "" with " in my output. 
                // Include or edit it as you wish.
                outputGrid[x, y] = outputGrid[x, y].Replace("\"\"", "\"");
            }
        }

        return outputGrid;
    }

    // splits a CSV row 
    public static string[] SplitCsvLine(string line)
    {
        return (from System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(line,
                @"(((?<x>(?=[,\r\n]+))|""(?<x>([^""]|"""")+)""|(?<x>[^,\r\n]+)),?)",
                System.Text.RegularExpressions.RegexOptions.ExplicitCapture)
                select m.Groups[1].Value).ToArray();
    }
    
    public static List<List<Dictionary<string, string>>> GetListGroupCSV(List<Dictionary<string, string>> csvData,
        string tagSeparator)
    {
        List<List<Dictionary<string, string>>> result = new List<List<Dictionary<string, string>>>();
        List<Dictionary<string, string>> csvListOfElement = new List<Dictionary<string, string>>();
        string groupIdentify = string.Empty;
        foreach (Dictionary<string, string> row in csvData)
        {
            if (row.ContainsKey(tagSeparator) && !row[tagSeparator].Equals(""))
            {
                string groupIdentifyNext = row[tagSeparator].Trim();
                if (!string.IsNullOrEmpty(groupIdentifyNext))
                {
                    if (string.IsNullOrEmpty(groupIdentify))
                    {
                        groupIdentify = groupIdentifyNext;
                    }

                    if (!groupIdentifyNext.Equals(groupIdentify))
                    {
                        result.Add(csvListOfElement);
                        csvListOfElement = new List<Dictionary<string, string>>();

                        groupIdentify = groupIdentifyNext;
                    }
                }
            }

            csvListOfElement.Add(row);
        }

        if (!string.IsNullOrEmpty(groupIdentify))
        {
            result.Add(csvListOfElement);
        }

        if (result.Count == 0)
        {
            return new List<List<Dictionary<string, string>>> { csvData };
        }

        return result;
    }

    public static List<Dictionary<string, string>> Read(TextAsset data)
    {
        return Read(data.text);
    }

    public static List<Dictionary<string, string>> Read(string content, bool lowerCaseKey = false)
    {
        return ReadSpecialSplit(content, lowerCaseKey, SPLIT_RE);
    }

    public static List<Dictionary<string, string>> ReadSpecialSplit(string content, bool lowerCaseKey = false , string keySplit = ",")
    {
        var list = new List<Dictionary<string, string>>();
        var lines = Regex.Split(content, LINE_SPLIT_RE);
        if (lines.Length <= 1)
            return list;

        var header = Regex.Split(lines[0], keySplit);
        for (var i = 1; i < lines.Length; i++)
        {

            var values = Regex.Split(lines[i], keySplit);
            if (values.Length == 0)
                continue;

            bool isEmptyAll = true;
            for (int j = 0; j < values.Length; j++)
            {
                if (!values[j].Equals(""))
                {
                    isEmptyAll = false;
                    break;
                }
            }
            if (isEmptyAll)
            {
                continue;
            }

            var entry = new Dictionary<string, string>();
            for (var j = 0; j < header.Length && j < values.Length; j++)
            {
                string value = values[j];
                value = value.TrimStart(TRIM_CHARS).TrimEnd(TRIM_CHARS);
                value = value.Replace(comma, ",");
                var key = lowerCaseKey ? header[j].ToLower() : header[j];
                key = key.TrimStart(' ').TrimEnd(' ');
                entry[key] = value;
            }
            list.Add(entry);
        }
        return list;
    }
    
}