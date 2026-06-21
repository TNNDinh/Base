using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Self-assembling PLACEHOLDER gameplay scene for Color Lock Jam (no art required).
    /// Builds a walled board: a grid floor framed by walls, colored LOCKS mounted on the walls (facing in),
    /// and colored KEYS sitting inside the board. Keys drag to a same-color lock on the wall.
    /// Replace cubes with art prefabs + a LevelConfig-driven board once available.
    /// </summary>
    public class CljSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private BoardController _board;
        [SerializeField] private GameplayController _gameplay;

        [Header("Placeholder layout")]
        [SerializeField] private int _colorCount = 4;
        [SerializeField] private float _boardSize = 5f; // NxN grid (world units, cell = 1)

        // Placeholder palette (id -> color). Mirrors the first ColorConfig entries until the .asset exists.
        private static readonly Color[] PALETTE =
        {
            new Color(1f, 0.17f, 0.09f),    // 1 red
            new Color(0.11f, 0.51f, 0.99f), // 2 blue
            new Color(0.60f, 0.98f, 0.25f), // 3 green
            new Color(1f, 0.45f, 0.14f),    // 4 orange
            new Color(0.61f, 0.21f, 1f),    // 5 purple
        };

        private static readonly Color WallColor = new Color(0.45f, 0.47f, 0.55f);
        private static readonly Color FloorColor = new Color(0.86f, 0.87f, 0.90f);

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

            float half = _boardSize * 0.5f;
            BuildWalls(half);

            int colors = Mathf.Clamp(_colorCount, 1, PALETTE.Length);

            // Locks are mounted ON the walls (facing inward); keys sit INSIDE the board.
            var lockSlots = new[]
            {
                new Vector3(-1.5f, half, -0.3f),  // top wall
                new Vector3(1.5f, half, -0.3f),   // top wall
                new Vector3(-half, 0.8f, -0.3f),  // left wall
                new Vector3(half, -0.8f, -0.3f),  // right wall
                new Vector3(0f, -half, -0.3f),    // bottom wall
            };
            var keyCells = new[]
            {
                new Vector3(-1.5f, 1.0f, -0.5f),
                new Vector3(1.5f, -1.0f, -0.5f),
                new Vector3(-1.0f, -1.2f, -0.5f),
                new Vector3(1.2f, 1.2f, -0.5f),
                new Vector3(0f, 0f, -0.5f),
            };

            for (int i = 0; i < colors; i++)
            {
                int colorId = i + 1;
                var color = PALETTE[i];

                var lockGo = CreateBox($"Lock_{colorId}", lockSlots[i], new Vector3(0.85f, 0.6f, 0.3f), color, true);
                var lockComp = lockGo.AddComponent<Lock>();
                lockComp.Init(colorId, 1);
                _board.RegisterLock(lockComp);

                var keyGo = CreateBox($"Key_{colorId}", keyCells[i], new Vector3(0.45f, 0.9f, 0.3f), color, true);
                var keyComp = keyGo.AddComponent<Key>();
                keyComp.Init(colorId);
                keyGo.AddComponent<KeyDragInput>();
                _board.RegisterKey(keyComp);
            }
        }

        private void BuildWalls(float half)
        {
            const float t = 0.6f;
            float wc = half + t * 0.5f;
            float span = _boardSize + 2f * t;

            CreateBox("Board_Floor", new Vector3(0f, 0f, 0.5f), new Vector3(_boardSize, _boardSize, 0.1f), FloorColor, false);
            CreateBox("Wall_Top", new Vector3(0f, wc, 0f), new Vector3(span, t, 0.5f), WallColor, false);
            CreateBox("Wall_Bottom", new Vector3(0f, -wc, 0f), new Vector3(span, t, 0.5f), WallColor, false);
            CreateBox("Wall_Left", new Vector3(-wc, 0f, 0f), new Vector3(t, span, 0.5f), WallColor, false);
            CreateBox("Wall_Right", new Vector3(wc, 0f, 0f), new Vector3(t, span, 0.5f), WallColor, false);
        }

        private static GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Color color, bool keepCollider)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;

            if (!keepCollider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Destroy(col);
            }

            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
            if (shader != null)
            {
                go.GetComponent<Renderer>().material = new Material(shader) { color = color };
            }
            else
            {
                go.GetComponent<Renderer>().material.color = color;
            }

            return go;
        }
    }
}
