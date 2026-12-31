namespace KifuwarabeShogiMaple.Library;

public sealed partial class Position
{
    public LessonParts? Parts { get; set; }
    /// <summary>盤のコピー。0が９一、80が１九です。</summary>
    public Piece[] Board => (Piece[])board.Clone();
    /// <summary>駒台のコピー。[先手0／後手1, 駒の種類]です。</summary>
    public int[,] Hands => (int[,])hands.Clone();
    public int Ply => GamePly;

    /// <summary>自作の局面更新で使う、新しい局面を作ります。配列はコピーします。</summary>
    public static Position Create(Piece[] board, int[,] hands, bool blackToMove,
        int ply = 0, LessonParts? parts = null)
    {
        if (board.Length != 81 || hands.GetLength(0) != 2 || hands.GetLength(1) != 8)
            throw new ArgumentException("盤は81マス、駒台は2×8です。");
        return new((Piece[])board.Clone(), (int[,])hands.Clone(), blackToMove)
        { GamePly = ply, Parts = parts };
    }

    public string ResearchKey => Parts?.HistoryKey is { } key ? key(this) : BorrowedResearchKey;
    public static bool IsBeforeFourfold(IReadOnlyDictionary<string, int> history, string key,
        string? attackKey = null, string? replyKey = null, LessonParts? parts = null) =>
        parts?.BeforeFourfold is { } check ? check(history, key, attackKey, replyKey)
        : BorrowedIsBeforeFourfold(history, key, attackKey, replyKey);
    private int LessonValue(PieceKind kind) => Parts?.PieceValue is { } value ? value(kind) : BorrowedPieceValue(kind);
    public static int BorrowedPieceValue(PieceKind kind) => PieceValues[(int)kind];
    public static PieceKind PromotePiece(PieceKind kind) => Promoted(kind);
    public static PieceKind UnpromotePiece(PieceKind kind) => Unpromoted(kind);
}
