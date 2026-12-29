# #005 ThreePhaseAttackUniTask

| モード | 領域 | 型 | ライブラリ | 難易度 | 目安 |
|---|---|---|---|---|---|
| 素振り | ゲームシステム | 比較 | 指定（UniTask） | ★★ | 45〜60分 |

## ねらい

#003 で コルーチンで書いた3段階の攻撃を UniTask の async/await で書き直し、「途中でやめる」ときに コルーチンと何が違うかを手で確かめる。

## 必須要件

シーンは `Scenes/Main.unity`。プレイヤーは `Player` という名前の Cube 1つ。攻撃は #003 と同じく「予備動作 → 攻撃判定 → 硬直 → 待機」の順に進む。

1. 攻撃ボタン（Player マップの Attack。マウス左クリックなど）を押すと攻撃が始まる。段階ごとに色が変わり（待機：白、予備動作：黄、攻撃判定：赤、硬直：灰）、決めた時間がたつと次へ進む。段階が変わるたびに、Console に `Phase: Prepare` のように段階名を1行出す
2. 攻撃判定の段階のあいだだけ、前方に半透明の当たり判定の箱が出る
3. 攻撃中に攻撃ボタンを連打しても、攻撃は重ならない。移動（Move）は待機中だけできる
4. **被弾**：H キーを押すと、どの段階にいても攻撃がその場で中断される。すぐに白・箱なしの待機に戻り、`Phase: Idle (Canceled)` を1行出す。中断したあと、元の攻撃の続きの段階のログや色の変化は出ない。そのあと攻撃ボタンを押すと、予備動作から普通に始まる
5. **退場**：攻撃中に K キーを押すと、`Player` を `Destroy` する。そのあと Console にエラーも段階のログも出ない

## 追加要件（任意）

- 被弾したとき、0.3秒ほど「のけぞり」の段階（色は自由）を挟んでから待機に戻る。のけぞり中も H は受け付ける
- 各段階の長さを Inspector から調整できる

## 制約

- ライブラリ：指定（UniTask）。asmdef で UniTask を参照済み
- コルーチン（`StartCoroutine`・`IEnumerator`）は使わない。段階の流れは1つの async メソッドとして上から下へ書く
- 段階の切り替えを Update / FixedUpdate / LateUpdate の中に書かない（移動に Update を使うのはよい）

## 裁量ポイント

- 各段階の長さ
- 被弾から待機に戻った直後に、攻撃ボタンをすぐ受け付けるか、少し受け付けない時間を置くか

決めた値は、コードの `[SerializeField]` の初期値かコメントで分かるようにする。

## 準備

- Attack と Move は `Assets/Others/InputSystem_Actions.inputactions` の Player マップにある。H と K は、そのマップに足すか、スクリプトの中で `InputAction` を作るか、どちらでもよい
- UniTask は導入済み（`Packages/manifest.json` の `com.cysharp.unitask`）

## 提出

実装してPRを作り、チャットで「採点して」と言う。

## ヒント

必要になったら、1段ずつ開く。

<details>
<summary>ヒント1：方向性</summary>

async メソッドは「待っている途中でやめて」と外から頼まれないかぎり、最後まで走ろうとする。やめさせたいときに、何を渡しておけばいいかを考える。
</details>

<details>
<summary>ヒント2：キーワード</summary>

`UniTask.Delay`、`CancellationToken`、`CancellationTokenSource`、`OperationCanceledException`、`UniTaskVoid` / `Forget()`
</details>

<details>
<summary>ヒント3：骨子</summary>

攻撃を始めるときに、その1回分の「やめる合図」を用意して、待つ処理すべてに渡す。被弾したらその合図を出す。やめたときの後始末（色と箱を戻す）は、流れの外ではなく流れの中の1か所にまとめる。合図は1つだけでなく、オブジェクトの寿命にも結び付けられるか調べる。
</details>

<details>
<summary>出題者メモ（完了してから開く）</summary>

- 学びの急所：要件5。コルーチンは GameObject が Destroy されると一緒に止まるが、async メソッドは止まらない。`UniTask.Delay` が明けたあとに破棄済みの Renderer に触れて `MissingReferenceException` が出るか、ログだけ流れ続ける。`destroyCancellationToken`（または `GetCancellationTokenOnDestroy()`）と被弾用の `CancellationTokenSource` を `CreateLinkedTokenSource` で合わせる発想にたどり着けたか
- 要件4の確かめどころ：キャンセルで飛んでくる `OperationCanceledException` を握りつぶして続きの段階に進んでいないか。`CancellationTokenSource` を使い終わったら `Dispose` しているか、被弾のたびに新しく作り直しているか（使い回すと2回目以降の攻撃が即キャンセルされる）
- 採点シナリオ（シーン `Scenes/Main.unity` を Play）
  - 要件1：Attack（マウス左クリック）を1回 → 各段階の途中でスクショ、Console に Prepare → Active 系 → Recovery 系 → Idle の順でログ（段階名は本人の命名でよい）
  - 要件2：攻撃判定の段階の途中で、箱のオブジェクトが active かを読む。前後の段階では inactive
  - 要件3：攻撃中に Attack を0.1秒間隔で5回 → 段階ログが1周分だけ。攻撃中に WASD を押して位置が変わらない、待機中は変わる
  - 要件4：予備動作中と攻撃判定中のそれぞれで H → 直後に色が白・箱が inactive、`Canceled` のログ1行。そこから各段階の長さの合計＋0.5秒待って、続きの段階ログが出ていない。そのあと Attack で予備動作から始まる。2回目以降の攻撃も中断できる
  - 要件5：攻撃判定中に K → 段階の長さの合計＋0.5秒待って、Console にエラーと段階ログが0件
- レビューで見るところ：`async void` ではなく `UniTaskVoid` か `UniTask` + `Forget()` になっているか。状態が enum で1か所にまとまっているか。#004 で指摘された点（空の Start/Update、マジックナンバー）が残っていないか
</details>
