using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Self-assembling PLACEHOLDER gameplay scene for Color Lock Jam (no art required).
    /// Walled board with a logical grid: multi-cell KEYS (>= 2 connected cubes) sit on grid cells and slide
    /// cell-to-cell without pushing each other; multi-slot LOCKS are mounted flush on the walls. Exactly
    /// enough keys per color exist to fill every lock. Replace cubes with art prefabs once available.
    /// </summary>
    public class CljSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private BoardController _board;
        [SerializeField] private GameplayController _gameplay;
        [SerializeField] private LevelData _level;    // optional — when set, the board is built from it
        [SerializeField] private int _grid = 5;       // NxN cells (overridden by _level.grid)
        [SerializeField] private float _cell = 1f;

        private static readonly Color Red = new Color(1f, 0.17f, 0.09f);
        private static readonly Color Blue = new Color(0.11f, 0.51f, 0.99f);
        private static readonly Color Green = new Color(0.60f, 0.98f, 0.25f);
        private static readonly Color WallColor = new Color(0.45f, 0.47f, 0.55f);
        private static readonly Color FloorColor = new Color(0.86f, 0.87f, 0.90f);

        // Palette indexed by colorId (1-based): red, blue, green, orange, purple, teal.
        private static readonly Color[] Palette =
        {
            new Color(1f, 0.17f, 0.09f), new Color(0.11f, 0.51f, 0.99f), new Color(0.60f, 0.98f, 0.25f),
            new Color(1f, 0.45f, 0.14f), new Color(0.61f, 0.21f, 1f), new Color(0.01f, 0.97f, 0.64f),
        };

        private static Color ColorOf(int id) => Palette[Mathf.Clamp(id - 1, 0, Palette.Length - 1)];

        private const float WallThickness = 0.6f;
        private const float Depth = 2f;
        private const float KeyZ = -0.5f;

        private void Awake()
        {
            if (_board == null) _board = GetComponent<BoardController>();
            if (_gameplay == null) _gameplay = GetComponent<GameplayController>();
        }

        private void Start()
        {
            EnsurePlayerData();

            if (_level != null)
            {
                BuildFromLevel(_level);
                if (_gameplay != null) _gameplay.StartLevel(_level.timerSeconds);
            }
            else
            {
                BuildPlaceholderBoard();
                if (_gameplay != null) _gameplay.StartLevel();
            }
        }

        private void BuildFromLevel(LevelData level)
        {
            _grid = Mathf.Max(2, level.grid);
            float half = _grid * _cell * 0.5f;
            BuildWalls(half);
            _board.ConfigureGrid(_grid, _grid, _cell);

            foreach (var l in level.locks)
            {
                ComputeLockTransform(l, half, out var pos, out var scale);
                SpawnLock(l.colorId, Mathf.Max(1, l.capacity), pos, scale, ColorOf(l.colorId));
            }

            foreach (var k in level.keys)
            {
                SpawnKey(k.colorId, ColorOf(k.colorId), k.orientation, Mathf.Max(2, k.length),
                    new Vector2Int(k.anchorX, k.anchorY));
            }
        }

        private void ComputeLockTransform(LockSpec spec, float half, out Vector3 pos, out Vector3 scale)
        {
            float along = (spec.slot - (_grid - 1) * 0.5f) * _cell;
            float lengthAlong = spec.capacity * 0.75f + 0.4f;
            switch (spec.side)
            {
                case WallSide.Bottom:
                    pos = new Vector3(along, -half, -0.3f); scale = new Vector3(lengthAlong, WallThickness, Depth); break;
                case WallSide.Left:
                    pos = new Vector3(-half, along, -0.3f); scale = new Vector3(WallThickness, lengthAlong, Depth); break;
                case WallSide.Right:
                    pos = new Vector3(half, along, -0.3f); scale = new Vector3(WallThickness, lengthAlong, Depth); break;
                default: // Top
                    pos = new Vector3(along, half, -0.3f); scale = new Vector3(lengthAlong, WallThickness, Depth); break;
            }
        }

        private void EnsurePlayerData()
        {
            DataPlayer.GetModule<PlayerProgression>().Load();
            DataPlayer.GetModule<PlayerWallet>().Load();
            DataPlayer.GetModule<PlayerBooster>().Load();
        }

        private void BuildPlaceholderBoard()
        {
            if (_board == null) return;

            float half = _grid * _cell * 0.5f;
            BuildWalls(half);
            _board.ConfigureGrid(_grid, _grid, _cell);

            // Locks mounted flush on the walls (capacity = number of keys of that color).
            SpawnLock(1, 2, new Vector3(0f, half, -0.3f), new Vector3(1.5f, WallThickness, Depth), Red);
            SpawnLock(2, 2, new Vector3(-half, 0.5f, -0.3f), new Vector3(WallThickness, 1.5f, Depth), Blue);
            SpawnLock(3, 1, new Vector3(half, -1f, -0.3f), new Vector3(WallThickness, 0.9f, Depth), Green);

            // Keys: connected cubes (length 2) placed on grid cells (anchor in cell coords, no overlaps).
            SpawnKey(1, Red, KeyOrientation.Horizontal, 2, new Vector2Int(0, 4));
            SpawnKey(1, Red, KeyOrientation.Horizontal, 2, new Vector2Int(3, 3));
            SpawnKey(2, Blue, KeyOrientation.Vertical, 2, new Vector2Int(0, 1));
            SpawnKey(2, Blue, KeyOrientation.Horizontal, 2, new Vector2Int(2, 2));
            SpawnKey(3, Green, KeyOrientation.Horizontal, 2, new Vector2Int(1, 0));
        }

        private void BuildWalls(float half)
        {
            float wc = half + WallThickness * 0.5f;
            float span = _grid * _cell + 2f * WallThickness;
            CreateBox("Board_Floor", new Vector3(0f, 0f, 0.6f), new Vector3(_grid * _cell, _grid * _cell, 0.1f), FloorColor);
            CreateBox("Wall_Top", new Vector3(0f, wc, 0f), new Vector3(span, WallThickness, Depth), WallColor);
            CreateBox("Wall_Bottom", new Vector3(0f, -wc, 0f), new Vector3(span, WallThickness, Depth), WallColor);
            CreateBox("Wall_Left", new Vector3(-wc, 0f, 0f), new Vector3(WallThickness, span, Depth), WallColor);
            CreateBox("Wall_Right", new Vector3(wc, 0f, 0f), new Vector3(WallThickness, span, Depth), WallColor);
        }

        private void SpawnLock(int colorId, int capacity, Vector3 pos, Vector3 scale, Color color)
        {
            var go = CreateBox($"Lock_{colorId}", pos, scale, color);
            var lockComp = go.AddComponent<Lock>();
            lockComp.Init(colorId, capacity);
            _board.RegisterLock(lockComp);
        }

        private void SpawnKey(int colorId, Color color, KeyOrientation orientation, int length, Vector2Int anchor)
        {
            var parent = new GameObject($"Key_{colorId}_{anchor.x}_{anchor.y}");
            parent.transform.position = new Vector3(0f, 0f, KeyZ);

            // Single picking collider covering the whole key (children are visuals only).
            var box = parent.AddComponent<BoxCollider>();
            box.size = orientation == KeyOrientation.Horizontal
                ? new Vector3(length, 0.95f, 0.4f)
                : new Vector3(0.95f, length, 0.4f);

            for (int i = 0; i < length; i++)
            {
                var seg = CreateBox("Seg", Vector3.zero, new Vector3(0.92f, 0.92f, 0.4f), color);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(parent.transform, false);
                float off = (i - (length - 1) * 0.5f) * _cell;
                seg.transform.localPosition = orientation == KeyOrientation.Horizontal
                    ? new Vector3(off, 0f, 0f)
                    : new Vector3(0f, off, 0f);
            }

            var key = parent.AddComponent<Key>();
            key.Init(colorId);
            parent.AddComponent<KeyDragInput>();
            _board.RegisterKey(key);
            key.InitGrid(orientation, length, anchor);
            key.PlaceAt(anchor);
        }

        private static GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;

            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
            if (shader != null) go.GetComponent<Renderer>().material = new Material(shader) { color = color };
            else go.GetComponent<Renderer>().material.color = color;

            return go;
        }
    }
}
