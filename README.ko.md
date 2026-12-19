[English](README.md) · **한국어** · [日本語](README.ja.md)

# UnityNextLab

**Unity 7(7000.0.0b2)이 Unity 6, C# 9와 무엇이 다른지 직접 실행해 볼 수 있는 작은 게임으로 보여 줍니다.**

![Unity 7000.0.0b2](https://img.shields.io/badge/Unity-7000.0.0b2-black?logo=unity) ![C# 14](https://img.shields.io/badge/C%23-14-239120) ![.NET 10 CoreCLR](https://img.shields.io/badge/.NET-10%20CoreCLR-512BD4) ![License: MIT](https://img.shields.io/badge/license-MIT-blue)

2026-12-19 작성. 영상과 이미지는 모두 같은 날 Unity 7000.0.0b2 에디터의 Play 모드(1920x1080)에서 찍었습니다.

![HUD 개요](docs/media/hud_overview.png)

## 목차

- [이 프로젝트를 만든 이유](#이-프로젝트를-만든-이유)
- [Unity 7에서 달라지는 것](#unity-7에서-달라지는-것)
- [이 프로젝트가 비교하는 것](#이-프로젝트가-비교하는-것)
- [기능 목록](#기능-목록)
- [기능 상세](#기능-상세)
- [벤치마크](#벤치마크)
- [시작하기](#시작하기)
- [알려진 한계](#알려진-한계)
- [관련 실험](#관련-실험)
- [프로젝트 구조](#프로젝트-구조)
- [제작 정보](#제작-정보)
- [라이선스](#라이선스)

## 이 프로젝트를 만든 이유

릴리스 노트는 무엇이 바뀌었는지는 알려 주지만 실제로 도는 모습은 잘 보여 주지 않습니다. 이 저장소는 Unity 6와 7 사이의 변경점 20개를 골라 작은 게임 하나에 담았습니다. 전체 목록은 아니지만 코드를 읽고 실행해 보며 예전 방식과 비교할 수 있습니다.

Unity 6와 C# 9는 이미 안다고 보고, 각 절은 *달라진 점*만 다룹니다.

프로젝트는 3D URP "그리드 디펜스" 미니 게임(적이 A* 경로로 기지에 다가오고 포탑이 쏩니다)과 2D Renderer "보상" 씬 하나(코인과 보석)입니다. 아래 런타임 기능은 게임 안에서 실제로 쓰이고, 에디터 전용 기능은 같은 프로젝트에서 보여 줍니다.

## Unity 7에서 달라지는 것

Unity 7은 아직 베타라(이 프로젝트는 **7000.0.0b2** 기준) 세부 내용이 바뀔 수 있습니다. 이 프로젝트가 다루는 변경점을 영역별로 묶었습니다:

| 영역 | 변경점 | 출처 |
|---|---|---|
| 언어 | C# 14(Unity 6는 C# 9): `field`, 확장 멤버, null 조건부 대입, 1급 `Span`, 사용자 정의 복합 대입, 그리고 C# 10~13 전체(`required`, 컬렉션 식, 주 생성자). 지원하는 플랫폼에서만 쓸 수 있고 나머지는 .NET Standard 2.1과 C# 9 그대로입니다 | [b2 릴리스 노트](https://unity.com/releases/editor/beta/7000.0.0b2), [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14), [13](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13), [12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11), [10](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-10) |
| 런타임 | Mono가 CoreCLR(.NET 10 기본 클래스 라이브러리)로 교체, 도메인 리로드 대신 코드 리로드 | [b2 릴리스 노트](https://unity.com/releases/editor/beta/7000.0.0b2), [.NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview) |
| ECS | Entities 런타임이 패키지가 아니라 엔진에 포함됨. 데이터 컴포넌트를 GameObject에 붙이고 MonoBehaviour에서 읽고 쓸 수 있음 | [b2 릴리스 노트](https://unity.com/releases/editor/beta/7000.0.0b2) |
| 2D | `Graphics.RenderSpriteInstanced`(6.5에서 추가), 2D 물리 바운스를 접촉 계산 이후에 처리 | [레퍼런스](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [b2 릴리스 노트](https://unity.com/releases/editor/beta/7000.0.0b2) |
| 렌더링 | Built-in Render Pipeline으로는 더 이상 렌더링되지 않음(6.5부터 deprecated), URP 물리 광원 단위, Lambertian 1/PI 정규화, 그림자 캐스케이드 블렌드 | [전략 문서](https://unity.com/topics/render-pipelines-strategy-for-2026), [b2 릴리스 노트](https://unity.com/releases/editor/beta/7000.0.0b2) |
| UI | UI Toolkit `box-shadow` | [b2 릴리스 노트](https://unity.com/releases/editor/beta/7000.0.0b2) |
| 에디터 | Transform 월드/로컬 전환, Build Analysis "Referenced By", Device Simulator CPU/GPU 사용률 | [b2 릴리스 노트](https://unity.com/releases/editor/beta/7000.0.0b2) |

## 이 프로젝트가 비교하는 것

각 행은 변경점 하나와 그것을 확인할 수 있는 게임 속 위치를 짝지었습니다. 비교 대상은 항상 Unity 6와 C# 9입니다.

| 게임 부분 | 위치 | 보여 주는 변경점 |
|---|---|---|
| 기지 HP와 기절 | Base 탭 | `field` 클램프, 확장 속성, null 조건부 대입 |
| A* 경로와 타일 클릭 | Base 탭(보드 클릭) | `PriorityQueue`, 주 생성자, 컬렉션 식, 확장 멤버 |
| 적, 포탑, 투사체 | 항상 동작 | GameObject의 ECS 데이터 컴포넌트, `GetComponentData` / `SetComponentData` |
| 벤치마크와 정적 변수 | Performance, Save 탭 | CoreCLR, .NET 10 GC 카운터, 코드 리로드, `[AutoStaticsCleanup]` |
| 스웜 | Performance 탭 | ECS + Burst, GPU 인스턴싱 대 GameObject |
| 라이팅과 품질 | Rendering 탭 | Lux / Lumen / EV100, 캐스케이드 블렌드, Adaptive Performance |
| 세이브 슬롯 | Save 탭 | `System.Text.Json`, `required` 레코드, 실행마다 달라지는 `string.GetHashCode` |
| HUD | 전체 | UI Toolkit `box-shadow` |
| 보상 씬 | Reward 2D 버튼 | `RenderSpriteInstanced`, 2D 물리 바운스 |
| 에디터 전용 기능 | 에디터 | Transform 공간 전환, Build Analysis, URP 에셋 |

## 기능 목록

영상은 각 절에서 바로 재생되고, 미디어 열은 파일 링크입니다. 영상은 대부분 약 4.5 FPS로 화면을 캡처한 것이라(Reward 2D 영상 두 개는 느리게 돌려 찍은 뒤 원래 속도로 맞췄습니다) 안에 보이는 FPS 숫자는 벤치마크가 아닙니다([벤치마크](#벤치마크) 참고). V5는 쓰지 않는 번호입니다.

| # | 기능 | 코드 | 문서 | 미디어 |
|---|---|---|---|---|
| V1 | Built-in RP 렌더링 중단, URP / 2D Renderer만 사용 | URP 에셋(스크립트 없음) | [전략](https://unity.com/topics/render-pipelines-strategy-for-2026), [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | — |
| V2 | C# 14 `field` | [PlayerState.cs](Assets/Scripts/Runtime/Core/PlayerState.cs#L17) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/field) | [영상](docs/media/v02_field_clamp.mp4) |
| V3 | 확장 속성 | [PlayerStateExtensions.cs](Assets/Scripts/Runtime/Core/PlayerStateExtensions.cs#L7-L10) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [영상](docs/media/v02_field_clamp.mp4) |
| V4 | null 조건부 대입 | [SaveService.cs](Assets/Scripts/Runtime/Save/SaveService.cs#L88) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [영상](docs/media/v18_save.mp4) |
| V6 | .NET 10 `PriorityQueue` | [GridPathfinder.cs](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L15) | [API](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2) | [영상](docs/media/v06_astar_repath.mp4) |
| V7 | Mono에서 CoreCLR로 | [BenchPanel.cs](Assets/Scripts/Runtime/Benchmark/BenchPanel.cs#L50-L51) | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [영상](docs/media/v07_bench.mp4) |
| V8 | 코드 리로드, `[AutoStaticsCleanup]`(6.5) | [SpawnStats.cs](Assets/Scripts/Runtime/Core/SpawnStats.cs#L11) | [특성](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute.html), [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [영상](docs/media/v18_save.mp4) |
| V9 | GameObject의 ECS 데이터 컴포넌트 | [HealthData.cs](Assets/Scripts/Runtime/Core/HealthData.cs#L6) | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | — |
| V10 | `GetComponentData` / `SetComponentData` | [EnemyHealth.cs](Assets/Scripts/Runtime/Enemies/EnemyHealth.cs#L31-L44) | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [영상](docs/media/v02_field_clamp.mp4) |
| V11 | ECS + Burst 스웜 | [SwarmController.cs](Assets/Scripts/Runtime/Swarm/SwarmController.cs#L174) | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [영상](docs/media/v11_swarm.mp4) |
| V12 | `RenderSpriteInstanced` | [CoinRain.cs](Assets/Scripts/Runtime/Reward/CoinRain.cs#L71) | [6.5 레퍼런스](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [7.0 레퍼런스](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/renderspriteinstanced) | [영상](docs/media/v12_coin_rain.mp4) |
| V13 | Transform 월드 / 로컬 전환 | 에디터 | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [로컬](docs/media/transform_local.png), [월드](docs/media/transform_world.png) |
| V14 | Build Analysis "Referenced By" | 에디터 | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [이미지](docs/media/build_analysis_referenced_by.png) |
| V15 | 접촉 계산 이후에 처리되는 2D 바운스 | [GemDrop.cs](Assets/Scripts/Runtime/Reward/GemDrop.cs#L92) | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2), [a7](https://unity.com/releases/editor/alpha/7000.0.0a7) | [영상](docs/media/v15_gem_bounce.mp4) |
| V16 | Device Simulator CPU/GPU 사용률, Adaptive Performance | [QualityAdapter.cs](Assets/Scripts/Runtime/Quality/QualityAdapter.cs) | [매뉴얼](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction.md), [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [영상](docs/media/v16_adaptive.mp4) |
| V17 | Span 변환, 확장 정적 멤버, `+=` 연산자 | [GridExtensions.cs](Assets/Scripts/Runtime/Core/GridExtensions.cs#L9-L31), [DamageTally.cs](Assets/Scripts/Runtime/Core/DamageTally.cs#L9) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [영상](docs/media/v06_astar_repath.mp4) |
| V18 | `System.Text.Json`, 실행마다 달라지는 `GetHashCode` | [SaveService.cs](Assets/Scripts/Runtime/Save/SaveService.cs#L18), [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs) | [JSON](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview), [BinaryFormatter](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide) | [영상](docs/media/v18_save.mp4) |
| V19 | UI Toolkit `box-shadow` | [Hud.uss](Assets/UI/Hud/Hud.uss#L31) | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [이미지](docs/media/hud_overview.png) |
| V20 | 광원 단위, 캐스케이드 블렌드 | [LightingDemo.cs](Assets/Scripts/Runtime/Lighting/LightingDemo.cs#L40) | [b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) | [영상](docs/media/v20_lighting.mp4) |
| V21 | C# 11~12: `required`, 컬렉션 식, 주 생성자 | [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs#L8-L18), [GridPathfinder.cs](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L9) | [C# 12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11) | — |

## 기능 상세

"Before" 코드는 Unity 6와 C# 9에서 같은 일을 하는 방식을 비교하려고 직접 쓴 것입니다. Unity 6에서 컴파일해 보지는 않았습니다.

### 언어: C# 14 이후

#### V2: `field` 키워드

https://github.com/user-attachments/assets/20ce1ac6-1298-44af-8a80-8a0ce38b5fbc

*Damage를 네 번 누르면 바가 비고 기지가 회색이 됩니다. Heal +120은 100에서 멈춥니다. 2026-12-19 촬영.*

코드: [PlayerState.cs#L17](Assets/Scripts/Runtime/Core/PlayerState.cs#L17) · 문서: [What's new in C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

```csharp
// Before (C# 9): 별도의 백킹 필드와 직접 만든 getter / setter
private int _hp = MaxHp;
public int Hp
{
    get => _hp;
    set => _hp = Math.Clamp(value, MinHp, MaxHp);
}
```

```csharp
// After (C# 14): 컴파일러가 만든 백킹 필드를 `field`로 바로 쓴다
public int Hp { get; set => field = Math.Clamp(value, MinHp, MaxHp); } = MaxHp;
```

필드를 직접 선언하지 않아도 자동 속성의 접근자에 로직을 넣을 수 있습니다.

#### V3: 확장 속성

코드: [PlayerStateExtensions.cs#L7-L10](Assets/Scripts/Runtime/Core/PlayerStateExtensions.cs#L7-L10) · 문서: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) · 미디어: V2와 같은 영상(HP 0에서 기지가 회색이 됩니다).

```csharp
// Before (C# 9): 확장 메서드만 가능해서 "속성"이 메서드 호출이었다
public static bool GetIsKnockedOut(this PlayerState state) => state.Hp <= PlayerState.MinHp;
// 사용: state.GetIsKnockedOut()
```

```csharp
// After (C# 14): extension 블록에 속성을 추가할 수 있다
extension(PlayerState state)
{
    public bool IsKnockedOut => state.Hp <= PlayerState.MinHp;
}
// 사용: state.IsKnockedOut
```

#### V4: null 조건부 대입

https://github.com/user-attachments/assets/6868a63c-756a-4531-b6ea-6dd010889f5d

*New slot, Quick save, Load. 2026-12-19 촬영.*

코드: [SaveService.cs#L88](Assets/Scripts/Runtime/Save/SaveService.cs#L88) · 문서: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

```csharp
// Before (C# 9)
if (slot != null) slot.SavedHp = hp;
```

```csharp
// After (C# 14): slot이 null이면 대입을 건너뛴다
slot?.SavedHp = hp;
```

#### V17: Span, 확장 정적 멤버, 사용자 정의 복합 대입

코드: [GridExtensions.cs#L9-L31](Assets/Scripts/Runtime/Core/GridExtensions.cs#L9-L31), [DamageTally.cs#L9](Assets/Scripts/Runtime/Core/DamageTally.cs#L9), [Enemy.cs#L28](Assets/Scripts/Runtime/Enemies/Enemy.cs#L28) · 문서: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

기존 타입에 정적 멤버 추가:

```csharp
// Before (C# 9): 어딘가의 유틸리티 클래스에 둔 정적 도우미
public static class GridUtil { public static Vector3 FromCell(Vector2Int c, float h = 0f) => new(c.x, h, c.y); }
// 사용: GridUtil.FromCell(cell)
```

```csharp
// After (C# 14): Vector3의 멤버처럼 읽힌다
extension(Vector3)
{
    public static Vector3 FromCell(Vector2Int cell, float height = 0f) => new(cell.x, height, cell.y);
}
// 사용: Vector3.FromCell(cell)
```

제자리에서 동작하는 `+=` 연산자(새 구조체 값을 만들지 않음):

```csharp
// Before (C# 9): `a += b`는 `a = a + b`이므로 매번 새 값을 만든다
public static DamageTally operator +(DamageTally t, int amount) => new DamageTally { Total = t.Total + amount };
```

```csharp
// After (C# 14)
public void operator +=(int amount) => Total += amount;
```

이제 배열이 확장 멤버의 수신자일 때도 `ReadOnlySpan<T>`로 변환되어, `ReadOnlySpan<Vector2Int>`에 만든 확장을 배열에서 바로 부를 수 있습니다. C# 9에서는 먼저 `.AsSpan()`을 불러야 했습니다. `List<T>`에는 이런 변환이 없어서 이 프로젝트는 `CollectionsMarshal.AsSpan`을 거칩니다([Enemy.cs#L28](Assets/Scripts/Runtime/Enemies/Enemy.cs#L28) 참고).

#### V21: C# 11~12

코드: [SaveData.cs#L8-L18](Assets/Scripts/Runtime/Save/SaveData.cs#L8-L18), [SaveService.cs#L13](Assets/Scripts/Runtime/Save/SaveService.cs#L13), [GridPathfinder.cs#L9](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L9) · 문서: [C# 12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [C# 11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11), [record](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record), [required](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/required), [컬렉션 식](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions)

`required` 멤버(C# 11). 레코드와 `init`은 C# 9에도 있지만 값을 빠뜨려도 조용히 기본값이 들어갔습니다.

```csharp
// Before (C# 9): SavedHp를 빠뜨려도 컴파일되고 조용히 0이 저장된다
public record SlotRecord { public string Id { get; init; } public int SavedHp { get; init; } }
```

```csharp
// After (C# 11): 둘 중 하나라도 빠뜨리면 컴파일 오류
public record SlotRecord
{
    public required string Id { get; init; }
    public required int SavedHp { get; init; }
}
```

주 생성자(C# 12)와 컬렉션 식(C# 12):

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

### 런타임: .NET 10과 CoreCLR

#### V6: A* 탐색의 `PriorityQueue`

https://github.com/user-attachments/assets/fa4ca5ea-70d3-48fc-936a-9470b87bdc9f

*보드 타일을 클릭해 벽을 놓으면 경로(벽돌 타일)가 다시 계산되고 위쪽 칩의 걸음 수가 바뀝니다. 2026-12-19 촬영.*

코드: [GridPathfinder.cs#L15](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L15) · 문서: [PriorityQueue&lt;TElement, TPriority&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2)

```csharp
// Before (Unity 6, .NET Standard 2.1): 기본 라이브러리에 우선순위 큐가 없어서
// 이진 힙을 직접 짜거나 List를 훑어 가장 작은 f-score를 찾았다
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

#### V7: Mono에서 CoreCLR로

https://github.com/user-attachments/assets/e9108ced-a0fa-41e9-bb58-1e4a326b229f

*"Run A\* x1000"은 런타임 버전, 1회당 시간, GC 카운터를 보여 줍니다. 2026-12-19 촬영.*

코드: [BenchPanel.cs#L50-L51](Assets/Scripts/Runtime/Benchmark/BenchPanel.cs#L50-L51) · 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2), [.NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)

에디터와 데스크톱 플레이어는 Mono 대신 .NET 10 기본 클래스 라이브러리를 쓰는 CoreCLR에서 실행됩니다. 패널은 A* 1,000회 전후로 `GC.CollectionCount(0)`과 `GC.GetAllocatedBytesForCurrentThread()`를 읽습니다. 작성자의 PC 에디터에서는 1,000회에 약 7.5~8.8 ms, gen0 수집 0회, 할당 0바이트로 나왔습니다(탐색이 버퍼를 재사용합니다). PC 한 대에서 나온 수치일 뿐 Mono와 CoreCLR의 비교가 아닙니다. 이 프로젝트에서 Unity 6는 실행하지 않았습니다.

#### V8: 코드 리로드와 `[AutoStaticsCleanup]`

코드: [SpawnStats.cs#L11](Assets/Scripts/Runtime/Core/SpawnStats.cs#L11) · 미디어: [Save 영상](docs/media/v18_save.mp4)의 "Plain static / AutoStaticsCleanup" 줄 · 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2)

코드 리로드는 `AssemblyLoadContext`를 여러 개 두고 바뀐 코드만 다시 불러옵니다. 도메인 리로드를 건너뛰면 Play 세션 사이에 정적 필드가 초기화되지 않는데, Unity 6의 빠른 Play 모드 진입에서도 마찬가지였습니다. [`[AutoStaticsCleanup]`](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute.html)을 붙이면 자동으로 초기화됩니다(클래스가 `partial`이어야 함). Unity 6.5 문서부터 나오는 특성이라, 7의 새 기능이 아니라 6.0~6.4 대비 변화입니다.

```csharp
// Before (Unity 6.0-6.4): 직접 초기화, 예를 들어 [RuntimeInitializeOnLoadMethod]
public static class Stats { public static int Spawned; [RuntimeInitializeOnLoadMethod] static void Reset() => Spawned = 0; }
```

```csharp
// After (6.5 이후)
[AutoStaticsCleanup]
public static partial class CleanStats { public static int Spawned; public static int PlayCount; }
```

#### V18: `System.Text.Json` 세이브와 무작위 문자열 해시

https://github.com/user-attachments/assets/6868a63c-756a-4531-b6ea-6dd010889f5d

코드: [SaveService.cs#L18](Assets/Scripts/Runtime/Save/SaveService.cs#L18), [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs) · 문서: [System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview), [BinaryFormatter는 obsolete](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide)

`BinaryFormatter`는 obsolete이므로 세이브는 `System.Text.Json`을 씁니다. .NET에서 `string.GetHashCode()`는 프로세스마다 무작위이므로 저장해 둔 해시는 앱이나 에디터를 다시 켜면 달라집니다. 같은 에디터 세션에서 Play만 다시 누르면 그대로입니다. Save 탭은 이번 실행의 해시와 이전 실행의 해시를 나란히 보여 줍니다. 계속 유지해야 하는 ID에는 안정적인 해시도 함께 기록합니다.

### GameObject 위의 ECS 데이터

#### V9와 V10: 데이터 컴포넌트와 `GetComponentData` / `SetComponentData`

코드: [HealthData.cs#L6](Assets/Scripts/Runtime/Core/HealthData.cs#L6), [EnemyHealth.cs#L31-L44](Assets/Scripts/Runtime/Enemies/EnemyHealth.cs#L31-L44), [Turret.cs#L50](Assets/Scripts/Runtime/Turrets/Turret.cs#L50) · 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) · 미디어: 적의 색이 HP를 따라 변하는 모습은 [HP 영상](docs/media/v02_field_clamp.mp4)

```csharp
// Before (Unity 6): 데이터는 MonoBehaviour 필드에 있었다
public class EnemyHealth : MonoBehaviour { int _current; int _max; }
```

```csharp
// After (Unity 7): 순수 ECS 데이터를 GameObject에 붙인다
public struct HealthData : IComponentData { public int Current; public int Max; }

gameObject.AddComponentData(new HealthData { Current = max, Max = max });
var data = gameObject.GetComponentData<HealthData>();
data.Current -= amount;
gameObject.SetComponentData(data);
```

포탑은 다른 오브젝트에서 같은 컴포넌트를 읽으므로(`e.gameObject.GetComponentData<HealthData>()`) 게임 코드와 ECS 쿼리가 같은 데이터를 읽습니다.

#### V11: ECS + Burst 스웜

https://github.com/user-attachments/assets/54a2ab23-4380-44e8-bb7b-71849fd82d62

*20,000개 에이전트에서 Off, GameObjects, Instanced, ECS + Burst. 영상 속 FPS에는 캡처 부하가 섞여 있습니다. 2026-12-19 촬영.*

코드: [SwarmController.cs](Assets/Scripts/Runtime/Swarm/SwarmController.cs#L174) · 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2)

ECS와 Burst 자체는 새 기능이 아니라 Unity 6에서도 패키지로 쓸 수 있었습니다. 달라진 점은 Entities 런타임이 엔진에 들어왔다는 것이고, 그래서 이 프로젝트의 매니페스트에는 Entities 패키지가 없습니다.

세 모드는 같은 에이전트를 서로 다른 방식으로 움직입니다. GameObjects(에이전트마다 렌더러, Transform, `Update()` 하나씩), Instanced(일반 배열, 메인 스레드 루프, GPU 인스턴싱), ECS(컴포넌트 데이터와 Burst로 컴파일한 병렬 `IJobChunk`, 같은 인스턴싱)입니다. 수치는 [벤치마크](#벤치마크)에 있습니다.

### 2D

#### V12: `RenderSpriteInstanced`

![Reward 2D 씬의 코인](docs/media/reward_coin_rain.png)

https://github.com/user-attachments/assets/6ac68634-5491-4807-a7b4-270726ba7796

*코인 240개가 그려지고 Hierarchy의 코인 오브젝트는 0개입니다. 2026-12-19 촬영.*

코드: [CoinRain.cs#L71](Assets/Scripts/Runtime/Reward/CoinRain.cs#L71) · 문서: [Graphics.RenderSpriteInstanced (6.5)](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [7.0](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/renderspriteinstanced)

이 API는 Unity 6.5에서 추가되어 Unity 7로 이어집니다. 따라서 7에서 새로 생긴 것이 아니라 6.0~6.4 대비 변화입니다.

```csharp
// Before (Unity 6.0-6.4): 코인마다 SpriteRenderer가 붙은 GameObject 하나
var coin = new GameObject("Coin").AddComponent<SpriteRenderer>(); coin.sprite = sprite;
```

```csharp
// After (6.5 이후): GameObject 없이 변환 행렬 배열로 스프라이트를 바로 그린다
Graphics.RenderSpriteInstanced(ref rp, ref sp, 0, _instances);
```

#### V15: 2D 물리 바운스

![Reward 2D 씬의 보석 바운스 테스트](docs/media/reward_gem_bounce.png)

https://github.com/user-attachments/assets/c31d684e-dd5d-4343-ab0a-12db5ca10fba

*반발 계수 0 / 0.3 / 0.6 / 0.9의 보석을 떨어뜨리고, 패널이 반발 높이를 이상값과 비교합니다. 2026-12-19 촬영.*

코드: [GemDrop.cs#L92](Assets/Scripts/Runtime/Reward/GemDrop.cs#L92) · 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2), [7000.0.0a7](https://unity.com/releases/editor/alpha/7000.0.0a7)

릴리스 노트에 따르면 매 스텝 나머지 접촉 계산이 끝난 뒤에 바운스를 처리하도록 바뀌어 바운스 정확도가 좋아졌습니다. 노트가 설명하는 것은 저수준 `PhysicsWorld` API입니다. 이 데모는 일반 `Rigidbody2D`와 `PhysicsMaterial2D`를 쓰며, 같은 변경이 거기에도 적용되는지는 노트만으로 확인하지 못했습니다. 대신 데모는 측정한 반발 높이를 이상값 `e² × 낙하 높이`와 나란히 보여 줍니다. 작성자 PC에서는 약 0.04 / 0.50 / 2.07 / 4.71이었고 이상값은 0 / 0.52 / 2.07 / 4.66입니다(월드 단위). 저수준 API는 [관련 실험](#관련-실험)을 참고하세요.

#### V16: Device Simulator CPU/GPU 사용률과 Adaptive Performance

https://github.com/user-attachments/assets/31f3157b-ad93-46fa-9f09-b373256c144c

*"Simulate thermal warning" 버튼(에디터 전용)이 시뮬레이션 기기 상태를 올리면 품질 칩이 Medium으로 내려갑니다. 2026-12-19 촬영.*

코드: [QualityAdapter.cs](Assets/Scripts/Runtime/Quality/QualityAdapter.cs) · 문서: [Adaptive Performance](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction.md), [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2)

여기서 Adaptive Performance는 별도 패키지가 아니라 엔진 모듈(`com.unity.modules.adaptiveperformance`)로 들어 있습니다. b2에서는 CPU와 GPU 사용률을 흉내 내는 Device Simulator 설정이 추가되어 시뮬레이터 서브시스템에서 읽을 수 있습니다. 이 데모는 버튼으로 가상의 열 상태를 바꾸고, 그에 맞춰 URP 렌더 스케일을 낮춥니다.

### 렌더링과 UI

#### V19: UI Toolkit `box-shadow`

코드: [Hud.uss#L31](Assets/UI/Hud/Hud.uss#L31) · 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2) · 미디어: [HUD 이미지](docs/media/hud_overview.png)

```css
/* Before (Unity 6): USS에 box-shadow가 없어서, 그림자는 오프셋을 준 흐릿한 이미지 요소를 따로 두어야 했다 */
```

```css
/* After (Unity 7) */
.card { box-shadow: 0 8px 20px 0 rgba(0, 0, 0, 0.55); }
```

#### V20: 물리 광원 단위와 캐스케이드 블렌드

https://github.com/user-attachments/assets/638e5171-2ddb-43d6-8e08-63681e541a62

*Day(100,000 lux, EV 15), Dusk(12,500 lux, EV 12), Night(195 lux, EV 6), 이어서 캐스케이드 블렌드 토글. 2026-12-19 촬영.*

코드: [LightingDemo.cs#L40](Assets/Scripts/Runtime/Lighting/LightingDemo.cs#L40) · 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2)

```csharp
// Before (Unity 6 URP): 단위 없는 강도를 눈대중으로 조절
light.intensity = 1.2f;
```

```csharp
// After (Unity 7 URP): 물리 단위
lamp.lightUnit = LightUnit.Lumen;
lamp.intensity = 3000f;
```

Lit 셰이더가 Lambertian 1/PI 정규화를 적용해, 점 광원이 더 이상 PI배 밝게 그려지지 않습니다. 기존 콘텐츠를 위해 Render Pipeline Converters에 "Off-by-Pi" 도구가 있습니다. URP 에셋에는 캐스케이드 블렌드 경계도 추가됩니다. 블렌드를 켜고 끈 차이는 미묘하니 [비교 이미지](docs/media/cascade_blend_diff.png)로 확인하세요.

#### V1: URP만 사용

Built-in Render Pipeline의 렌더링 경로는 비활성화되고(b2 노트에 따르면 검은 화면), 프로젝트가 아직 사용하고 있으면 배너가 나타납니다. Unity의 전략 문서에 따르면 deprecated 절차는 6.5에서 시작됐고 제거 버전은 정해지지 않았습니다. 같은 문서는 HDRP를 새 기능 계획 없이 유지 보수한다고 설명합니다. 이 프로젝트는 하나의 URP 에셋에 Universal과 2D Renderer를 모두 등록해 URP를 씁니다. 문서: [렌더 파이프라인 전략](https://unity.com/topics/render-pipelines-strategy-for-2026), [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2).

### 에디터

#### V13: Transform 월드 / 로컬 전환

![로컬](docs/media/transform_local.png) ![월드](docs/media/transform_world.png)

*-45도 회전한 포탑을 Inspector에서 로컬 값과 월드 값으로 본 모습(이전 빌드에서 찍은 것이라 Turret 컴포넌트는 그 뒤로 바뀌었습니다). 2026-12-19 촬영.* 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2)

#### V14: Build Analysis "Referenced By"

![Referenced By](docs/media/build_analysis_referenced_by.png)

*코인 텍스처가 빌드에 들어간 이유: 트리가 그것을 참조하는 Material을 보여 줍니다. 2026-12-19 촬영.* 문서: [7000.0.0b2 노트](https://unity.com/releases/editor/beta/7000.0.0b2)

## 벤치마크

모든 수치는 Windows PC 한 대에서, 플레이어 빌드가 아니라 Unity 에디터에서, 1920x1080으로 측정했습니다. 에디터의 기준선이 약 ±10% 흔들리므로 그보다 큰 차이만 의미가 있습니다. 본인 PC에서 다시 재 보세요.

**스웜**: Performance 탭에서 먼저 `Uncapped`를 누른 뒤 모드와 에이전트 수를 고르세요. 프로젝트 기본값은 60 FPS 제한이고 Game 뷰에도 별도의 VSync 토글이 있는데, `Uncapped`가 이들을 모두 끕니다. 모드마다 6초 뒤의 FPS를 읽었습니다.

| 에이전트 | Off(기준선) | GameObjects | Instanced | ECS + Burst |
|---|---|---|---|---|
| 5,000 | 166–174 | 53–68 | 149–151 | 152–161 |
| 20,000 | 135–171 | 30–32 | 113–117 | 약 149 |

20,000개에서 프레임 시간은 GameObjects 약 32 ms, Instanced 약 8.7 ms, ECS + Burst 약 6.7 ms이고, 빈 씬은 약 6.5 ms입니다. 가장 큰 차이는 GameObjects에서 Instanced로 갈 때 납니다. 이때 에이전트별 렌더러, Transform, `Update()` 호출이 한꺼번에 없어지므로 인스턴싱만의 효과가 얼마인지는 알 수 없습니다. Instanced와 ECS는 그리는 방식이 같습니다. Burst, 병렬 잡, ECS 데이터 배치를 합친 효과는 20,000개에서 약 1.3배이고, 5,000개에서는 오차 범위 안입니다.

![ECS + Burst 모드의 에이전트 20,000개](docs/media/swarm_ecs_20000.png)

**A\* ×1000**: 1,000회에 약 7.5~8.8 ms, gen0 GC 0회, 할당 0바이트.

## 시작하기

- Unity **7000.0.0b2**([ProjectSettings/ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) 참고). 패키지는 [Packages/manifest.json](Packages/manifest.json)에 있습니다: URP 17.7, Input System, ProBuilder 6.1.4.
- 프로젝트를 열고 `Assets/Scenes/GridDefense.unity`를 연 뒤 Play를 누르세요. 씬 전환은 **Reward 2D** 버튼으로 합니다.
- 모든 조작은 아래쪽 버튼 **Base**, **Performance**, **Rendering**, **Save**, **Reward 2D**로 합니다. 보드 타일을 클릭하면 벽이 토글됩니다.
- 레이아웃은 1920x1080 기준입니다. 다른 해상도는 확인하지 않았습니다.

## 알려진 한계

- 베타 프로젝트이므로 Unity 7 정식 출시 전에 API 이름이 바뀔 수 있습니다.
- 모든 것은 에디터 Play 모드에서 실행했고 플레이어 빌드는 테스트하지 않았습니다.
- 이 저장소를 위해 Unity 6는 실행하지 않았습니다. "Before" 코드는 직접 쓴 C# 9 상당 코드이고, Unity 6의 동작은 릴리스 노트와 언어 규칙으로 설명했습니다.
- 캐스케이드 블렌드 차이는 작아서 비교 이미지에서 가장 잘 보입니다.
- V9(Inspector의 데이터 컴포넌트, 다중 오브젝트 편집)와 V1(URP 에셋 설정)에는 미디어가 없습니다. 데이터 컴포넌트의 다중 선택 편집은 Inspector에서 손으로가 아니라 스크립트로 확인했습니다.
- V15: 릴리스 노트는 저수준 2D 물리 API를 설명하지만 데모는 일반 컴포넌트를 씁니다(V15 참고).
- Adaptive Performance 열 상태 버튼은 에디터 전용이며, 실제 기기에서 Device Simulator 패널을 확인하지는 못했습니다.
- 메시와 텍스처는 이 저장소에 포함되지 않은 에디터 스크립트로 생성했습니다.
- 영상은 대부분 프레임 레이트가 낮은 화면 캡처입니다.

## 관련 실험

[Unity-PhysicsCore2D-Comparison](https://github.com/hakrimryu/Unity-PhysicsCore2D-Comparison)은 같은 대규모 2D 전투를 기존 `Physics2D`와 새 저수준 `Unity.U2D.Physics`(PhysicsCore2D, Box2D v3 기반)로 두 번 만들고, 최대 5,000 유닛까지 에디터에서 둘 다 측정합니다. Unity 6.5에서 만들었고 V15와 함께 보면 좋습니다.

## 프로젝트 구조

```
Assets/
  Scenes/        GridDefense, Reward2D
  Scripts/Runtime/
    Core/ Pathfinding/ Grid/ Enemies/ Turrets/   게임 로직
    Swarm/ Benchmark/ Quality/ Lighting/ Save/   데모별 폴더
    Reward/ Hud/                                  2D 씬과 UI Toolkit HUD
  UI/Hud/        UXML과 USS
docs/media/      이 README에 쓰인 영상과 이미지
```

## 제작 정보

- 기획, 구성, 검수, 프로젝트 하네스: **hakrimryu**
- 작업지시서 작성과 1차 점검: **Claude Sonnet 5.5**
- 스크립트 작성: **Qwen4-35B-A3B**
- 이후 코드 점검, HUD 재작성, 스웜 재구성, 버그 수정: **Claude Sonnet 5.5**

## 라이선스

[MIT](LICENSE) © 2026 HakrimRyu
