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

    // Frame cap control for benchmarking: the project default is a 60 FPS target.
    // In the editor the Game view has its own VSync toggle that also pins the frame rate, so it is switched too.
    public static bool IsUncapped => Application.targetFrameRate == -1 && QualitySettings.vSyncCount == 0 && !EditorGameViewVSync;

    public static void SetUncapped(bool uncapped)
    {
        QualitySettings.vSyncCount = uncapped ? 0 : 1;
        Application.targetFrameRate = uncapped ? -1 : 60;
        EditorGameViewVSync = !uncapped;
    }

    private static bool EditorGameViewVSync
    {
#if UNITY_EDITOR
        get => GameViewWindow() is { } w && GameViewProperty()?.GetValue(w) is true;
        set { if (GameViewWindow() is { } w) GameViewProperty()?.SetValue(w, value); }
#else
        get => false;
        set { }
#endif
    }

#if UNITY_EDITOR
    private static System.Type GameViewType => typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");

    private static System.Reflection.PropertyInfo GameViewProperty()
        => GameViewType?.GetProperty("vSyncEnabled", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

    // Looks up an already open Game view; never opens a new window.
    private static UnityEngine.Object GameViewWindow()
        => GameViewType == null ? null : System.Array.Find(Resources.FindObjectsOfTypeAll(GameViewType), w => w != null);
#endif
}
