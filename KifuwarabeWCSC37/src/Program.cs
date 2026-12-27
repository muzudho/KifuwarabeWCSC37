// Step01
//new ResignUsiProgram().Run();

// Step02
//BoardText.Print(new Board());

// Step03
//BoardText.Print(InitialBoard.Create());

// Step04
//string placement = args.Length == 0
//    ? "4k4/9/9/9/4P4/9/9/9/4K4"
//    : args[0].Split(' ')[0];
//BoardText.Print(SfenBoard.Read(placement));

// Step05
var words = args.Length == 0 ? new[] { "startpos" } : args[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
var position = Position.FromCommand(words);
foreach (var move in position.AllLegalMoves())
    Console.WriteLine(move.ToUsi());
