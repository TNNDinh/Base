using System.Collections.Generic;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Self-assembling PLACEHOLDER gameplay scene for Color Lock Jam (no art required). Spawns colored cube
    /// keys + locks, registers them with the board, and starts the level. Replace with art prefabs + a
    /// level-data driven board (LevelConfig .asset) once available.
    /// </summary>
    public class CljSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private BoardController _board;
        [SerializeField] private GameplayController _gameplay;

        [Header("Placeholder layout")]
        [SerializeField] private int _colorCount = 3;
        [SerializeField] private int _pairsPerColor = 1;
        [SerializeField] private float _spacing = 1.6f;

        // Placeholder palette (id -> color). Mirrors the first ColorConfig entries until the .asset exists.
        private static readonly Color[] PALETTE =
        {
            new Color(1f, 0.17f, 0.09f), // 1 red
            new Color(0.11f, 0.51f, 0.99f), // 2 blue
            new Color(0.60f, 0.98f, 0.25f), // 3 green
            new Color(1f, 0.45f, 0.14f), // 4 orange
            new Color(0.61f, 0.21f, 1f), // 5 purple
        };

        private void Awake()
        {
            if (_board == null) _board = GetComponent<BoardController>();
            if (_gameplay == null) _gameplay = GetComponent<GameplayController>();
        }

        private void Start()
        {
            EnsurePlayerData();
            BuildPlaceholderBoard();
            if (_gameplay != null) _gameplay.StartLevel();
        }

        /// <summary>
        /// Bare-scene safety: the real game loads DataPlayer modules at boot. In this standalone test scene
        /// we load the ones gameplay touches so their dataBase is initialized (avoids NRE in services).
        /// </summary>
        private void EnsurePlayerData()
        {
            DataPlayer.GetModule<PlayerProgression>().Load();
            DataPlayer.GetModule<PlayerWallet>().Load();
            DataPlayer.GetModule<PlayerBooster>().Load();
        }

        private void BuildPlaceholderBoard()
        {
            if (_board == null) return;

            int colors = Mathf.Clamp(_colorCount, 1, PALETTE.Length);
            int total = colors * _pairsPerColor;
            int index = 0;

            for (int c = 0; c < colors; c++)
            {
                int colorId = c + 1;
                for (int p = 0; p < _pairsPerColor; p++)
                {
                    float x = (index - (total - 1) * 0.5f) * _spacing;

                    var lockObj = CreateCube($"Lock_{colorId}_{p}", new Vector3(x, _spacing, 0f), PALETTE[c]);
                    var lockComp = lockObj.AddComponent<Lock>();
                    lockComp.Init(colorId, 1);
                    _board.RegisterLock(lockComp);

                    var keyObj = CreateCube($"Key_{colorId}_{p}", new Vector3(x, -_spacing, 0f), PALETTE[c]);
                    var keyComp = keyObj.AddComponent<Key>();
                    keyComp.Init(colorId);
                    keyObj.AddComponent<KeyDragInput>();
                    _board.RegisterKey(keyComp);

                    index++;
                }
            }
        }

        private static GameObject CreateCube(string name, Vector3 pos, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;

            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
            if (shader != null)
            {
                var mat = new Material(shader) { color = color };
                go.GetComponent<Renderer>().material = mat;
            }
            else
            {
                go.GetComponent<Renderer>().material.color = color;
            }

            return go;
        }
    }
}
