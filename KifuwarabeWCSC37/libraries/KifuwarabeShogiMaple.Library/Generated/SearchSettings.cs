namespace KifuwarabeShogiMaple.Library;

public sealed record SearchSettings(int Milliseconds = 200, bool ImmediateMateFirstPass = false, bool AvoidImmediateMateOnTimeout = false, bool AvoidPerpetualCheckLoss = false, bool ScoreQuietFourfoldRepetition = false, bool ReviewBishopExchange = false, bool CheckForcedMateInThree = false, bool CheckTwoReplyMateInThree = false, BeginnerMoveOptions Beginner = default, bool CheckThreeReplyMateInThree = false, bool CheckMateInThreeWithHistory = false, bool CheckFourReplyMateInThree = false, bool ScoreNonPerpetualFourfoldRepetition = false);
