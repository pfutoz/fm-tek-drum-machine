# FM-TEK DX7 — 6-Operator FM Drum Synthesizer & Step Sequencer

Windows ネイティブ（C# / WPF / .NET 10 + NAudio）で動作する、**Yamaha DX7 6オペレーターFM音源エミュレーター＆ステップシーケンサー**です。世界中の DX7 `.syx` 音色バンクや `.mid` ドラムMIDIファイルをドラッグ＆ドロップしてそのまま演奏できます。

![FM-TEK Screenshot](src/FmDrumMachine.App/Help/images/01-overview.png)

## 主な機能

- **本物の Yamaha DX7 6オペレーターFMエミュレーション**（全32アルゴリズム・4ステージRate/Level EG・ピッチEG・Fixed/Ratioモード・2サンプル平均フィードバック・LFO）
  - 世界中の **DX7 `.syx` ファイル（VMEM 4,104B / VCED 163B）** を単体・フォルダ一括で読み込み、ループ再生を止めずに `Cart ◀ ▶`・`Patch ◀ ▶` で次々聴き比べ可能
  - **6-Op Inspector（OP1–OP6）** での直接編集＆標準 `.syx` ファイルへのエクスポート対応
  - 内蔵32音色 DX7 カートリッジ（Cyber Techno / Electro / Industrial / Minimal の4キット）
- **MIDI ファイル（`.mid`）ドラムパターン読み込み＆演奏**
  - `.mid` ファイルをドラッグ＆ドロップ（または `Load .mid`）すると BPM・GM ドラム割り当て・ベロシティを自動解析してシーケンサーへ取り込み即演奏可能
- **手持ちWAVサンプル読み込み＆ハイブリッド合成**
  - 各トラックへ `.wav` / `.mp3` / `.aiff` をドラッグ＆ドロップ可能。`DX7 6-Op` / `WAV Sample` / `Hybrid Mix` をリアルタイム切替。
- **サンプル精度ステップシーケンサー**
  - BPM (40–240) / Swing (0–75%) / 16・32ステップ切替 / ベロシティ4段階 / SubStepロール (`2x`–`4x`) / 発音確率 (`Probability`)
- **内蔵プリセット**
  - 5種類のFMドラムキット（FM Techno, DX Electro, MD / Chiptune FM, Industrial Metal, Minimal Deep）
  - 10種類のドラムパターン（Techno, Hard Acid, Minimal, Electro Funk, Breakbeat/Jungle, House, UKG, Trap, IDM/Glitch FM, Empty）
- **保存・書き出し・ヘルプ**
  - プロジェクト JSON 保存／読込、ループ WAV / ワンショット WAV のオフライン書き出し
  - **`F1` キー**でスクリーンショット10枚入りの HTML ヘルプ（`Help/index.html`）を起動

## ダウンロード（Windows インストーラー）

[Releases](https://github.com/pfutoz/fm-tek-drum-machine/releases) から `FM-TEK-Setup-2.0.0.exe` をダウンロードして実行するだけでインストールできます（.NET 10 ランタイム同梱・x64 Windows 10/11 対応）。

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
