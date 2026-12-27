# C# 競技プログラミング早見表

[README](../README.md#jp) · [全部入りの提出用ファイル](../Program.cs) · [ライブラリの原本](../src)

## 問題を解き始める

通常のバッチ問題が対象です。すぐに使う場合は、全機能を含む `Program.cs` を手元の `Solution.cs` にコピーします。小さく始める場合は次のいずれかをリポジトリ直下で実行します。Python 3.9 以上が必要です。

| 用途 | コマンド |
|---|---|
| 部品名と依存関係を表示 | `python3 tools/bundle.py --list` |
| 入出力だけ | `python3 tools/bundle.py FastScanner -o Solution.cs` |
| 連結判定と区間集計 | `python3 tools/bundle.py UnionFind SegmentTree -o Solution.cs` |
| 重み付き最短路と座標圧縮 | `python3 tools/bundle.py Dijkstra CoordinateCompression -o Solution.cs` |
| 幅優先探索と最長増加部分列 | `python3 tools/bundle.py Bfs LisIndices -o Solution.cs` |
| 全部入り | `python3 tools/bundle.py -o Solution.cs` |

`FastScanner`、`FastWriter`、選んだ部品の依存先は自動で入ります。`-o` は新規作成専用です。既存の解答を残す場合は別名を指定します。出力先を省くと標準出力に書き出します。

次のグループはまとめて指定しても、必要な部品だけを指定しても、解答中の呼び出し方は同じです。たとえば `Bfs` だけでも `new Graph(n)` と `graph.Bfs(0)` が使えます。

| グループ名 | 個別に指定できる部品 |
|---|---|
| `Graph` | `Bfs`、`ZeroOneBfs`、`Dijkstra`、`TopologicalSort`、`StronglyConnectedComponents` |
| `SequenceAlgorithms` | `LisIndices`、`Inversions`、`SlidingMin`、`NextPermutation` |

1. `Solution Area Start` と `Solution Area Finish` の間に処理を書きます。入力は `fsc`、出力は `fwr`、経過時間は `runtimeTimer.ElapsedMilliseconds` で参照できます。
2. .NET 9 SDK で `dotnet run -c Release` を実行します。リポジトリ直下にある `Solution.cs` が優先され、なければ `Program.cs` が実行されます。別名の例は `dotnet run -c Release -p:Submission=ABC.cs` です。
3. 提出するファイルの先頭に参照URLが残っていることを確認します。Gitの追跡対象から自動で外れる作業用ファイルは直下の `Solution.cs` です。

## 用途別の選び方

添字は **0始まり**、区間は **左端を含み右端を含まない** `[l, r)` です。入力が1始まりの閉区間 `[L, R]` なら `l = L - 1`、`r = R` とします。

| したいこと | 部品と主な操作 | 計算量の目安 |
|---|---|---|
| 連結判定・成分サイズ | [UnionFind](../src/DataStructures/UnionFind.cs) の `Merge`、`Same`、`Leader`、`Size` | 償却 O(α(n)) |
| 更新なしの区間和・長方形和 | [PrefixSum](../src/DataStructures/PrefixSum.cs) の `Sum(l,r)`、同じ部品の `PrefixSum2D.Sum(top,left,bottom,right)` | 構築 O(n) または O(hw)、照会 O(1) |
| 一点加算・区間和・累積度数の検索 | [FenwickTree](../src/DataStructures/FenwickTree.cs) の `Add`、`Sum`、`LowerBound` | 構築 O(n)、操作 O(log n) |
| 一点更新・区間の最小値や積 | [SegmentTree](../src/DataStructures/SegmentTree.cs) の `Set`、`Prod`、`MaxRight`、`MinLeft` | 構築 O(n)、操作 O(log n) |
| 区間をまとめて更新・集計 | [LazySegmentTree](../src/DataStructures/LazySegmentTree.cs) の `Apply`、`Prod` | 構築 O(n)、操作 O(log n) |
| 両端の追加・削除 | [Deque](../src/Collections/Deque.cs)、固定長なら [FastRingBuffer](../src/Collections/FastRingBuffer.cs) | 償却 O(1) |
| キー別のリスト・頻度 | [DefaultDict](../src/Collections/DefaultDict.cs)、[Counter](../src/Collections/Counter.cs) | 追加と照会は平均 O(1) |
| 辺数・0/1コストでの最短路 | [Graph](../src/Graphs/GraphCore.cs) の [Bfs](../src/Graphs/Bfs.cs)、[ZeroOneBfs](../src/Graphs/ZeroOneBfs.cs) | O(V+E) |
| 非負コストでの最短路 | [Dijkstra](../src/Graphs/Dijkstra.cs) の `graph.Dijkstra(start, out var previous)` | O(V+E log(E+1)) |
| 依存順・強連結成分 | [TryTopologicalSort](../src/Graphs/TopologicalSort.cs)、[StronglyConnectedComponents](../src/Graphs/StronglyConnectedComponents.cs) | O(V+E) |
| 重み付き無向グラフの最小全域森 | [Kruskal](../src/Graphs/Kruskal.cs) の `MinimumSpanningForest` | O(V+E log(E+1)) |
| 木の共通祖先・辺数・祖先への移動 | [LcaTree](../src/Graphs/LcaTree.cs) の `Lca`、`Distance`、`Ancestor` | 構築 O(n log n)、照会 O(log n) |
| 二分探索・座標圧縮 | [Bounds](../src/Sequences/Bounds.cs)、[CoordinateCompression](../src/Sequences/CoordinateCompression.cs) | 探索 O(log n)、圧縮 O(n log n) |
| 最長増加部分列・転倒数 | `SequenceAlgorithms` の [LisIndices](../src/Sequences/LisIndices.cs)、[Inversions](../src/Sequences/Inversions.cs) | O(n log n) |
| 窓ごとの最小値・次の順列 | `SequenceAlgorithms` の [SlidingMin](../src/Sequences/SlidingMin.cs)、[NextPermutation](../src/Sequences/NextPermutation.cs) | O(n) |
| 文字列の一致・接頭辞 | [StringAlgorithms](../src/Sequences/StringAlgorithms.cs) の `Kmp`、`Z`、`PrefixFunction` | 入力長に対して線形 |

比較・演算・配列アクセスを定数時間とした目安です。Fenwick木は区間和が `long` に収まる入力を想定します。セグ木の演算や更新は呼び出し側で型と計算範囲を選びます。

## 実装例

以下の各例は独立しています。全部入りの解答欄で実行できます。

### キーごとに初期値を用意する

`DefaultDict` の添字で未登録キーを読むと、そのキーに初期値を登録します。`GetOrDefault` と `TryGetValue` は登録しません。リストなどをキーごとに作るときは、毎回新しいインスタンスを返す関数を渡します。

```csharp
var costs = new DefaultDict<int, int>(capacity: 100, defaultValue: -1);
fwr.WriteLine(costs[3]); // -1
var lists = new DefaultDict<int, List<int>>(static () => new());
lists[0].Add(7);
fwr.WriteLine(lists[0][0]);   // 7
fwr.WriteLine(lists[1].Count); // 0
```

固定の初期値が `null` になる場合は構築時に `ArgumentNullException` が発生します。これには `List<int>` などで初期値を省略した場合も含みます。関数が `null` を返すと `InvalidOperationException` が発生し、その値は登録されません。

### 連結判定

`Merge` は実際に2成分を統合した場合だけ `true` を返します。`Groups()` を呼ぶと全成分の頂点一覧を作ります。個数だけなら `GroupCount` で取得できます。

```csharp
var uf = new UnionFind(4);
uf.Merge(0, 1);
uf.Merge(1, 2);
fwr.WriteLineYesNo(uf.Same(0, 2)); // Yes
fwr.WriteLine(uf.Size(1));         // 3
fwr.WriteLine(uf.GroupCount);      // 2
```

### 一点更新と境界探索

`op` は結合則を満たす演算、`identity` は左右の単位元です。空区間では単位元を返します。`MaxRight` と `MinLeft` の判定は単位元で真となり、区間を広げて一度偽になると真に戻らないことが条件です。

```csharp
long[] a = [2, 1, 4, 3];
var seg = new SegmentTree<long>(a, 0L, (x, y) => x + y);
seg[1] = 2;
fwr.WriteLine(seg.Prod(1, 3));                 // 6
fwr.WriteLine(seg.MaxRight(0, sum => sum <= 5)); // 2
fwr.WriteLine(seg.MinLeft(4, sum => sum <= 7));  // 2
fwr.WriteLine(seg.AllProd);                    // 11
```

`FenwickTree.LowerBound(t)` は `PrefixSum(i + 1) >= t` を満たす最初の添字を返します。該当しなければ `Length` です。探索時はすべての要素が非負である必要があります。

### 区間加算と区間和

`map(更新, 集計値, 区間長)` は区間全体に更新を適用します。`compose(新, 旧)` は旧更新の後に新更新を適用した合成です。区間を分割して更新した後に結合しても、直接更新した結果と一致する必要があります。

```csharp
var seg = new LazySegmentTree<long, long>(
    [1, 2, 3, 4], 0L, (x, y) => x + y,
    (add, sum, len) => sum + add * len,
    (newer, older) => older + newer);
seg.Apply(1, 4, 5);
fwr.WriteLine(seg.Prod(0, 3)); // 16
```

### 重み付き最短路

`Bfs` はコストを無視し、複数の始点も指定できます。`ZeroOneBfs` は全辺のコストが0または1のときに使います。各最短路の未到達距離は `-1` です。`Dijkstra` の最短距離が `long` を超えると例外になります。

```csharp
var graph = new Graph(4);
graph.AddUndirected(0, 1, 3);
graph.AddDirected(1, 2, 4);
graph.AddDirected(0, 2, 10);
long[] dist = graph.Dijkstra(0, out var previous);
fwr.WriteJoin(' ', dist); // 0 3 7 -1
fwr.WriteLine(previous[2]); // 1
```

`TryTopologicalSort` は閉路を検出すると `false` と空配列を返します。強連結成分の番号は縮約後のトポロジカル順です。`LcaTree` には無向辺を各1回渡します。根より上の祖先への移動は `-1` を返します。

### 座標圧縮と部分列

`Rank` は登録済みの値に使います。未登録の値の挿入位置は `LowerBound` で求めます。`LisIndices` の結果は元の配列の添字列です。`strict: false` で同じ値が連続する部分列も許可します。

```csharp
int[] a = [30, 10, 10, 20];
var ranks = new CoordinateCompression<int>(a);
fwr.WriteJoin(' ', ranks.Encode(a)); // 2 0 0 1
int[] indices = SequenceAlgorithms.LisIndices(a, strict: false);
fwr.WriteJoin(' ', indices.Select(i => a[i])); // 10 10 20
fwr.WriteLine(SequenceAlgorithms.Inversions(a)); // 3
```

`NextPermutation` は配列を直接更新し、最後の順列では先頭の順列に戻して `false` を返します。文字列の位置は UTF-16 のコード単位で数えます。`Kmp` は重なりを含めて一致箇所を返し、空パターンは長さ n の文字列で n+1 箇所に一致します。

### 文字列の比較順をそろえる

`Bounds`、`CoordinateCompression`、`SequenceAlgorithms` で要素型が `string` のとき、既定の比較方法は `StringComparer.Ordinal` です。二分探索の前に配列を並べ替えるときも同じ比較方法を使います。別の順序を使うときは、ソートと探索の両方に同じ比較器を渡してください。

```csharp
string[] words = ["a", "Z", "A"];
fwr.WriteLine(SequenceAlgorithms.Inversions(words)); // 3
fwr.WriteLine(SequenceAlgorithms.LisIndices(words).Length); // 1
Array.Sort(words, StringComparer.Ordinal);
fwr.WriteLine(Bounds.LowerBound(words, "a")); // 2
```

## 整数計算

- [MathUtil](../src/Math/MathUtil.cs) は最大公約数、最小公倍数、整数平方根、剰余演算、約数列挙、`FloorSum`、`Crt` などを提供します。`FloorSum(n,m,a,b)` は n,a,b が非負、m が正の場合に、0 ≤ i < n で ⌊(ai+b)/m⌋ を合計します。`Crt` は矛盾する合同条件で `false`、途中の法が `long` に収まらない場合は例外が発生します。
- [PrimeSieve](../src/Math/PrimeSieve.cs) は最大値までの最小素因数を線形時間で前計算します。小さい整数の分解を繰り返す場合に向きます。`MathUtil.Factorize` の試し割りは最悪 O(√n) です。
- [ModCombination](../src/Math/ModCombination.cs) は階乗と逆階乗を前計算します。既定の法は 998244353 です。`maxN < mod` かつ `maxN!` と法が互いに素である必要があります。`nCr`、`nPr`、`nHr`、`Catalan` は前計算範囲内なら O(1) です。

## 旧版から移行するとき

| 項目 | 現在の動作 |
|---|---|
| [FastScanner](../src/IO/FastScanner.cs) | 入力終了は `EndOfStreamException`。終了を許すループでは `TryNextInt(out int x)` などを使います。不正な整数は `FormatException`、範囲外は `OverflowException` です。 |
| 行と文字 | `NextLine()` は現在行の残りを読み、空行も残します。`NextInt()` 直後に改行があれば空文字列です。補助平面の文字は `NextRune()` で読みます。 |
| [FastWriter](../src/IO/FastWriter.cs) | UTF-8、改行は LF、数値はカルチャ非依存です。`Write(byte)` は生バイトを出します。数として出すときは `int` に変換します。`Dispose` は出力を確定し、渡したストリームは開いたままにします。 |
| DefaultDict | `DefaultDict<int, int>` の `(100)` は初期値100、`(capacity: 100)` は容量100・初期値0、`(100, -1)` は容量100・初期値−1です。[ライブラリ化直後の版](https://github.com/oz-coden/AtCoder-Templates/pull/1) で初期値・容量の順に渡していた場合は `(capacity: 100, defaultValue: -1)` のように名前を明記してください。 |
| 文字列の順序 | 数列処理で実行環境の比較規則を使うには `StringComparer.CurrentCulture` を明示します。提出用の `Submission.csproj` は `InvariantGlobalization` が有効です。 |
| Counter | 未登録キーを読んでも追加せず0を返します。明示的な0と負の個数を保持し、最小・最大にも含めます。空ならどちらも0です。 |
| 辞書の型 | 両クラスとも `IReadOnlyDictionary` を実装します。`Dictionary` へのキャストや内部参照の取得には対応しません。 |
| 計算範囲 | `Gcd`、`Lcm` などで表現できない結果は例外です。`PrimeSieve.IsPrime` の上限超過も例外になります。 |

## ライブラリを保守する

ローカルプロジェクトからは [Competitive.csproj](../src/Competitive.csproj) をプロジェクト参照し、`using Competitive;` で利用します。単一ファイル版ではライブラリの型がグローバル名前空間に展開されます。

新しい部品は `src/<分類>/<部品名>.cs` に置きます。先頭に必要なら `// Requires: UnionFind RangeGuard` のように直接の依存先を書き、次に `namespace Competitive;` を置きます。共通の名前空間は [GlobalUsings.cs](../src/GlobalUsings.cs) に追加します。生成ツールはファイル名の重複、未知の依存先、循環を検出します。

変更後は `python3 tools/bundle.py --write`、続いて `python3 tools/verify.py` を実行します。ライブラリ版と単一ファイル版の両方で、通常設定と `InvariantGlobalization`・整数オーバーフロー検査を有効にした設定のテストを実行します。さらに、生成物の一致、グループと個別指定の対応、各部品の単独コンパイル、標準入出力例とこのページの実装例の出力を確認します。
