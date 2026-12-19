using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityNextLab.Core;
using UnityNextLab.Grid;

namespace UnityNextLab.Enemies;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private GridBoard _board;
    [SerializeField] private BaseController _base;
    [SerializeField] private TMP_Text _statsLabel;
    [SerializeField] private float _interval = 3f;
    [SerializeField] private int _damage = 10;

    private DamageTally _tally;

    public int SpawnedCount { get; private set; }
    public int LeakedDamage => _tally.Total;
    private float _timer;

    private void Start()
    {
        PlainStats.PlayCount++;
        CleanStats.PlayCount++;
        RefreshStats();
    }

    private void Update()
    {
        // Debug input: press X to deal 25 damage to all enemies.
        if (Keyboard.current != null && Keyboard.current.xKey.wasPressedThisFrame)
        {
            HitAllEnemies(25);
        }

        _timer += Time.deltaTime;
        if (_timer >= _interval)
        {
            _timer = 0f;
            Spawn();
        }
    }

    // Debug helper: applies damage to every active EnemyHealth in the scene.
    private static void HitAllEnemies(int damage)
    {
        foreach (var e in FindObjectsByType<EnemyHealth>())
            e.TakeDamage(damage);
    }

    private void Spawn()
    {
        var path = _board.Path;
        if (path.Count < 2) return;

        var cells = new Vector2Int[path.Count];
        for (int i = 0; i < path.Count; i++)
            cells[i] = path[i];

        var enemy = Instantiate(_enemyPrefab);
        enemy.Initialize(_board, cells, _base, _damage, OnEnemyArrived);

        SpawnedCount++;
        PlainStats.Spawned++;
        CleanStats.Spawned++;
        RefreshStats();
    }

    private void OnEnemyArrived(int damage)
    {
        _tally += damage;
    }

    private void RefreshStats()
    {
        if (!_statsLabel) return;
        _statsLabel.text =
            $"Plain static   plays: {PlainStats.PlayCount}  spawned: {PlainStats.Spawned}\n" +
            $"AutoStaticsCleanup  plays: {CleanStats.PlayCount}  spawned: {CleanStats.Spawned}\n" +
            $"(plain keeps growing on re-Play)";
    }
}
