# KifuwarabeWCSC37

C# で作る「きふわらべ」の将棋思考エンジン。WCSC37 に向けて、仕組みを学びながら開発します。大会のエントリー名は未定です。

## 開発環境

- .NET 10 SDK（`global.json` の指定バージョンを使用）
- C# コンソールアプリケーション

GUI は含みません。初期状態では起動メッセージを表示して終了します。USI 通信、局面管理、合法手生成、評価・探索はこれから実装します。

## ビルドと起動

リポジトリーのルートで実行します。

```powershell
dotnet build -c Release
dotnet run --project KifuwarabeWCSC37 -c Release --no-build
```

表示結果：

```text
Hello, KifuwarabeWCSC37!
```

## ファイル構成

- `KifuwarabeWCSC37.slnx`: ソリューション
- `KifuwarabeWCSC37/KifuwarabeWCSC37.csproj`: プロジェクト設定
- `KifuwarabeWCSC37/src/Program.cs`: プログラムの開始位置
- `KifuwarabeWCSC37/bin/`: ビルド結果（自動生成、Git 管理対象外）
- `KifuwarabeWCSC37/obj/`: ビルド中間ファイル（自動生成、Git 管理対象外）

ソリューションの下に複数のプロジェクトを追加できる構成です。各プロジェクトの `src/` にはソースコードだけを置き、プロジェクト設定とビルド生成物はその外に配置します。

```text
KifuwarabeWCSC37.slnx
KifuwarabeWCSC37/
  KifuwarabeWCSC37.csproj
  src/
    Program.cs
  bin/
  obj/
```
