using System;

// The same run for everybody on one day. The number comes from the date, so nothing has to be sent.
public static class DailyRun
{
    private const int PURPOSE = 500;

    // The day is the same all over the world, it starts at midnight UTC. Written as 20261230, 0 is no day.
    public static int DayOf(DateTime utc) => utc.Year * 10000 + utc.Month * 100 + utc.Day;

    // Never 0, that is no run
    public static int SeedOf(int day) => new Dice(day, 0, PURPOSE).Range(1, int.MaxValue);

    public static string TextFor(int day) => $"{day / 10000:0000}-{day / 100 % 100:00}-{day % 100:00}";

    public static int HoursLeft(DateTime utc) => (int)Math.Ceiling((utc.Date.AddDays(1) - utc).TotalHours);
}

// The best runs of the player on this machine. Fields that are public, so they can be written to a file.
[Serializable]
public class EndlessRecords
{
    public const int MostSectors = 200;

    // Alone and in a team it is not the same game, so each has its own
    [Serializable]
    public class Board
    {
        // From the first area on
        public int most;
        // 0 without one
        public float fastestSector;
        public int bestDaily;
        // The newest daily run that was played, and how far it went
        public int day;
        public int mostOfDay;
        // For runs that started later, by the sectors they left out. These count from there.
        public int[] later = new int[0];
    }

    // How many were cleared, runs can start behind each of them
    public int sectors;
    public Board alone = new Board();
    public Board team = new Board();

    public Board Of(bool isTeam) => isTeam ? team : alone;

    // How many areas the best run like this one cleared
    public int Best(bool isTeam, int start, int day)
    {
        Board board = Of(isTeam);
        if (day > 0) return board.day == day ? board.mostOfDay : 0;
        int left = start / AreaPlanner.AreasInSector;
        return left == 0 ? board.most : left < board.later.Length ? board.later[left] : 0;
    }

    // Start: how many areas the run left out. Day: 0 for no daily run.
    public void AreaCleared(bool isTeam, int area, int start, int day)
    {
        int cleared = area - start, left = start / AreaPlanner.AreasInSector;
        if (cleared <= 0 || start < 0 || left > MostSectors) return;
        Board board = Of(isTeam);
        sectors = Math.Min(MostSectors, Math.Max(sectors, area / AreaPlanner.AreasInSector));
        if (left == 0) board.most = Math.Max(board.most, cleared);
        else
        {
            if (board.later.Length <= left) Array.Resize(ref board.later, left + 1);
            board.later[left] = Math.Max(board.later[left], cleared);
        }

        if (day <= 0) return;
        board.bestDaily = Math.Max(board.bestDaily, cleared);
        // One from yesterday that was saved and goes on does not take the place of today's
        if (day < board.day) return;
        board.mostOfDay = Math.Max(day == board.day ? board.mostOfDay : 0, cleared);
        board.day = day;
    }

    // True if it was the fastest
    public bool SectorCleared(bool isTeam, float seconds)
    {
        Board board = Of(isTeam);
        if (!(seconds > 0f) || (board.fastestSector > 0f && seconds >= board.fastestSector)) return false;
        board.fastestSector = seconds;
        return true;
    }

    // A file can be broken, or changed by somebody
    public void Repair()
    {
        sectors = Math.Max(0, Math.Min(MostSectors, sectors));
        alone = alone ?? new Board();
        team = team ?? new Board();
        foreach (Board board in new[] { alone, team })
        {
            board.later = board.later ?? new int[0];
            if (board.later.Length > MostSectors + 1) Array.Resize(ref board.later, MostSectors + 1);
            if (!(board.fastestSector > 0f) || float.IsInfinity(board.fastestSector)) board.fastestSector = 0f;
        }
    }
}
