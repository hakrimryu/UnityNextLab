using UnityEngine;
using UnityEngine.UIElements;

namespace UnityNextLab.Hud;

// Small helpers shared by the HUD controllers.
public static class HudUtil
{
    // Writing a label only when its text changed avoids needless layout and repaint work.
    public static void SetText(this Label label, string text)
    {
        if (label.text != text) label.text = text;
    }

    public static T Require<T>(this VisualElement root, string name) where T : VisualElement
        => root.Q<T>(name) ?? throw new System.InvalidOperationException($"HUD element '{name}' not found");

    // True when the screen position (origin bottom-left) is over a pickable HUD element.
    public static bool IsOverUi(UIDocument document, Vector2 screenPosition)
    {
        var root = document.rootVisualElement;
        var panel = root.panel;
        if (panel == null) return false;

        var panelPosition = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screenPosition.x, Screen.height - screenPosition.y));
        var picked = panel.Pick(panelPosition);
        return picked != null && picked != root;
    }
}
