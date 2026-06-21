using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ColorLockJam.EditorTools
{
    /// <summary>
    /// Level configuration window for Color Lock Jam: edit grid size, timer, the keys placed inside the
    /// board and the locks mounted on the walls of a <see cref="LevelData"/> asset, with a solvability check.
    /// Open via menu "Color Lock Jam/Level Editor".
    /// </summary>
    public class CljLevelEditorWindow : EditorWindow
    {
        private LevelData _level;
        private Vector2 _scroll;
        private string _message = "";

        private static readonly string[] ColorNames = { "1 Red", "2 Blue", "3 Green", "4 Orange", "5 Purple", "6 Teal" };

        [MenuItem("Color Lock Jam/Level Editor")]
        public static void Open() => GetWindow<CljLevelEditorWindow>("CLJ Level Editor");

        private void OnGUI()
        {
            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                _level = (LevelData)EditorGUILayout.ObjectField("Level Asset", _level, typeof(LevelData), false);
                if (GUILayout.Button("Create New", GUILayout.Width(100))) CreateNew();
            }

            if (_level == null)
            {
                EditorGUILayout.HelpBox("Select or create a LevelData asset to edit.", MessageType.Info);
                return;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUI.BeginChangeCheck();

            _level.grid = Mathf.Clamp(EditorGUILayout.IntField("Grid (NxN)", _level.grid), 2, 12);
            _level.timerSeconds = Mathf.Max(1, EditorGUILayout.IntField("Timer (sec)", _level.timerSeconds));

            DrawKeys();
            DrawLocks();

            if (EditorGUI.EndChangeCheck()) EditorUtility.SetDirty(_level);

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Validate")) _message = Validate();
                if (GUILayout.Button("Save")) { AssetDatabase.SaveAssets(); _message = "Saved."; }
            }

            if (!string.IsNullOrEmpty(_message))
                EditorGUILayout.HelpBox(_message, _message.StartsWith("OK") ? MessageType.Info : MessageType.Warning);

            EditorGUILayout.EndScrollView();
        }

        private void DrawKeys()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Keys ({_level.keys.Count}) — inside the board", EditorStyles.boldLabel);
            int remove = -1;
            for (int i = 0; i < _level.keys.Count; i++)
            {
                var k = _level.keys[i];
                using (new EditorGUILayout.HorizontalScope("box"))
                {
                    k.colorId = EditorGUILayout.Popup(k.colorId - 1, ColorNames, GUILayout.Width(80)) + 1;
                    k.head = (HeadDirection)EditorGUILayout.EnumPopup(k.head, GUILayout.Width(90));
                    k.length = Mathf.Max(2, EditorGUILayout.IntField("Len", k.length, GUILayout.Width(70)));
                    k.anchorX = EditorGUILayout.IntField("X", k.anchorX, GUILayout.Width(60));
                    k.anchorY = EditorGUILayout.IntField("Y", k.anchorY, GUILayout.Width(60));
                    if (GUILayout.Button("X", GUILayout.Width(24))) remove = i;
                }
            }
            if (remove >= 0) _level.keys.RemoveAt(remove);
            if (GUILayout.Button("+ Add Key")) _level.keys.Add(new KeySpec());
        }

        private void DrawLocks()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Locks ({_level.locks.Count}) — on the walls", EditorStyles.boldLabel);
            int remove = -1;
            for (int i = 0; i < _level.locks.Count; i++)
            {
                var l = _level.locks[i];
                using (new EditorGUILayout.HorizontalScope("box"))
                {
                    l.colorId = EditorGUILayout.Popup(l.colorId - 1, ColorNames, GUILayout.Width(80)) + 1;
                    l.capacity = Mathf.Max(1, EditorGUILayout.IntField("Slots", l.capacity, GUILayout.Width(80)));
                    l.side = (WallSide)EditorGUILayout.EnumPopup(l.side, GUILayout.Width(80));
                    l.slot = EditorGUILayout.IntField("Slot", l.slot, GUILayout.Width(70));
                    if (GUILayout.Button("X", GUILayout.Width(24))) remove = i;
                }
            }
            if (remove >= 0) _level.locks.RemoveAt(remove);
            if (GUILayout.Button("+ Add Lock")) _level.locks.Add(new LockSpec());
        }

        private void CreateNew()
        {
            var path = EditorUtility.SaveFilePanelInProject("New Level", "CljLevel", "asset", "Create a new level asset",
                "Assets/_Project/Features/ColorLockJam/Level");
            if (string.IsNullOrEmpty(path)) return;
            var asset = CreateInstance<LevelData>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            _level = asset;
        }

        /// <summary>Check bounds, key overlaps, and that each color has enough keys to fill all its lock slots.</summary>
        private string Validate()
        {
            var occupied = new HashSet<Vector2Int>();
            foreach (var k in _level.keys)
            {
                bool horizontal = k.head is HeadDirection.Left or HeadDirection.Right;
                for (int i = 0; i < Mathf.Max(2, k.length); i++)
                {
                    var c = horizontal
                        ? new Vector2Int(k.anchorX + i, k.anchorY)
                        : new Vector2Int(k.anchorX, k.anchorY + i);
                    if (c.x < 0 || c.x >= _level.grid || c.y < 0 || c.y >= _level.grid)
                        return $"Key (color {k.colorId}) is out of bounds at cell {c}.";
                    if (!occupied.Add(c))
                        return $"Two keys overlap at cell {c}.";
                }
            }

            var keyCount = _level.keys.GroupBy(k => k.colorId).ToDictionary(g => g.Key, g => g.Count());
            var slotCount = _level.locks.GroupBy(l => l.colorId).ToDictionary(g => g.Key, g => g.Sum(l => Mathf.Max(1, l.capacity)));
            foreach (var kv in slotCount)
            {
                keyCount.TryGetValue(kv.Key, out int keys);
                if (keys < kv.Value)
                    return $"Color {kv.Key}: {keys} keys but {kv.Value} lock slots — not enough keys to open all locks.";
            }

            return "OK — level looks solvable (bounds, no overlaps, enough keys per color).";
        }
    }
}
