# HatakooUnityExperiment

「Unityに触れようプロジェクト」のリポジトリ。Claudeが出すUnityの実装お題を1題ずつ実装し、PRで提出してレビューを受ける。

## 環境

- Unity 6000.3.6f1 / URP 3D / Input System（新）
- C# 9 まで。ファイルスコープ名前空間（`namespace X;`）は使えない
- CI 上に Unity は無い。レビューはコードと映像を読むだけの静的なものになる

## 構成

- `PRACTICE_LOG.md`：お題の履歴とお題の種。**main でだけ更新する。PR ブランチでは編集しない**（チャット側の Claude が、出題のときにまとめて更新する）
- `Assets/_Practice/<YYYYMMDD>/<お題名>/`：お題フォルダ
  - `README.md`：上半分がお題シート、下半分（`---` より下）が本人の実装メモと振り返り
  - `Hatakoo.Practice.<お題名>.asmdef`：お題ごとのアセンブリ。名前空間も同じ名前
  - `Scenes/`、`Scripts/`
  - `Docs~/`：提出用の `demo.gif`（人が見る用）と `frames.png`（時刻付きのコマ割り。レビュー用）。名前が `~` で終わるので Unity はインポートしない。素振りでは無いこともある
- `Assets/Others/`：URP 設定やプロジェクト全体の Input Actions など、共通のもの

## ブランチと PR

- お題ごとに `practice/<ID>-<お題名>` ブランチで実装し、PR で提出する
- PR が作られる（下書きなら Ready になる）と、`.github/workflows/practice-review.yml` が `/unity-practice-review` を実行してレビューする
- 練習お題の PR で `@claude` と呼ばれたときも、`.claude/skills/unity-practice-review/SKILL.md` の考え方に沿って答える

## 書き方

- 日本語で書く
- 答えを先回りして書きすぎない。練習なので、本人が考える余地を残す
