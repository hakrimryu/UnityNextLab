using System;
using System.Collections.Generic;
using UnityEngine;

// Unity 6 (C# 9, .NET Standard 2.1) had no PriorityQueue; .NET 10 ships System.Collections.Generic.PriorityQueue.
namespace UnityNextLab.Pathfinding;

// Unity 6 (C# 9): needed explicit constructor with backing fields for width and height.
public class GridPathfinder(int width, int height)
{
    private readonly bool[] _blocked = new bool[width * height];
    private readonly int[] _gScore = new int[width * height];
    private readonly int[] _cameFrom = new int[width * height];
    private readonly bool[] _closed = new bool[width * height];
    private readonly PriorityQueue<int, int> _open = new();

    // Unity 6 (C# 9): needed explicit array initialization syntax.
    private static readonly Vector2Int[] Directions = [Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down];

    public int Width => width;
    public int Height => height;

    public bool InBounds(int x, int z) => x >= 0 && x < width && z >= 0 && z < height;

    public bool IsBlocked(int x, int z)
    {
        if (!InBounds(x, z)) return false;
        return _blocked[x * height + z];
    }

    public void SetBlocked(int x, int z, bool blocked)
    {
        if (!InBounds(x, z)) return;
        _blocked[x * height + z] = blocked;
    }

    public bool FindPath(Vector2Int start, Vector2Int goal, List<Vector2Int> result)
    {
        result.Clear();

        if (!InBounds(start.x, start.y) || !InBounds(goal.x, goal.y)) return false;
        if (_blocked[start.x * height + start.y] || _blocked[goal.x * height + goal.y]) return false;

        Array.Fill(_gScore, int.MaxValue);
        Array.Fill(_cameFrom, -1);
        Array.Fill(_closed, false);
        _open.Clear();

        var startIdx = start.x * height + start.y;
        var goalIdx = goal.x * height + goal.y;

        _gScore[startIdx] = 0;
        _open.Enqueue(startIdx, Heuristic(start, goal));

        while (_open.Count > 0)
        {
            var current = _open.Dequeue();

            if (_closed[current]) continue;
            _closed[current] = true;

            if (current == goalIdx) break;

            var cx = current / height;
            var cz = current % height;

            for (int i = 0; i < Directions.Length; i++)
            {
                var dir = Directions[i];
                var nx = cx + dir.x;
                var nz = cz + dir.y;

                if (!InBounds(nx, nz)) continue;

                var nIdx = nx * height + nz;
                if (_closed[nIdx] || _blocked[nIdx]) continue;

                var tentativeG = _gScore[current] + 1;
                if (tentativeG < _gScore[nIdx])
                {
                    _gScore[nIdx] = tentativeG;
                    _cameFrom[nIdx] = current;
                    _open.Enqueue(nIdx, tentativeG + Heuristic(new Vector2Int(nx, nz), goal));
                }
            }
        }

        if (_cameFrom[goalIdx] == -1 && startIdx != goalIdx) return false;

        var node = goalIdx;
        while (node != -1)
        {
            var nx = node / height;
            var nz = node % height;
            result.Add(new Vector2Int(nx, nz));
            node = _cameFrom[node];
        }
        result.Reverse();

        return true;
    }

    private static int Heuristic(Vector2Int a, Vector2Int b)
    {
        return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
    }
}
