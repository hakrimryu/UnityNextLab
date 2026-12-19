using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnityNextLab.Lighting;

// Physical light units: sun in lux, lamps in lumen, camera exposure in EV100.
// Unity 6 URP lights used unitless intensities (not verified against Unity 6 in this project).
public class LightingDemo : MonoBehaviour
{
    [SerializeField] private Light _sun;
    [SerializeField] private Volume _volume;
    [SerializeField] private Light[] _lamps;

    public const float LampLumen = 3000f;

    private readonly record struct Preset(string Name, float SunLux, Color SunColor, Vector3 SunEuler, float Ev100, float AmbientScale);

    private static readonly Preset[] Presets =
    [
        new("Day", 100000f, new Color(1f, 0.96f, 0.88f), new Vector3(50f, -30f, 0f), 15f, 100f),
        new("Dusk", 12500f, new Color(1f, 0.62f, 0.38f), new Vector3(14f, -60f, 0f), 12f, 12.5f),
        new("Night", 195f, new Color(0.55f, 0.65f, 1f), new Vector3(38f, 150f, 0f), 6f, 0.2f),
    ];

    private int _presetIndex;
    private bool _cascadeBlendOn = true;

    private void Start()
    {
        _presetIndex = 0;
        _cascadeBlendOn = true;

        if (_lamps != null)
        {
            foreach (var lamp in _lamps)
            {
                if (lamp != null)
                {
                    lamp.lightUnit = LightUnit.Lumen;
                    lamp.intensity = LampLumen;
                    lamp.color = new Color(1f, 0.78f, 0.5f);
                }
            }
        }

        Apply();
    }

    public string PresetName => Presets[_presetIndex].Name;
    public float SunLux => Presets[_presetIndex].SunLux;
    public float Ev100 => Presets[_presetIndex].Ev100;
    public int PresetIndex => _presetIndex;
    public bool CascadeBlendOn => _cascadeBlendOn;

    public void SetPreset(int index)
    {
        _presetIndex = Mathf.Clamp(index, 0, Presets.Length - 1);
        Apply();
    }

    public void ToggleCascadeBlend()
    {
        _cascadeBlendOn = !_cascadeBlendOn;
        Apply();
    }

    private void Apply()
    {
        var preset = Presets[_presetIndex];

        // Apply sun settings.
        if (_sun != null)
        {
            _sun.lightUnit = LightUnit.Lux;
            _sun.intensity = preset.SunLux;
            _sun.color = preset.SunColor;
            _sun.transform.rotation = Quaternion.Euler(preset.SunEuler);
        }

        // Apply ambient lighting.
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.42f, 0.48f, 0.58f) * preset.AmbientScale;

        // Apply volume overrides.
        if (_volume != null && _volume.profile != null)
        {
            if (_volume.profile.TryGet(out ExposureVolume exposure))
            {
                exposure.mode.Override(ExposureVolume.Mode.Fixed);
                exposure.fixedExposure.Override(preset.Ev100);
            }

            if (_volume.profile.TryGet(out ShadowsVolumeOverride shadows))
            {
                float border = _cascadeBlendOn ? 0.3f : 0f;
                shadows.cascadeBorder0.Override(border);
                shadows.cascadeBorder1.Override(border);
                shadows.cascadeBorder2.Override(border);
            }
        }
    }
}
