using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if UNITY_EDITOR
using UnityEditor.AdaptivePerformance.Simulator.Editor;
using UnityEngine.AdaptivePerformance.Provider;
#endif

namespace UnityNextLab.Quality;

public enum QualityTier { High, Medium, Low }

// Unity 6 (C# 9): Adaptive Performance came from a separate package; Unity 7 b2 ships it as an engine module (UnityEngine.AdaptivePerformanceModule).
public class QualityAdapter : MonoBehaviour
{
        private static readonly float[] ScaleFactor = [1f, 0.75f, 0.5f];

    private UniversalRenderPipelineAsset _urp;
    private float _baseScale;

    public QualityTier Tier { get; private set; }
    public float RenderScale => _urp != null ? _urp.renderScale : 0f;
    public WarningLevel Warning { get; private set; }
    public float Temperature { get; private set; }
    public bool IsActive { get; private set; }

    private void Start()
    {
        _urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (_urp != null) _baseScale = _urp.renderScale;
    }

    private void Update()
    {
        var ap = Holder.Instance;
        IsActive = ap != null;
        if (!IsActive)
        {
            SetTier(QualityTier.High);
            return;
        }

        var thermal = ap.ThermalStatus.ThermalMetrics;
        Warning = thermal.WarningLevel;
        Temperature = thermal.TemperatureLevel;

        SetTier(Warning switch
        {
            WarningLevel.ThrottlingImminent => QualityTier.Medium,
            WarningLevel.Throttling => QualityTier.Low,
            _ => QualityTier.High
        });
    }

    private void SetTier(QualityTier tier)
    {
        Tier = tier;
        if (_urp != null) _urp.renderScale = _baseScale * ScaleFactor[(int)tier];
    }

    private void OnDestroy()
    {
        if (_urp != null) _urp.renderScale = _baseScale;
    }

#if UNITY_EDITOR
    // Button action (editor only): steps the Device Simulator thermal state NoWarning -> Imminent -> Throttling.
    public void CycleSimulatedThermal()
    {
        var sim = Holder.Instance?.Subsystem as SimulatorAdaptivePerformanceSubsystem;
        if (sim == null) return;

        WarningLevel next = (WarningLevel)(((int)sim.WarningLevel + 1) % 3);
        sim.WarningLevel = next;
        sim.TemperatureLevel = next switch
        {
            WarningLevel.NoWarning => 0f,
            WarningLevel.ThrottlingImminent => 0.6f,
            _ => 0.9f
        };
        sim.ChangeFlags = Feature.WarningLevel | Feature.TemperatureLevel | Feature.TemperatureTrend;
    }
#endif
}
