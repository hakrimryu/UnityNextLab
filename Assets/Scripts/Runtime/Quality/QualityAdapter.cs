using TMPro;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if UNITY_EDITOR
using UnityEditor.AdaptivePerformance.Simulator.Editor;
using UnityEngine.AdaptivePerformance.Provider;
#endif

namespace UnityNextLab.Quality
{
    public enum QualityTier { High, Medium, Low }

    // Unity 6 (C# 9): Adaptive Performance came from a separate package; Unity 7 b2 ships it as an engine module (UnityEngine.AdaptivePerformanceModule).
    public class QualityAdapter : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;

        private static readonly float[] ScaleFactor = [1f, 0.75f, 0.5f];

        private UniversalRenderPipelineAsset _urp;
        private float _baseScale;
        private QualityTier _tier;

        private void Start()
        {
            _urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (_urp != null) _baseScale = _urp.renderScale;
        }

        private void Update()
        {
#if UNITY_EDITOR
            var kb = Keyboard.current;
            if (kb != null && kb.tKey.wasPressedThisFrame)
            {
                CycleSimulatedThermal();
            }
#endif
            var ap = Holder.Instance;
            if (ap == null)
            {
                SetTier(QualityTier.High);
                if (_label != null) _label.text = "Adaptive Performance: not active";
                return;
            }

            var thermal = ap.ThermalStatus.ThermalMetrics;
            QualityTier tier = thermal.WarningLevel switch
            {
                WarningLevel.ThrottlingImminent => QualityTier.Medium,
                WarningLevel.Throttling => QualityTier.Low,
                _ => QualityTier.High
            };

            SetTier(tier);

            if (_label != null)
            {
                float scale = _urp != null ? _urp.renderScale : 0f;
                _label.text = $"Quality: {tier} (render scale {scale:F2})\n"
                            + $"Thermal: {thermal.WarningLevel} (temp {thermal.TemperatureLevel:F2})\n"
                            + $"T: simulate thermal warning (editor)";
            }
        }

        private void SetTier(QualityTier tier)
        {
            _tier = tier;
            if (_urp != null) _urp.renderScale = _baseScale * ScaleFactor[(int)tier];
        }

        private void OnDestroy()
        {
            if (_urp != null) _urp.renderScale = _baseScale;
        }

#if UNITY_EDITOR
        private void CycleSimulatedThermal()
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
}
