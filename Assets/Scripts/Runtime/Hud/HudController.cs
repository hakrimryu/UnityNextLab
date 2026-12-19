using UnityEngine;
using UnityEngine.UIElements;
using UnityNextLab.Core;
using UnityNextLab.Enemies;
using UnityNextLab.Grid;

namespace UnityNextLab.Hud;

// All visual styling lives in Hud.uss; this class only pushes values.
public class HudController : MonoBehaviour
{
    [SerializeField] private UIDocument _document;
    [SerializeField] private BaseController _base;
    [SerializeField] private EnemySpawner _spawner;

    private VisualElement _hpFill;
    private Label _hpValue;
    private Label _hpState;
    private Label _spawnedValue;
    private Label _aliveValue;
    private Label _leakedValue;
    private float _aliveTimer;

    private void OnEnable()
    {
        var root = _document.rootVisualElement;
        _hpFill = root.Q<VisualElement>("hp-fill");
        _hpValue = root.Q<Label>("hp-value");
        _hpState = root.Q<Label>("hp-state");
        _spawnedValue = root.Q<Label>("stat-spawned-value");
        _aliveValue = root.Q<Label>("stat-alive-value");
        _leakedValue = root.Q<Label>("stat-leaked-value");
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        int hp = _base.State.Hp;
        _hpFill.style.width = Length.Percent(hp * 100f / PlayerState.MaxHp);
        _hpValue.text = $"{hp} / {PlayerState.MaxHp}";

        bool low = hp <= PlayerState.MaxHp * 30 / 100;
        _hpFill.EnableInClassList("hp-fill--low", low);
        _hpFill.EnableInClassList("hp-fill--ok", !low);

        bool down = _base.State.IsKnockedOut;
        _hpState.text = down ? "KNOCKED OUT" : string.Empty;
        _hpState.EnableInClassList("card-badge--visible", down);

        _spawnedValue.text = _spawner.SpawnedCount.ToString();
        _leakedValue.text = _spawner.LeakedDamage.ToString();

        _aliveTimer -= Time.unscaledDeltaTime;
        if (_aliveTimer <= 0f)
        {
            _aliveTimer = 0.25f;
            _aliveValue.text = FindObjectsByType<Enemy>().Length.ToString();
        }
    }
}
