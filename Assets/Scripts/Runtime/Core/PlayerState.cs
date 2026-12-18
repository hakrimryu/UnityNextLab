using System;

namespace UnityNextLab.Core;

/// <summary>
/// The base's player state.
/// </summary>
public class PlayerState
{
    public const int MaxHp = 100;
    public const int MinHp = 0;

    /// <summary>
    /// The C# 14 field keyword clamps every assignment to [MinHp, MaxHp].
    /// Unity 6 (C# 9): needed an explicit backing field and a manual setter.
    /// </summary>
    public int Hp { get; set => field = Math.Clamp(value, MinHp, MaxHp); } = MaxHp;
}
