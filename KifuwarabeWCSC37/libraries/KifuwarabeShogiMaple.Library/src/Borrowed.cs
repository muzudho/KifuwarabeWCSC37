namespace KifuwarabeShogiMaple.Library;

/// <summary>学習者のメソッドから明示的に呼ぶ完成済み部品です。</summary>
public static partial class Borrowed
{
    public static int ReadEmptyCount(char digit) => digit is >= '1' and <= '9'
        ? digit - '0' : throw new FormatException("空マス数は1～9です。");
    public static int PieceValue(PieceKind kind) => Position.BorrowedPieceValue(kind);
    public static string[] SplitCommand(string line) => line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    public static string RandomMove(Position position)
    {
        var moves = position.AllLegalMoves().ToArray();
        if (moves.Length == 0)
            return "resign";
        int index = position.Parts?.PickIndex is { } pick ? pick(moves.Length) : Random.Shared.Next(moves.Length);
        return moves[index].ToUsi();
    }
}
