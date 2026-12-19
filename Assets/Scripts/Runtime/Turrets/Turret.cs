using UnityEngine;
using UnityNextLab.Core;
using UnityNextLab.Enemies;

namespace UnityNextLab.Turrets;

public class Turret : MonoBehaviour
{
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private float _range = 3.5f;
    [SerializeField] private float _fireInterval = 0.8f;
    [SerializeField] private int _damage = 25;
    [SerializeField] private float _projectileSpeed = 9f;

    private float _timer;

    public int Shots { get; private set; }
    public int LastTargetHp { get; private set; }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < _fireInterval) return;

        var target = FindWeakestInRange(out int hp);
        if (!target) return;

        _timer = 0f;
        Shots++;
        LastTargetHp = hp;

        var proj = Instantiate(_projectilePrefab, transform.position, Quaternion.identity);
        proj.Launch(target, _damage, _projectileSpeed);
    }

    private EnemyHealth FindWeakestInRange(out int hp)
    {
        EnemyHealth weakest = null;
        int weakestHp = int.MaxValue;
        float rangeSqr = _range * _range;
        var active = EnemyHealth.Active;

        for (int i = 0; i < active.Count; i++)
        {
            var e = active[i];
            if (e.transform.position.SqrDistanceXZ(transform.position) > rangeSqr) continue;

            // Health lives in ECS component data attached to the GameObject (Unity 7).
            // Unity 6 (C# 9): this value would be read from a MonoBehaviour field.
            int current = e.gameObject.GetComponentData<HealthData>().Current;
            if (current < weakestHp)
            {
                weakestHp = current;
                weakest = e;
            }
        }

        hp = weakest ? weakestHp : 0;
        return weakest;
    }

    private void OnDrawGizmosSelected() => Gizmos.DrawWireSphere(transform.position, _range);
}
