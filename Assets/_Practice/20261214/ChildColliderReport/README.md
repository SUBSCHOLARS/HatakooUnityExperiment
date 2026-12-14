# #004 ChildColliderReport

| モード | 領域 | 型 | ライブラリ | 難易度 | 目安 |
|---|---|---|---|---|---|
| 素振り | 物理 | 検証 | 標準のみ | ★★ | 45〜60分 |

## ねらい

親子にまたがるコライダーがぶつかったとき、「誰に通知が届き、`Collision` の中に誰が入っているか」を、予想と実測の両方で言えるようになる。

## 必須要件

1つのシーンに、次の3ケースを横に並べる。どのケースも、親（Cube）の横に子（小さな Cube）を出っ張らせて付け、子の出っ張りが先に壁へ当たる向きで置く。子には `Child` タグ、親には `Parent` タグを付ける（どちらも #001 で作成済み）。

- **ケースA**：親に Rigidbody と Collider。子は Collider だけ（Rigidbody なし）。親に横向きの初速を与え、床の上を滑らせて壁に当てる
- **ケースB**：ケースAと同じだが、子にも Rigidbody を付ける
- **ケースC**：親にも子にも Rigidbody を付けない。親の `transform.position` を毎フレーム書き換えて、壁に向かって動かす

壁はどのケースも Cube 1つで、Rigidbody は付けない。

1. Play を押すと3ケースが同時に動き出す
2. 親・子・壁のすべてに同じ報告用スクリプトを付ける。`OnCollisionEnter` を受けたら、Console に1行で「受け取ったオブジェクト / `collision.gameObject` / `collision.collider` / `collision.rigidbody`」の名前を出す。Rigidbody が無ければ `none` と出し、例外を出さない
3. 壁は、子（`Child` タグ）に当たったら青、それ以外に当たったら赤に変わる。ケースAとケースBで、どちらも正しく青になる
4. Play する**前に**、各ケースで「誰のスクリプトに通知が届くか」「`collision.gameObject` に何が入るか」の予想を、実装メモの表に書く。Play したあとで、同じ表に実測を書き足す（予想が外れていても消さない）
5. ケースCで通知が出たか出なかったかを確かめ、その理由を1文で書く。そのうえで、ケースCを複製したケースC′を作り、何か1つだけ変えて、壁に通知が届くようにする

## 追加要件（任意）

- ケースBで、子が親から離れていくか、ついていくかを観察して一言書く
- 親の側から見て「自分のどの Collider が当たったか」も出す
- 床や壁にも `Collision` の中身を全部出させ、床との接触がログを埋め尽くさないように工夫する

## 制約

- ライブラリ：標準のみ（UniTask / R3 / DOTween は使わない。asmdef でも参照できないようにしてある）
- 報告用スクリプトは1種類だけ書き、全員に同じものを付ける。ケースごとの分岐をスクリプトに書かない
- ケースA〜Cの構成（Rigidbody の有無、動かし方）は上の指定どおりにする。構成を変えてよいのはケースC′だけ

## 裁量ポイント

- ケースC′で何を変えるか（何を足す／何を変える）。決めたことと、ほかの候補を選ばなかった理由を「実装メモ」に1行で

## 提出

- 振り返りを書いてプッシュし、PR を作る（タイトルは `#004 ChildColliderReport`）。PR にレビューが付く
- 映像は任意。付けるなら、OS標準の画面録画で、3ケースが壁に当たる場面と Console が同時に見える画面を撮り、チャットで `/unity-practice 提出` と一緒に渡すと、Claude が `Docs~/` に GIF とコマ割り画像を作る

## ヒント

必要になったら、1段ずつ開く。

<details>
<summary>ヒント1：方向性</summary>

`Collision` には「当たった Collider」「その Collider が属する Rigidbody」「GameObject」が別々に入っている。どれも同じものを指すとは限らない。まずは判定を書く前に、要件2のログで中身を全部見てから、壁の判定にどれを使うかを決める。
</details>

