using UnityEngine;
using UnityNextLab.Core;

namespace UnityNextLab.Grid;

public class BaseController : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Material _aliveMaterial;
    [SerializeField] private Material _knockedOutMaterial;
    [SerializeField] private int _damagePerHit = 30;
    [SerializeField] private int _healAmount = 120;

    public PlayerState State { get; } = new();

    private int _shownHp = int.MinValue;

    private void Start() => Refresh();

    private void Update() => Refresh();

    // Button actions. The Hp property clamps every assignment to [0, 100].
    public void Damage() => State.Hp -= _damagePerHit;

    public void Heal() => State.Hp += _healAmount;

    public void ResetHp() => State.Hp = PlayerState.MaxHp;

    private void Refresh()
    {
        if (State.Hp == _shownHp) return;
        _shownHp = State.Hp;

        _renderer.sharedMaterial = State.IsKnockedOut ? _knockedOutMaterial : _aliveMaterial;
    }
}
