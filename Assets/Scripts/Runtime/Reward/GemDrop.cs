// Unity 7 b2 reportedly changes the 2D contact resolution order (unverified here), so each measured rebound
// is shown next to the ideal height e^2 * drop height.
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnityNextLab.Reward
{
    public class GemDrop : MonoBehaviour
    {
        [SerializeField] private Sprite _gemSprite;
        [SerializeField] private Material _material;
        [SerializeField] private Material _floorMaterial;
        [SerializeField] private CoinRain _coinRain;
        [SerializeField] private TMP_Text _label;

        private static readonly float[] Bounciness = new float[] { 0f, 0.3f, 0.6f, 0.9f };

        private GameObject _rig;
        private GemTracker[] _trackers = new GemTracker[4];
        private readonly PhysicsMaterial2D[] _materials = new PhysicsMaterial2D[4];
        private float _extrasAt;
        private bool _extrasSpawned = true;
        private bool _gemMode;

        private void Start()
        {
            RefreshLabel();
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.gKey.wasPressedThisFrame)
            {
                SetGemMode(!_gemMode);
                return;
            }

            if (_gemMode && kb.rKey.wasPressedThisFrame)
            {
                BuildRig();
                return;
            }

            if (_gemMode)
            {
                if (!_extrasSpawned && Time.time >= _extrasAt)
                {
                    _extrasSpawned = true;
                    for (int i = 0; i < 4; i++)
                    {
                        SpawnGem(i, 1);
                        SpawnGem(i, 2);
                    }
                }

                RefreshLabel();
            }
        }

        private void SetGemMode(bool on)
        {
            _gemMode = on;
            _coinRain.enabled = !on;

            if (on)
                BuildRig();
            else
                DestroyRig();

            RefreshLabel();
        }

        private void BuildRig()
        {
            DestroyRig();

            _rig = new GameObject("GemRig");

            // Floor
            var floor = new GameObject("Floor");
            floor.transform.SetParent(_rig.transform, false);
            floor.transform.position = new Vector3(3f, -4.5f, 0f);
            var floorCol = floor.AddComponent<BoxCollider2D>();
            floorCol.size = new Vector2(14f, 1f);

            // Visible ground matching the collider (textured quad, not a SpriteRenderer).
            if (_floorMaterial)
            {
                var visual = new GameObject("FloorVisual");
                visual.transform.SetParent(floor.transform, false);
                visual.transform.localPosition = new Vector3(-3f, 0f, 0f); // widen the ground to the screen edges
                visual.transform.localScale = new Vector3(22f, 1f, 1f);
                visual.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
                visual.AddComponent<MeshRenderer>().sharedMaterial = _floorMaterial;
            }

            for (int i = 0; i < 4; i++)
            {
                _materials[i] = new PhysicsMaterial2D
                {
                    bounciness = Bounciness[i],
                    friction = 0.4f
                };

                // Only the measured gem falls now; the others join later so they cannot disturb the first rebound.
                SpawnGem(i, 0);
            }

            _extrasAt = Time.time + 3.5f;
            _extrasSpawned = false;
        }

        private void SpawnGem(int column, int index)
        {
            float x = -0.5f + column * 2f;
            var gem = new GameObject($"Gem_{column}_{index}");
            gem.transform.SetParent(_rig.transform, false);
            gem.transform.position = new Vector3(x, 2f + index * 1.5f, 0f);
            gem.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

            var sr = gem.AddComponent<SpriteRenderer>();
            sr.sprite = _gemSprite;
            sr.sharedMaterial = _material;
            sr.color = Color.Lerp(
                new Color(0.75f, 0.45f, 1f),
                new Color(0.45f, 0.15f, 0.9f),
                column / 3f);

            var rb = gem.AddComponent<Rigidbody2D>();
            rb.gravityScale = 1f;

            var col = gem.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;
            col.sharedMaterial = _materials[column];

            if (index == 0)
            {
                var tracker = gem.AddComponent<GemTracker>();
                tracker.Bounciness = Bounciness[column];
                _trackers[column] = tracker;
            }
        }

        private void DestroyRig()
        {
            if (_rig != null)
            {
                Destroy(_rig);
                _rig = null;
            }
            System.Array.Clear(_trackers, 0, _trackers.Length);
        }

        private void RefreshLabel()
        {
            if (_label == null) return;

            if (!_gemMode)
            {
                _label.text = string.Empty; // The coin label already advertises the G key.
                _label.transform.parent.gameObject.SetActive(false);
                return;
            }

            _label.transform.parent.gameObject.SetActive(true);
            const float dropHeight = 5.75f;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Gem bounce test (drop height ~5.75)");

            for (int i = 0; i < 4; i++)
            {
                float e = Bounciness[i];
                float ideal = e * e * dropHeight;
                string h;
                if (_trackers[i] != null && _trackers[i].ReboundHeight >= 0f)
                    h = _trackers[i].ReboundHeight.ToString("F2");
                else
                    h = "...";

                sb.AppendLine($"bounciness {e:F1}: rebound {h} (ideal {ideal:F2})");
            }

            sb.Append("R: drop again   G: back to coins");
            _label.text = sb.ToString();
        }
    }
}
