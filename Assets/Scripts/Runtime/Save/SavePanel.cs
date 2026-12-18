using System.IO;
using TMPro;
using UnityEngine;
using UnityNextLab.Grid;

namespace UnityNextLab.Save
{
    public class SavePanel : MonoBehaviour
    {
        [SerializeField] private BaseController _base;
        [SerializeField] private TMP_Text _label;

        private SaveService _service;
        private string _lastAction = "Ready";

        private void Start()
        {
            // JSON is saved to Application.persistentDataPath (platform-specific user data folder).
            _service = new SaveService(Path.Combine(Application.persistentDataPath, "save_slots.json"));
            Refresh();
        }

        public void NewSlot()
        {
            _service.NewSlot(_base.State.Hp);
            _lastAction = $"New slot saved (HP {_base.State.Hp})";
            Refresh();
        }

        public void QuickSave()
        {
            _lastAction = _service.QuickSave(_base.State.Hp)
                ? $"Quick saved (HP {_base.State.Hp})"
                : "Quick save skipped: no slot yet";
            Refresh();
        }

        public void Load()
        {
            var hp = _service.Load();
            if (hp.HasValue)
            {
                _base.State.Hp = hp.Value;
                _lastAction = $"Loaded HP {hp.Value}";
            }
            else
            {
                _lastAction = "Load skipped: no slot yet";
            }
            Refresh();
        }

        private void Refresh()
        {
            var latest = _service.Latest;
            var latestId = latest != null ? latest.Id : "none";
            var prev = _service.PreviousRunHash;
            var prevLabel = prev == 0 ? "first run" : (_service.CurrentRunHash == prev ? "SAME" : "DIFFERENT");

            _label.text =
                $"Slots: {_service.SlotCount} | latest: {latestId}\n" +
                $"Action: {_lastAction}\n" +
                $"GetHashCode: {_service.CurrentRunHash}\n" +
                $"Previous run: {prev} ({prevLabel})\n" +
                $"Stable hash: {SaveService.StableHash("UnityNextLab"):X8} (same every run)";
        }
    }
}
