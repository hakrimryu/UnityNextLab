using System;
using UnityEngine;

namespace UnityNextLab.Core;

public static class GridExtensions
{
    // Unity 6 (C# 9): extension methods required a separate static class with 'this' parameter.
    extension(Vector3)
    {
        // Extension static member - no receiver parameter needed.
        // Unity 6 (C# 9): static helpers lived in a separate utility class.
        public static Vector3 FromCell(Vector2Int cell, float height = 0f) => new(cell.x, height, cell.y);
    }

    extension(Vector3 v)
    {
        public float SqrDistanceXZ(Vector3 other)
        {
            float dx = v.x - other.x;
            float dz = v.z - other.z;
            return dx * dx + dz * dz;
        }
    }

    // C# 14 also applies the array-to-span conversion to extension receivers, so arrays work directly.
    // Unity 6 (C# 9): an array receiver needed an explicit .AsSpan().
    extension(ReadOnlySpan<Vector2Int> cells)
    {
        public Vector3 WorldPoint(int index, float height = 0f) => Vector3.FromCell(cells[index], height);
    }
}
