using Unity.Entities;
using UnityEngine;

namespace UnityNextLab.Swarm;

// ECS component data for a single swarm particle.
// Both GameObject and ECS modes use the same position formula via SwarmMath.
// Unity 6 (C# 9): In Unity 6 this data would have to live in MonoBehaviour fields
// because unmanaged IComponentData with generic queries was not available.
public struct SwarmAgent : IComponentData
{
    public float BaseX;
    public float BaseZ;
    public float Speed;
    public float Phase;
}

public static class SwarmMath
{
    public const float Amplitude = 1.4f;
    public const float Height = 1.6f;
    public const float Scale = 0.14f;

    public static Matrix4x4 Matrix(in SwarmAgent a) => Matrix4x4.TRS(Position(a), Quaternion.identity, Vector3.one * Scale);

    public static Vector3 Position(in SwarmAgent a) => new Vector3(
        a.BaseX + Mathf.Sin(a.Phase) * Amplitude,
        Height,
        a.BaseZ + Mathf.Cos(a.Phase * 0.7f) * Amplitude
    );
}
