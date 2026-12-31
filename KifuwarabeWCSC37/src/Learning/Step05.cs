using KifuwarabeShogiMaple.Library;
using Position = KifuwarabeShogiMaple.Library.Position;
using Board = KifuwarabeShogiMaple.Library.Board;
using Move = KifuwarabeShogiMaple.Library.Move;
using Piece = KifuwarabeShogiMaple.Library.Piece;
using PieceKind = KifuwarabeShogiMaple.Library.PieceKind;
using BeginnerMoveOptions = KifuwarabeShogiMaple.Library.BeginnerMoveOptions;
using AvoidPolicy = KifuwarabeShogiMaple.Library.AvoidPolicy;
using UsiProtocol = KifuwarabeShogiMaple.Library.UsiProtocol;

namespace MapleStudies;

public static class Step05
{
    /// <summary>完成済みの合法手生成を呼び、指し手の列を返す。</summary>
    /// <param name="position">
    ///     指す前の局面。BoardとHandsはコピーです。
    /// </param>
    /// <param name="allowDrops">
    ///     trueなら駒打ちも生成します。falseなら盤上の駒の移動だけです。
    /// </param>
    /// <returns>
    ///     自玉を王手にさらさない合法手の列。合法手がなければ空。
    /// </returns>
    /// <remarks>
    ///     通常移動・成り・駒打ちと、二歩・打ち歩詰めを扱います。
    ///     標準出力には書きません。
    ///     詳細はStep05-Guide.md。
    /// </remarks>
    public static IEnumerable<Move> Generate(Position position, bool allowDrops)
    {
        // TODO[Step05-01-00]-[00]: ■ 実装：完成済みの合法手生成を呼び、指し手の列を返す。（入口）
        //throw new NotImplementedException("Step05-01: Generate を実装してください。");
        return position.BorrowedLegalMoves(allowDrops);
    }

    /// <summary>駒の動きと進路から、移動先に届くかを判定する。</summary>
    /// <param name="position">
    ///     指す前の局面。BoardとHandsはコピーです。
    /// </param>
    /// <param name="piece">
    ///     移動する駒。種類と先後を持ちます。
    /// </param>
    /// <param name="from">
    ///     移動元のマス番号。0～80。
    /// </param>
    /// <param name="to">
    ///     移動先のマス番号。0～80。
    /// </param>
    /// <returns>
    ///     駒の動きと進路で届くならtrue。
    /// </returns>
    /// <remarks>
    ///     移動先の味方駒や、自玉が王手になるかは呼び出し側が調べます。
    ///     標準出力には書きません。
    ///     詳細はStep05-Guide.md。
    /// </remarks>
    public static bool CanReach(Position position, Piece piece, int from, int to)
    {
        // TODO[Step05-01-01-00]-[00]: ■ 実装：駒の動きと進路から、移動先に届くかを判定する。（任意の枝）
        // 借用中：この呼び出しを自作へ置き換えられます。
        return position.BorrowedCanReach(piece, from, to);
    }

    /// <summary>飛び道具の途中に障害物がないかを調べる。</summary>
    /// <param name="position">
    ///     指す前の局面。BoardとHandsはコピーです。
    /// </param>
    /// <param name="from">
    ///     移動元のマス番号。0～80。
    /// </param>
    /// <param name="to">
    ///     移動先のマス番号。0～80。
    /// </param>
    /// <param name="dx">
    ///     移動先の列－移動元の列。飛車か角か香車の進路です。
    /// </param>
    /// <param name="dy">
    ///     移動先の段－移動元の段。fromとtoは異なります。
    /// </param>
    /// <returns>
    ///     移動元と移動先の間に駒がなければtrue。
    /// </returns>
    /// <remarks>
    ///     両端のマスは調べません。移動先まで一直線という前提です。
    ///     標準出力には書きません。
    ///     詳細はStep05-Guide.md。
    /// </remarks>
    public static bool PathClear(Position position, int from, int to, int dx, int dy)
    {
        // TODO[Step05-01-01-01-00]-[00]: ■ 実装：飛び道具の途中に障害物がないかを調べる。（任意の枝）
        // 借用中：この呼び出しを自作へ置き換えられます。
        return position.BorrowedPathClear(from, to, dx, dy);
    }

    /// <summary>駒取り・成り・駒打ちを反映した次の局面を作る。</summary>
    /// <param name="position">
    ///     指す前の局面。BoardとHandsはコピーです。
    /// </param>
    /// <param name="move">
    ///     指す前の局面で生成された合法手。
    /// </param>
    /// <returns>
    ///     着手後の新しいPosition。手番が反転します。
    /// </returns>
    /// <remarks>
    ///     元の局面は変更しません。PartsとPly+1も引き継ぎます。
    ///     標準出力には書きません。
    ///     詳細はStep05-Guide.md。
    /// </remarks>
    public static Position Apply(Position position, Move move)
    {
        // TODO[Step05-01-02-00]-[00]: ■ 実装：駒取り・成り・駒打ちを反映した次の局面を作る。（任意の枝）
        // 借用中：この呼び出しを自作へ置き換えられます。
        return position.BorrowedApply(move);
    }

    /// <summary>指定した側の玉が王手かを判定する。</summary>
    /// <param name="position">
    ///     指す前の局面。BoardとHandsはコピーです。
    /// </param>
    /// <param name="side">
    ///     王手か調べる側。trueが先手、falseが後手。
    /// </param>
    /// <returns>
    ///     指定した側の玉が相手の駒に狙われていればtrue。
    /// </returns>
    /// <remarks>
    ///     盤には先後それぞれの玉がある前提です。
    ///     標準出力には書きません。
    ///     詳細はStep05-Guide.md。
    /// </remarks>
    public static bool InCheck(Position position, bool side)
    {
        // TODO[Step05-01-03-00]-[00]: ■ 実装：指定した側の玉が王手かを判定する。（任意の枝）
        // 借用中：この呼び出しを自作へ置き換えられます。
        return position.BorrowedInCheck(side);
    }

    /// <summary>指定した筋に手番側の歩があるかを調べる。</summary>
    /// <param name="position">
    ///     指す前の局面。BoardとHandsはコピーです。
    /// </param>
    /// <param name="file">
    ///     調べる筋。９筋が0、１筋が8です。
    /// </param>
    /// <returns>
    ///     手番側の成っていない歩がその筋にあればtrue。
    /// </returns>
    /// <remarks>
    ///     相手の歩、と金は数えません。
    ///     標準出力には書きません。
    ///     詳細はStep05-Guide.md。
    /// </remarks>
    public static bool PawnInFile(Position position, int file)
    {
        // TODO[Step05-01-04-00]-[00]: ■ 実装：指定した筋に手番側の歩があるかを調べる。（任意の枝）
        // 借用中：この呼び出しを自作へ置き換えられます。
        return position.BorrowedPawnInFile(file);
    }

    public static void Install(LessonParts parts)
    {
        parts.LegalMoves = Generate;
        parts.CanReach = CanReach;
        parts.PathClear = PathClear;
        parts.Apply = Apply;
        parts.InCheck = InCheck;
        parts.PawnInFile = PawnInFile;
    }
}
