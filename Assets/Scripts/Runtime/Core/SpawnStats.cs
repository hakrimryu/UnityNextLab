namespace UnityNextLab.Core;

using Unity.Scripting.LifecycleManagement;

// Unity 6 (C# 9): statics were only reset by a domain reload or by hand-written [RuntimeInitializeOnLoadMethod] code.
// Plain static: survives Play Mode restarts when Domain Reload is disabled.
public static class PlainStats { public static int Spawned; public static int PlayCount; }

// Unity 6.5 and later: statics of this class are reset automatically when Play Mode starts.
// The class must be partial (and so must every containing type).
[AutoStaticsCleanup]
public static partial class CleanStats { public static int Spawned; public static int PlayCount; }
