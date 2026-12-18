namespace UnityNextLab.Core;

public struct DamageTally
{
    public int Total;

    // In-place compound assignment - no new struct instance created.
    // Unity 6 (C# 9): a += b was only available as a = a + b, which creates a new value.
    public void operator +=(int amount) => Total += amount;
}
