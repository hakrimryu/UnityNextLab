using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityNextLab.Reward;

namespace UnityNextLab.Hud;

// HUD of the 2D reward scene: coin statistics, the gem bounce table and three buttons.
public class RewardHudController : MonoBehaviour
{
    [SerializeField] private UIDocument _document;
    [SerializeField] private CoinRain _coins;
    [SerializeField] private GemDrop _gems;
    [SerializeField] private string _defenseScene = "GridDefense";

    private VisualElement _gemCard;
    private Button _modeButton, _dropButton;
    private readonly Label[] _rows = new Label[GemDrop.ColumnCount];
    private bool _shownGemMode;
    private float _timer;

    private void OnEnable()
    {
        var root = _document.rootVisualElement;
        root.pickingMode = PickingMode.Ignore;

        _gemCard = root.Require<VisualElement>("gem-card");
        _modeButton = root.Require<Button>("nav-mode");
        _dropButton = root.Require<Button>("nav-drop");
        for (int i = 0; i < _rows.Length; i++)
            _rows[i] = root.Require<Label>($"gem-row-{i}");

        root.Require<Button>("nav-back").clicked += () => SceneManager.LoadScene(_defenseScene);
        _modeButton.clicked += _gems.ToggleGemMode;
        _dropButton.clicked += _gems.DropAgain;
        _shownGemMode = !_gems.GemMode; // force the first refresh
    }

    private void Update()
    {
        if (_gems.GemMode != _shownGemMode)
        {
            _shownGemMode = _gems.GemMode;
            _gemCard.style.display = _shownGemMode ? DisplayStyle.Flex : DisplayStyle.None;
            _dropButton.style.display = _shownGemMode ? DisplayStyle.Flex : DisplayStyle.None;
            _modeButton.text = _shownGemMode ? "Coin Shower" : "Gem Test";
            _document.rootVisualElement.Require<Label>("stat-drawn-value").text = (_shownGemMode ? 0 : _coins.Count).ToString();
            _document.rootVisualElement.Require<Label>("stat-renderers-value").text = _coins.SpriteRendererCount.ToString();
        }

        if (!_shownGemMode) return;

        _timer -= Time.unscaledDeltaTime;
        if (_timer > 0f) return;
        _timer = 0.1f;

        for (int i = 0; i < _rows.Length; i++)
        {
            float e = GemDrop.BouncinessOf(i);
            float rebound = _gems.ReboundOf(i);
            string measured = rebound >= 0f ? rebound.ToString("F2") : "...";
            _rows[i].SetText($"bounciness {e:F1}:  {measured} / {e * e * GemDrop.DropHeight:F2}");
        }
    }
}
