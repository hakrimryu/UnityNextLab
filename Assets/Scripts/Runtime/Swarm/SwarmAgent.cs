using Unity.Entities;
using UnityEngine;

namespace UnityNextLab.Swarm;

// ECS component data for a single swarm particle.
// Both GameObject and ECS modes use the same position formula via SwarmMath.
// Unity 6 could do the same with the separate Entities package.
// In Unity 7 the Entities runtime ships inside the engine, so no package is needed.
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
