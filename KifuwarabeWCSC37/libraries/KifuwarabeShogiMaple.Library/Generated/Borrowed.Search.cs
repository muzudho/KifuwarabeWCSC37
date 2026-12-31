namespace KifuwarabeShogiMaple.Library;
public static partial class Borrowed
{
    public static Move? Search(Position position, SearchSettings settings) => position.BorrowedBestMove(settings.Milliseconds, settings.ImmediateMateFirstPass, settings.AvoidImmediateMateOnTimeout, settings.AvoidPerpetualCheckLoss, settings.ScoreQuietFourfoldRepetition, settings.ReviewBishopExchange, settings.CheckForcedMateInThree, settings.CheckTwoReplyMateInThree, settings.Beginner, settings.CheckThreeReplyMateInThree, settings.CheckMateInThreeWithHistory, settings.CheckFourReplyMateInThree, settings.ScoreNonPerpetualFourfoldRepetition);
}
