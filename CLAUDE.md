# HatakooUnityExperiment

「Unityに触れようプロジェクト」のリポジトリ。Claudeが出すUnityの実装お題を1題ずつ実装し、PRで提出して採点を受ける。本人は実装に専念し、README に実装メモや振り返りは書かない。

## 環境

- Unity 6000.3.6f1 / URP 3D / Input System（新）
- C# 9 まで。ファイルスコープ名前空間（`namespace X;`）は使えない
- CI 上に Unity は無い。採点は本人の PC で uloop（Unity CLI Loop）を使い、Claude が Unity を実際に動かして行う（チャットから Remote Control で起動する）

## 構成

- `PRACTICE_LOG.md`：お題の履歴（1行1題の索引）。`SEEDS.md`：お題の種。どちらも **main でだけ更新する。PR ブランチでは編集しない**（チャット側の Claude が、出題のときにまとめて更新する）
- `Assets/_Practice/<YYYYMMDD>/<お題名>/`：お題フォルダ
  - `README.md`：お題シート。採点シナリオは畳んだ出題者メモにある
  - `Hatakoo.Practice.<お題名>.asmdef`：お題ごとのアセンブリ。名前空間も同じ名前
  - `Scenes/`、`Scripts/`
  - `Docs~/`：古いお題の提出映像（`demo.gif`、`frames.png`）。名前が `~` で終わるので Unity はインポートしない。今の流れでは作らない
- `Assets/Others/`：URP 設定やプロジェクト全体の Input Actions など、共通のもの

## ブランチと PR

- お題ごとに `practice/<ID>-<お題名>` ブランチで実装し、PR で提出する
- PR を作ったら、チャットで「採点して」と頼む。手元の Claude Code が `/unity-practice-review <PR番号>` を実行し、Unity を動かして採点を PR にコメントする（PR 作成時の自動レビューは無い）
- 練習お題の PR で `@claude` と呼ばれたときも、`.claude/skills/unity-practice-review/SKILL.md` の考え方に沿って答える（Actions 上では Unity を動かせないので、コードから答える）

## 書き方

- 日本語で書く
- 答えを先回りして書きすぎない。練習なので、本人が考える余地を残す
