using TMPro;
using UnityEngine;
using UnityNextLab.Core;
using UnityNextLab.Grid;

namespace UnityNextLab.Enemies;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private GridBoard _board;
    [SerializeField] private BaseController _base;
    [SerializeField] private TMP_Text _tallyLabel;
    [SerializeField] private TMP_Text _statsLabel;
    [SerializeField] private float _interval = 3f;
    [SerializeField] private int _damage = 10;

    private DamageTally _tally;
    private float _timer;

    private void Start()
    {
        _tallyLabel.text = "Leaked damage: 0";

        PlainStats.PlayCount++;
        CleanStats.PlayCount++;
        RefreshStats();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _interval)
        {
            _timer = 0f;
            Spawn();
        }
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

        PlainStats.Spawned++;
        CleanStats.Spawned++;
        RefreshStats();
    }

    private void OnEnemyArrived(int damage)
    {
        _tally += damage;
        _tallyLabel.text = $"Leaked damage: {_tally.Total}";
    }

    private void RefreshStats()
    {
        if (!_statsLabel) return;
        _statsLabel.text =
            $"Plain static   plays: {PlainStats.PlayCount}  spawned: {PlainStats.Spawned}\n" +
            $"AutoStaticsCleanup  plays: {CleanStats.PlayCount}  spawned: {CleanStats.Spawned}\n" +
            $"(plain keeps growing across Play restarts)";
    }
}
