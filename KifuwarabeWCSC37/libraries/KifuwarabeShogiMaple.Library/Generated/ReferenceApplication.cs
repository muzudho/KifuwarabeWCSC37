// Generated from Reference by Scripts/Update-BorrowedLessons.py.
namespace KifuwarabeShogiMaple.Library;

using System.Globalization;

public static class ReferenceApplication
{
    public static void Run(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        if (DevelopmentCommands.TryRun(args))
        {
            return;
        }

        UsiProtocol.Run();
    }
}
