using UnityEngine;
using TMPro;
using UnityNextLab.Core;
using UnityNextLab.Enemies;

namespace UnityNextLab.Turrets;

public class Turret : MonoBehaviour
{
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private TMP_Text _statusLabel;
    [SerializeField] private float _range = 3.5f;
    [SerializeField] private float _fireInterval = 0.8f;
    [SerializeField] private int _damage = 25;
    [SerializeField] private float _projectileSpeed = 9f;

    private float _timer;
    private int _shots;

    private void Start()
    {
        UpdateLabel(null, 0);
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < _fireInterval) return;

        var target = FindWeakestInRange(out int hp);
        if (!target) return;

        _timer = 0f;
        _shots++;

        var proj = Instantiate(_projectilePrefab, transform.position, Quaternion.identity);
        proj.Launch(target, _damage, _projectileSpeed);
        UpdateLabel(target, hp);
    }

    private EnemyHealth FindWeakestInRange(out int hp)
    {
        hp = 0;
        EnemyHealth weakest = null;
        int weakestHp = int.MaxValue;
        float rangeSqr = _range * _range;

        foreach (var e in FindObjectsByType<EnemyHealth>())
        {
            Vector3 diff = e.transform.position - transform.position;
            float distSqr = diff.x * diff.x + diff.z * diff.z;
            if (distSqr > rangeSqr) continue;

            // Read health via GetComponentData from ECS component data attached to the GameObject.
            // Unity 6 (C# 9): this value would be read from a MonoBehaviour field.
            int current = e.gameObject.GetComponentData<HealthData>().Current;
            if (current < weakestHp)
            {
                weakestHp = current;
                weakest = e;
            }
        }

        hp = weakest != null ? weakestHp : 0;
        return weakest;
    }

    private void UpdateLabel(EnemyHealth target, int hp)
    {
        if (!_statusLabel) return;

        if (target)
            _statusLabel.text = $"Turret: shots {_shots} | last target HP {hp}";
        else
            _statusLabel.text = "Turret: idle";
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, _range);
    }
}