<details>
<summary>ヒント2：キーワード</summary>

`Collision.collider`、`Collision.rigidbody`、`Collision.gameObject`、`Component.CompareTag`、複合コライダー（Compound Collider）、`Rigidbody.isKinematic`、衝突の通知が出る組み合わせの表（Unity マニュアルの Collider の衝突行列）
</details>

<details>
<summary>ヒント3：骨子</summary>

報告用スクリプトは、自分の名前と、`Collision` の各プロパティの名前を文字列補間で1行に並べるだけでよい（Rigidbody は null になりうる）。壁の色の判定は、ログでケースAの子の名前がどの項目に出ていたかを見てから書く。ケースCは、マニュアルの衝突行列で「動いている側」と「壁」がそれぞれどの種類のコライダーに当たるかを確かめ、通知が出る組み合わせになるように1か所だけ変える。
</details>

<details>
<summary>出題者メモ（完了してから開く）</summary>

- 学びの急所：要件3のケースA。`collision.gameObject`（と `collision.transform`）は、相手の Collider に Rigidbody が付いていればその Rigidbody の GameObject を返す。ケースAで子が壁に当たっても `collision.gameObject` は親になり、`collision.gameObject.CompareTag("Child")` で書くと壁が赤になる。ログを見て `collision.collider` で判定し直す流れにたどり着けたか。#001 で「単純な構成では再現しなかった」受講生のつまずきの、有力な原因候補でもある。ケースBでは子が自分の Rigidbody を持つので、同じ書き方でも青になり、A と B の差がそのまま答えになる
- ケースC：Rigidbody の無い Collider 同士（静的コライダー同士）では、transform で重ねても衝突の通知は出ない。C′ の直し方で「動く側に Kinematic な Rigidbody を足す」だけだと、Kinematic 対 静的コライダーなので、まだ `OnCollisionEnter` は出ない（Trigger なら出る）。動的な Rigidbody にする、壁に Rigidbody を付ける、Trigger にして `OnTriggerEnter` で受ける、などのどれを選び、なぜかを言えているかを見る。transform の直書きで動かす物理の問題（すり抜け、押し返しが効かない）に触れられていると良い
- 通知の届き先：出題時のこのメモには「ケースAでは子のスクリプトにも届く（はず）」と書いていたが、本人の実測では子には届かず、Rigidbody を持つ親にだけ届いた（`OnCollisionEnter` は Rigidbody の GameObject に送られる。Trigger の通知とは届き方が違う）。出題側の前提の誤りなので、ここで本人を減点しない。判定は本人のログを正とし、食い違いをどう説明しているかを見る
- レビューで見るところ：予想と実測を分けて書けているか（予想を後から直していないか）。報告用スクリプトが `collision.rigidbody` の null で例外を出さないか。壁の判定がタグ文字列の比較（`tag ==`）ではなく `CompareTag` になっているか。床との接触でログが埋まって肝心の行が読めなくなっていないか
</details>

---

## 動作

![demo](Docs~/demo.gif)

## 実装メモ

- 裁量ポイントで決めたこと：

C'はCとほぼ同じで、子にのみ`Rigidbody`を付ける。

<予想>
* ケースA
親: collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
子: collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
壁: collision.gameObject -> 親, collision.collider -> 子, collision.rigidbody -> 親

* ケースB
親: collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
子: collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
壁: collision.gameObject -> 親, collision.collider -> 子, collision.rigidbody -> 親

* ケースC
親: collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
子: collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
壁: collision.gameObject -> 親, collision.collider -> 子, collision.rigidbody -> none

<実際>
* ケースA
親: collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
子: collision.gameObject -> 表示されない, collision.collider -> 表示されない, collision.rigidbody -> 表示されない　（Rigidbodyを付けていないから、そもそもcollisionが効かない？）
壁: collision.gameObject -> 親, collision.collider -> 子, collision.rigidbody -> 親

