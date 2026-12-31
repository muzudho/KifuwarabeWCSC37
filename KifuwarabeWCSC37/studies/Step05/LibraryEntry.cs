using KifuwarabeShogiMaple.Library;

internal static class StudyEntry
{
    public static void Run(string[] args)
    {
        var parts = new LessonParts();
        MapleStudies.Step04.Install(parts);
        MapleStudies.Step05.Install(parts);
        StudyRunner.Run(5, args, parts);
    }
}
