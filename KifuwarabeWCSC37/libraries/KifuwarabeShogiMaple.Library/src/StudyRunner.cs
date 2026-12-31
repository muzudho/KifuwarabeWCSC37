using System.Globalization;

namespace KifuwarabeShogiMaple.Library;

/// <summary>教材の入出力を担当します。実装課題はLessonPartsに指定した部品です。</summary>
public static class StudyRunner
{
    public static void Run(int step, string[] args, LessonParts parts)
    {
        if (step == 4)
        {
            var board = parts.ReadBoard!(args.Length > 0 ? args[0] : "lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL");
            BoardText.Print(board);
            return;
        }
        if (step is 6 or 7) { RunSmallProtocol(step, parts); return; }
        if (step == 12) { parts.ProtocolRunner!(); return; }
        string command = args.Length > 0 ? args[0] : step == 8
            ? "sfen 4k4/9/9/9/9/9/9/9/4K4 b - 1 moves 5i4i 5a4a 4i5i 4a5a" : "startpos";
        var position = Position.FromCommand(Borrowed.SplitCommand(command), step is 8 or 11, parts);
        if (step == 8)
        {
            var history = position.RepetitionHistory;
            for (int i = 0; i < history.Count; i++)
            {
                var entry = history[i];
                int occurrence = history.Take(i + 1).Count(e => e.Key == entry.Key);
                string mover = entry.MoverBlack is null ? "start" : entry.MoverBlack.Value ? "black" : "white";
                Console.WriteLine($"{i}: occurrence={occurrence} mover={mover} check={entry.Check}");
            }
            return;
        }
        if (step == 11)
        {
            if (args.Length > 1) Position.Policy = AvoidPolicy.Load(args[1]);
            var move = position.BestMove();
            Console.WriteLine($"bestmove {move?.ToUsi() ?? "resign"}");
            Console.WriteLine($"depth={position.LastDepth} nodes={position.LastNodes} score={position.LastScore} timedOut={position.LastTimedOut}");
            return;
        }
        var moves = position.AllLegalMoves().ToArray();
        if (step == 9)
        {
            moves = position.PracticeCandidates(moves, BeginnerMoveOptions.All, false);
            Console.WriteLine($"legal={position.AllLegalMoves().Count()} candidates={moves.Length}");
        }
        if (step == 10)
        {
            var model = AvoidPolicy.Load(args.Length > 1 ? args[1] : Path.Combine(AppContext.BaseDirectory, "ExampleData", "sample-policy.json"));
            var probabilities = model.Probabilities(position, moves);
            var penalties = model.Penalties(position, moves);
            foreach (var move in moves)
                Console.WriteLine($"{move.ToUsi()} probability={probabilities[move].ToString("F6", CultureInfo.InvariantCulture)} penalty={penalties[move]}");
            return;
        }
        foreach (var move in moves) Console.WriteLine(move.ToUsi());
    }

    private static void RunSmallProtocol(int step, LessonParts parts)
    {
        var position = Position.Start(parts);
        while (Console.ReadLine() is { } line)
        {
            var words = Borrowed.SplitCommand(line);
            if (words.Length == 0) continue;
            switch (words[0])
            {
                case "usi": Console.WriteLine("id name Maple Library Study"); Console.WriteLine("usiok"); break;
                case "isready": Console.WriteLine("readyok"); break;
                case "usinewgame": position = Position.Start(parts); break;
                case "position": position = Position.FromCommand(words[1..], parts); break;
                case "go" when words.Length > 1 && words[1] == "mate": Console.WriteLine("checkmate notimplemented"); break;
                case "go":
                    var chosen = step == 6 ? parts.RandomChoose!(position) : new MaterialGainPolicy(position).ChooseMove();
                    Console.WriteLine($"bestmove {chosen}"); break;
                case "quit": return;
            }
        }
    }
}
