[English](README.md) · [한국어](README.ko.md) · **日本語**

# UnityNextLab

**Unity 7（7000.0.0b2）が Unity 6、C# 9 と何が違うのかを、動かして確かめられる小さなゲームで示します。**

![Unity 7000.0.0b2](https://img.shields.io/badge/Unity-7000.0.0b2-black?logo=unity) ![C# 14](https://img.shields.io/badge/C%23-14-239120) ![.NET 10 CoreCLR](https://img.shields.io/badge/.NET-10%20CoreCLR-512BD4) ![License: MIT](https://img.shields.io/badge/license-MIT-blue)

2026-12-19 作成。動画と画像はすべて同じ日に、Unity 7000.0.0b2 のエディター（Play モード、1920x1080）で撮影しました。

![HUD overview](docs/media/hud_overview.png)

## 目次

- [このプロジェクトの目的](#このプロジェクトの目的)
- [Unity 7 での変更点](#unity-7-での変更点)
- [このプロジェクトが比較するもの](#このプロジェクトが比較するもの)
- [機能一覧](#機能一覧)
- [機能の詳細](#機能の詳細)
- [ベンチマーク](#ベンチマーク)
- [はじめに](#はじめに)
- [既知の制限](#既知の制限)
- [関連する実験](#関連する実験)
- [プロジェクト構成](#プロジェクト構成)
- [クレジット](#クレジット)
- [ライセンス](#ライセンス)

## このプロジェクトの目的

リリースノートは何が変わったかを教えてくれますが、実際に動く様子はあまり見せてくれません。このリポジトリでは、Unity 6 から 7 への変更を 20 個選び、小さなゲーム一つにまとめました。すべての変更を網羅したものではありませんが、コードを読み、動かし、従来の書き方と比べられます。

Unity 6 と C# 9 は知っている前提なので、各セクションは *違い* だけを扱います。

プロジェクトは 3D URP の「グリッドディフェンス」ミニゲーム（敵が A* の経路で拠点に迫り、タレットが撃ちます）と、2D Renderer の「報酬」シーン一つ（コインと宝石）です。以下のランタイム機能はゲームの中で実際に使い、エディター専用の機能は同じプロジェクト上で示しています。

## Unity 7 での変更点

Unity 7 はまだベータ版（このプロジェクトは **7000.0.0b2**）なので、細部は変わるかもしれません。このプロジェクトが扱う変更を領域別にまとめます:

| 領域 | 変更点 | 出典 |
|---|---|---|
| 言語 | C# 14（Unity 6 は C# 9）: `field`、拡張メンバー、null 条件付き代入、ファーストクラスの `Span`、ユーザー定義の複合代入、さらに C# 10〜13 のすべて（`required`、コレクション式、プライマリコンストラクター）。対応プラットフォームのみで、それ以外は .NET Standard 2.1 と C# 9 のままです | [b2 リリースノート](https://unity.com/releases/editor/beta/7000.0.0b2), [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14), [13](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13), [12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11), [10](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-10) |
| ランタイム | Mono が .NET 10 の基本クラスライブラリを持つ CoreCLR に置き換わり、ドメインリロードの代わりにコードリロード | [b2 リリースノート](https://unity.com/releases/editor/beta/7000.0.0b2), [.NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview) |
| ECS | Entities ランタイムがパッケージではなくエンジンに同梱。データコンポーネントを GameObject 上に置き、MonoBehaviour から読み書きできる | [b2 リリースノート](https://unity.com/releases/editor/beta/7000.0.0b2) |
| 2D | `Graphics.RenderSpriteInstanced`（6.5 で追加）、2D 物理のバウンスを接触解決の後で処理 | [リファレンス](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [b2 リリースノート](https://unity.com/releases/editor/beta/7000.0.0b2) |
| レンダリング | Built-in Render Pipeline では描画されなくなった（6.5 から非推奨）、URP の物理ライト単位、Lambertian 1/PI 正規化、シャドウカスケードブレンド | [戦略ページ](https://unity.com/topics/render-pipelines-strategy-for-2026), [b2 リリースノート](https://unity.com/releases/editor/beta/7000.0.0b2) |
| UI | UI Toolkit の `box-shadow` | [b2 リリースノート](https://unity.com/releases/editor/beta/7000.0.0b2) |
| エディター | Transform のワールド/ローカル切り替え、Build Analysis の「Referenced By」、Device Simulator の CPU/GPU 使用率 | [b2 リリースノート](https://unity.com/releases/editor/beta/7000.0.0b2) |

## このプロジェクトが比較するもの

各行は、変更点と、それをゲームで確かめられる場所を対応させています。比較の相手は常に Unity 6 と C# 9 です。

| ゲームの部分 | 場所 | 示す変更 |
|---|---|---|
| 拠点の HP とノックアウト | Base タブ | `field` によるクランプ、拡張プロパティ、null 条件付き代入 |
| A* 経路とタイルのクリック | Base タブ（ボードをクリック） | `PriorityQueue`、プライマリコンストラクター、コレクション式、拡張メンバー |
| 敵、タレット、弾 | 常に動作 | GameObject 上の ECS データコンポーネント、`GetComponentData` / `SetComponentData` |
| ベンチマークと static | Performance、Save タブ | CoreCLR、.NET 10 の GC カウンター、コードリロード、`[AutoStaticsCleanup]` |
| スウォーム | Performance タブ | ECS + Burst、GPU インスタンシングと GameObject の比較 |
| ライティングと品質 | Rendering タブ | Lux / lumen / EV100、カスケードブレンド、Adaptive Performance |
| セーブスロット | Save タブ | `System.Text.Json`、`required` レコード、実行ごとに変わる `string.GetHashCode` |
| HUD | 全体 | UI Toolkit の `box-shadow` |
| 報酬シーン | Reward 2D ボタン | `RenderSpriteInstanced`、2D 物理のバウンス |
| エディター専用機能 | エディター | Transform 空間の切り替え、Build Analysis、URP アセット |

## 機能一覧

各動画は該当セクションでそのまま再生され、メディア列はファイルへのリンクです。動画の多くは約 4.5 FPS で画面を録ったものなので（Reward 2D の 2 本はスローで撮影し、通常の速度に戻しています）、中に映る FPS の数字はベンチマークではありません（[ベンチマーク](#ベンチマーク)を参照）。V5 は欠番です。

| # | 機能 | コード | ドキュメント | メディア |
|---|---|---|---|---|
| V1 | Built-in RP の描画停止、URP / 2D Renderer のみ | URP アセット（スクリプトなし） | [戦略](https://unity.com/topics/render-pipelines-strategy-for-2026), [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | — |
| V2 | C# 14 `field` | [PlayerState.cs](Assets/Scripts/Runtime/Core/PlayerState.cs#L17) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/field) | [動画](docs/media/v02_field_clamp.mp4) |
| V3 | 拡張プロパティ | [PlayerStateExtensions.cs](Assets/Scripts/Runtime/Core/PlayerStateExtensions.cs#L7-L10) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [動画](docs/media/v02_field_clamp.mp4) |
| V4 | null 条件付き代入 | [SaveService.cs](Assets/Scripts/Runtime/Save/SaveService.cs#L88) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [動画](docs/media/v18_save.mp4) |
| V6 | .NET 10 の `PriorityQueue` | [GridPathfinder.cs](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L15) | [API](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2) | [動画](docs/media/v06_astar_repath.mp4) |
| V7 | Mono から CoreCLR へ | [BenchPanel.cs](Assets/Scripts/Runtime/Benchmark/BenchPanel.cs#L50-L51) | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [動画](docs/media/v07_bench.mp4) |
| V8 | コードリロード、`[AutoStaticsCleanup]`（6.5） | [SpawnStats.cs](Assets/Scripts/Runtime/Core/SpawnStats.cs#L11) | [属性](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute.html), [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [動画](docs/media/v18_save.mp4) |
| V9 | GameObject 上の ECS データコンポーネント | [HealthData.cs](Assets/Scripts/Runtime/Core/HealthData.cs#L6) | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | — |
| V10 | `GetComponentData` / `SetComponentData` | [EnemyHealth.cs](Assets/Scripts/Runtime/Enemies/EnemyHealth.cs#L31-L44) | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [動画](docs/media/v02_field_clamp.mp4) |
| V11 | ECS + Burst スウォーム | [SwarmController.cs](Assets/Scripts/Runtime/Swarm/SwarmController.cs#L174) | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [動画](docs/media/v11_swarm.mp4) |
| V12 | `RenderSpriteInstanced` | [CoinRain.cs](Assets/Scripts/Runtime/Reward/CoinRain.cs#L71) | [6.5 リファレンス](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [7.0 リファレンス](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/renderspriteinstanced) | [動画](docs/media/v12_coin_rain.mp4) |
| V13 | Transform のワールド / ローカル切り替え | エディター | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [ローカル](docs/media/transform_local.png), [ワールド](docs/media/transform_world.png) |
| V14 | Build Analysis の「Referenced By」 | エディター | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [画像](docs/media/build_analysis_referenced_by.png) |
| V15 | 接触解決の後で処理される 2D バウンス | [GemDrop.cs](Assets/Scripts/Runtime/Reward/GemDrop.cs#L92) | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2), [a7](https://unity.com/releases/editor/alpha/7000.0.0a7) | [動画](docs/media/v15_gem_bounce.mp4) |
| V16 | Device Simulator の CPU/GPU 使用率、Adaptive Performance | [QualityAdapter.cs](Assets/Scripts/Runtime/Quality/QualityAdapter.cs) | [マニュアル](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction.md), [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [動画](docs/media/v16_adaptive.mp4) |
| V17 | Span 変換、拡張 static メンバー、`+=` 演算子 | [GridExtensions.cs](Assets/Scripts/Runtime/Core/GridExtensions.cs#L9-L31), [DamageTally.cs](Assets/Scripts/Runtime/Core/DamageTally.cs#L9) | [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) | [動画](docs/media/v06_astar_repath.mp4) |
| V18 | `System.Text.Json`、実行ごとに変わる `GetHashCode` | [SaveService.cs](Assets/Scripts/Runtime/Save/SaveService.cs#L18), [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs) | [JSON](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview), [BinaryFormatter](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide) | [動画](docs/media/v18_save.mp4) |
| V19 | UI Toolkit の `box-shadow` | [Hud.uss](Assets/UI/Hud/Hud.uss#L31) | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [画像](docs/media/hud_overview.png) |
| V20 | ライト単位、カスケードブレンド | [LightingDemo.cs](Assets/Scripts/Runtime/Lighting/LightingDemo.cs#L40) | [b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) | [動画](docs/media/v20_lighting.mp4) |
| V21 | C# 11〜12: `required`、コレクション式、プライマリコンストラクター | [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs#L8-L18), [GridPathfinder.cs](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L9) | [C# 12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11) | — |

## 機能の詳細

「Before」のコードは、Unity 6 と C# 9 で同じことをどう書くかを、比較のために手で書いたものです。Unity 6 ではコンパイルしていません。

### 言語: C# 14 以降

#### V2: `field` キーワード

https://github.com/user-attachments/assets/20ce1ac6-1298-44af-8a80-8a0ce38b5fbc

*Damage を 4 回押すとバーが空になり、拠点が灰色になります。Heal +120 は 100 で止まります。2026-12-19 撮影。*

コード: [PlayerState.cs#L17](Assets/Scripts/Runtime/Core/PlayerState.cs#L17) · ドキュメント: [What's new in C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

```csharp
// Before (C# 9): 別のバッキングフィールドと手書きの getter / setter
private int _hp = MaxHp;
public int Hp
{
    get => _hp;
    set => _hp = Math.Clamp(value, MinHp, MaxHp);
}
```

```csharp
// After (C# 14): コンパイラが生成するバッキングフィールドを `field` で参照できる
public int Hp { get; set => field = Math.Clamp(value, MinHp, MaxHp); } = MaxHp;
```

フィールドを手で宣言しなくても、自動実装プロパティのアクセサにロジックを書けます。

#### V3: 拡張プロパティ

コード: [PlayerStateExtensions.cs#L7-L10](Assets/Scripts/Runtime/Core/PlayerStateExtensions.cs#L7-L10) · ドキュメント: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) · メディア: V2 と同じ動画（HP が 0 になると拠点が灰色になります）。

```csharp
// Before (C# 9): 拡張メソッドしかなく、「プロパティ」はメソッド呼び出しだった
public static bool GetIsKnockedOut(this PlayerState state) => state.Hp <= PlayerState.MinHp;
// 使用: state.GetIsKnockedOut()
```

```csharp
// After (C# 14): extension ブロックでプロパティを追加できる
extension(PlayerState state)
{
    public bool IsKnockedOut => state.Hp <= PlayerState.MinHp;
}
// 使用: state.IsKnockedOut
```

#### V4: null 条件付き代入

https://github.com/user-attachments/assets/6868a63c-756a-4531-b6ea-6dd010889f5d

*New slot、Quick save、Load。2026-12-19 撮影。*

コード: [SaveService.cs#L88](Assets/Scripts/Runtime/Save/SaveService.cs#L88) · ドキュメント: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

```csharp
// Before (C# 9)
if (slot != null) slot.SavedHp = hp;
```

```csharp
// After (C# 14): slot が null のときは代入をスキップする
slot?.SavedHp = hp;
```

#### V17: Span、拡張 static メンバー、ユーザー定義の複合代入

コード: [GridExtensions.cs#L9-L31](Assets/Scripts/Runtime/Core/GridExtensions.cs#L9-L31), [DamageTally.cs#L9](Assets/Scripts/Runtime/Core/DamageTally.cs#L9), [Enemy.cs#L28](Assets/Scripts/Runtime/Enemies/Enemy.cs#L28) · ドキュメント: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

既存の型への static メンバー追加:

```csharp
// Before (C# 9): どこかのユーティリティクラスにある static ヘルパー
public static class GridUtil { public static Vector3 FromCell(Vector2Int c, float h = 0f) => new(c.x, h, c.y); }
// 使用: GridUtil.FromCell(cell)
```

```csharp
// After (C# 14): Vector3 のメンバーのように読める
extension(Vector3)
{
    public static Vector3 FromCell(Vector2Int cell, float height = 0f) => new(cell.x, height, cell.y);
}
// 使用: Vector3.FromCell(cell)
```

その場で動く `+=` 演算子（新しい構造体の値を作りません）:

```csharp
// Before (C# 9): `a += b` は `a = a + b` の意味で、毎回新しい値を作っていた
public static DamageTally operator +(DamageTally t, int amount) => new DamageTally { Total = t.Total + amount };
```

```csharp
// After (C# 14)
public void operator +=(int amount) => Total += amount;
```

配列は拡張メンバーのレシーバーになるときも `ReadOnlySpan<T>` に変換されるようになり、`ReadOnlySpan<Vector2Int>` への拡張を配列から直接呼べます。C# 9 では先に `.AsSpan()` を呼ぶ必要がありました。`List<T>` にはこの変換がないため、このプロジェクトでは `CollectionsMarshal.AsSpan` を使っています（[Enemy.cs#L28](Assets/Scripts/Runtime/Enemies/Enemy.cs#L28) を参照）。

#### V21: C# 11〜12

コード: [SaveData.cs#L8-L18](Assets/Scripts/Runtime/Save/SaveData.cs#L8-L18), [SaveService.cs#L13](Assets/Scripts/Runtime/Save/SaveService.cs#L13), [GridPathfinder.cs#L9](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L9) · ドキュメント: [C# 12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12), [C# 11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11), [records](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record), [required](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/required), [コレクション式](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions)

`required` メンバー（C# 11）。レコードと `init` は C# 9 にもありますが、値を忘れても黙ってデフォルト値になりました。

```csharp
// Before (C# 9): SavedHp を忘れてもコンパイルが通り、黙って 0 が保存される
public record SlotRecord { public string Id { get; init; } public int SavedHp { get; init; } }
```

```csharp
// After (C# 11): どちらかを忘れるとコンパイルエラー
public record SlotRecord
{
    public required string Id { get; init; }
    public required int SavedHp { get; init; }
}
```

プライマリコンストラクター（C# 12）とコレクション式（C# 12）:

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

### ランタイム: .NET 10 と CoreCLR

#### V6: A* 探索の `PriorityQueue`

https://github.com/user-attachments/assets/fa4ca5ea-70d3-48fc-936a-9470b87bdc9f

*ボードのタイルをクリックして壁を置くと、経路（レンガのタイル）が再計算され、上のチップの歩数が変わります。2026-12-19 撮影。*

コード: [GridPathfinder.cs#L15](Assets/Scripts/Runtime/Pathfinding/GridPathfinder.cs#L15) · ドキュメント: [PriorityQueue&lt;TElement, TPriority&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2)

```csharp
// Before (Unity 6, .NET Standard 2.1): 基本ライブラリに優先度付きキューがなく、
// 二分ヒープを自作するか、List を走査して最小の f スコアを探していた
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

#### V7: Mono から CoreCLR へ

https://github.com/user-attachments/assets/e9108ced-a0fa-41e9-bb58-1e4a326b229f

*「Run A\* x1000」はランタイムのバージョン、1 回あたりの時間、GC カウンターを表示します。2026-12-19 撮影。*

コード: [BenchPanel.cs#L50-L51](Assets/Scripts/Runtime/Benchmark/BenchPanel.cs#L50-L51) · ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2), [.NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)

エディターとデスクトッププレイヤーは、Mono ではなく .NET 10 の基本クラスライブラリを持つ CoreCLR で動きます。パネルは A* を 1,000 回実行する前後で `GC.CollectionCount(0)` と `GC.GetAllocatedBytesForCurrentThread()` を読みます。作者のマシンのエディターでは、1,000 回あたり約 7.5〜8.8 ms、gen0 コレクション 0 回、割り当て 0 バイトでした（探索はバッファーを再利用します）。これは 1 台のマシンの数値で、Mono と CoreCLR の比較ではありません。このプロジェクトでは Unity 6 を動かしていません。

#### V8: コードリロードと `[AutoStaticsCleanup]`

コード: [SpawnStats.cs#L11](Assets/Scripts/Runtime/Core/SpawnStats.cs#L11) · メディア: [Save 動画](docs/media/v18_save.mp4)の Save タブの行「Plain static / AutoStaticsCleanup」 · ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2)

コードリロードは複数の `AssemblyLoadContext` を使い、変更されたコードだけを再読み込みします。ドメインリロードを省くと、Play セッション間で static フィールドがリセットされませんが、これは Unity 6 の Fast Enter Play Mode でも同じでした。[`[AutoStaticsCleanup]`](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute.html) を付けると自動でリセットされます（クラスは `partial` である必要があります）。Unity 6.5 のドキュメントから載っている属性なので、7 の新機能ではなく 6.0〜6.4 と比べた変更です。

```csharp
// Before (Unity 6.0-6.4): 手動でリセット。例えば [RuntimeInitializeOnLoadMethod]
public static class Stats { public static int Spawned; [RuntimeInitializeOnLoadMethod] static void Reset() => Spawned = 0; }
```

```csharp
// After (6.5 以降)
[AutoStaticsCleanup]
public static partial class CleanStats { public static int Spawned; public static int PlayCount; }
```

#### V18: `System.Text.Json` のセーブと、ランダム化される文字列ハッシュ

https://github.com/user-attachments/assets/6868a63c-756a-4531-b6ea-6dd010889f5d

コード: [SaveService.cs#L18](Assets/Scripts/Runtime/Save/SaveService.cs#L18), [SaveData.cs](Assets/Scripts/Runtime/Save/SaveData.cs) · ドキュメント: [System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview), [BinaryFormatter は obsolete](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide)

`BinaryFormatter` は obsolete なので、セーブには `System.Text.Json` を使います。.NET では `string.GetHashCode()` がプロセスごとにランダム化されるため、保存したハッシュはアプリやエディターを再起動すると変わります。同じエディターのセッションで Play を押し直すだけなら同じ値です。Save タブは今回の実行のハッシュと前回の実行のハッシュを並べて表示します。プロジェクトは、保持が必要な ID のために安定したハッシュも書き出します。

### GameObject 上の ECS データ

#### V9 と V10: データコンポーネントと `GetComponentData` / `SetComponentData`

コード: [HealthData.cs#L6](Assets/Scripts/Runtime/Core/HealthData.cs#L6), [EnemyHealth.cs#L31-L44](Assets/Scripts/Runtime/Enemies/EnemyHealth.cs#L31-L44), [Turret.cs#L50](Assets/Scripts/Runtime/Turrets/Turret.cs#L50) · ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) · メディア: 敵の色が HP に従って変わる様子は [HP 動画](docs/media/v02_field_clamp.mp4)

```csharp
// Before (Unity 6): データは MonoBehaviour のフィールドにあった
public class EnemyHealth : MonoBehaviour { int _current; int _max; }
```

```csharp
// After (Unity 7): 素の ECS データを GameObject に付ける
public struct HealthData : IComponentData { public int Current; public int Max; }

gameObject.AddComponentData(new HealthData { Current = max, Max = max });
var data = gameObject.GetComponentData<HealthData>();
data.Current -= amount;
gameObject.SetComponentData(data);
```

タレットは別のオブジェクトから同じコンポーネントを読むので（`e.gameObject.GetComponentData<HealthData>()`）、ゲームコードと ECS クエリが同じデータを読みます。

#### V11: ECS + Burst スウォーム

https://github.com/user-attachments/assets/54a2ab23-4380-44e8-bb7b-71849fd82d62

*20,000 体で Off、GameObjects、Instanced、ECS + Burst。動画内の FPS にはキャプチャの負荷が含まれます。2026-12-19 撮影。*

コード: [SwarmController.cs](Assets/Scripts/Runtime/Swarm/SwarmController.cs#L174) · ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2)

ECS と Burst 自体は新機能ではなく、Unity 6 でもパッケージとして使えました。変わったのは Entities ランタイムがエンジンに同梱された点で、このプロジェクトのマニフェストに Entities パッケージはありません。

3 つのモードは同じエージェントを別々の方法で動かします。GameObjects（エージェントごとにレンダラー、Transform、`Update()` が一つずつ）、Instanced（普通の配列、メインスレッドのループ、GPU インスタンシング）、ECS（コンポーネントデータと Burst でコンパイルした並列 `IJobChunk`、同じインスタンシング）です。数値は[ベンチマーク](#ベンチマーク)にあります。

### 2D

#### V12: `RenderSpriteInstanced`

![Reward 2D シーンのコイン](docs/media/reward_coin_rain.png)

https://github.com/user-attachments/assets/6ac68634-5491-4807-a7b4-270726ba7796

*コイン 240 枚が描画され、Hierarchy のコインオブジェクトは 0 個です。2026-12-19 撮影。*

コード: [CoinRain.cs#L71](Assets/Scripts/Runtime/Reward/CoinRain.cs#L71) · ドキュメント: [Graphics.RenderSpriteInstanced (6.5)](https://docs.unity3d.com/ScriptReference/Graphics.RenderSpriteInstanced.html), [7.0](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/renderspriteinstanced)

この API は Unity 6.5 で追加され、Unity 7 に引き継がれています。したがって 7 で新しくなったものではなく、6.0〜6.4 と比べた変更です。

```csharp
// Before (Unity 6.0-6.4): コインごとに SpriteRenderer 付きの GameObject を一つ
var coin = new GameObject("Coin").AddComponent<SpriteRenderer>(); coin.sprite = sprite;
```

```csharp
// After (6.5 以降): GameObject なしで、変換行列の配列からスプライトを直接描画する
Graphics.RenderSpriteInstanced(ref rp, ref sp, 0, _instances);
```

#### V15: 2D 物理のバウンス

![Reward 2D シーンの宝石バウンステスト](docs/media/reward_gem_bounce.png)

https://github.com/user-attachments/assets/c31d684e-dd5d-4343-ab0a-12db5ca10fba

*反発係数 0 / 0.3 / 0.6 / 0.9 の宝石を落とし、パネルが跳ね返りの高さを理想値と比べます。2026-12-19 撮影。*

コード: [GemDrop.cs#L92](Assets/Scripts/Runtime/Reward/GemDrop.cs#L92) · ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2), [7000.0.0a7](https://unity.com/releases/editor/alpha/7000.0.0a7)

リリースノートによると、各ステップで残りの接触解決が終わった後にバウンスを処理するようになり、バウンスの精度が向上しました。ノートが説明しているのは低レベルの `PhysicsWorld` API です。このデモは通常の `Rigidbody2D` と `PhysicsMaterial2D` を使っており、同じ変更がそちらにも適用されるかは、ノートからは確認できませんでした。代わりにデモは、測定した跳ね返りの高さを理想値 `e² × 落下高さ` と並べて示します。作者のマシンでは約 0.04 / 0.50 / 2.07 / 4.71 で、理想値は 0 / 0.52 / 2.07 / 4.66 です（ワールド単位）。低レベル API については[関連する実験](#関連する実験)を参照してください。

#### V16: Device Simulator の CPU/GPU 使用率と Adaptive Performance

https://github.com/user-attachments/assets/31f3157b-ad93-46fa-9f09-b373256c144c

*「Simulate thermal warning」ボタン（エディター専用）がシミュレートされた端末の状態を進め、品質チップが Medium に下がります。2026-12-19 撮影。*

コード: [QualityAdapter.cs](Assets/Scripts/Runtime/Quality/QualityAdapter.cs) · ドキュメント: [Adaptive Performance](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction.md), [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2)

ここでは Adaptive Performance が別パッケージではなくエンジンモジュール（`com.unity.modules.adaptiveperformance`）として入っています。b2 では CPU と GPU の使用率を模擬する Device Simulator の設定が加わり、シミュレーターのサブシステムから読めます。このデモはボタンで仮想の熱状態を動かし、それに合わせて URP のレンダースケールを下げます。

### レンダリングと UI

#### V19: UI Toolkit の `box-shadow`

コード: [Hud.uss#L31](Assets/UI/Hud/Hud.uss#L31) · ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2) · メディア: [HUD 画像](docs/media/hud_overview.png)

```css
/* Before (Unity 6): USS に box-shadow がなく、影は別途、オフセットしたぼかし画像の要素で作っていた */
```

```css
/* After (Unity 7) */
.card { box-shadow: 0 8px 20px 0 rgba(0, 0, 0, 0.55); }
```

#### V20: 物理ライト単位とカスケードブレンド

https://github.com/user-attachments/assets/638e5171-2ddb-43d6-8e08-63681e541a62

*Day（100,000 lux、EV 15）、Dusk（12,500 lux、EV 12）、Night（195 lux、EV 6）、続いてカスケードブレンドの切り替え。2026-12-19 撮影。*

コード: [LightingDemo.cs#L40](Assets/Scripts/Runtime/Lighting/LightingDemo.cs#L40) · ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2)

```csharp
// Before (Unity 6 URP): 単位のない強度を目分量で調整
light.intensity = 1.2f;
```

```csharp
// After (Unity 7 URP): 物理単位
lamp.lightUnit = LightUnit.Lumen;
lamp.intensity = 3000f;
```

Lit シェーダーが Lambertian 1/PI 正規化を適用するようになり、点光源が PI 倍明るく描画されることはなくなりました。古いコンテンツ向けに、Render Pipeline Converters に「Off-by-Pi」ツールがあります。URP アセットにはカスケードのブレンド境界も加わります。ブレンドのオンとオフの差は小さいので、[比較画像](docs/media/cascade_blend_diff.png)で確認してください。

#### V1: URP のみ

Built-in Render Pipeline のレンダリングパスは無効化され（b2 のノートでは黒く描画されるとされています）、プロジェクトがまだ使っている場合はバナーが表示されます。Unity の戦略ページによると、非推奨化は 6.5 で始まり、削除バージョンは決まっていません。同じページでは、HDRP は新機能の予定なしで保守を続けるとされています。このプロジェクトは、一つの URP アセットに Universal と 2D の両 Renderer を登録して URP を使います。ドキュメント: [レンダーパイプライン戦略](https://unity.com/topics/render-pipelines-strategy-for-2026), [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2)。

### エディター

#### V13: Transform のワールド / ローカル切り替え

![Local](docs/media/transform_local.png) ![World](docs/media/transform_world.png)

*-45° 回転させたタレットを、Inspector でローカル値とワールド値で表示したもの（以前のビルドで撮影したため、Turret コンポーネントはその後変わっています）。2026-12-19 撮影。* ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2)

#### V14: Build Analysis の「Referenced By」

![Referenced By](docs/media/build_analysis_referenced_by.png)

*コインのテクスチャがビルドに含まれる理由: ツリーが、それを参照する Material を示します。2026-12-19 撮影。* ドキュメント: [7000.0.0b2 ノート](https://unity.com/releases/editor/beta/7000.0.0b2)

## ベンチマーク

すべての数値は、Windows PC 1 台の Unity エディター上（プレイヤービルドではありません）で、1920x1080 で測定したものです。エディターの基準値は約 ±10% 揺れるので、それより大きい差だけが意味を持ちます。お手元の PC でも測り直してみてください。

**スウォーム**: Performance タブで、まず `Uncapped` を押し、続けてモードとエージェント数を選びます。プロジェクトの既定は 60 FPS 制限で、Game ビューにも独自の VSync 切り替えがありますが、`Uncapped` がそのすべてをオフにします。FPS は各モードで 6 秒後に読みました。

| エージェント数 | Off（基準） | GameObjects | Instanced | ECS + Burst |
|---|---|---|---|---|
| 5,000 | 166–174 | 53–68 | 149–151 | 152–161 |
| 20,000 | 135–171 | 30–32 | 113–117 | 約 149 |

20,000 体でのフレーム時間は、GameObjects が約 32 ms、Instanced が約 8.7 ms、ECS + Burst が約 6.7 ms で、空のシーンは約 6.5 ms です。最も大きな差は GameObjects から Instanced に移るところで出ます。ここではエージェントごとのレンダラー、Transform、`Update()` 呼び出しが一度になくなるため、インスタンシングだけの効果は分かりません。Instanced と ECS は描画方法が同じです。Burst、並列ジョブ、ECS のデータ配置を合わせた効果は 20,000 体で約 1.3 倍、5,000 体では誤差の範囲です。

![ECS + Burst モードの 20,000 体](docs/media/swarm_ecs_20000.png)

**A\* ×1000**: 1,000 回あたり約 7.5〜8.8 ms、gen0 GC は 0 回、割り当ては 0 バイト。

## はじめに

- Unity **7000.0.0b2**（[ProjectSettings/ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) を参照）。パッケージは [Packages/manifest.json](Packages/manifest.json) にあります: URP 17.7、Input System、ProBuilder 6.1.4。
- プロジェクトを開き、`Assets/Scenes/GridDefense.unity` を開いて Play を押します。シーンの切り替えは **Reward 2D** ボタンで行います。
- 操作はすべて下部のボタン **Base**、**Performance**、**Rendering**、**Save**、**Reward 2D** で行います。ボードのタイルをクリックすると壁が切り替わります。
- レイアウトは 1920x1080 向けです。他の解像度は確認していません。

## 既知の制限

- ベータ版のプロジェクトなので、Unity 7 の正式リリースまでに API 名が変わる可能性があります。
- すべてエディターの Play モードで実行しました。プレイヤービルドはテストしていません。
- このリポジトリのために Unity 6 は実行していません。「Before」のコードは手書きの C# 9 相当で、Unity 6 の挙動はリリースノートと言語仕様から説明しています。
- カスケードブレンドの差は小さく、比較画像で最もよく分かります。
- V9（Inspector 上のデータコンポーネント、複数オブジェクトの編集）と V1（URP アセットの設定）にはメディアがありません。データコンポーネントの複数選択編集は、Inspector で手動ではなくスクリプトで確認しました。
- V15: リリースノートは低レベルの 2D 物理 API を説明していますが、デモは通常のコンポーネントを使っています（V15 を参照）。
- Adaptive Performance の熱状態ボタンはエディター専用です。実機で Device Simulator のパネルを見ることはできませんでした。
- メッシュとテクスチャは、このリポジトリに含まれないエディタースクリプトで生成しています。
- 動画の多くはフレームレートの低い画面キャプチャです。

## 関連する実験

[Unity-PhysicsCore2D-Comparison](https://github.com/hakrimryu/Unity-PhysicsCore2D-Comparison) は、同じ大規模な 2D バトルを、従来の `Physics2D` と、新しい低レベルの `Unity.U2D.Physics`（PhysicsCore2D、Box2D v3 ベース）の両方で作り、最大 5,000 ユニットまでエディター上で両方を測定します。Unity 6.5 で作られており、V15 と合わせて読むと面白いです。

## プロジェクト構成

```
Assets/
  Scenes/        GridDefense, Reward2D
  Scripts/Runtime/
    Core/ Pathfinding/ Grid/ Enemies/ Turrets/   ゲームロジック
    Swarm/ Benchmark/ Quality/ Lighting/ Save/   デモごとに一フォルダー
    Reward/ Hud/                                  2D シーンと UI Toolkit の HUD
  UI/Hud/        UXML と USS
docs/media/      この README で使う動画と画像
```

## クレジット

- 企画、設計、レビュー、プロジェクトのハーネス: **hakrimryu**
- 作業指示書の作成と一次チェック: **Claude Sonnet 5.5**
- スクリプトの実装: **Qwen4-35B-A3B**
- その後のコードレビュー、HUD の書き直し、スウォームの再構成、バグ修正: **Claude Sonnet 5.5**

## ライセンス

[MIT](LICENSE) © 2026 HakrimRyu
