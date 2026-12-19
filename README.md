**English** · [한국어](README.ko.md) · [日本語](README.ja.md)

# UnityNextLab

**What changed in Unity 7 (7000.0.0b2) compared with Unity 6 and C# 9, shown in a small game you can run.**

![Unity 7000.0.0b2](https://img.shields.io/badge/Unity-7000.0.0b2-black?logo=unity) ![C# 14](https://img.shields.io/badge/C%23-14-239120) ![.NET 10 CoreCLR](https://img.shields.io/badge/.NET-10%20CoreCLR-512BD4) ![License: MIT](https://img.shields.io/badge/license-MIT-blue)

Written 2026-12-19. All media captured 2026-12-19 on Unity 7000.0.0b2, Editor Play Mode, 1920x1080.

![HUD overview](docs/media/hud_overview.png)

## Contents

- [Why this project](#why-this-project)
- [What changes in Unity 7](#what-changes-in-unity-7)
- [What this project compares](#what-this-project-compares)
- [Feature index](#feature-index)
- [Features in detail](#features-in-detail)
- [Benchmarks](#benchmarks)
- [Getting started](#getting-started)
- [Known limitations](#known-limitations)
- [Related experiment](#related-experiment)
- [Project layout](#project-layout)
- [Credits](#credits)
- [License](#license)

## Why this project

Release notes tell you what changed but rarely show it running. This repository takes 20 changes between Unity 6 and Unity 7 and puts them into one small playable project. It is a selection, not a complete list. You can read the code, watch it run, and compare it with the old way.

It assumes you already know Unity 6 and C# 9, so each section covers only what is *different*.

The project is a 3D URP "Grid Defense" mini game (enemies walk an A* path to your base while a turret shoots them) plus one 2D Renderer "reward" scene (coins and gems). The runtime features below are used by the game itself; the Editor-only ones are shown on the same project.

## What changes in Unity 7

Unity 7 is in beta (this project targets **7000.0.0b2**), so details can still change. The changes this project covers, grouped by area:

| Area | What changes | Sources |
|---|---|---|
| Language | C# 14 (Unity 6 was C# 9): `field`, extension members, null-conditional assignment, first-class `Span`, user-defined compound assignment, plus everything from C# 10 to 13 (`required`, collection expressions, primary constructors). Only on platforms that support it; others stay on .NET Standard 2.1 and C# 9 | [b2 release notes](https://unity.com/releases/editor/beta/7000.0.0b2), [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14), [13](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13), [12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11), [10](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-10) |
| Runtime | Mono is replaced by CoreCLR with the .NET 10 base class library; code reload replaces domain reload | [b2 release notes](https://unity.com/releases/editor/beta/7000.0.0b2), [.NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview) |
| ECS | The Entities runtime ships inside the engine instead of a package; data components can sit on GameObjects and be read and written from MonoBehaviours | [b2 release notes](https://unity.com/releases/editor/beta/7000.0.0b2) |
| 2D | `Graphics.RenderSpriteInstanced` (added in 6.5), 2D physics bounce resolved after contact solving | [reference](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [b2 release notes](https://unity.com/releases/editor/beta/7000.0.0b2) |
| Rendering | Built-in Render Pipeline no longer renders (deprecated since 6.5); URP physical light units, Lambertian 1/PI normalization, shadow cascade blend | [strategy](https://unity.com/topics/render-pipelines-strategy-for-2026), [b2 release notes](https://unity.com/releases/editor/beta/7000.0.0b2) |
| UI | UI Toolkit `box-shadow` | [b2 release notes](https://unity.com/releases/editor/beta/7000.0.0b2) |
| Editor | Transform world/local toggle, Build Analysis "Referenced By", Device Simulator CPU/GPU utilization | [b2 release notes](https://unity.com/releases/editor/beta/7000.0.0b2) |

## What this project compares

Each row maps one change to the place in the game where you can see it. "Compared with" is always Unity 6 and C# 9.

| Game part | Where | Changes it shows |
|---|---|---|
| Base HP and knock-out | Base tab | `field` clamp, extension property, null-conditional assignment |
| A* path and tile clicks | Base tab (click the board) | `PriorityQueue`, primary constructor, collection expressions, extension members |
| Enemies, turret, projectiles | Always running | ECS data components on GameObjects, `GetComponentData` / `SetComponentData` |
| Benchmark and statics | Performance, Save tabs | CoreCLR, .NET 10 GC counters, code reload, `[AutoStaticsCleanup]` |
| Swarm | Performance tab | ECS + Burst, GPU instancing vs GameObjects |
| Lighting and quality | Rendering tab | Lux / lumen / EV100, cascade blend, Adaptive Performance |
| Save slots | Save tab | `System.Text.Json`, `required` records, randomized `string.GetHashCode` |
| HUD | Everywhere | UI Toolkit `box-shadow` |
| Reward scene | Reward 2D button | `RenderSpriteInstanced`, 2D physics bounce |
| Editor-only features | Editor | Transform space toggle, Build Analysis, URP asset |

## Feature index

Each demo video plays inline in its section; the Media column links to the file. Most videos are screen captures at about 4.5 FPS (the two Reward 2D clips were captured in slow motion and play back at normal speed), so the FPS shown inside them is not a benchmark (see [Benchmarks](#benchmarks)). The number V5 is not used.

| # | Feature | Code | Docs | Media |
|---|---|---|---|---|
| V1 | Built-in RP no longer renders, URP / 2D Renderer only | URP asset (no script) | [strategy](https://unity.com/topics/render-pipelines-strategy-for-2026), [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | — |
| V2 | C# 14 `field` | [PlayerState.cs](Assets/Scripts/Runtime/Core/PlayerState.cs#L17) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/field) | [video](docs/media/v02_field_clamp.mp4) |
| V3 | Extension property | [PlayerStateExtensions.cs](Assets/Scripts/Runtime/Core/PlayerStateExtensions.cs#L7-L10) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [video](docs/media/v02_field_clamp.mp4) |
| V4 | Null-conditional assignment | [SaveService.cs](Assets/Scripts/Runtime/Save/SaveService.cs#L88) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [video](docs/media/v18_save.mp4) |
| V6 | .NET 10 `PriorityQueue` | [GridPathfinder.cs](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L15) | [API](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2) | [video](docs/media/v06_astar_repath.mp4) |
| V7 | Mono to CoreCLR | [BenchPanel.cs](Assets/Scripts/Runtime/Benchmark/BenchPanel.cs#L50-L51) | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [video](docs/media/v07_bench.mp4) |
| V8 | Code reload, `[AutoStaticsCleanup]` (6.5) | [SpawnStats.cs](Assets/Scripts/Runtime/Core/SpawnStats.cs#L11) | [attribute](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute.html), [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [video](docs/media/v18_save.mp4) |
| V9 | ECS data component on a GameObject | [HealthData.cs](Assets/Scripts/Runtime/Core/HealthData.cs#L6) | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | — |
| V10 | `GetComponentData` / `SetComponentData` | [EnemyHealth.cs](Assets/Scripts/Runtime/Enemies/EnemyHealth.cs#L31-L44) | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [video](docs/media/v02_field_clamp.mp4) |
| V11 | ECS + Burst swarm | [SwarmController.cs](Assets/Scripts/Runtime/Swarm/SwarmController.cs#L174) | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [video](docs/media/v11_swarm.mp4) |
| V12 | `RenderSpriteInstanced` | [CoinRain.cs](Assets/Scripts/Runtime/Reward/CoinRain.cs#L71) | [6.5 reference](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [7.0 reference](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/renderspriteinstanced) | [video](docs/media/v12_coin_rain.mp4) |
| V13 | Transform world / local toggle | Editor | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [local](docs/media/transform_local.png), [world](docs/media/transform_world.png) |
| V14 | Build Analysis "Referenced By" | Editor | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [image](docs/media/build_analysis_referenced_by.png) |
| V15 | 2D bounce resolved after contact solving | [GemDrop.cs](Assets/Scripts/Runtime/Reward/GemDrop.cs#L92) | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2), [a7](https://unity.com/releases/editor/alpha/7000.0.0a7) | [video](docs/media/v15_gem_bounce.mp4) |
| V16 | Device Simulator CPU/GPU utilization, Adaptive Performance | [QualityAdapter.cs](Assets/Scripts/Runtime/Quality/QualityAdapter.cs) | [manual](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction.md), [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [video](docs/media/v16_adaptive.mp4) |
| V17 | Span conversion, extension static members, `+=` operator | [GridExtensions.cs](Assets/Scripts/Runtime/Core/GridExtensions.cs#L9-L31), [DamageTally.cs](Assets/Scripts/Runtime/Core/DamageTally.cs#L9) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [video](docs/media/v06_astar_repath.mp4) |
| V18 | `System.Text.Json`, randomized `GetHashCode` | [SaveService.cs](Assets/Scripts/Runtime/Save/SaveService.cs#L18), [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs) | [JSON](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview), [BinaryFormatter](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide) | [video](docs/media/v18_save.mp4) |
| V19 | UI Toolkit `box-shadow` | [Hud.uss](Assets/UI/Hud/Hud.uss#L31) | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [image](docs/media/hud_overview.png) |
| V20 | Light units, cascade blend | [LightingDemo.cs](Assets/Scripts/Runtime/Lighting/LightingDemo.cs#L40) | [b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) | [video](docs/media/v20_lighting.mp4) |
| V21 | C# 11-12: `required`, collection expressions, primary constructors | [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs#L8-L18), [GridPathfinder.cs](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L9) | [C# 12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11) | — |

## Features in detail

The "Before" snippets show how the same thing is written in Unity 6 with C# 9. They are hand-written equivalents for comparison and were not compiled in Unity 6 for this repository.

### Language: C# 14 and later

#### V2: `field` keyword

https://github.com/user-attachments/assets/20ce1ac6-1298-44af-8a80-8a0ce38b5fbc

*Damage ×4 empties the bar and the base turns gray. Heal +120 stops at 100. Captured 2026-12-19.*

Code: [PlayerState.cs#L17](Assets/Scripts/Runtime/Core/PlayerState.cs#L17) · Docs: [What's new in C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

```csharp
// Before (C# 9): a separate backing field and a manual getter and setter
private int _hp = MaxHp;
public int Hp
{
    get => _hp;
    set => _hp = Math.Clamp(value, MinHp, MaxHp);
}
```

```csharp
// After (C# 14): the compiler-generated backing field is reachable as `field`
public int Hp { get; set => field = Math.Clamp(value, MinHp, MaxHp); } = MaxHp;
```

An auto-property accessor can now hold logic without a hand-declared field.

#### V3: Extension properties

Code: [PlayerStateExtensions.cs#L7-L10](Assets/Scripts/Runtime/Core/PlayerStateExtensions.cs#L7-L10) · Docs: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) · Media: same video as V2 (the base turns gray at 0 HP).

```csharp
// Before (C# 9): only extension methods, so a "property" was a method call
public static bool GetIsKnockedOut(this PlayerState state) => state.Hp <= PlayerState.MinHp;
// usage: state.GetIsKnockedOut()
```

```csharp
// After (C# 14): an extension block can add properties
extension(PlayerState state)
{
    public bool IsKnockedOut => state.Hp <= PlayerState.MinHp;
}
// usage: state.IsKnockedOut
```

#### V4: Null-conditional assignment

https://github.com/user-attachments/assets/6868a63c-756a-4531-b6ea-6dd010889f5d

*New slot, Quick save, Load. Captured 2026-12-19.*

Code: [SaveService.cs#L88](Assets/Scripts/Runtime/Save/SaveService.cs#L88) · Docs: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

```csharp
// Before (C# 9)
if (slot != null) slot.SavedHp = hp;
```

```csharp
// After (C# 14): the assignment is skipped when slot is null
slot?.SavedHp = hp;
```

#### V17: Spans, extension static members, user-defined compound assignment

Code: [GridExtensions.cs#L9-L31](Assets/Scripts/Runtime/Core/GridExtensions.cs#L9-L31), [DamageTally.cs#L9](Assets/Scripts/Runtime/Core/DamageTally.cs#L9), [Enemy.cs#L28](Assets/Scripts/Runtime/Enemies/Enemy.cs#L28) · Docs: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

Static members on an existing type:

```csharp
// Before (C# 9): a static helper in some utility class
public static class GridUtil { public static Vector3 FromCell(Vector2Int c, float h = 0f) => new(c.x, h, c.y); }
// usage: GridUtil.FromCell(cell)
```

```csharp
// After (C# 14): it reads as a member of Vector3
extension(Vector3)
{
    public static Vector3 FromCell(Vector2Int cell, float height = 0f) => new(cell.x, height, cell.y);
}
// usage: Vector3.FromCell(cell)
```

An in-place `+=` operator (no new struct value is created):

```csharp
// Before (C# 9): `a += b` meant `a = a + b`, building a new value each time
public static DamageTally operator +(DamageTally t, int amount) => new DamageTally { Total = t.Total + amount };
```

```csharp
// After (C# 14)
public void operator +=(int amount) => Total += amount;
```

An array now converts to `ReadOnlySpan<T>` when it is the receiver of an extension, so an extension on `ReadOnlySpan<Vector2Int>` can be called on an array directly. In C# 9 you had to call `.AsSpan()` first. `List<T>` has no such conversion; this project goes through `CollectionsMarshal.AsSpan` (see [Enemy.cs#L28](Assets/Scripts/Runtime/Enemies/Enemy.cs#L28)).

#### V21: C# 11 and 12

Code: [SaveData.cs#L8-L18](Assets/Scripts/Runtime/Save/SaveData.cs#L8-L18), [SaveService.cs#L13](Assets/Scripts/Runtime/Save/SaveService.cs#L13), [GridPathfinder.cs#L9](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L9) · Docs: [C# 12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [C# 11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11), [records](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record), [required](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/required), [collection expressions](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions)

`required` members (C# 11). Records and `init` already exist in C# 9, but a missing value was a silent default:

```csharp
// Before (C# 9): forgetting SavedHp compiles and silently saves 0
public record SlotRecord { public string Id { get; init; } public int SavedHp { get; init; } }
```

```csharp
// After (C# 11): forgetting either one is a compile error
public record SlotRecord
{
    public required string Id { get; init; }
    public required int SavedHp { get; init; }
}
```

Primary constructor (C# 12) and collection expressions (C# 12):

```csharp
// Before (C# 9)
public class GridPathfinder
{
    private readonly int _width, _height;
    private readonly bool[] _blocked;
    public GridPathfinder(int width, int height) { _width = width; _height = height; _blocked = new bool[width * height]; }
    private static readonly Vector2Int[] Directions = new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
}

// SaveService
private readonly List<SaveSlot> _slots = new List<SaveSlot>();
```

```csharp
// After (C# 12)
public class GridPathfinder(int width, int height)
{
    private readonly bool[] _blocked = new bool[width * height];
    private static readonly Vector2Int[] Directions = [Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down];
}

// SaveService
private readonly List<SaveSlot> _slots = [];
```

### Runtime: .NET 10 and CoreCLR

#### V6: `PriorityQueue` in the A* search

https://github.com/user-attachments/assets/fa4ca5ea-70d3-48fc-936a-9470b87bdc9f

*Clicking board tiles places walls; the path (brick tiles) is recomputed and the step count in the top chip changes. Captured 2026-12-19.*

Code: [GridPathfinder.cs#L15](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L15) · Docs: [PriorityQueue&lt;TElement, TPriority&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2)

```csharp
// Before (Unity 6, .NET Standard 2.1): no priority queue in the base library,
// so you wrote a binary heap or scanned a List for the lowest f-score
var open = new List<int>();
int best = 0;
for (int i = 1; i < open.Count; i++) if (fScore[open[i]] < fScore[open[best]]) best = i;
```

```csharp
// After (.NET 10)
private readonly PriorityQueue<int, int> _open = new();
_open.Enqueue(startIdx, Heuristic(start, goal));
var current = _open.Dequeue();
```

#### V7: Mono to CoreCLR

https://github.com/user-attachments/assets/e9108ced-a0fa-41e9-bb58-1e4a326b229f

*"Run A\* x1000" shows the runtime version, time per run, and GC counters. Captured 2026-12-19.*

Code: [BenchPanel.cs#L50-L51](Assets/Scripts/Runtime/Benchmark/BenchPanel.cs#L50-L51) · Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2), [.NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)

The Editor and desktop players run on CoreCLR with the .NET 10 base class library instead of Mono. The panel reads `GC.CollectionCount(0)` and `GC.GetAllocatedBytesForCurrentThread()` around 1,000 A* runs. On the author's machine in the Editor it reported about 7.5 to 8.8 ms per 1,000 runs, 0 gen0 collections and 0 bytes allocated (the search reuses its buffers). These are numbers from one machine, not a Mono versus CoreCLR comparison. I did not run Unity 6 for this project.

#### V8: Code reload and `[AutoStaticsCleanup]`

Code: [SpawnStats.cs#L11](Assets/Scripts/Runtime/Core/SpawnStats.cs#L11) · Media: the Save tab line "Plain static / AutoStaticsCleanup" in the [Save video](docs/media/v18_save.mp4) · Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2)

Code reload uses several `AssemblyLoadContext`s so only changed code reloads. Static fields are not reset between Play sessions when you skip the domain reload, which was already true with Fast Enter Play Mode in Unity 6. [`[AutoStaticsCleanup]`](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute.html) resets them for you (the class must be `partial`). It is documented from Unity 6.5 on, so it is new compared with 6.0 to 6.4, not new in 7:

```csharp
// Before (Unity 6.0-6.4): reset by hand, for example with [RuntimeInitializeOnLoadMethod]
public static class Stats { public static int Spawned; [RuntimeInitializeOnLoadMethod] static void Reset() => Spawned = 0; }
```

```csharp
// After (6.5 and later)
[AutoStaticsCleanup]
public static partial class CleanStats { public static int Spawned; public static int PlayCount; }
```

#### V18: `System.Text.Json` saves and randomized string hashes

https://github.com/user-attachments/assets/6868a63c-756a-4531-b6ea-6dd010889f5d

Code: [SaveService.cs#L18](Assets/Scripts/Runtime/Save/SaveService.cs#L18), [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs) · Docs: [System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview), [BinaryFormatter is obsolete](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide)

`BinaryFormatter` is obsolete, so saves use `System.Text.Json`. `string.GetHashCode()` is randomized per process on .NET, so a stored hash differs after the app or Editor restarts. Pressing Play again in the same Editor session keeps the same hash. The Save tab prints this run's hash next to the previous run's hash; the project also writes a stable hash for IDs you must keep.

### ECS data on GameObjects

#### V9 and V10: Data components and `GetComponentData` / `SetComponentData`

Code: [HealthData.cs#L6](Assets/Scripts/Runtime/Core/HealthData.cs#L6), [EnemyHealth.cs#L31-L44](Assets/Scripts/Runtime/Enemies/EnemyHealth.cs#L31-L44), [Turret.cs#L50](Assets/Scripts/Runtime/Turrets/Turret.cs#L50) · Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) · Media: enemy color follows its HP in the [HP video](docs/media/v02_field_clamp.mp4)

```csharp
// Before (Unity 6): the data lived in a MonoBehaviour field
public class EnemyHealth : MonoBehaviour { int _current; int _max; }
```

```csharp
// After (Unity 7): plain ECS data attached to the GameObject
public struct HealthData : IComponentData { public int Current; public int Max; }

gameObject.AddComponentData(new HealthData { Current = max, Max = max });
var data = gameObject.GetComponentData<HealthData>();
data.Current -= amount;
gameObject.SetComponentData(data);
```

The turret reads the same component from another object (`e.gameObject.GetComponentData<HealthData>()`), so game code and ECS queries read the same data.

#### V11: ECS + Burst swarm

https://github.com/user-attachments/assets/54a2ab23-4380-44e8-bb7b-71849fd82d62

*Off, GameObjects, Instanced, ECS + Burst at 20,000 agents. FPS inside the video includes capture overhead. Captured 2026-12-19.*

Code: [SwarmController.cs](Assets/Scripts/Runtime/Swarm/SwarmController.cs#L174) · Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2)

ECS and Burst are not new in themselves: Unity 6 had them as packages. What changed is that the Entities runtime now ships in the engine, so this project has no Entities package in its manifest.

The three modes move the same agents in different ways: GameObjects (one renderer, one Transform and one `Update()` per agent), Instanced (plain array, main-thread loop, GPU instancing), and ECS (component data and a Burst-compiled parallel `IJobChunk`, same instancing). Numbers are in [Benchmarks](#benchmarks).

### 2D

#### V12: `RenderSpriteInstanced`

![Reward 2D scene, coin rain](docs/media/reward_coin_rain.png)

https://github.com/user-attachments/assets/6ac68634-5491-4807-a7b4-270726ba7796

*240 coins are drawn, and the Hierarchy holds 0 coin objects. Captured 2026-12-19.*

Code: [CoinRain.cs#L71](Assets/Scripts/Runtime/Reward/CoinRain.cs#L71) · Docs: [Graphics.RenderSpriteInstanced (6.5)](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [7.0](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/renderspriteinstanced)

This API was added in Unity 6.5 and carries into Unity 7, so it is a change relative to 6.0 to 6.4 rather than something new in 7.

```csharp
// Before (Unity 6.0-6.4): one GameObject with a SpriteRenderer per coin
var coin = new GameObject("Coin").AddComponent<SpriteRenderer>(); coin.sprite = sprite;
```

```csharp
// After (6.5 and later): draw sprites straight from an array of transforms, no GameObjects
Graphics.RenderSpriteInstanced(ref rp, ref sp, 0, _instances);
```

#### V15: 2D physics bounce

![Reward 2D scene, gem bounce test](docs/media/reward_gem_bounce.png)

https://github.com/user-attachments/assets/c31d684e-dd5d-4343-ab0a-12db5ca10fba

*Gems with bounciness 0 / 0.3 / 0.6 / 0.9 are dropped; the panel compares rebound height to the ideal. Captured 2026-12-19.*

Code: [GemDrop.cs#L92](Assets/Scripts/Runtime/Reward/GemDrop.cs#L92) · Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2), [7000.0.0a7](https://unity.com/releases/editor/alpha/7000.0.0a7)

The release notes say bouncing accuracy improved because bounce is now resolved after the rest of contact solving each step. The notes describe the low-level `PhysicsWorld` API. This demo uses the regular `Rigidbody2D` and `PhysicsMaterial2D`, and I did not confirm from the notes that the same change applies there. The demo shows the measured rebound height next to the ideal `e² × drop height`. On the author's machine it was about 0.04 / 0.50 / 2.07 / 4.71 against an ideal of 0 / 0.52 / 2.07 / 4.66, in world units. See [Related experiment](#related-experiment) for the low-level API.

#### V16: Device Simulator CPU/GPU utilization and Adaptive Performance

https://github.com/user-attachments/assets/31f3157b-ad93-46fa-9f09-b373256c144c

*The "Simulate thermal warning" button (Editor only) steps the simulated device; the quality chip drops to Medium. Captured 2026-12-19.*

Code: [QualityAdapter.cs](Assets/Scripts/Runtime/Quality/QualityAdapter.cs) · Docs: [Adaptive Performance](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction.md), [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2)

Adaptive Performance ships as an engine module here (`com.unity.modules.adaptiveperformance`) instead of a separate package. b2 adds Device Simulator settings that simulate CPU and GPU utilization and exposes them on the simulator subsystem. This demo drives the simulated thermal state from a button and lowers the URP render scale in response.

### Rendering and UI

#### V19: UI Toolkit `box-shadow`

Code: [Hud.uss#L31](Assets/UI/Hud/Hud.uss#L31) · Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2) · Media: [HUD image](docs/media/hud_overview.png)

```css
/* Before (Unity 6): no box-shadow in USS; a shadow meant an extra offset, blurred image element */
```

```css
/* After (Unity 7) */
.card { box-shadow: 0 8px 20px 0 rgba(0, 0, 0, 0.55); }
```

#### V20: Physical light units and cascade blend

https://github.com/user-attachments/assets/638e5171-2ddb-43d6-8e08-63681e541a62

*Day (100,000 lux, EV 15), Dusk (12,500 lux, EV 12), Night (195 lux, EV 6), then the cascade blend toggle. Captured 2026-12-19.*

Code: [LightingDemo.cs#L40](Assets/Scripts/Runtime/Lighting/LightingDemo.cs#L40) · Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2)

```csharp
// Before (Unity 6 URP): unitless intensity, tuned by eye
light.intensity = 1.2f;
```

```csharp
// After (Unity 7 URP): physical units
lamp.lightUnit = LightUnit.Lumen;
lamp.intensity = 3000f;
```

Lit shaders now apply the Lambertian 1/PI normalization, so punctual lights no longer render PI times brighter; the Render Pipeline Converters include an "Off-by-Pi" tool for old content. URP also gains cascade blend borders on the URP asset. The difference between blend on and off is subtle: [comparison image](docs/media/cascade_blend_diff.png).

#### V1: URP only

Built-in Render Pipeline rendering paths are disabled (the b2 notes say they render black) and a banner appears if a project still uses them. Unity's strategy page says the deprecation started in 6.5 and that no removal version is decided. The same page says HDRP stays in maintenance with no new features planned. This project uses URP with both a Universal and a 2D Renderer registered in one URP asset. Docs: [render pipelines strategy](https://unity.com/topics/render-pipelines-strategy-for-2026), [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2).

### Editor

#### V13: Transform world / local toggle

![Local](docs/media/transform_local.png) ![World](docs/media/transform_world.png)

*A turret rotated -45° in the Inspector, shown with local and with world values (an earlier build, so the Turret component has since changed). Captured 2026-12-19.* Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2)

#### V14: Build Analysis "Referenced By"

![Referenced By](docs/media/build_analysis_referenced_by.png)

*Why the coin texture is in the build: the tree shows the Material that references it. Captured 2026-12-19.* Docs: [7000.0.0b2 notes](https://unity.com/releases/editor/beta/7000.0.0b2)

## Benchmarks

All numbers are from one Windows PC, in the Unity Editor (not a player build), at 1920x1080. The Editor baseline moves by about ±10%, so only differences bigger than that mean something. Re-run them on your hardware.

**Swarm**: Performance tab: press `Uncapped` first, then pick a mode and an agent count. The project defaults to a 60 FPS cap, and the Game view has its own VSync toggle; `Uncapped` turns off all of them. FPS read after six seconds per mode.

| Agents | Off (baseline) | GameObjects | Instanced | ECS + Burst |
|---|---|---|---|---|
| 5,000 | 166–174 | 53–68 | 149–151 | 152–161 |
| 20,000 | 135–171 | 30–32 | 113–117 | about 149 |

At 20,000 agents the frame time is about 32 ms (GameObjects), 8.7 ms (Instanced) and 6.7 ms (ECS + Burst), against about 6.5 ms for the empty scene. The big step is from GameObjects to Instanced, which removes per-agent renderers, Transforms and `Update()` calls all at once, so it does not show how much instancing alone gives. From Instanced to ECS the drawing stays the same; Burst, parallel jobs and the ECS data layout together give roughly 1.3x at 20,000 and stay within noise at 5,000.

![20,000 agents in ECS + Burst mode](docs/media/swarm_ecs_20000.png)

**A\* ×1000**: about 7.5 to 8.8 ms per 1,000 runs, 0 gen0 GCs, 0 bytes allocated.

## Getting started

- Unity **7000.0.0b2** (see [ProjectSettings/ProjectVersion.txt](ProjectSettings/ProjectVersion.txt)). Packages are listed in [Packages/manifest.json](Packages/manifest.json): URP 17.7, Input System, ProBuilder 6.1.4.
- Open the project, then open `Assets/Scenes/GridDefense.unity` and press Play. Switch scenes with the **Reward 2D** button.
- Everything is controlled with buttons at the bottom: **Base**, **Performance**, **Rendering**, **Save**, **Reward 2D**. Click board tiles to toggle walls.
- The layout is designed for 1920x1080. Other resolutions were not checked.

## Known limitations

- This is a beta project and the API names may change before Unity 7 ships.
- Everything was run in the Editor's Play Mode. A player build was not tested.
- Unity 6 was not run for this repository. "Before" code is a hand-written C# 9 equivalent, and Unity 6 behavior is described from the release notes and language rules.
- The cascade blend difference is small and best seen in the comparison image.
- V9 (data components in the Inspector, multi-object editing) and V1 (URP asset setup) have no media. Multi-select editing of a data component was checked with a script, not by hand in the Inspector.
- V15: the release notes describe the low-level 2D physics API; the demo uses the regular components (see V15).
- The Adaptive Performance thermal button is Editor-only; I did not see a device-simulator panel on a device.
- Meshes and textures are generated by Editor scripts that are not part of this repository.
- Most of the videos are low frame rate screen captures.

## Related experiment

[Unity-PhysicsCore2D-Comparison](https://github.com/hakrimryu/Unity-PhysicsCore2D-Comparison) builds the same large 2D battle twice, once on the legacy `Physics2D` and once on the new low-level `Unity.U2D.Physics` (PhysicsCore2D, based on Box2D v3), and measures both in the Editor with up to 5,000 units. It was made on Unity 6.5 and pairs well with V15.

## Project layout

```
Assets/
  Scenes/        GridDefense, Reward2D
  Scripts/Runtime/
    Core/ Pathfinding/ Grid/ Enemies/ Turrets/   game logic
    Swarm/ Benchmark/ Quality/ Lighting/ Save/   one folder per demo
    Reward/ Hud/                                  2D scene and UI Toolkit HUD
  UI/Hud/        UXML and USS
docs/media/      videos and images used in this README
```

## Credits

- Concept, design, review and project harness: **hakrimryu**
- Work-order writing and first-pass checks: **Claude Sonnet 5.5**
- Script implementation: **Qwen4-35B-A3B**
- Later code review, HUD rewrite, swarm rework and bug fixes: **Claude Sonnet 5.5**

## License

[MIT](LICENSE) © 2026 HakrimRyu
