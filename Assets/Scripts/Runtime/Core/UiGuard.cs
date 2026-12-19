using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace UnityNextLab.Core;

// Lets world-space input (tile clicks) ignore pointers that are over the HUD.
// Unity 7: the field is reset automatically when Play Mode starts (the class must be partial).
[AutoStaticsCleanup]
public static partial class UiGuard
{
    public static Func<Vector2, bool> IsPointerOverUi;

    public static bool Blocks(Vector2 screenPosition) => IsPointerOverUi?.Invoke(screenPosition) ?? false;
}
