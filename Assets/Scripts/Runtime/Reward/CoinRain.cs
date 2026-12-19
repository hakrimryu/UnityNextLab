// Unity 6 (C# 9): every coin needed a GameObject with a SpriteRenderer.
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnityNextLab.Reward
{
    public class CoinRain : MonoBehaviour
    {
        [SerializeField] private Sprite _sprite;
        [SerializeField] private Material _material;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private int _count = 400;

        private struct CoinInstance
        {
            public Matrix4x4 objectToWorld;
        }

        private CoinInstance[] _instances;
        private Vector2[] _pos;
        private float[] _speed;
        private float[] _spin;
        private float[] _size;

        private void Start()
        {
            _instances = new CoinInstance[_count];
            _pos = new Vector2[_count];
            _speed = new float[_count];
            _spin = new float[_count];
            _size = new float[_count];

            for (int i = 0; i < _count; i++)
            {
                _pos[i] = new Vector2(
                    Hash(i, 12.9898f) * 18f - 9f, // scattered over the whole screen
                    Hash(i, 78.233f) * 11f - 5.5f);
                _size[i] = 0.35f + Mathf.Repeat(i * 0.2360680f, 1f) * 0.3f; // size variety reads as depth
                _speed[i] = 1.5f + Mathf.Repeat(i * 0.381966f, 1f) * 3f;
                _spin[i] = 90f + Mathf.Repeat(i * 0.618034f, 1f) * 180f;
            }

            RefreshLabel();
        }

        private void Update()
        {
            for (int i = 0; i < _count; i++)
            {
                _pos[i].y -= _speed[i] * Time.deltaTime;
                if (_pos[i].y < -5.5f)
                    _pos[i].y += 11f;

                float angle = Time.time * _spin[i];
                _instances[i].objectToWorld = Matrix4x4.TRS(
                    new Vector3(_pos[i].x, _pos[i].y, 0f),
                    Quaternion.Euler(0f, 0f, angle),
                    new Vector3(_size[i], _size[i], 1f));
            }

            var rp = new RenderParams(_material)
            {
                worldBounds = new Bounds(Vector3.zero, new Vector3(100f, 100f, 100f))
            };
            var sp = new SpriteParams(_sprite, Color.white, SpriteMaskInteraction.None);
            Graphics.RenderSpriteInstanced(ref rp, ref sp, 0, _instances);
        }

        private static float Hash(int i, float k) => Mathf.Repeat(Mathf.Sin(i * k) * 43758.5453f, 1f);

        private void RefreshLabel()
        {
            if (!_label) return;
            _label.text =
                $"Sprites drawn: {_count} via RenderSpriteInstanced\n" +
                $"SpriteRenderer objects in scene: {FindObjectsByType<SpriteRenderer>().Length}\n" +
                "B: back to GridDefense   G: gem physics";
        }
    }
}
