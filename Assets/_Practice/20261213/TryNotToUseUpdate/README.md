# #002 TryNotToUseUpdate

| モード | 領域 | 型 | ライブラリ | 難易度 | 目安 |
|---|---|---|---|---|---|
| 自主 | 入力・操作 | 制約 | 標準のみ | - | - |

## お題・ねらい
<!-- 何を確かめたかったか、一言で -->
Updateをなるべく使わずにゲームを制御できるか？という問いに対して、まずプレイヤーの移動やジャンプなどのアクションの処理からアプローチするもの。
Unity6系では新たなInput Actionが正にその要件を満たすのでは？と感じ、ネット上の記事を見て実装してみた。

## 要件
<!-- 自主お題なので、やったことを要件の形で書き起こす -->
Updateをなるべく使わずにプレイヤーの移動やアクションを制御する。

## 制約
- Update を使わない

## 実装メモ
- シーン：`TryNotToUseUpdate.unity`
- `InputSystem(ButUseUpdate)/`：フォルダ名どおり、どちらもまだ Update を使う版
  - `ControllerWithAction`：`InputSystem.actions.FindAction` でプロジェクト全体のアクションをコードから取得し、Update で毎フレーム読む
  - `ControllerWithActionAndPlayerInputComponent`：PlayerInput の Unity Events で入力を受け取り、移動は Update で行う
- `PlayerMove`：中身は未実装
- asmdef：`Unity.InputSystem` を参照

## 振り返り
- 所要時間：30分程度
- 手応え：>易 / 適 / 難
- 学んだこと：結局ダメなのはUpdateに複雑な状態管理を埋め込むことであり、毎フレーム処理させるということは悪ではなく、むしろ王道のものなのだと学んだ
- 次に同じものを作るなら：移動以外の攻撃や、UI変化などの処理もUpdateに状態の遷移処理を深く書かずに実装できるか試す。
