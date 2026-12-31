using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

// How a level went, for every player and for the team. The server counts in coop and sends it to everybody at the end.
public class LevelStats
{
    // Kills by gas and the like, which belong to no player
    public const ulong NOBODY = ulong.MaxValue;
    public const int MAX_NAME = 16;

    public class Player
    {
        public ulong Id;
        public string Name;
        public int Kills;
        public int Deaths;
    }

    private readonly List<Player> players = new List<Player>();

    public float Seconds;

    // In the order they joined. Players who left stay, their kills still count.
    public IReadOnlyList<Player> Players => players;
    public bool IsTeam => players.Count(p => p.Id != NOBODY) > 1;
    public int Kills => players.Sum(p => p.Kills);
    public int Deaths => players.Sum(p => p.Deaths);
    public int KillsOf(ulong id) => players.Find(p => p.Id == id)?.Kills ?? 0;
    public int DeathsOf(ulong id) => players.Find(p => p.Id == id)?.Deaths ?? 0;

    public void CountKill(ulong id) => Find(id).Kills++;
    public void CountDeath(ulong id) => Find(id).Deaths++;

    public void Save(EndlessSave into)
    {
        into.seconds = Seconds;
        into.kills = players.Where(p => p.Id != NOBODY).Sum(p => p.Kills);
        into.trapKills = players.Where(p => p.Id == NOBODY).Sum(p => p.Kills);
        into.deaths = Deaths;
    }

    // Of somebody who plays alone
    public void Load(EndlessSave from)
    {
        Seconds = from.seconds;
        Find(0).Kills = from.kills;
        Find(0).Deaths = from.deaths;
        if (from.trapKills > 0) Find(NOBODY).Kills = from.trapKills;
    }

    // The name comes from another machine, so it is cleaned here
    public void Name(ulong id, string name)
    {
        Player player = Find(id);
        string clean = CleanName(name);
        if (clean != "") player.Name = clean;
    }

    public string NameOf(ulong id) => Find(id).Name;

    // As the server sent it
    public void Add(ulong id, string name, int kills, int deaths)
    {
        Name(id, name);
        Player player = Find(id);
        player.Kills = kills;
        player.Deaths = deaths;
    }

    private Player Find(ulong id)
    {
        Player player = players.Find(p => p.Id == id);
        if (player != null) return player;

        player = new Player { Id = id, Name = id == NOBODY ? "Traps" : $"Player {id + 1}" };
        // Always below the players
        int end = players.FindIndex(p => p.Id == NOBODY);
        players.Insert(end < 0 ? players.Count : end, player);
        return player;
    }

    // Unity names look like Zombie#1234. Without the number, and without anything that changes how the text looks.
    public static string CleanName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";
        int number = name.LastIndexOf('#');
        if (number > 0) name = name.Substring(0, number);

        StringBuilder clean = new StringBuilder();
        foreach (char letter in name)
        {
            UnicodeCategory kind = char.GetUnicodeCategory(letter);
            bool isHidden = kind == UnicodeCategory.Control || kind == UnicodeCategory.Format || kind == UnicodeCategory.Surrogate
                || kind == UnicodeCategory.LineSeparator || kind == UnicodeCategory.ParagraphSeparator;
            if (!isHidden && letter != '<' && letter != '>') clean.Append(letter);
        }
        string result = clean.ToString().Trim();
        return result.Length <= MAX_NAME ? result : result.Substring(0, MAX_NAME).Trim();
    }

    // 4:07, or 1:04:07
    public string Time
    {
        get
        {
            return TextFor(Seconds);
        }
    }

    public static string TextFor(float time)
    {
        int seconds = (int)time;
        return seconds < 3600
            ? $"{seconds / 60}:{seconds % 60:00}"
            : $"{seconds / 3600}:{seconds / 60 % 60:00}:{seconds % 60:00}";
    }
}
