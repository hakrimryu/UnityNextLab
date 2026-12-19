using System.IO;
using UnityEngine;
using UnityNextLab.Grid;

namespace UnityNextLab.Save;

// Save/load actions for the HUD buttons; the HUD reads Service and LastAction to display the state.
public class SavePanel : MonoBehaviour
{
    [SerializeField] private BaseController _base;

    public SaveService Service { get; private set; }
    public string LastAction { get; private set; } = "Ready";

    private void Awake()
    {
        // JSON is saved to Application.persistentDataPath (platform-specific user data folder).
        Service = new SaveService(Path.Combine(Application.persistentDataPath, "save_slots.json"));
    }

    public void NewSlot()
    {
        Service.NewSlot(_base.State.Hp);
        LastAction = $"New slot saved (HP {_base.State.Hp})";
    }

    public void QuickSave()
    {
        LastAction = Service.QuickSave(_base.State.Hp)
            ? $"Quick saved (HP {_base.State.Hp})"
            : "Quick save skipped: no slot yet";
    }

    public void Load()
    {
        if (Service.Load() is int hp)
        {
            _base.State.Hp = hp;
            LastAction = $"Loaded HP {hp}";
        }
        else
        {
            LastAction = "Load skipped: no slot yet";
        }
    }
}
