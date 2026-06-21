using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Self-assembling PLACEHOLDER gameplay scene for Color Lock Jam (no art required).
    /// Walled board with a logical grid: multi-cell KEYS (>= 2 connected cubes) sit on grid cells, slide
    /// cell-to-cell without pushing each other, and dock into multi-slot LOCKS mounted on the walls — only
    /// the key's HEAD enters, so each key's head must face its lock's wall. Enough keys per color exist to
    /// fill every lock. Builds from an assigned <see cref="LevelData"/>, else a built-in layout.
    /// </summary>
    public class CljSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private BoardController _board;
        [SerializeField] private GameplayController _gameplay;
        [SerializeField] private LevelData _level;
        [SerializeField] private int _grid = 5;
        [SerializeField] private float _cell = 1f;

        private static readonly Color WallColor = new Color(0.45f, 0.47f, 0.55f);
        private static readonly Color FloorColor = new Color(0.86f, 0.87f, 0.90f);

        private static readonly Color[] Palette =
        {
            new Color(1f, 0.17f, 0.09f), new Color(0.11f, 0.51f, 0.99f), new Color(0.60f, 0.98f, 0.25f),
            new Color(1f, 0.45f, 0.14f), new Color(0.61f, 0.21f, 1f), new Color(0.01f, 0.97f, 0.64f),
        };

        private const float WallThickness = 0.6f;
        private const float Depth = 2f;
        private const float KeyZ = -0.5f;

        private static Color ColorOf(int id) => Palette[Mathf.Clamp(id - 1, 0, Palette.Length - 1)];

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
                BuildDefault();
                if (_gameplay != null) _gameplay.StartLevel(120);
            }
        }

        private void EnsurePlayerData()
        {
            DataPlayer.GetModule<PlayerProgression>().Load();
            DataPlayer.GetModule<PlayerWallet>().Load();
            DataPlayer.GetModule<PlayerBooster>().Load();
        }

        private void BuildFromLevel(LevelData level)
        {
            _grid = Mathf.Max(2, level.grid);
            Prepare();
            foreach (var l in level.locks)
                SpawnLock(l.colorId, Mathf.Max(1, l.capacity), l.side, l.slot);
            foreach (var k in level.keys)
                SpawnKey(k.colorId, k.head, Mathf.Max(2, k.length), new Vector2Int(k.anchorX, k.anchorY));
        }

        /// <summary>Built-in 5x5 demo: red lock on Top (2 holes), blue on Left (2), green on Right (1),
        /// with keys whose heads face their lock's wall.</summary>
        private void BuildDefault()
        {
            _grid = 5;
            Prepare();

            SpawnLock(1, 2, WallSide.Top, 2);
            SpawnKey(1, HeadDirection.Up, 2, new Vector2Int(2, 0));
            SpawnKey(1, HeadDirection.Up, 2, new Vector2Int(3, 1));

            SpawnLock(2, 2, WallSide.Left, 2);
            SpawnKey(2, HeadDirection.Left, 2, new Vector2Int(1, 2));
            SpawnKey(2, HeadDirection.Left, 2, new Vector2Int(2, 3));

            SpawnLock(3, 1, WallSide.Right, 1);
            SpawnKey(3, HeadDirection.Right, 2, new Vector2Int(0, 1));
        }

        private void Prepare()
        {
            BuildWalls(_grid * _cell * 0.5f);
            _board.ConfigureGrid(_grid, _grid, _cell);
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

        private void SpawnLock(int colorId, int capacity, WallSide side, int slot)
        {
            float half = _grid * _cell * 0.5f;
            float alongCells = slot + (capacity - 1) * 0.5f;
            float along = (alongCells - (_grid - 1) * 0.5f) * _cell;
            float lengthAlong = capacity * _cell + 0.3f;

            Vector3 pos, scale;
            switch (side)
            {
                case WallSide.Bottom:
                    pos = new Vector3(along, -half, -0.3f); scale = new Vector3(lengthAlong, WallThickness, Depth); break;
                case WallSide.Left:
                    pos = new Vector3(-half, along, -0.3f); scale = new Vector3(WallThickness, lengthAlong, Depth); break;
                case WallSide.Right:
                    pos = new Vector3(half, along, -0.3f); scale = new Vector3(WallThickness, lengthAlong, Depth); break;
                default:
                    pos = new Vector3(along, half, -0.3f); scale = new Vector3(lengthAlong, WallThickness, Depth); break;
            }

            var go = CreateBox($"Lock_{colorId}_{side}_{slot}", pos, scale, ColorOf(colorId));
            var lockComp = go.AddComponent<Lock>();
            lockComp.Init(colorId, capacity);
            lockComp.SetWall(side, slot);
            _board.RegisterLock(lockComp);
        }

        private void SpawnKey(int colorId, HeadDirection head, int length, Vector2Int anchor)
        {
            bool horizontal = head is HeadDirection.Left or HeadDirection.Right;
            var parent = new GameObject($"Key_{colorId}_{anchor.x}_{anchor.y}");
            parent.transform.position = new Vector3(0f, 0f, KeyZ);

            var box = parent.AddComponent<BoxCollider>();
            box.size = horizontal ? new Vector3(length, 0.95f, 0.4f) : new Vector3(0.95f, length, 0.4f);

            for (int i = 0; i < length; i++)
            {
                var seg = CreateBox("Seg", Vector3.zero, new Vector3(0.92f, 0.92f, 0.4f), ColorOf(colorId));
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(parent.transform, false);
                float off = (i - (length - 1) * 0.5f) * _cell;
                seg.transform.localPosition = horizontal ? new Vector3(off, 0f, 0f) : new Vector3(0f, off, 0f);
            }

            var key = parent.AddComponent<Key>();
            key.Init(colorId);
            parent.AddComponent<KeyDragInput>();
            _board.RegisterKey(key);
            key.InitGrid(head, length, anchor);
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
