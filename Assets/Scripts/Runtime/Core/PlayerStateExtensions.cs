namespace UnityNextLab.Core;

// Extension property - no modification to the original class.
// Unity 6 (C# 9): this needed a GetIsKnockedOut(this PlayerState) extension method.
public static class PlayerStateExtensions
{
    extension(PlayerState state)
    {
        public bool IsKnockedOut => state.Hp <= PlayerState.MinHp;
    }
}
