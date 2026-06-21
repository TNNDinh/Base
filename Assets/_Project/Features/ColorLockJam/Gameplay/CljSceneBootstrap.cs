using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Self-assembling PLACEHOLDER gameplay scene for Color Lock Jam (no art required).
    /// Builds a walled board: grid floor framed by walls, colored multi-slot LOCKS embedded flush in the
    /// walls, and exactly enough colored KEYS inside the board to fill every lock. Keys are physics bodies
    /// (Rigidbody + SphereCollider) so they block and slide past one another and stay inside the walls.
    /// Replace cubes with art prefabs + a LevelConfig-driven board once available.
    /// </summary>
    public class CljSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private BoardController _board;
        [SerializeField] private GameplayController _gameplay;
        [SerializeField] private float _boardSize = 5f; // NxN grid (world units)

        private static readonly Color Red = new Color(1f, 0.17f, 0.09f);
        private static readonly Color Blue = new Color(0.11f, 0.51f, 0.99f);
        private static readonly Color Green = new Color(0.60f, 0.98f, 0.25f);
        private static readonly Color WallColor = new Color(0.45f, 0.47f, 0.55f);
        private static readonly Color FloorColor = new Color(0.86f, 0.87f, 0.90f);

        private const float WallThickness = 0.6f;
        private const float Depth = 2f; // z-scale of walls/locks so they collide with the key plane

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

        /// <summary>Bare-scene safety: load the DataPlayer modules gameplay touches (the real game does this at boot).</summary>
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
            float wc = half + WallThickness * 0.5f; // wall centre line
            BuildWalls(half, wc);

            // colorId 1 = Red (2-slot lock, top wall), 2 = Blue (2-slot, left wall), 3 = Green (1-slot, right wall).
            // Locks sit flush on the inner edge of the wall (board boundary) and render in front (z = -0.3) so
            // they read as part of the wall, facing inward. Keys per color == total slots, so every lock fills.
            SpawnLock(1, 2, new Vector3(0f, half, -0.3f), new Vector3(1.5f, WallThickness, Depth), Red);
            SpawnKey(1, new Vector3(-0.9f, 1.3f, -0.5f), Red);
            SpawnKey(1, new Vector3(0.9f, 0.6f, -0.5f), Red);

            SpawnLock(2, 2, new Vector3(-half, 0.6f, -0.3f), new Vector3(WallThickness, 1.5f, Depth), Blue);
            SpawnKey(2, new Vector3(-1.4f, -0.4f, -0.5f), Blue);
            SpawnKey(2, new Vector3(-0.3f, 0.1f, -0.5f), Blue);

            SpawnLock(3, 1, new Vector3(half, -0.8f, -0.3f), new Vector3(WallThickness, 0.9f, Depth), Green);
            SpawnKey(3, new Vector3(1.2f, -1.3f, -0.5f), Green);
        }

        private void BuildWalls(float half, float wc)
        {
            float span = _boardSize + 2f * WallThickness;
            CreateBox("Board_Floor", new Vector3(0f, 0f, 0.6f), new Vector3(_boardSize, _boardSize, 0.1f), FloorColor, false);
            CreateBox("Wall_Top", new Vector3(0f, wc, 0f), new Vector3(span, WallThickness, Depth), WallColor, true);
            CreateBox("Wall_Bottom", new Vector3(0f, -wc, 0f), new Vector3(span, WallThickness, Depth), WallColor, true);
            CreateBox("Wall_Left", new Vector3(-wc, 0f, 0f), new Vector3(WallThickness, span, Depth), WallColor, true);
            CreateBox("Wall_Right", new Vector3(wc, 0f, 0f), new Vector3(WallThickness, span, Depth), WallColor, true);
        }

        private void SpawnLock(int colorId, int capacity, Vector3 pos, Vector3 scale, Color color)
        {
            var go = CreateBox($"Lock_{colorId}", pos, scale, color, true);
            var lockComp = go.AddComponent<Lock>();
            lockComp.Init(colorId, capacity);
            _board.RegisterLock(lockComp);
        }

        private void SpawnKey(int colorId, Vector3 pos, Color color)
        {
            var go = CreateBox($"Key_{colorId}", pos, new Vector3(0.55f, 0.55f, 0.4f), color, false);
            var sphere = go.AddComponent<SphereCollider>();
            sphere.radius = 0.62f; // local radius * scale(0.55) ~= 0.34 world
            go.AddComponent<Rigidbody>(); // configured by KeyDragInput
            var key = go.AddComponent<Key>();
            key.Init(colorId);
            go.AddComponent<KeyDragInput>();
            _board.RegisterKey(key);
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
