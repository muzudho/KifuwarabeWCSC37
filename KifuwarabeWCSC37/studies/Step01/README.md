# Step01：共通srcで復習する

[実装する順番](implementation-order.md) ・ [問題文](exercises/README.md) ・ [ヒント](hints/README.md) ・ [学習一覧](../README.md)

## タスク一覧から実装箇所へ移動する

1. Visual Studioの **［表示］→［タスク一覧］** を開きます。標準のショートカットは **Ctrl+\ を押してから T** です。
2. 表示対象を選ぶ欄があれば **［コメント］** を選び、**［説明］列を昇順**に並べます。
3. タスク一覧の検索欄に **`Step01-`** と入力し、この段階のTODOに絞ります。
4. `Step01-01` から順にダブルクリックすると、そのコメントのコード位置へ移動します。

「現在のプロジェクト」だけでは、リンクされた前段階のTODOも含まれるため、段階番号で絞ります。検索欄が見当たらない場合も、説明列を番号順に並べて `Step01-` のまとまりから進められます。番号ごとの作業内容は「実装する順番」で確認できます。

番号は `01`～`99`、`HH100`～`HH999`、`HHH1000`～`HHH9999` と続けます。３桁以上では数字の桁数より１個少ないHを付け、Hと数字の間は区切りません。既存の番号を振り直さず、文字コード順でもこの順番になります。これは本教材での約束です。VS2026の説明列が使う比較方式は実画面では未確認です。

TODOを残しておけば、実装して行が増えてもタスク一覧から移動できます。完了した項目を一覧から外したい場合は、コメントの先頭の `TODO` を `完了` などへ変更します。コードの実装内容は変える必要がありません。

[タスク一覧の公式説明](https://learn.microsoft.com/en-us/visualstudio/ide/using-the-task-list)（検索欄とその表示位置は、このPCのVS2026では未確認です）。拡張機能や移動スクリプトは不要です。

## ソースと復習用プロジェクト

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
