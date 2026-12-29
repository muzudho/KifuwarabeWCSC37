// Step03: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal static class InitialBoard
{
    /// <summary>平手の対局を始めるための、駒を並べた盤を作ります。</summary>
    /// <returns>平手の駒を配置した新しい盤。呼び出し側は、この盤から対局用の局面を作ります。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい盤を作ります。
    ///         既存の盤は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「平手初期局面」。
    ///     </pre>
    /// </remarks>
    public static Board Create()
    {
        // TODO[Step03-01]-[00]: ■ 実装：空の盤に、平手初期局面の駒を配置する。
        //throw new System.NotImplementedException("Step03: Create を実装してください。");
        var board = new Board();
        // １段目
        board[0, 0] = "l";
        board[1, 0] = "n";
        board[2, 0] = "s";
        board[3, 0] = "g";
        board[4, 0] = "k";
        board[5, 0] = "g";
        board[6, 0] = "s";
        board[7, 0] = "n";
        board[8, 0] = "l";
        // ２段目
        board[1, 1] = "r";
        board[7, 1] = "b";
        // ３段目
        board[0, 2] = "p";
        board[1, 2] = "p";
        board[2, 2] = "p";
        board[3, 2] = "p";
        board[4, 2] = "p";
        board[5, 2] = "p";
        board[6, 2] = "p";
        board[7, 2] = "p";
        board[8, 2] = "p";
        // ７段目
        board[0, 6] = "P";
        board[1, 6] = "P";
        board[2, 6] = "P";
        board[3, 6] = "P";
        board[4, 6] = "P";
        board[5, 6] = "P";
        board[6, 6] = "P";
        board[7, 6] = "P";
        board[8, 6] = "P";
        // ８段目
        board[1, 7] = "B";
        board[7, 7] = "R";
        // ９段目
        board[0, 8] = "L";
        board[1, 8] = "N";
        board[2, 8] = "S";
        board[3, 8] = "G";
        board[4, 8] = "K";
        board[5, 8] = "G";
        board[6, 8] = "S";
        board[7, 8] = "N";
        board[8, 8] = "L";
        return board;
    }
}
