# AdvancedNoHUD

[![Build and Release](https://github.com/denpadokei/AdvancedNoHUD/actions/workflows/build-and-release.yml/badge.svg)](https://github.com/denpadokei/AdvancedNoHUD/actions/workflows/build-and-release.yml)

ゲーム中に表示される HUD の各要素を、プレイ中・一時停止中・LIV カメラという場面ごとに個別に切り替える MOD です。上流は headassbtw/AdvancedNoHUD で、現在はこのフォークで Beat Saber 1.39.1 向けにメンテナンスしています。

## 機能

- Combo、Score、Rank、Multiplier、Progress、Energy bar の 6 要素を個別に表示/非表示できる
- 場面ごとに Gameplay / Paused / LIV の 3 つのプリセットを持ち、それぞれ独立して保存する
- 「All HUD visible」トグルで 6 要素をまとめて切り替えられる
- 一時停止すると Paused の設定を適用し、再開すると Gameplay の設定へ戻す
- 設定画面は MOD メニューの「AdvancedNoHUD」ボタンから開く専用フロー (タイトルは HUD Settings)
- 設定画面を閉じたときに 3 タブ分の設定をまとめて反映・保存する

## 動作環境

| 項目 | 内容 |
| --- | --- |
| Beat Saber | 1.39.1 |
| 依存 MOD | BSIPA 4.3.5 / BeatSaberMarkupLanguage 1.12.4 / SiraUtil 3.1.14 |

## インストール

1. Beat Saber を 1.39.1 に合わせる (BSManager などのバージョン管理ツールを推奨)
2. BSIPA と上記の依存 MOD をインストールする
3. [Releases](https://github.com/denpadokei/AdvancedNoHUD/releases) から `AdvancedNoHUD-3.0.1-bs1.39.1.zip` をダウンロードし、`Plugins` フォルダをゲームフォルダへ上書きコピーする

## 使い方

1. メインメニューの「AdvancedNoHUD」ボタンを押すと HUD Settings が開く
2. 左から Gameplay / Paused / LIV の 3 つのタブが並ぶ。各タブで 6 要素のトグルを切り替える
3. 戻るボタンで閉じると 3 タブ分の設定が保存される
4. 曲を開始すると Gameplay の設定が適用され、一時停止すると Paused の設定に切り替わる

LIV タブの設定は保存されますが、このバージョンでは LIV カメラへ反映する処理は呼ばれていません (カメラのレイヤーを操作するコードは残っていますが未使用です)。

## 設定

変更はゲーム内の HUD Settings から行います。値は BSIPA の生成設定として `UserData` フォルダ内の JSON に保存されます。

| 項目 | 型 | 既定値 | 説明 |
| --- | --- | --- | --- |
| HMD | LocationPreset | 全要素 true / Everything false | プレイ中 (Gameplay タブ) のプリセット |
| Pause | LocationPreset | 全要素 true / Everything false | 一時停止中 (Paused タブ) のプリセット |
| LIV | LocationPreset | 全要素 true / Everything false | LIV タブのプリセット |

各プリセットの中身:

| 項目 | 型 | 既定値 | 説明 |
| --- | --- | --- | --- |
| Everything | bool | false | 「All HUD visible」の状態 |
| Where | WhereHUD | HMD / LIV / Pause | プリセットの適用先 |
| Elements.Combo | bool | true | コンボ数の表示 |
| Elements.Score | bool | true | スコアの表示 |
| Elements.Rank | bool | true | ランク (相対スコア) の表示 |
| Elements.Multiplier | bool | true | スコア倍率の表示 |
| Elements.Progress | bool | true | 曲の進行バーの表示 |
| Elements.EnargyBar | bool | true | 体力バーの表示 (プロパティ名は実装どおり `EnargyBar`) |

## ビルド

```powershell
git clone https://github.com/denpadokei/AdvancedNoHUD.git
cd AdvancedNoHUD
dotnet build .\AdvancedNoHUD\AdvancedNoHUD.csproj -c Release
```

`BeatSaberDir` に Beat Saber のインストール先を設定すると、ゲームの参照アセンブリを解決できます。csproj は `..\Refs` が存在する場合にそこを `BeatSaberDir` に使うため、CI では `-p:BeatSaberDir=...` で明示しています。

GitHub Actions の `build-and-release.yml` が push ごとにビルドし、`X.X.X` 形式のタグを push するとリリースを作成します。

## ライセンス

MIT License (Copyright (c) 2022 denpadokei)。上流の [headassbtw/AdvancedNoHUD](https://github.com/headassbtw/AdvancedNoHUD) とその作者に感謝します。
