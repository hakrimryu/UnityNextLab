using UnityEngine;

namespace UnityNextLab.Reward
{
    public class GemTracker : MonoBehaviour
    {
        public float Bounciness;
        public float ReboundHeight { get; private set; } = -1f;

        private Rigidbody2D _body;
        private bool _hit;
        private float _contactY;
        private float _apexY;
        private bool _done;
        private float _hitTime;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_hit) return;
            _hit = true;
            _contactY = transform.position.y;
            _apexY = _contactY;
            _hitTime = Time.time;
        }

        private void FixedUpdate()
        {
            if (!_hit || _done) return;

            _apexY = Mathf.Max(_apexY, transform.position.y);

            // Rigidbody2D.linearVelocity (Unity 6 renamed from velocity)
            if (_body.linearVelocity.y < 0f && _apexY > _contactY + 0.02f)
            {
                ReboundHeight = _apexY - _contactY;
                _done = true;
                return;
            }

            // Timeout: if the body has not risen noticeably within 0.3s, treat the rebound as zero.
            if (_apexY <= _contactY + 0.02f && Time.time - _hitTime > 0.3f)
            {
                ReboundHeight = 0f;
                _done = true;
            }
        }
    }
}
