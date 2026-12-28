# 自分で作るきふわらべ

実装の実体は `src/` の１箇所です。[studiesの案内](studies/README.md)から、問題文・ヒント・段階ごとの復習用プロジェクトを開けます。１つ上のフォルダーのソリューション に本体と各段階の入口をまとめています。

```powershell
dotnet build KifuwarabeWCSC37.csproj -c Release
dotnet run --project KifuwarabeWCSC37.csproj -c Release --no-build
```

本体はデプロイ済みの最も大きい段階で起動します。次の課題も配布元の `Scripts/Export-Starter.py` で同じ作業用ルートへデプロイします。自作srcは保持され、新しい部品と復習用の入口が増えます。未実装箇所は自分で埋めてください。

`src/Program.cs` は全段階共用の短い起動入口です。段階ごとの起動処理は `studies/StepNN/Entry.cs` にあります。`studies/Active.props`、ソリューション、デプロイ管理JSONなどはツールが更新します。手で変更されていれば、上書きせず止まります。

以前の独立した作業フォルダーから移す場合は、新しい作業先へ `--previous` で必要なsrcを引き継げます。元のProgram.csは起動構成が異なるため取り込みません。元のフォルダーやファイルは変更しません。
