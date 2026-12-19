using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;
using UnityNextLab.Core;

namespace UnityNextLab.Enemies;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private Renderer _renderer;

    // Every live enemy registers itself, so turrets and the HUD never need FindObjectsByType.
    // Enemies remove themselves in OnDisable, so the list is empty again after Play Mode stops.
    private static readonly List<EnemyHealth> s_active = new();
    public static IReadOnlyList<EnemyHealth> Active => s_active;

    private MaterialPropertyBlock _block;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private void OnEnable() => s_active.Add(this);

    private void OnDisable() => s_active.Remove(this);

    private void Awake()
    {
        if (!_renderer)
            _renderer = GetComponent<Renderer>();

        // Attach ECS component data directly to the GameObject via Unity 7 API.
        gameObject.AddComponentData(new HealthData { Current = _maxHealth, Max = _maxHealth });

        _block = new MaterialPropertyBlock();
        ApplyColor(1f);
    }

    public void TakeDamage(int amount)
    {
        // Read current health from ECS component data on this GameObject.
        var data = gameObject.GetComponentData<HealthData>();
        data.Current = Mathf.Max(0, data.Current - amount);

        // Write the modified component data back to the GameObject.
        gameObject.SetComponentData(data);

        ApplyColor((float)data.Current / data.Max);

        if (data.Current <= 0)
            Destroy(gameObject);
    }

    private void ApplyColor(float t)
    {
        if (!_renderer) return;

        var color = Color.Lerp(Color.red, Color.green, t);
        _renderer.GetPropertyBlock(_block);
        _block.SetColor(BaseColorId, color);
        _renderer.SetPropertyBlock(_block);
    }
}
