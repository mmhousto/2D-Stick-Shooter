using System.Collections.Generic;
using UnityEngine;

// Follows a run for the records of the player on this machine. Written down with each cleared area, so nothing is lost when somebody leaves.
public class EndlessScore
{
    private readonly int start, day;
    private readonly bool counts;
    // Before this run, alone and in a team
    private readonly int bestAlone, bestInTeam;
    private int area;
    private int reported;
    private bool isTeam;
    // The first area of the sector that is timed, 0 while there is none
    private int sectorFrom;
    private float sectorSeconds;

    // Counts: false while testing
    public EndlessScore(int start, int day, bool counts)
    {
        this.start = start;
        this.day = day;
        this.counts = counts;
        area = reported = start;
        bestAlone = EndlessStart.Records.Best(false, start, day);
        bestInTeam = EndlessStart.Records.Best(true, start, day);
    }

    public void Save(EndlessSave into)
    {
        into.sectorFrom = sectorFrom;
        into.sectorSeconds = sectorSeconds;
    }

    public void Load(EndlessSave from)
    {
        area = reported = from.area;
        sectorFrom = from.sectorFrom;
        sectorSeconds = from.sectorSeconds;
    }

    private int Best => isTeam ? bestInTeam : bestAlone;

    // Call it in each frame. Returns what to tell about an area that was just cleared, mostly nothing.
    public string Follow(int nowIn, bool isCleared, int players)
    {
        // Still one after the others have left
        if (players > 1) isTeam = true;
        // Real time, without the pauses
        if (!GameTime.IsFrozen) sectorSeconds += Mathf.Min(Time.unscaledDeltaTime, Time.maximumDeltaTime);
        if (nowIn != area && !isCleared)
        {
            area = nowIn;
            if ((area - 1) % AreaPlanner.AreasInSector == 0)
            {
                sectorFrom = area;
                sectorSeconds = 0f;
            }
        }
        if (!isCleared || nowIn <= reported) return "";

        reported = nowIn;
        if (!counts) return "";
        EndlessStart.Records.AreaCleared(isTeam, nowIn, start, day);
        Achievements.ClearAreas(nowIn - start, day > 0);
        // Only once, not with every area after that
        string news = Best > 0 && nowIn - start == Best + 1 ? $"\nA new record: {nowIn - start} {(nowIn - start == 1 ? "area" : "areas")}!" : "";
        // Not when only a part of it was played
        if (AreaPlanner.IsBossArea(nowIn) && sectorFrom > 0 && sectorFrom == nowIn - AreaPlanner.AreasInSector + 1)
        {
            bool isFastest = EndlessStart.Records.SectorCleared(isTeam, sectorSeconds);
            news += $"\nFive areas in {LevelStats.TextFor(sectorSeconds)}{(isFastest ? ", your fastest" : "")}.";
            sectorFrom = 0;
        }
        EndlessStart.SaveRecords();
        return news;
    }

    // For the Game Over screen
    public List<(string, string)> Results(int cleared)
    {
        List<(string, string)> lines = new List<(string, string)> { ("Areas cleared", cleared.ToString()) };
        if (counts) lines.Add((day > 0 ? "Your best today" : "Your best", cleared > Best ? "New record" : Best.ToString()));
        if (start > 0) lines.Add(("Started in area", (start + 1).ToString()));
        if (day > 0) lines.Add(("Daily run", DailyRun.TextFor(day)));
        return lines;
    }
}
