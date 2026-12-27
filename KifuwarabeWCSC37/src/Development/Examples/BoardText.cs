internal static class BoardText
{
    /// <summary>
    ///     <pre>
    ///         以下のような盤面を表示するぜ。
    ///             
    ///                9  8  7  6  5  4  3  2  1
    ///             a  .  .  .  .  .  .  .  .  .
    ///             b  .  .  .  .  .  .  .  .  .
    ///             c  .  .  .  .  .  .  .  .  .
    ///             d  .  .  .  .  .  .  .  .  .
    ///             e  .  .  .  .  .  .  .  .  .
    ///             f  .  .  .  .  .  .  .  .  .
    ///             g  .  .  .  .  .  .  .  .  .
    ///             h  .  .  .  .  .  .  .  .  .
    ///             i  .  .  .  .  .  .  .  .  .
    ///     </pre>
    /// </summary>
    /// <param name="board"></param>
    public static void Print(Board board)
    {
        Console.WriteLine("   9  8  7  6  5  4  3  2  1");
        for (int rank = 0; rank < 9; rank++)
        {
            Console.Write((char)('a' + rank) + " ");
            for (int file = 0; file < 9; file++)
                Console.Write(board[file, rank].PadLeft(2) + " ");
            Console.WriteLine();
        }
    }
}
