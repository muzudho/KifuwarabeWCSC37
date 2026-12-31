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

public static class Step04
{
    /// <summary>SFENを完成済みの部品へ渡し、返された盤を受け取る。</summary>
    /// <param name="placement">
    ///     SFENの盤面部分だけ。例：4k4/9/9/9/9/9/9/9/4K4。
    /// </param>
    /// <param name="parts">
    ///     この起動で使う部品。返す局面にも引き継ぎます。
    /// </param>
    /// <returns>
    ///     新しいBoard。書式不正はFormatException。
    /// </returns>
    /// <remarks>
    ///     元の入力は変更しません。盤の配置だけを読みます。
    ///     標準出力には書きません。
    ///     詳細はStep04-Guide.md。
    /// </remarks>
    public static Board Read(string placement, LessonParts parts)
    {
        // TODO[Step04-01-00]-[00]: ■ 実装：SFENを完成済みの部品へ渡し、返された盤を受け取る。（入口）
        throw new NotImplementedException("Step04-01: Read を実装してください。");
    }

    /// <summary>数字１文字を空マス数へ変換する。</summary>
    /// <param name="digit">
    ///     空マス数の数字１文字。1～9だけ有効です。
    /// </param>
    /// <returns>
    ///     1～9の整数。それ以外はFormatException。
    /// </returns>
    /// <remarks>
    ///     例：文字の4を数の4へ変換します。
    ///     標準出力には書きません。
    ///     詳細はStep04-Guide.md。
    /// </remarks>
    public static int ReadEmptyCount(char digit)
    {
        // TODO[Step04-01-01-00]-[00]: ■ 実装：数字１文字を空マス数へ変換する。（任意の枝）
        // 借用中：この呼び出しを自作へ置き換えられます。
        return Borrowed.ReadEmptyCount(digit);
    }

    public static void Install(LessonParts parts)
    {
        parts.ReadBoard = placement => Read(placement, parts);
        parts.ReadEmptyCount = ReadEmptyCount;
    }
}
