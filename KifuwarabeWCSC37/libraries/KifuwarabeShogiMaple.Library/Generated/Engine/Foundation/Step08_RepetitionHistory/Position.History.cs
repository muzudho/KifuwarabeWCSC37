// Generated from Reference by Scripts/Update-BorrowedLessons.py.
namespace KifuwarabeShogiMaple.Library;

public sealed partial class Position
{
    public static Position FromCommand(string[] words, bool trackRepetitions, LessonParts? parts = null)
    {
        if (!trackRepetitions)
            return FromCommand(words, parts);

        var (state, cursor) = ReadCommandStart(words, parts);
        var history = new List<RepetitionEntry> { new(state.ResearchKey, null, false) };
        if (cursor < words.Length && words[cursor++] != "moves")
            throw new FormatException("Expected moves after the position.");
        for (; cursor < words.Length; cursor++)
        {
            bool mover = state.black;
            state = state.Apply(state.FindLegalMove(words[cursor]));
            history.Add(new(state.ResearchKey, mover, state.ResearchInCheck));
        }
        state.repetitionHistory = history;
        return state;
    }

    public string BorrowedResearchKey => (black ? "b:" : "w:") +
        string.Join(',', board.Select(p => (p.Black ? 1 : -1) * (int)p.Kind)) + ":" +
        string.Join(',', hands.Cast<int>());
    // USIで渡された局面履歴を保持する。着手候補から外す判断は Policy 側で行う。
    public sealed record RepetitionEntry(string Key, bool? MoverBlack, bool Check);
    private List<RepetitionEntry>? repetitionHistory;

    public IReadOnlyList<RepetitionEntry> RepetitionHistory => repetitionHistory is null
        ? Array.Empty<RepetitionEntry>() : repetitionHistory.AsReadOnly();

    // 次の局面を追加した時点で同一局面が４回にならないことを確かめる。
    public static bool BorrowedIsBeforeFourfold(IReadOnlyDictionary<string, int> history, string key,
        string? attackKey = null, string? replyKey = null) =>
        history.GetValueOrDefault(key) + (key == attackKey ? 1 : 0) + (key == replyKey ? 1 : 0) < 3;
}
