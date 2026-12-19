using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityNextLab.Benchmark;
using UnityNextLab.Core;
using UnityNextLab.Enemies;
using UnityNextLab.Grid;
using UnityNextLab.Lighting;
using UnityNextLab.Quality;
using UnityNextLab.Save;
using UnityNextLab.Swarm;
using UnityNextLab.Turrets;

namespace UnityNextLab.Hud;

// All visual styling lives in Hud.uss; this class wires buttons to the game scripts and pushes values.
// Always-visible elements (HP, enemy counts, path, FPS) update only when their value changes;
// the text of the open tab page refreshes a few times per second.
public class HudController : MonoBehaviour
{
    [SerializeField] private UIDocument _document;
    [SerializeField] private BaseController _base;
    [SerializeField] private EnemySpawner _spawner;
    [SerializeField] private GridBoard _board;
    [SerializeField] private Turret _turret;
    [SerializeField] private BenchPanel _bench;
    [SerializeField] private SwarmController _swarm;
    [SerializeField] private QualityAdapter _quality;
    [SerializeField] private LightingDemo _lighting;
    [SerializeField] private SavePanel _save;
    [SerializeField] private string _rewardScene = "Reward2D";

    private const float PageRefreshInterval = 0.25f;

    private VisualElement _hpFill;
    private Label _hpValue, _hpState, _spawned, _alive, _leaked;
    private Label _pathChip, _fpsChip, _qualityChip, _turretChip;
    private Label _benchInfo, _swarmInfo, _lightInfo, _qualityInfo, _saveInfo, _hashInfo, _staticsInfo;
    private Button _cascadeButton;

    private readonly Dictionary<string, VisualElement> _pages = new();
    private readonly Dictionary<string, Button> _navButtons = new();
    private readonly Button[] _swarmButtons = new Button[4];
    private readonly Button[] _countButtons = new Button[2];
    private static readonly int[] SwarmCounts = [5000, 20000];
    private Button _capButton;
    private readonly Button[] _lightButtons = new Button[3];
    private string _openPage;
    private float _pageTimer;

    // Last shown values, so unchanged values cost nothing.
    private int _shownHp = -1, _shownSpawned = -1, _shownAlive = -1, _shownLeaked = -1, _shownPath = -2, _shownFps = -1, _shownShots = -1;
    private QualityTier _shownTier = (QualityTier)(-1);

