# Step04：SFENの駒配置を表示する

数字１文字を数にするところから始め、１段の読み取り、９段の組み合わせへ進みます。小さな処理を完成させて、その処理を次の問で使います。各問の後に判定できます。

このステップは、このGuideの上から順に進めてください。

1. [事前準備](#事前準備)
2. [タスク一覧を開いて始める](#タスク一覧を開いて始める)
3. [実装すること](#実装すること)・[実装する順番](#実装する順番)
4. [実装後の判定](#実装後の判定)

## 事前準備

**すでにこのStepをデプロイ済みなら、次の「タスク一覧を開いて始める」へ進みます。**

初めてこのStepに取り組むときは、デプロイと判定に使う設定ファイルを用意し、次のコマンドで配置を確認します。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 4
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 4 --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step04プロジェクトの **Step04-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 4 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 4 --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step04-`** と入力します。
4. 最初の **Step04-01** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

1. 数字１文字を空マス数に変える。
2. １段だけ読み、盤に玉を置く。
3. １段を読む処理を使い、９段の盤を作る。
4. 成っていない駒を追加し、不正な文字を拒否する。
5. 成駒を追加する。

１～３問目の入力例には数字とK・kを使います。玉の枚数や配置の合法性は調べません。手番・持ち駒・手数も対象外です。

教材改善により、旧Step04の課題番号は付け直しています。以前のRead全体を一度に実装する必要はありません。

使う土台：Step02の盤を利用する。Step03の初期配置生成への依存は不要。

取り次ぎ・起動・確認用表示などの共通用具は準備済みです。

## 実装する順番

- [ ] **Step04-01** [SfenBoard.cs](../../src/Engine/Foundation/Step04_SfenBoard/SfenBoard.cs) — `ReadEmptyCount`
  数字１文字を、空マスの数に変える。

  **今回作るもの**

  盤はまだ操作しません。`digit`に入った１文字から、空マスの個数を返します。例えば`'4'`なら整数の`4`です。
  ここを完成させると、次の問で「盤の列をいくつ進めるか」が分かるようになります。

  **実装要件（必須）：**

  - 数字の文字1～9を整数1～9へ変える。0や数字以外はFormatExceptionにする。

  **実装前に必ず読む：** [仕様参照](../docs/Step04/Step04-01-Spec.cs)

  **ここまでの判定：** 配布元リポジトリーのルートで実行します。後の問が未実装でも、この問までを判定できます。

  ```powershell
  python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 4 --exercise 1
  ```

- [ ] **Step04-02** [SfenBoard.cs](../../src/Engine/Foundation/Step04_SfenBoard/SfenBoard.cs) — `ReadRank`
  １段分の文字列を読み、盤の指定した段に駒を置く。

  **今回作るもの**

  新しい盤は呼び出し側が用意します。あなたは渡された`board`の１段だけを書き換えます。`row`が`"4k4"`なら、空の４マス、後手玉１枚、空の４マスです。

  **使うデータと道具**

  盤は81マスの配列を持ち、`board[file, rank] = "k";`で１マスに書き込めます。ここで管理する位置は盤の列`file`だけです。
  準備済みの`ReadTokens(row)`は、`"4k4"`を`"4"`、`"k"`、`"4"`の順に渡します。文字列の位置を管理する必要はありません。
  数字のtokenは`ReadEmptyCount(token[0])`で数にします。駒のtokenは`ReadPieceToken(token)`で盤へ入れるstringにします。この道具は盤には書き込みません。
  呼び出し例は`foreach (string token in ReadTokens(row))`です。このループの中で、数字なら列を進め、駒なら盤へ置きます。

  **実装要件（必須）：**

  - 数字の個数はReadEmptyCountで求め、空マスの分だけfileを進める。駒はReadPieceTokenで文字列にしてboard[file, rank]へ置き、fileを１つ進める。
  - 書き込み前の盤外と、段を読み終えた時点のマス数の過不足はFormatExceptionにする。入力例は数字・K・k。玉の枚数は調べない。

  **実装前に必ず読む：** [仕様参照](../docs/Step04/Step04-02-Spec.cs)

  **ここまでの判定：** 配布元リポジトリーのルートで実行します。後の問が未実装でも、この問までを判定できます。

  ```powershell
  python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 4 --exercise 2
  ```

- [ ] **Step04-03** [SfenBoard.cs](../../src/Engine/Foundation/Step04_SfenBoard/SfenBoard.cs) — `Read`
  １段を読む処理を使って、９段分の盤を作って返す。

  **今回作るもの**

  `placement`の配置を再現した新しいBoardを返します。空のBoardを作り、文字列を`/`で分けるところは準備済みです。
  あなたは段番号`rank`を使って完成済みの`ReadRank`を９回呼び、最後に盤を返します。文字や駒の読み取りは前の問に任せます。

  **実装要件（必須）：**

  - 用意済みのrowsを、rankが0～8の順にReadRank(board, rank, rows[rank])へ渡す。最後にboardを返す。

  **実装前に必ず読む：** [仕様参照](../docs/Step04/Step04-03-Spec.cs)

  **ここまでの判定：** 配布元リポジトリーのルートで実行します。後の問が未実装でも、この問までを判定できます。

  ```powershell
  python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 4 --exercise 3
  ```

- [ ] **Step04-04** [SfenBoard.cs](../../src/Engine/Foundation/Step04_SfenBoard/SfenBoard.cs) — `ReadUnpromotedPiece`
  成っていない駒１文字を読み、不正な文字を拒否する。

  **実装要件（必須）：**

  - 成っていない全種類の駒を受け付け、大文字・小文字を変えずに１文字のstringを返す。
  - 数字・+・その他の文字は、このメソッドではFormatExceptionにする。数字や+の振り分けは準備済みの道具が担当する。

  **実装前に必ず読む：** [仕様参照](../docs/Step04/Step04-04-Spec.cs)

  **ここまでの判定：** 配布元リポジトリーのルートで実行します。後の問が未実装でも、この問までを判定できます。

  ```powershell
  python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 4 --exercise 4
  ```

- [ ] **Step04-05** [SfenBoard.cs](../../src/Engine/Foundation/Step04_SfenBoard/SfenBoard.cs) — `ReadPromotedPiece`
  成駒を表す文字列を作り、成れない駒を拒否する。

  **実装要件（必須）：**

  - +の直後の１文字を受け取り、成れる駒なら+を付けたstringを返す。大文字・小文字を保つ。
  - 玉・金・その他の文字はFormatExceptionにする。末尾の+の検出は準備済みのReadTokensが担当する。

  **実装前に必ず読む：** [仕様参照](../docs/Step04/Step04-05-Spec.cs)

  **ここまでの判定：** 配布元リポジトリーのルートで実行します。後の問が未実装でも、この問までを判定できます。

  ```powershell
  python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 4 --exercise 5
  ```

１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。
3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 4
```

設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。

DLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step04: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step04: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step04: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

<details>
<summary>手動で確かめる動作例・お手本の実行（任意）</summary>

各問の「ここまでの判定」を使います。５問目が終わったらStep04全体を判定します。

</details>

## 必要なときに開く資料

- [このStepの仕様参照先一覧](../docs/Step04/Step04-Specifications.md)
- [ヒント一覧](hints/Step04-Hints.md)
- [項目別ヒント](hints/tasks/Step04-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。
- [Engine/Foundation/Step04_SfenBoard/SfenBoard.cs](../../src/Engine/Foundation/Step04_SfenBoard/SfenBoard.cs)
- [Engine/Foundation/Step02_EmptyBoard/Board.cs](../../src/Engine/Foundation/Step02_EmptyBoard/Board.cs)
- [Development/Examples/BoardText.cs](../../src/Development/Examples/BoardText.cs)
