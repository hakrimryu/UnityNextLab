// The Unity 7 b2 notes say bouncing is now resolved after the rest of the contact solving, so each measured rebound
// is shown next to the ideal height e^2 * drop height.
using UnityEngine;

namespace UnityNextLab.Reward;

public class GemDrop : MonoBehaviour
{
    [SerializeField] private Sprite _gemSprite;
    [SerializeField] private Material _material;
    [SerializeField] private Material _floorMaterial;
    [SerializeField] private CoinRain _coinRain;

    private static readonly float[] Bounciness = [0f, 0.3f, 0.6f, 0.9f];

    private GameObject _rig;
    private readonly GemTracker[] _trackers = new GemTracker[4];
    private readonly PhysicsMaterial2D[] _materials = new PhysicsMaterial2D[4];
    private float _extrasAt;
    private bool _extrasSpawned = true;
    private bool _gemMode;

    public bool GemMode => _gemMode;

    // Ideal rebound height for a bounciness e dropped from DropHeight is e^2 * DropHeight.
    public const float DropHeight = 5.75f;

    public static int ColumnCount => Bounciness.Length;

    public static float BouncinessOf(int column) => Bounciness[column];

    // Measured rebound height, or a negative value while the gem is still falling.
    public float ReboundOf(int column) => _trackers[column] != null ? _trackers[column].ReboundHeight : -1f;

    private void Update()
    {
        if (!_gemMode || _extrasSpawned || Time.time < _extrasAt) return;

        _extrasSpawned = true;
        for (int i = 0; i < 4; i++)
        {
            SpawnGem(i, 1);
            SpawnGem(i, 2);
        }
    }

    // Button actions.
    public void ToggleGemMode() => SetGemMode(!_gemMode);

    public void DropAgain()
    {
        if (_gemMode) BuildRig();
    }

    private void SetGemMode(bool on)
    {
        _gemMode = on;
        _coinRain.enabled = !on;

        if (on)
            BuildRig();
        else
            DestroyRig();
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
}
