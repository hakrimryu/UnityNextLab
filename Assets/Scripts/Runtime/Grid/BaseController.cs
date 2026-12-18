using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityNextLab.Core;

namespace UnityNextLab.Grid;

public class BaseController : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private TMP_Text _hpLabel;
    [SerializeField] private Material _aliveMaterial;
    [SerializeField] private Material _knockedOutMaterial;
    [SerializeField] private int _damagePerHit = 30;
    [SerializeField] private int _healAmount = 120;

    public PlayerState State { get; } = new();

    private int _shownHp = int.MinValue;

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.spaceKey.wasPressedThisFrame)
            State.Hp -= _damagePerHit;

        if (keyboard.hKey.wasPressedThisFrame)
            State.Hp += _healAmount;

        if (keyboard.rKey.wasPressedThisFrame)
            State.Hp = PlayerState.MaxHp;

        Refresh();
    }

    private void Refresh()
    {
        if (State.Hp == _shownHp) return;
        _shownHp = State.Hp;

        _hpLabel.text = State.IsKnockedOut
            ? $"Base HP: {State.Hp} / {PlayerState.MaxHp}  KNOCKED OUT"
            : $"Base HP: {State.Hp} / {PlayerState.MaxHp}";

        _renderer.sharedMaterial = State.IsKnockedOut ? _knockedOutMaterial : _aliveMaterial;
    }
}
