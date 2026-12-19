using System;
using System.Collections.Generic;
using UnityEngine;
using UnityNextLab.Core;
using UnityNextLab.Grid;

namespace UnityNextLab.Enemies;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed = 2.5f;

    private GridBoard _board;
    private Vector2Int[] _cells;
    private int _index;
    private int _damage;
    private BaseController _base;
    private Action<int> _onArrived;
    private bool _arrived;

    private const float Height = 0.5f;

    // Reusable buffer for repath calculations.
    private readonly List<Vector2Int> _repathBuffer = new();

    public void Initialize(GridBoard board, Vector2Int[] cells, BaseController target, int damage, Action<int> onArrived)
    {
        _board = board;
        _cells = cells;
        _base = target;
        _damage = damage;
        _onArrived = onArrived;
        _index = 1;
        // Array implicitly converts to ReadOnlySpan<Vector2Int> receiver.
        transform.position = _cells.WorldPoint(0, Height);

        _board.PathChanged += Repath;
    }

    private void OnDestroy()
    {
        if (_board)
            _board.PathChanged -= Repath;
    }

    // Recalculate route from current position when the board path changes.
    private void Repath()
    {
        if (_arrived || _cells == null) return;

        var here = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.z));
        if (!_board.TryFindPathFrom(here, _repathBuffer)) return;

        _cells = _repathBuffer.ToArray();
        _index = 1;
        if (_cells.Length < 2)
            _index = _cells.Length;
    }

    private void Update()
    {
        if (_cells == null) return;

        if (_index >= _cells.Length)
        {
            Arrive();
            return;
        }

        var goal = _cells.WorldPoint(_index, Height);

        // Face the travel direction (the model's front is +Z); turn smoothly at corners.
        var dir = goal - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), 720f * Time.deltaTime);

        transform.position = Vector3.MoveTowards(transform.position, goal, _speed * Time.deltaTime);

        if (transform.position.SqrDistanceXZ(goal) < 0.0001f)
            _index++;

        if (_index >= _cells.Length)
            Arrive();
    }

    private void Arrive()
    {
        if (_arrived) return;
        _arrived = true;

        _base.State.Hp -= _damage;
        _onArrived(_damage);
        Destroy(gameObject);
    }
}
