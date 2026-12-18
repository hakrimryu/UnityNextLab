#nullable enable

// Unity 6 (C# 9): no required members / init-only records for save data like this.
// C# 11 adds required members and init-only setters on records.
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
