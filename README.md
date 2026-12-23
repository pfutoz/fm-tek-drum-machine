# FM-TEK — FM Drum Synthesizer & Step Sequencer

Windows ネイティブ（C# / WPF / .NET 10 + NAudio）で動作する、**リアルタイムFM音源ドラムシンセサイザー＆ステップシーケンサー**です。

![FM-TEK Screenshot](src/FmDrumMachine.App/Help/images/01-overview.png)

## 主な機能

- **10ボイス・リアルタイムFMドラムシンセ音源**（サンプル不要で即座に発音）
  - `BD` (FM Kick) / `SD` (FM Snare) / `CP` (FM Clap) / `CH` (Closed Hat・6オペ金属FMクラスタ＋OHチョーク) / `OH` (Open Hat) / `LT` (Low Tom) / `HT` (High Tom) / `RM` (FM Rim) / `CB` (FM Cowbell) / `PC` (FM Perc / Zap)
  - リアルタイム波形プレビュー・トラック別 🎲 スマートランダマイザー・キック連動サイドチェインダッキング・ソフトクリップ搭載
- **手持ちWAVサンプル読み込み＆ハイブリッド合成**
  - 各トラックへ `.wav` / `.mp3` / `.aiff` をドラッグ＆ドロップ可能。`FM Synth` / `WAV Sample` / `Hybrid Mix` をリアルタイム切替。
- **サンプル精度ステップシーケンサー**
  - BPM (40–240) / Swing (0–75%) / 16・32ステップ切替 / ベロシティ4段階 / SubStepロール (`2x`–`4x`) / 発音確率 (`Probability`)
- **内蔵プリセット**
  - 5種類のFMドラムキット（FM Techno, DX Electro, MD / Chiptune FM, Industrial Metal, Minimal Deep）
  - 10種類のドラムパターン（Techno, Hard Acid, Minimal, Electro Funk, Breakbeat/Jungle, House, UKG, Trap, IDM/Glitch FM, Empty）
- **保存・書き出し・ヘルプ**
  - プロジェクト JSON 保存／読込、ループ WAV / ワンショット WAV のオフライン書き出し
  - **`F1` キー**でスクリーンショット10枚入りの HTML ヘルプ（`Help/index.html`）を起動

## ダウンロード（Windows インストーラー）

[Releases](https://github.com/pfutoz/fm-tek-drum-machine/releases) から `FM-TEK-Setup-1.2.0.exe` をダウンロードして実行するだけでインストールできます（.NET 10 ランタイム同梱・x64 Windows 10/11 対応）。

## ビルド＆実行（開発者向け）

必要環境: [.NET 10 SDK](https://dotnet.microsoft.com/)（Windows）

```powershell
# ビルド＆テスト
dotnet build FmDrumMachine.slnx
dotnet test tests/FmDrumMachine.Tests/FmDrumMachine.Tests.csproj

# アプリ起動
dotnet run --project src/FmDrumMachine.App/FmDrumMachine.App.csproj
```

### インストーラーの再ビルド（Inno Setup 6）

```powershell
powershell -ExecutionPolicy Bypass -File installer/build-installer.ps1
```

## 外部フリー素材（WAVサンプル）について

本アプリの標準ドラム音色はすべて C# のリアルタイム FM 音声合成 DSP によるオリジナル生成音であり、外部サンプルは同梱していません。WAVサンプルを追加して楽しみたい場合は、アプリ内ヘルプ（`F1`）または以下の CC0 / オープンライセンス素材をご参照ください：

- **Dustyroom「Fake Acoustic Drum Kit」**（FM8製 504音・CC0）
- **Freesound.org**（Creative Commons 0 フィルタで `fm drum` / `fm percussion` を検索）
- **GitHub オープンソース・ドラムサンプル集**（`free drum samples CC0`）