* ケースB
どちらにもRigidbodyを付けると、速度を親に与えるだけでは子は同じ速度にならないことを見落としていた...
親: collision.gameObject -> 子, collision.collider -> 子, collision.rigidbody -> 子
子(親との接触時): collision.gameObject -> 親, collision.collider -> 親, collision.rigidbody -> 親
子(壁との接触時): collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
壁: collision.gameObject -> 子, collision.collider -> 子, collision.rigidbody -> 子

* ケースC
そもそもどのオブジェクトにも衝突の概念が発生しない（collisionのみから引っ張ってきているから）

* ケースC'
親: collision.gameObject -> 子, collision.collider -> 子, collision.rigidbody -> 子
子(親との接触時): collision.gameObject -> 親, collision.collider -> 親, collision.rigidbody -> none
子(壁との接触時): collision.gameObject -> 壁, collision.collider -> 壁, collision.rigidbody -> none
壁: 表示なし？親がtransformの変更を常に行うことで壁を貫通するので、何か不備があるのかも

### 予想と実測

| ケース | 通知が届くスクリプト（予想） | `collision.gameObject`（予想） | 通知が届くスクリプト（実測） | `collision.gameObject`（実測） |
|---|---|---|---|---|
| A |  |  |  |  |
| B |  |  |  |  |
| C |  |  |  |  |
| C′ |  |  |  |  |

- ケースCの結果と理由：

## 振り返り

- 所要時間：1時間ぐらい
- 手応え（易 / 適 / 難）：易
- 学んだこと：
まずClaudeの前提に色々不備があったように感じた。
親・子・壁にそれぞれ`CollisionReport.cs`というスクリプトを付けたが、基本的に`collision`は`Rigidbody`コンポーネントに依存しているため、ケースCではそもそもなにも出力がない。出力されないという予想をするのも一つ答えではあると思うが、それでも表形式で一概にまとめられないのでは？と感じた。
実際の`Debug.Log()`は以下のようになっている。
```log.txt
------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Parent entered B_Child (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Child (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Child (UnityEngine.Rigidbody)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Child entered B_Parent (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Parent (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Parent (UnityEngine.Rigidbody)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

A_Parent entered WallA (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

WallA (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

none
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

WallA entered A_Parent (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

A_Child (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

A_Parent (UnityEngine.Rigidbody)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child entered WallC' (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

WallC' (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

none
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

WallC' entered C'_Child (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child (UnityEngine.Rigidbody)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Child entered WallB (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

WallB (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

none
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

WallB entered B_Child (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Child (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

B_Child (UnityEngine.Rigidbody)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child entered C'_Parent (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Parent (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

none
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Parent entered C'_Child (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child (UnityEngine.Rigidbody)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child entered C'_Parent (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Parent (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

none
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Parent entered C'_Child (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child (UnityEngine.Rigidbody)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child entered C'_Parent (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Parent (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

none
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:21)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Parent entered C'_Child (UnityEngine.GameObject)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:22)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child (UnityEngine.BoxCollider)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:23)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

C'_Child (UnityEngine.Rigidbody)
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:24)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)

------------------------------------------------
UnityEngine.Debug:Log (object)
Hatakoo.Practice.ChildColliderReport.CollisionReport:OnCollisionEnter (UnityEngine.Collision) (at Assets/_Practice/20261214/ChildColliderReport/Scripts/CollisionReport.cs:25)
UnityEngine.Physics:OnSceneContact (UnityEngine.PhysicsScene,intptr,int)
```

壁の色変化についてだが、Claude側はA, BではChildを判定できるとしているが、実際`collision`のみで判定していたら、子に`Rigidbody`を付けていないAでは赤になってしまう。
`collision.collider`としてればその限りではない。

- やりきれなかったこと・気になったこと：当たり判定をやるならこういったシミュレーション的なものよりは、応用としてプレイヤーキャラのアニメーションとか、オブジェクトの破壊の伴う当たり判定の分割とか、前やろうとした影に当たり判定つけるみたいなことをしてみたくなった
- 次に同じものを作るなら：上に同じ
