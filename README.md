# AtCoder C# Templates

[日本語](#jp) · [使い方とAPI早見表](docs/guide.ja.md) · [Program.cs](Program.cs) · [Checks](https://github.com/oz-coden/AtCoder-Templates/actions/workflows/ci.yml)

Personal C# 13 / .NET 9 library and single-file template for batch programming contests. The generated [Program.cs](Program.cs) contains the complete template, including its source URL. It needs no external packages or generator to compile.

This repository is public for source verification under [AtCoder's rules on generative AI](https://info.atcoder.jp/entry/llm-rules-en). Keep the reference on the first line of a submission. Publish changes to AI-assisted template code before the contest and check the applicable contest rules.

## Layout

- [src/Competitive.csproj](src/Competitive.csproj) builds the library under the `Competitive` namespace. Source files live under [src](src).
- [tools/Main.cs](tools/Main.cs) contains the entry point. The generated single file exposes types in the global namespace.
- [Submission.csproj](Submission.csproj) builds only `Solution.cs` if present, otherwise `Program.cs`. It enables invariant globalization. The local solution is ignored by Git.
- [tools/verify.py](tools/verify.py) tests both the library and the single file with normal settings and with invariant globalization plus checked arithmetic. It also checks generation, module selections, sample I/O and the Japanese guide examples.

## Local maintainer workflow

The maintainer can generate a working copy with Python 3.9+ and run it with the .NET 9 SDK. Insert the solution between the two `Solution Area` markers. The generator refuses to overwrite an existing output file.

```sh
python3 tools/bundle.py UnionFind SegmentTree -o Solution.cs
dotnet run -c Release
```

Omit module names for the full template. Select individual algorithms such as `Bfs LisIndices` or include the entire groups `Graph SequenceAlgorithms`. Run `python3 tools/bundle.py --list` for names and dependencies. After source changes, regenerate with `python3 tools/bundle.py --write` and verify with `python3 tools/verify.py`.

For `DefaultDict<int, int>`, one positional integer sets the default value. Two specify capacity first, then the default value. Use `capacity: 100, defaultValue: -1` to make the order explicit. Use a factory such as `static () => new List<int>()` for a fresh list per key. String comparisons in sequence algorithms default to `StringComparer.Ordinal`.

## License and Usage

Copyright (c) 2026 oz-coden. All rights reserved.

No permission is granted to use, copy, modify, redistribute, or incorporate the source code into other projects, except as permitted by applicable law or GitHub's Terms of Service.

This repository is not licensed as open-source software.

---

<a id="jp"></a>

# AtCoder C# テンプレート

C# 13 / .NET 9 の通常のバッチ問題を対象とした個人用の競技プログラミングライブラリです。[Program.cs](Program.cs) に全機能をまとめてあり、この1ファイルだけでコンパイルできます。

[AtCoderの生成AI対策ルール](https://info.atcoder.jp/entry/llm-rules-ja)に対応するため、ソースを公開しています。提出時は先頭の参照URLを残し、生成AIを使って作成・更新したテンプレートはコンテスト開始前に公開します。参加するコンテストのルールも確認してください。

## 作者向けのローカル実行手順

[使い方とAPI早見表](docs/guide.ja.md) に用途別の一覧、実装例、旧版からの変更点をまとめています。

1. 全部使う場合は [Program.cs](Program.cs) を `Solution.cs` にコピーします。必要な部品だけで始める場合は、下のコマンドで作業用ファイルを作ります。
2. `Solution Area Start` と `Solution Area Finish` の間に解答を書きます。
3. リポジトリ直下で `dotnet run -c Release` を実行します。提出するのは編集した `Solution.cs` です。

```sh
python3 tools/bundle.py UnionFind SegmentTree -o Solution.cs
```

入出力と依存する部品は自動で追加されます。既存の `Solution.cs` は上書きしません。Windowsでは環境に応じて `python3` を `py -3` に読み替えてください。

`Bfs LisIndices` のように個別のアルゴリズムを選べます。`Graph` と `SequenceAlgorithms` でそれぞれの機能をまとめて取り込むこともできます。ローカルの提出用プロジェクトは `InvariantGlobalization` を有効にしています。

## 保守と検証

.NET 9 SDK と Python 3.9 以上を使用します。実装の原本は [src](src)、エントリーポイントは [tools/Main.cs](tools/Main.cs) です。`Program.cs` は再生成で置き換わります。

```sh
python3 tools/bundle.py --write
python3 tools/verify.py
```

## ライセンスと利用条件

Copyright (c) 2026 oz-coden. All rights reserved.

適用される法令またはGitHubの利用規約によって認められる場合を除き、本リポジトリのソースコードの利用、複製、改変、再配布、および他のプロジェクトへの組み込みを許可しません。

本リポジトリは、オープンソースソフトウェアとしてライセンスを付与しているものではありません。
