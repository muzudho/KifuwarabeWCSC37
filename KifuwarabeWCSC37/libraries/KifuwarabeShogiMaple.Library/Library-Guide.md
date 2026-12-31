# 借りて使い、少しずつ置き換える楓ライブラリー

各Stepの開始場所は、そのStepのGuideです。この資料はライブラリーの保守用です。

`KifuwarabeShogiMaple.Library.csproj` は実際のC#クラスライブラリーです。ビルドするとDLLになります。Referenceの将棋処理を別の名前空間へ生成し、学習者のコードから呼び出せるようにしています。Reference本体は変更しません。

- `Generated/`：Referenceから生成した完成済みの処理。直接編集しません。
- `src/LessonParts.cs`：自作部品を指定する接続口。
- `src/Position.Borrowing.cs`：盤のコピー、自作した次局面の生成などの公開API。
- `src/StudyRunner.cs`：各Stepの入出力。問題にはしない教材側の処理。

学習者は自分の `src/Learning/StepNN.cs` を編集します。各メソッドの `Borrowed...` 呼び出しが借用している部分です。その１つを自分の処理に書き換えると、借用している他の処理からもその自作部品が呼ばれます。登録するInstallや起動処理を実装課題にする必要はありません。

自作部品の失敗はエラーとして伝えます。未実装や例外を検知して完成済み実装へ切り替えません。探索予算の時間切れだけは専用の例外で扱い、自作部品からの一般のTimeoutExceptionと区別します。

局面の `Board` と `Hands` はコピーです。自作Applyでは配列を変更して `Position.Create` で新しい局面を返し、`Parts` も引き継ぎます。列と段・手番・持ち駒の仕様は学習用の共通資料を参照してください。

配布元でReferenceを変更したときは、リポジトリーのルートで次を実行します。

```powershell
python Scripts/Update-BorrowedLessons.py
python Scripts/Update-BorrowedLessons.py --check
python Scripts/Test-BorrowedLessons.py
python Scripts/Test-StudyDeployment.py
```

ツリー・課題文・引数の説明は `Scripts/borrowed_curriculum.py` が生成元です。旧来の細かな内部課題の資料は保持していますが、新しいstarterのコンパイル対象には含めません。

デプロイ先にはソースとプロジェクトを同梱します。配布元の絶対パスやネットワークには依存せず、その場所でDLLを再ビルドできます。共通のモデル型と入出力もこのライブラリーにあります。全ての枝を自作しても、DLL参照自体を外す作業は別になります。
