#nullable enable

// C# 12: primary constructor on a sealed class.
// This is a plain C# class, not a UnityEngine.Object, so ?. and ?? are safe.
namespace UnityNextLab.Save;

public sealed class SaveSlot(string id)
{
    public string Id { get; } = id;
    public int SavedHp { get; set; }
}
