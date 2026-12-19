using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityNextLab.Core;
using UnityNextLab.Pathfinding;

namespace UnityNextLab.Grid;

public class GridBoard : MonoBehaviour
{
    [SerializeField] private Renderer[] _tiles;
    [SerializeField] private Material _groundMaterial;
    [SerializeField] private Material _obstacleMaterial;
    [SerializeField] private Material _pathMaterial;
    [SerializeField] private Camera _camera;

    private const int Size = 10;
    private static readonly Vector2Int StartCell = new(0, 0);
    private static readonly Vector2Int GoalCell = new(9, 9);

    // Unity 6 (C# 9): needed explicit array initialization syntax.
    private static readonly Vector2Int[] InitialObstacles = [new(3,0), new(3,1), new(3,2), new(3,3), new(3,4), new(3,5), new(3,6), new(6,3), new(6,4), new(6,5), new(6,6), new(6,7), new(6,8), new(6,9)];

    private readonly GridPathfinder _pathfinder = new(Size, Size);
    private readonly List<Vector2Int> _path = new();

    public IReadOnlyList<Vector2Int> Path => _path;

    public GridPathfinder Pathfinder => _pathfinder;

    // Number of steps of the current route, or -1 when the goal is unreachable.
    public int PathSteps => _path.Count > 0 ? _path.Count - 1 : -1;

    // Raised after every recalculation so enemies can switch to the new route.
    public event Action PathChanged;

    private void Start()
    {
        for (int i = 0; i < InitialObstacles.Length; i++)
            _pathfinder.SetBlocked(InitialObstacles[i].x, InitialObstacles[i].y, true);

        Recalculate();
    }

    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (!mouse.leftButton.wasPressedThisFrame) return;

        var pointer = mouse.position.ReadValue();
        if (UiGuard.Blocks(pointer)) return;

        var ray = _camera.ScreenPointToRay(pointer);
        if (!Physics.Raycast(ray, out var hit)) return;

        var x = Mathf.RoundToInt(hit.point.x);
        var z = Mathf.RoundToInt(hit.point.z);

        if (!_pathfinder.InBounds(x, z)) return;
        if (x == StartCell.x && z == StartCell.y) return;
        if (x == GoalCell.x && z == GoalCell.y) return;

        _pathfinder.SetBlocked(x, z, !_pathfinder.IsBlocked(x, z));
        Recalculate();
    }

    // Try to find a path from an arbitrary cell to the goal.
    public bool TryFindPathFrom(Vector2Int start, List<Vector2Int> result) => _pathfinder.FindPath(start, GoalCell, result);

    private void Recalculate()
    {
        _pathfinder.FindPath(StartCell, GoalCell, _path);

        for (int x = 0; x < Size; x++)
        {
            for (int z = 0; z < Size; z++)
            {
                var idx = x * Size + z;
                var blocked = _pathfinder.IsBlocked(x, z);
                _tiles[idx].sharedMaterial = blocked ? _obstacleMaterial : _groundMaterial;

                // Raised wall block on top of blocked cells (child object named "Wall").
                var wall = _tiles[idx].transform.Find("Wall");
                if (wall != null) wall.gameObject.SetActive(blocked);
            }
        }

        for (int i = 0; i < _path.Count; i++)
        {
            var cell = _path[i];
            var idx = cell.x * Size + cell.y;
            _tiles[idx].sharedMaterial = _pathMaterial;
        }

        PathChanged?.Invoke();
    }
}
