// How a level went for the whole team. The server counts in coop and sends it to everybody at the end.
public struct LevelStats
{
    public float Seconds;
    public int Kills;
    public int Deaths;

    // 4:07, or 1:04:07
    public string Time
    {
        get
        {
            int seconds = (int)Seconds;
            return seconds < 3600
                ? $"{seconds / 60}:{seconds % 60:00}"
                : $"{seconds / 3600}:{seconds / 60 % 60:00}:{seconds % 60:00}";
        }
    }
}
