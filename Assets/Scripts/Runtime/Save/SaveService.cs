#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace UnityNextLab.Save;

public sealed class SaveService
{
    private readonly string _path;
    private readonly List<SaveSlot> _slots = [];

    // string.GetHashCode() returns a different value per process in .NET (randomized seed).
    // This means the hash changes every time the application restarts, which is a common pitfall
    // when using it as a persistent identifier. Use StableHash instead for cross-run consistency.
    public int CurrentRunHash { get; } = "UnityNextLab".GetHashCode();

    public int PreviousRunHash { get; private set; }

    public int SlotCount => _slots.Count;

    public SaveSlot? Latest => _slots.Count > 0 ? _slots[^1] : null;

    public SaveService(string path)
    {
        _path = path;

        // Read existing file before overwriting so PreviousRunHash is preserved.
        if (File.Exists(path))
        {
            try
            {
                var json = File.ReadAllText(path);
                var file = JsonSerializer.Deserialize<SaveFile>(json);
                if (file != null)
                {
                    PreviousRunHash = file.PreviousRunHash;
                    foreach (var record in file.Slots)
                    {
                        _slots.Add(new SaveSlot(record.Id) { SavedHp = record.SavedHp });
                    }
                }
            }
            catch (JsonException)
            {
                // Corrupted file: start with empty state.
            }
        }

        // Persist immediately so CurrentRunHash is written for the next run to read as PreviousRunHash.
        Persist();
    }

    /// <summary>
    /// FNV-1a 32-bit hash. Produces the same value across processes and runs.
    /// </summary>
    public static int StableHash(string text)
    {
        unchecked
        {
            uint hash = 2166136261;
            foreach (char c in text)
            {
                hash ^= c;
                hash *= 16777619;
            }
            return (int)hash;
        }
    }

    public SaveSlot NewSlot(int hp)
    {
        int n = _slots.Count + 1;
        var id = $"slot-{StableHash($"Slot {n}"):X8}";
        var slot = new SaveSlot(id) { SavedHp = hp };
        _slots.Add(slot);
        Persist();
        return slot;
    }

    public bool QuickSave(int hp)
    {
        var slot = Latest;
        // C# 14 null-conditional assignment: if slot is null, the assignment is skipped entirely.
        // Unity 6 (C# 9): if (slot != null) slot.SavedHp = hp;
        slot?.SavedHp = hp;

        if (slot == null) return false;

        Persist();
        return true;
    }

    public int? Load()
    {
        return Latest?.SavedHp;
    }

    private void Persist()
    {
        var records = new SlotRecord[_slots.Count];
        for (int i = 0; i < _slots.Count; i++)
        {
            records[i] = new SlotRecord
            {
                Id = _slots[i].Id,
                SavedHp = _slots[i].SavedHp
            };
        }

        var file = new SaveFile
        {
            Slots = records,
            PreviousRunHash = CurrentRunHash
        };

        var json = JsonSerializer.Serialize(file, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_path, json);
    }
}
