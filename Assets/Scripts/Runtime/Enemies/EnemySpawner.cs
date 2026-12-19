using UnityEngine;
using UnityNextLab.Core;
using UnityNextLab.Grid;

namespace UnityNextLab.Enemies;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private GridBoard _board;
    [SerializeField] private BaseController _base;
    [SerializeField] private float _interval = 3f;
    [SerializeField] private int _damage = 10;

    private DamageTally _tally;
    private float _timer;

    public int SpawnedCount { get; private set; }
    public int LeakedDamage => _tally.Total;
    public int AliveCount => EnemyHealth.Active.Count;

    private void Start()
    {
        PlainStats.PlayCount++;
        CleanStats.PlayCount++;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < _interval) return;

        _timer = 0f;
        Spawn();
    }

    // Debug action: applies damage to every live enemy (iterates backwards because enemies unregister when they die).
    public void HitAll(int damage)
    {
        var active = EnemyHealth.Active;
        for (int i = active.Count - 1; i >= 0; i--)
            active[i].TakeDamage(damage);
    }

    private void Spawn()
    {
        var path = _board.Path;
        if (path.Count < 2) return;

        var enemy = Instantiate(_enemyPrefab);
        enemy.Initialize(_board, path, _base, _damage, OnEnemyArrived);

        SpawnedCount++;
        PlainStats.Spawned++;
        CleanStats.Spawned++;
    }

    private void OnEnemyArrived(int damage) => _tally += damage;
}
