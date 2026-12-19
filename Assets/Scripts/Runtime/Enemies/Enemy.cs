using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityNextLab.Core;
using UnityNextLab.Grid;

namespace UnityNextLab.Enemies;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed = 2.5f;

    private GridBoard _board;
    private readonly List<Vector2Int> _route = new();
    private int _index;
    private int _damage;
    private BaseController _base;
    private Action<int> _onArrived;
    private bool _arrived;

    private const float Height = 0.5f;

    // Reusable buffer for repath calculations.
    private readonly List<Vector2Int> _repathBuffer = new();

    // The route as a span. A List<T> has no implicit span conversion, so CollectionsMarshal provides it.
    private ReadOnlySpan<Vector2Int> Cells => CollectionsMarshal.AsSpan(_route);

    public void Initialize(GridBoard board, IReadOnlyList<Vector2Int> path, BaseController target, int damage, Action<int> onArrived)
    {
        _board = board;
        _route.Clear();
        for (int i = 0; i < path.Count; i++)
            _route.Add(path[i]);
        _base = target;
        _damage = damage;
        _onArrived = onArrived;
        _index = 1;
        transform.position = Cells.WorldPoint(0, Height);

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
        if (_arrived || _route.Count == 0) return;

        var here = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.z));
        if (!_board.TryFindPathFrom(here, _repathBuffer)) return;

        _route.Clear();
        _route.AddRange(_repathBuffer);
        _index = Mathf.Min(1, _route.Count);
    }

    private void Update()
    {
        if (_route.Count == 0) return;

        if (_index >= _route.Count)
        {
            Arrive();
            return;
        }

        var goal = Cells.WorldPoint(_index, Height);

        // Face the travel direction (the model's front is +Z); turn smoothly at corners.
        var dir = goal - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), 720f * Time.deltaTime);

        transform.position = Vector3.MoveTowards(transform.position, goal, _speed * Time.deltaTime);

        if (transform.position.SqrDistanceXZ(goal) < 0.0001f)
            _index++;

        if (_index >= _route.Count)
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
