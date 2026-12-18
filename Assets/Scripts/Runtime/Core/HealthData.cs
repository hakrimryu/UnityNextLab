using Unity.Entities;

namespace UnityNextLab.Core;

// Unity 6 (C# 9): this data would live in a MonoBehaviour field. Unity 7 can attach plain ECS component data directly to a GameObject.
public struct HealthData : IComponentData
{
    public int Current;
    public int Max;
}
