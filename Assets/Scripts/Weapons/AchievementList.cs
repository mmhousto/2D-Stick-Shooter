using System;
using System.Linq;

public class Achievement
{
    // Written to files, and later the name on Steam. Never change one.
    public string Id;
    public string Name;
    public string Text;
    // How often it has to happen
    public int Goal = 1;
}

// Every achievement of the game. What each of them unlocks is in AvatarParts.
public static class AchievementList
{
    public const float PACE_SECONDS = 300f;
    public const int TRAP_KILLS = 50, BOOM_KILLS = 5;

    // The names of the scenes, in the order of the story. Above the list, which needs it.
    private static readonly string[] LEVELS =
        { "Lab", "Quarantine", "Streets", "Subway", "CureFacility", "Harbor", "Maglev", "ExclusionZone", "Blockade", "GovernmentLab" };

    public static readonly Achievement[] All =
    {
        // One for each story level, see OfLevel
        New("lab", "Breakout", "Finish the Lab"),
        New("quarantine", "Discharged", "Finish Quarantine"),
        New("streets", "Eleven Blocks", "Finish the Streets"),
        New("subway", "Mind the Gap", "Finish the Subway"),
        New("cure-facility", "One Vial", "Finish the Cure Facility"),
        New("harbor", "High Tide", "Finish the Harbor"),
        New("maglev", "End of the Line", "Finish the Maglev"),
        New("exclusion-zone", "Ashes to Ashes", "Finish the Exclusion Zone"),
        New("blockade", "Friendly Fire", "Finish the Blockade"),
        New("government-lab", "It Does Not Get Up Again", "Finish the Government Lab"),

        // One for each relic in the story, see OfRelic
        New("relic-harbor", "Insert Coin", "Find the relic in the Harbor"),
        New("relic-maglev", "Now Showing", "Find the relic on the Maglev"),
        New("relic-exclusion-zone", "80 Percent", "Find the relic in the Exclusion Zone"),
        New("relic-blockade", "Blow Into It", "Find the relic in the Blockade"),
        New("relic-government-lab", "There Was Cake", "Find the relic in the Government Lab"),

        New("shotty-snipes", "Shotty Snipes", "Hold a Shotblaster and a Sniper Blaster"),
        New("pacifist", "Pacifist", "Beat the Subway lockdown without anybody shooting"),
        New("heavy-lifting", "Heavy Lifting", "Beat the Harbor lockdown without anybody shooting"),
        New("silence", "Silence!", "Mute yourself in the lobby"),
        New("no-bean-left-behind", "No Bean Left Behind", "Beat the whole story in one go, without anyone going down"),

        New("not-a-scratch", "Not a Scratch", "Finish a story level without losing health"),
        New("secret-keeper", "Secret Keeper", "Find everything there is in a story level"),
        New("all-notes", "Bookworm", "Read all notes and terminals on every story level", LEVELS.Length),
        New("99-pace", "99 Pace", "Finish a story level in under 5 minutes"),
        New("house-special", "House Special", "Let traps kill 50 zombies in one story level"),
        New("better-together", "Better Together", "Finish a story level in a team"),

        New("kills-100", "Square Destroyer I", "Eliminate 100 ZombSquares", 100),
        New("kills-1000", "Square Destroyer II", "Eliminate 1,000 ZombSquares", 1000),
        New("kills-10000", "Square Destroyer III", "Eliminate 10,000 ZombSquares", 10000),
        New("boss-buster", "Boss Buster", "Beat bosses", 10),
        New("big-boom", "Big Boom", "Kill 5 zombies with one explosion"),

        New("full-arsenal", "Full Arsenal", "Carry every blaster at once"),
        New("too-hot", "Too Hot to Handle", "Overheat both hands at the same time"),
        New("legendary", "Legendary", "Get a legendary weapon in Endless"),
        New("bunny-hop", "Bunny Hop", "Jump", 500),
        New("bullet-time", "Bullet Time", "Spend seconds in slow motion", 300),
        New("it-happens", "It Happens", "Go down for the first time"),

        New("endless-5", "Just Looking Around", "Clear 5 areas in one run of Endless"),
        New("endless-20", "Frequent Flyer", "Clear 20 areas in one run of Endless"),
        New("daily-dose", "Daily Dose", "Clear 5 areas in a daily run")
    };

    public static int StoryLength => LEVELS.Length;
    public static int NumberOf(string scene) => Array.IndexOf(LEVELS, scene);

    // Null for what is no story level
    public static string OfLevel(string scene)
    {
        int number = NumberOf(scene);
        return number < 0 ? null : All[number].Id;
    }

    // Null where there is none
    public static string OfRelic(string scene)
    {
        string id = "relic-" + OfLevel(scene);
        return Find(id) != null ? id : null;
    }

    // What the records remember a level under where everything was read. Null for what is no story level.
    public static string ReadIn(string scene) => OfLevel(scene) is string level ? "read-" + level : null;

    // Null for one that does not exist
    public static Achievement Find(string id) => All.FirstOrDefault(one => one.Id == id);

    private static Achievement New(string id, string name, string text, int goal = 1) => new Achievement { Id = id, Name = name, Text = text, Goal = goal };
}
