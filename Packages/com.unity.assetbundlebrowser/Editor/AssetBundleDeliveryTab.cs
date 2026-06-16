using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace AssetBundleBrowser
{
    [Serializable]
    internal class AssetBundleDeliveryTab
    {
        private const string k_SettingsPath   = "ProjectSettings/PADBundleDeliveryModes.json";
        private const string k_PADConfigPath  = "Library/PlayAssetPackConfig.json";
        private const float  k_RowHeight      = 22f;
        private const float  k_DropdownWidth  = 148f;
        private const float  k_DotSize        = 8f;

        private static readonly string[] k_ModeNames    = { "Do Not Package", "Install Time", "Fast Follow", "On Demand" };
        // Must match AssetPackDeliveryMode enum names exactly (used in JSON)
        private static readonly string[] k_ModeEnumNames = { "DoNotPackage", "InstallTime", "FastFollow", "OnDemand" };

        // per-mode accent colours (dot + folder tint)
        private static readonly Color[] k_ModeColors =
        {
            new Color(0.50f, 0.50f, 0.50f), // DoNotPackage  – grey
            new Color(0.25f, 0.78f, 0.35f), // InstallTime   – green
            new Color(1.00f, 0.68f, 0.18f), // FastFollow    – orange
            new Color(0.28f, 0.62f, 1.00f), // OnDemand      – blue
        };

        private static readonly Color k_RowEven    = new Color(0.19f, 0.19f, 0.19f, 1f);
        private static readonly Color k_RowOdd     = new Color(0.225f, 0.225f, 0.225f, 1f);
        private static readonly Color k_FolderBg   = new Color(0.22f, 0.22f, 0.27f, 1f);
        private static readonly Color k_HeaderLine = new Color(0.35f, 0.35f, 0.45f, 1f);

        // bundle name → delivery mode (0–3)
        private readonly Dictionary<string, int> _modes    = new Dictionary<string, int>();
        private readonly Dictionary<string, bool> _expanded = new Dictionary<string, bool>();

        private Vector2 _scroll;
        private string  _outputFolder  = "AssetBundles/Android";
        private string  _generatePath  = "Assets/_Project/Features/Systems/AssetBundles/AssetBundleName.cs";
        private int     _rowIdx; // used for alternating colour

        // ── serializable helpers ──────────────────────────────────────────

        [Serializable] class SettingsJson
        {
            public string       outputFolder  = "AssetBundles/Android";
            public string       generatePath  = "Assets/_Project/Features/Systems/AssetBundles/AssetBundleName.cs";
            public List<string> names  = new List<string>();
            public List<int>    values = new List<int>();
        }

        // Field names and types must exactly match SerializableAssetPackConfig /
        // SerializableMultiTargetingAssetBundle in the Google Play plugin.
        [Serializable] class PADConfigJson
        {
            public bool                    splitBaseModuleAssets;
            public string                  defaultTextureCompressionFormat = "Default"; // lowercase
            public List<PADBundleEntry>    assetBundles = new List<PADBundleEntry>();
            public List<PADAssetPackEntry> assetPacks   = new List<PADAssetPackEntry>();
        }

        [Serializable] class PADBundleEntry
        {
            public string           name;
            public string           deliveryMode = "DoNotPackage"; // lowercase, string not int
            public List<PADVariant> assetBundles = new List<PADVariant>();
        }

        [Serializable] class PADVariant
        {
            public string path;
            public string textureCompressionFormat = "Default"; // lowercase
        }

        [Serializable] class PADAssetPackEntry
        {
            public string name;
            public string deliveryMode = "DoNotPackage"; // lowercase, string
            public string path;
        }

        // ── lifecycle ─────────────────────────────────────────────────────

        internal void OnEnable()  => LoadSettings();
        internal void OnDisable() => SaveSettings();

        // ── GUI ───────────────────────────────────────────────────────────

        internal void OnGUI()
        {
            DrawToolbar();
            DrawOutputFolderRow();
            DrawColumnHeaders();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            _rowIdx = 0;
            DrawBundleTree();
            EditorGUILayout.EndScrollView();

            DrawSummaryBar();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton, GUILayout.Width(70)))
                PruneRemovedBundles();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Generate C#", EditorStyles.toolbarButton, GUILayout.Width(90)))
                GenerateBundleNamesClass();
            GUILayout.Space(4);
            if (GUILayout.Button("Sync to PAD", EditorStyles.toolbarButton, GUILayout.Width(100)))
                SyncToPADConfig();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawOutputFolderRow()
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Output Folder", GUILayout.Width(92));
            string v = EditorGUILayout.TextField(_outputFolder);
            if (v != _outputFolder) { _outputFolder = v; SaveSettings(); }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(2);
        }

        private void DrawColumnHeaders()
        {
            Rect r = EditorGUILayout.GetControlRect(false, 18f);
            EditorGUI.DrawRect(r, k_HeaderLine);
            var bold = EditorStyles.boldLabel;
            GUI.Label(new Rect(r.x + 28, r.y + 1, r.width - 28 - k_DropdownWidth - 6, 16), "Bundle Name", bold);
            GUI.Label(new Rect(r.xMax - k_DropdownWidth - 2, r.y + 1, k_DropdownWidth, 16), "Delivery Mode", bold);
            EditorGUILayout.Space(1);
        }

        // ── tree ──────────────────────────────────────────────────────────

        private void DrawBundleTree()
        {
            string[] all = AssetDatabase.GetAllAssetBundleNames();

            var root = new BundleNode();
            foreach (string name in all.OrderBy(n => n))
            {
                string[] parts = name.Split(new[] { "__" }, StringSplitOptions.None);
                var node = root;
                for (int i = 0; i < parts.Length - 1; i++)
                    node = node.GetOrAdd(parts[i]);
                node.AddLeaf(parts[parts.Length - 1], name);
            }

            DrawNodeContents(root, 0, "");
            GUILayout.Space(4);
        }

        private void DrawNodeContents(BundleNode node, int depth, string pathPrefix)
        {
            float indent = 8 + depth * 16f;

            foreach (var leaf in node.Leaves.OrderBy(l => l.Key))
                DrawBundleRow(leaf.Value, leaf.Key, indent);

            foreach (var child in node.Children.OrderBy(c => c.Key))
            {
                string key = string.IsNullOrEmpty(pathPrefix) ? child.Key : pathPrefix + "__" + child.Key;
                if (!_expanded.ContainsKey(key)) _expanded[key] = true;
                DrawFolderHeader(child.Key, key, child.Value, indent);
                if (_expanded[key])
                    DrawNodeContents(child.Value, depth + 1, key);
            }
        }

        private void DrawFolderHeader(string displayName, string key, BundleNode node, float indent)
        {
            var allLeaves = GetAllLeaves(node);
            Color tint = k_FolderBg;
            if (allLeaves.Count > 0)
            {
                int dominant = allLeaves
                    .Select(n => _modes.TryGetValue(n, out int m) ? m : 0)
                    .GroupBy(m => m).OrderByDescending(g => g.Count())
                    .First().Key;
                tint = Color.Lerp(k_FolderBg, k_ModeColors[dominant], 0.12f);
            }

            Rect r = EditorGUILayout.GetControlRect(false, 24f);
            EditorGUI.DrawRect(r, tint);

            // left accent bar at current indent level
            EditorGUI.DrawRect(new Rect(r.x + indent, r.y, 3, r.height), k_HeaderLine);

            string arrow = _expanded[key] ? "▾" : "▸";
            string label = $"  {arrow}  {displayName}  ({allLeaves.Count})";
            if (GUI.Button(new Rect(r.x + indent + 4, r.y + 2, r.width - indent - 4, r.height - 4), label, EditorStyles.boldLabel))
                _expanded[key] = !_expanded[key];
        }

        private static List<string> GetAllLeaves(BundleNode node)
        {
            var result = new List<string>();
            CollectLeaves(node, result);
            return result;
        }

        private static void CollectLeaves(BundleNode node, List<string> result)
        {
            foreach (var leaf in node.Leaves.Values)
                result.Add(leaf);
            foreach (var child in node.Children.Values)
                CollectLeaves(child, result);
        }

        private void DrawBundleRow(string fullName, string displayName, float indent)
        {
            if (!_modes.ContainsKey(fullName)) _modes[fullName] = 0;
            int modeVal = _modes[fullName];

            Rect r = EditorGUILayout.GetControlRect(false, k_RowHeight);
            EditorGUI.DrawRect(r, (_rowIdx++ % 2 == 0) ? k_RowEven : k_RowOdd);

            // mode colour dot
            float dotY = r.y + (r.height - k_DotSize) * 0.5f;
            EditorGUI.DrawRect(new Rect(r.x + indent, dotY, k_DotSize, k_DotSize), k_ModeColors[modeVal]);

            // bundle name
            float nameX   = r.x + indent + k_DotSize + 6;
            float nameW   = r.width - indent - k_DotSize - 6 - k_DropdownWidth - 6;
            GUI.Label(new Rect(nameX, r.y + 2, nameW, r.height - 2), displayName, EditorStyles.label);

            // delivery mode popup
            Rect pop = new Rect(r.xMax - k_DropdownWidth - 2, r.y + 2, k_DropdownWidth, r.height - 4);
            int newMode = EditorGUI.Popup(pop, modeVal, k_ModeNames);
            if (newMode != modeVal) { _modes[fullName] = newMode; SaveSettings(); }
        }

        // ── summary bar ───────────────────────────────────────────────────

        private void DrawSummaryBar()
        {
            int[] counts = new int[4];
            foreach (int m in _modes.Values)
                if (m >= 0 && m < 4) counts[m]++;

            Rect r = EditorGUILayout.GetControlRect(false, 20f);
            EditorGUI.DrawRect(r, k_FolderBg);

            string summary =
                $"InstallTime: {counts[1]}   FastFollow: {counts[2]}   OnDemand: {counts[3]}   DoNotPackage: {counts[0]}";
            GUI.Label(new Rect(r.x + 8, r.y + 2, r.width - 8, r.height), summary, EditorStyles.miniLabel);
        }

        // ── sync ──────────────────────────────────────────────────────────

        internal void SyncToPADConfig() => SyncToPADConfig(_outputFolder);

        internal void SyncToPADConfig(string outputFolder)
        {
            if (!string.IsNullOrEmpty(outputFolder)) _outputFolder = outputFolder;
            SaveSettings();
            WritePADConfig(_outputFolder);
            RefreshOpenPADWindows();
            Debug.Log($"[PAD Delivery] Synced {_modes.Count} bundles → {k_PADConfigPath}");
        }

        private void WritePADConfig(string outputFolder)
        {
            bool splitBase = false;
            if (File.Exists(k_PADConfigPath))
            {
                try
                {
                    var prev = JsonUtility.FromJson<PADConfigJson>(File.ReadAllText(k_PADConfigPath));
                    if (prev != null) splitBase = prev.splitBaseModuleAssets;
                }
                catch { }
            }

            string folder = outputFolder.Replace("\\", "/").TrimEnd('/');
            var config = new PADConfigJson { splitBaseModuleAssets = splitBase };

            foreach (var kvp in _modes.OrderBy(x => x.Key))
            {
                int modeIdx = Mathf.Clamp(kvp.Value, 0, k_ModeEnumNames.Length - 1);
                config.assetBundles.Add(new PADBundleEntry
                {
                    name         = kvp.Key,
                    deliveryMode = k_ModeEnumNames[modeIdx],
                    assetBundles = new List<PADVariant>
                    {
                        new PADVariant { path = $"{folder}/{kvp.Key}" }
                    }
                });
            }

            File.WriteAllText(k_PADConfigPath, JsonUtility.ToJson(config, true));
        }

        private static void RefreshOpenPADWindows()
        {
            // Iterate all open EditorWindows instead of Type.GetType to avoid assembly binding issues.
            const string k_PADWindowType = "Google.Android.AppBundle.Editor.Internal.AssetPacks.AssetDeliveryWindow";
            foreach (var w in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                if (w.GetType().FullName != k_PADWindowType) continue;
                w.GetType().GetMethod("ForceReload")?.Invoke(w, null);
            }
        }

        // ── settings ──────────────────────────────────────────────────────

        private void LoadSettings()
        {
            _modes.Clear();
            if (!File.Exists(k_SettingsPath)) return;
            try
            {
                var data = JsonUtility.FromJson<SettingsJson>(File.ReadAllText(k_SettingsPath));
                if (data == null) return;
                _outputFolder = string.IsNullOrEmpty(data.outputFolder) ? "AssetBundles/Android" : data.outputFolder;
                _generatePath = string.IsNullOrEmpty(data.generatePath)  ? "Assets/_Project/Features/Systems/AssetBundles/AssetBundleName.cs" : data.generatePath;

                // Chỉ load entry của bundle thực sự tồn tại — filter bỏ bundle cũ đã xóa/đổi tên
                var existing = new HashSet<string>(AssetDatabase.GetAllAssetBundleNames());
                for (int i = 0; i < data.names.Count && i < data.values.Count; i++)
                {
                    if (existing.Contains(data.names[i]))
                        _modes[data.names[i]] = data.values[i];
                }
            }
            catch { }
        }

        private void SaveSettings()
        {
            // Chỉ persist entry của bundle thực sự tồn tại — tránh ghi lại entry cũ đã xóa
            var existing = new HashSet<string>(AssetDatabase.GetAllAssetBundleNames());
            var data = new SettingsJson { outputFolder = _outputFolder, generatePath = _generatePath };
            foreach (var kvp in _modes)
            {
                if (!existing.Contains(kvp.Key)) continue;
                data.names.Add(kvp.Key);
                data.values.Add(kvp.Value);
            }
            File.WriteAllText(k_SettingsPath, JsonUtility.ToJson(data, true));
        }

        private void PruneRemovedBundles()
        {
            var existing = new HashSet<string>(AssetDatabase.GetAllAssetBundleNames());
            foreach (var k in _modes.Keys.Where(k => !existing.Contains(k)).ToList())
                _modes.Remove(k);
        }

        // ── C# code generation ────────────────────────────────────────────

        private void GenerateBundleNamesClass()
        {
            string path = _generatePath;
            string dir  = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string className = Path.GetFileNameWithoutExtension(path);
            string[] bundles = AssetDatabase.GetAllAssetBundleNames();
            string code = BuildClassCode(className, bundles);

            File.WriteAllText(path, code, Encoding.UTF8);
            AssetDatabase.ImportAsset(path);
            Debug.Log($"[BundleNames] Generated {bundles.Length} entries → {path}");
        }

        private static string BuildClassCode(string className, string[] bundles)
        {
            var root = new BundleNode();
            foreach (string name in bundles.OrderBy(n => n))
            {
                string[] parts = name.Split(new[] { "__" }, StringSplitOptions.None);
                var node = root;
                for (int i = 0; i < parts.Length - 1; i++)
                    node = node.GetOrAdd(parts[i]);
                node.AddLeaf(parts[parts.Length - 1], name);
            }

            var sb = new StringBuilder();
            sb.AppendLine("// Auto-generated by Asset Bundle Browser — Delivery tab.");
            sb.AppendLine("// Do not edit manually.");
            sb.AppendLine($"public static class {className}");
            sb.AppendLine("{");
            WriteNode(sb, root, 1);
            sb.Append("}");
            return sb.ToString();
        }

        private static void WriteNode(StringBuilder sb, BundleNode node, int depth)
        {
            string pad = new string(' ', depth * 4);

            // leaf constants first
            foreach (var leaf in node.Leaves.OrderBy(l => l.Key))
            {
                string identifier = ToIdentifier(leaf.Key);
                sb.AppendLine($"{pad}public const string {identifier} = \"{leaf.Value}\";");
            }

            // child folder classes
            bool firstChild = node.Leaves.Count == 0;
            foreach (var child in node.Children.OrderBy(c => c.Key))
            {
                if (!firstChild) sb.AppendLine();
                firstChild = false;

                string className = ToIdentifier(child.Key);
                sb.AppendLine($"{pad}public static class {className}");
                sb.AppendLine($"{pad}{{");
                WriteNode(sb, child.Value, depth + 1);
                sb.AppendLine($"{pad}}}");
            }
        }

        // Converts a token like "petal_plate_party" → "PetalPlateParty"
        private static string ToIdentifier(string token)
        {
            if (string.IsNullOrEmpty(token)) return "_";
            var parts = token.Split('_');
            var result = new StringBuilder();
            foreach (var p in parts)
            {
                if (p.Length == 0) continue;
                result.Append(char.ToUpper(p[0]));
                if (p.Length > 1) result.Append(p.Substring(1));
            }
            string id = result.ToString();
            // Ensure valid C# identifier start
            return char.IsDigit(id[0]) ? "_" + id : id;
        }

        // Simple tree node for building the nested class structure
        private class BundleNode
        {
            public Dictionary<string, BundleNode> Children { get; } = new Dictionary<string, BundleNode>();
            public Dictionary<string, string>     Leaves   { get; } = new Dictionary<string, string>();

            public BundleNode GetOrAdd(string key)
            {
                if (!Children.TryGetValue(key, out var child))
                {
                    child = new BundleNode();
                    Children[key] = child;
                }
                return child;
            }

            // displayName = last token, fullName = original bundle name string
            public void AddLeaf(string displayName, string fullName) => Leaves[displayName] = fullName;
        }
    }
}
