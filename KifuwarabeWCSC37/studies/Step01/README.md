# Step01：共通srcで復習する

[実装する順番](implementation-order.md) ・ [問題文](exercises/README.md) ・ [ヒント](hints/README.md) ・ [学習一覧](../README.md)

実装の実体はプロジェクト直下の `src/` にあります。このフォルダーの `Step01.csproj` は、その段階に必要なsrcだけをリンクしています。`Entry.cs` はこの段階の入力と結果表示の入口です。リンクから編集した内容は共通srcにも反映されます。

作業用プロジェクトのルートで実行します。

```powershell
dotnet build studies/Step01/Step01.csproj -c Release
dotnet run --project studies/Step01/Step01.csproj -c Release --no-build
python studies/tools/Check-Exercise.py --step 1 --target studies/Step01/bin/Release/net8.0/KifuwarabeStudy.Step01.dll
```

過去のコードの保存ではなく、今のsrcをこの段階の部品だけで動かす仕組みです。コピー内の資料リンクや事前準備コマンドは配布元リポジトリーを参照します。次の段階も同じ作業用ルートへデプロイしてください。

## この段階で使う共通ソース

- [Engine/Policy/Step01_Resign/ResignPolicy.cs](../../src/Engine/Policy/Step01_Resign/ResignPolicy.cs)
- [Protocol/Step01_Resign/ResignUsiProgram.cs](../../src/Protocol/Step01_Resign/ResignUsiProgram.cs)
