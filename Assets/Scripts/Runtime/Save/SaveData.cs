#nullable enable

// Records and init-only setters are C# 9, but required members are C# 11, which Unity 6 (C# 9) cannot compile.
// "required" makes a missing Id or SavedHp a compile error instead of a silent default.
// BinaryFormatter is obsolete in .NET 10; System.Text.Json is used instead.
namespace UnityNextLab.Save;

public record SlotRecord
{
    public required string Id { get; init; }
    public required int SavedHp { get; init; }
}

public record SaveFile
{
    public required SlotRecord[] Slots { get; init; }
    public int PreviousRunHash { get; init; }
}