    private void OnEnable()
    {
        var root = _document.rootVisualElement;
        root.pickingMode = PickingMode.Ignore;

        _hpFill = root.Require<VisualElement>("hp-fill");
        _hpValue = root.Require<Label>("hp-value");
        _hpState = root.Require<Label>("hp-state");
        _spawned = root.Require<Label>("stat-spawned-value");
        _alive = root.Require<Label>("stat-alive-value");
        _leaked = root.Require<Label>("stat-leaked-value");
        _pathChip = root.Require<Label>("path-chip");
        _fpsChip = root.Require<Label>("fps-chip");
        _qualityChip = root.Require<Label>("quality-chip");
        _turretChip = root.Require<Label>("turret-chip");
        _benchInfo = root.Require<Label>("bench-info");
        _swarmInfo = root.Require<Label>("swarm-info");
        _lightInfo = root.Require<Label>("light-info");
        _qualityInfo = root.Require<Label>("quality-info");
        _saveInfo = root.Require<Label>("save-info");
        _hashInfo = root.Require<Label>("hash-info");
        _staticsInfo = root.Require<Label>("statics-info");
        _cascadeButton = root.Require<Button>("btn-cascade");

        // Bottom navigation: one tab opens one page above the bar; a second click closes it.
        foreach (var key in new[] { "base", "perf", "render", "data" })
        {
            _pages[key] = root.Require<VisualElement>($"page-{key}");
            var nav = root.Require<Button>($"nav-{key}");
            _navButtons[key] = nav;
            string captured = key;
            nav.clicked += () => TogglePage(captured);
        }
        root.Require<Button>("nav-reward").clicked += () => SceneManager.LoadScene(_rewardScene);

        // Base commands.
        root.Require<Button>("btn-damage").clicked += _base.Damage;
        root.Require<Button>("btn-heal").clicked += _base.Heal;
        root.Require<Button>("btn-reset").clicked += _base.ResetHp;
        root.Require<Button>("btn-hitall").clicked += () => _spawner.HitAll(25);

        // Performance.
        root.Require<Button>("btn-bench").clicked += RunBench;
        string[] swarmNames = { "off", "go", "instanced", "ecs" };
        for (int i = 0; i < swarmNames.Length; i++)
        {
            var mode = (SwarmMode)i;
            _swarmButtons[i] = root.Require<Button>($"btn-swarm-{swarmNames[i]}");
            _swarmButtons[i].clicked += () => { _swarm.SetMode(mode); RefreshPage(); };
        }

        for (int i = 0; i < _countButtons.Length; i++)
        {
            int count = SwarmCounts[i];
            _countButtons[i] = root.Require<Button>($"btn-count-{i}");
            _countButtons[i].clicked += () => { _swarm.SetCount(count); RefreshPage(); };
        }
        _capButton = root.Require<Button>("btn-cap");
        _capButton.clicked += () =>
        {
            // The project runs with a 60 FPS cap by default; measuring needs the cap and every VSync off.
            HudUtil.SetUncapped(!HudUtil.IsUncapped);
            RefreshPage();
        };

        // Rendering.
        for (int i = 0; i < _lightButtons.Length; i++)
        {
            int preset = i;
            _lightButtons[i] = root.Require<Button>($"btn-light-{i}");
            _lightButtons[i].clicked += () => { _lighting.SetPreset(preset); RefreshPage(); };
        }
        _cascadeButton.clicked += () => { _lighting.ToggleCascadeBlend(); RefreshPage(); };

        var thermal = root.Require<Button>("btn-thermal");
#if UNITY_EDITOR
        thermal.clicked += () => { _quality.CycleSimulatedThermal(); RefreshPage(); };
#else
        thermal.style.display = DisplayStyle.None; // The Device Simulator only exists in the editor.
#endif

        // Save and statics.
        root.Require<Button>("btn-newslot").clicked += () => { _save.NewSlot(); RefreshPage(); };
        root.Require<Button>("btn-quicksave").clicked += () => { _save.QuickSave(); RefreshPage(); };
        root.Require<Button>("btn-load").clicked += () => { _save.Load(); RefreshPage(); };

        UiGuard.IsPointerOverUi = position => HudUtil.IsOverUi(_document, position);
        _benchInfo.SetText($"Runtime: {_bench.Runtime}. Press the button to measure.");
    }

    private void OnDisable() => UiGuard.IsPointerOverUi = null;

    private void Update()
    {
        RefreshAlways();

        _pageTimer -= Time.unscaledDeltaTime;
        if (_pageTimer <= 0f)
        {
            _pageTimer = PageRefreshInterval;
            RefreshPage();
        }
    }

    private void TogglePage(string key)
    {
        _openPage = _openPage == key ? null : key;
        foreach (var (name, page) in _pages)
        {
            page.EnableInClassList("page--on", name == _openPage);
            _navButtons[name].EnableInClassList("nav-btn--on", name == _openPage);
        }
        RefreshPage();
    }

    private void RunBench()
    {
        _bench.Run();
        _benchInfo.SetText($"Runtime: {_bench.Runtime}\n{_bench.Result}");
    }

