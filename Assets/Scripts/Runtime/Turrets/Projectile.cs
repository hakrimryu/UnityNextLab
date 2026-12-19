using UnityEngine;
using UnityNextLab.Enemies;

namespace UnityNextLab.Turrets;

public class Projectile : MonoBehaviour
{
    private const float HitRadiusSqr = 0.15f * 0.15f;

    private EnemyHealth _target;
    private int _damage;
    private float _speed;

    public void Launch(EnemyHealth target, int damage, float speed)
    {
        _target = target;
        _damage = damage;
        _speed = speed;
    }

    private void Update()
    {
        if (!_target)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            _target.transform.position,
            _speed * Time.deltaTime);

        if ((transform.position - _target.transform.position).sqrMagnitude < HitRadiusSqr)
        {
            _target.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
