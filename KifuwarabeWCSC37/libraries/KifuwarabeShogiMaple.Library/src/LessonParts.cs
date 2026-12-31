namespace KifuwarabeShogiMaple.Library;

/// <summary>この起動で使う部品。未指定の部品は楓の完成済み実装を使います。</summary>
/// <remarks>指定した自作部品の例外はそのまま伝えます。失敗時の自動切替はありません。</remarks>
public sealed class LessonParts
{
    public Func<string, Board>? ReadBoard { get; set; }
    public Func<char, int>? ReadEmptyCount { get; set; }
    public Func<Position, bool, IEnumerable<Move>>? LegalMoves { get; set; }
    public Func<Position, Piece, int, int, bool>? CanReach { get; set; }
    public Func<Position, int, int, int, int, bool>? PathClear { get; set; }
    public Func<Position, Move, Position>? Apply { get; set; }
    public Func<Position, bool, bool>? InCheck { get; set; }
    public Func<Position, int, bool>? PawnInFile { get; set; }
    public Func<Position, string>? RandomChoose { get; set; }
    public Func<int, int>? PickIndex { get; set; }
    public Func<Position, bool, int>? Material { get; set; }
    public Func<PieceKind, int>? PieceValue { get; set; }
    public Func<Position, string>? HistoryKey { get; set; }
    public Func<IReadOnlyDictionary<string, int>, string, string?, string?, bool>? BeforeFourfold { get; set; }
    public Func<Position, Move[], BeginnerMoveOptions, bool, Move[]>? Practice { get; set; }
    public Func<Position, Move, bool>? IsLosingCapture { get; set; }
    public Func<Position, Move, bool>? IsImmediateMate { get; set; }
    public Func<Position, Move, string[]>? Features { get; set; }
    public Func<AvoidPolicy, Position, IReadOnlyList<Move>, Dictionary<Move, double>>? Probabilities { get; set; }
    public Func<AvoidPolicy, Position, IReadOnlyList<Move>, Dictionary<Move, int>>? Penalties { get; set; }
    public Func<Position, SearchSettings, Move?>? Search { get; set; }
    public Func<Position, bool, IEnumerable<Move>>? RootMoves { get; set; }
    public Func<Position, IReadOnlySet<Move>>? PerpetualCheckLossMoves { get; set; }
    public Action? ProtocolRunner { get; set; }
    public Func<string, string[]>? SplitCommand { get; set; }
}