    private void RefreshAlways()
    {
        int hp = _base.State.Hp;
        if (hp != _shownHp)
        {
            _shownHp = hp;
            _hpFill.style.width = Length.Percent(hp * 100f / PlayerState.MaxHp);
            _hpValue.text = $"{hp} / {PlayerState.MaxHp}";

            bool low = hp <= PlayerState.MaxHp * 30 / 100;
            _hpFill.EnableInClassList("hp-fill--low", low);
            _hpFill.EnableInClassList("hp-fill--ok", !low);

            bool down = _base.State.IsKnockedOut;
            _hpState.text = down ? "KNOCKED OUT" : string.Empty;
            _hpState.EnableInClassList("card-badge--visible", down);
        }

        Show(ref _shownSpawned, _spawner.SpawnedCount, _spawned);
        Show(ref _shownAlive, _spawner.AliveCount, _alive);
        Show(ref _shownLeaked, _spawner.LeakedDamage, _leaked);

        int steps = _board.PathSteps;
        if (steps != _shownPath)
        {
            _shownPath = steps;
            _pathChip.text = steps >= 0 ? $"Path: {steps} steps" : "No path";
            _pathChip.EnableInClassList("chip--bad", steps < 0);
        }

        int fps = Mathf.RoundToInt(_swarm.Fps);
        if (fps != _shownFps)
        {
            _shownFps = fps;
            _fpsChip.text = $"{fps} FPS";
        }

        if (_turret.Shots != _shownShots)
        {
            _shownShots = _turret.Shots;
            _turretChip.text = _shownShots == 1 ? "Turret: 1 shot" : $"Turret: {_shownShots} shots";
        }

        if (_quality.Tier != _shownTier)
        {
            _shownTier = _quality.Tier;
            _qualityChip.text = $"Quality: {_shownTier}";
            _qualityChip.EnableInClassList("chip--hidden", _shownTier == QualityTier.High);
        }
    }

    private static void Show(ref int shown, int value, Label label)
    {
        if (value == shown) return;
        shown = value;
        label.text = value.ToString();
    }

    private void RefreshPage()
    {
        switch (_openPage)
        {
            case "perf":
                for (int i = 0; i < _swarmButtons.Length; i++)
                    _swarmButtons[i].EnableInClassList("seg--on", (int)_swarm.Mode == i);
                for (int i = 0; i < _countButtons.Length; i++)
                    _countButtons[i].EnableInClassList("seg--on", _swarm.Count == SwarmCounts[i]);
                bool uncapped = HudUtil.IsUncapped;
                _capButton.text = uncapped ? "Uncapped" : "Frame cap: 60";
                _capButton.EnableInClassList("seg--on", uncapped);
                _swarmInfo.SetText(_swarm.Mode == SwarmMode.Off
                    ? "Swarm is off."
                    : $"{_swarm.Count:N0} agents, {_swarm.Mode}: {_swarm.Fps:F0} FPS ({(_swarm.Fps > 0f ? 1000f / _swarm.Fps : 0f):F1} ms)");
                break;

            case "render":
                for (int i = 0; i < _lightButtons.Length; i++)
                    _lightButtons[i].EnableInClassList("seg--on", _lighting.PresetIndex == i);
                _lightInfo.SetText($"Sun {_lighting.SunLux:N0} lux, exposure EV {_lighting.Ev100:0.#}, three lamps at {LightingDemo.LampLumen:N0} lm each");
                _cascadeButton.text = _lighting.CascadeBlendOn ? "Cascade blend: ON" : "Cascade blend: OFF";
                _cascadeButton.EnableInClassList("seg--on", _lighting.CascadeBlendOn);
                _qualityInfo.SetText(_quality.IsActive
                    ? $"Quality {_quality.Tier} (render scale {_quality.RenderScale:F2}), thermal {_quality.Warning} (level {_quality.Temperature:F2})"
                    : "Adaptive Performance is not active.");
                break;

            case "data":
                var service = _save.Service;
                _saveInfo.SetText($"Slots: {service.SlotCount}, latest: {service.Latest?.Id ?? "none"}. {_save.LastAction}");
                int previous = service.PreviousRunHash;
                string same = previous == 0 ? "first run" : service.CurrentRunHash == previous ? "same as last run" : "differs from last run";
                _hashInfo.SetText($"string.GetHashCode: {service.CurrentRunHash} ({same}). Stable hash: {SaveService.StableHash("UnityNextLab"):X8}");
                _staticsInfo.SetText($"Plain static: {PlainStats.PlayCount} plays, {PlainStats.Spawned} spawned. AutoStaticsCleanup: {CleanStats.PlayCount} plays, {CleanStats.Spawned} spawned");
                break;
        }
    }
}
