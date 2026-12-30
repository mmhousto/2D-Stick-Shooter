using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

// Runs Endless: rooms to explore, a lockdown, a safe room, and again, until everybody is down.
// The server decides what happens and sends one number for the whole run. Every machine builds the same rooms from it (AreaPlanner),
// so nothing about the rooms has to be sent. Who is in them comes from EndlessRun, only on the server.
public partial class EndlessDirector : NetworkBehaviour
{
    private const float LOST_CHECK_SECONDS = 1f;
    private const float TIP_SECONDS = 7f;
    private const float LEVEL_UP_SECONDS = 4f;
    private const int GROUP_SIZE = 5;
    // Of a safe room
    private const int MOST_DOORS = 3;
    // Room for four lines
    private static readonly Vector2 PANEL_SIZE = new Vector2(640f, 180f);
    private const int OFFERS = 4;
    // Not for a machine that never answers
    private const float MOST_SECONDS_TO_WAIT = 20f;
    // Zombies come in at least this far from a player, where the room allows it
    private const float CLOSEST = 4f;
    // Nothing a player has does more with one shot
    private const int MOST_DAMAGE = 500;

    // Own dice for each of them, see Dice
    private enum Purpose { Offers = 300, Shop = 400, Room = 1000, Chest = 2000 }
    // So each chest has other dice for each of them
    private const int MOST_PLAYERS = 100;
    // Only one of ten shots explodes, so there is some time between two, also with both hands
    private const float SECONDS_BETWEEN_BLASTS = 0.25f;
    // From the player who shot. Bullets do not live longer than that.
    private const float FARTHEST_BLAST = 80f;
    // Below this part of the health a careful lockdown has failed. It is not asked for from somebody who is almost there.
    private const float CAREFUL = 0.5f, HEALTHY = 0.75f;

    public enum ChallengeState { Running, Done, Failed }

    public enum Phase
    {
        Explore,
        // Somebody used the terminal, the door shuts in a moment
        Warning,
        Lockdown,
        // The doors to the safe room are open. The next area is built behind it.
        Cleared
    }

    // All that the server has to tell. Kind and new enemy are places in the lists of the rules, or -1.
    public struct Status : INetworkSerializeByMemcpy
    {
        // 0 until the server is there
        public int Seed;
        public int Area;
        public Phase Phase;
        // The gate to the next area
        public int IsOpen;
        public int Wave;
        public int Waves;
        public int Left;
        public int Seconds;
        public int Kind;
        public int NewEnemy;
        // All that was earned in this run. Everybody gets it, and each player spends it for themselves.
        public int Scrap;
        // Which door of each mantrap is open, see PlaceOf
        public int Mantraps;
        // Each one is a point for everybody
        public int Relics;
        // A place in the list of the rules, or -1. Of the next area as soon as the way there is open.
        public int Twist;
        // The extra of this lockdown. The seconds are only for a quick one.
        public Challenge Challenge;
        public ChallengeState ChallengeState;
        public int ChallengeSeconds;
        // How often the team has chosen between two doors, and which one it was: a bit for each, 0 for the first door
        public int Choices;
        public ulong Ways;
        // Behind the two doors of this area, like Twist
        public int FirstTwist;
        public int SecondTwist;
        // Where the first sector is. Always 0, but while testing.
        public int FirstLook;
        // How many areas the run left out
        public int Start;
        // Of a daily run, see DailyRun. 0 for any other.
        public int Day;
        // 1 while something is tried out, that is nothing for the records
        public int IsTest;
    }

    private class Placed
    {
        public int Area;
        public PlannedRoom Plan;
        public EndlessRoom Room;
        // Of a safe room, one for each door. Only used by the server or a solo player.
        public readonly Mantrap[] Mantraps = new Mantrap[MOST_DOORS];
    }

    public static EndlessDirector Instance { get; private set; }

    public EndlessRules rules;
    [Tooltip("Made by ZombSquare > Build Endless Rooms")]
    public EndlessRooms rooms;

    // Without those the run left out
    private int ClearedHere => Mathf.Max(0, AreasCleared - Current.Start);

    // Area 0 is the safe room everybody starts in, nothing was cleared there
    private static readonly Status START = new Status { Phase = Phase.Cleared, Kind = -1, NewEnemy = -1, Twist = -1, FirstTwist = -1, SecondTwist = -1 };
    private readonly NetworkVariable<Status> status = new NetworkVariable<Status>(START);
    private Status soloStatus = START;

    // On every peer
    private List<RoomShape> shapes;
    private AreaPlanner planner;
    private readonly List<PlannedArea> plans = new List<PlannedArea>();
    private readonly List<Placed> placed = new List<Placed>();
    private readonly List<Placed> toBuild = new List<Placed>();
    private (int area, bool isLocked, int choices) arrangedFor = (-1, false, 0);
    private bool needsNavMesh;
    private int reportedArea;
    private Status shown = START;
    private LockdownAlarm alarm;
    private HudPanel panel;
    private string shownText;
    private int tipShownIn;
    private int shownLevel;
    private bool hasArrived;
    private EndlessScore score;
    // About the area that was just cleared
    private string news = "";

    // Of the player on this machine
    private readonly EndlessUpgrades own = new EndlessUpgrades();
    private readonly List<UpgradeKind> offers = new List<UpgradeKind>();
    private Dice offerDice;
    private EndlessPurse ownPurse;
    // The last shop they bought the weapon of
    private int boughtIn = -1;

    // Only used by the server or a solo player
    private EndlessRun run;
    private readonly Dictionary<ulong, EndlessUpgrades> upgrades = new Dictionary<ulong, EndlessUpgrades>();
    private readonly Dictionary<ulong, EndlessPurse> purses = new Dictionary<ulong, EndlessPurse>();
    private readonly Dictionary<ulong, EndlessArsenal> arsenals = new Dictionary<ulong, EndlessArsenal>();
    private readonly Dictionary<ulong, float> nextBlast = new Dictionary<ulong, float>();
    // By number, what each drop on the floor is worth
    private readonly Dictionary<int, int> scrapAround = new Dictionary<int, int>();
    private int drops;
    private float scrapOwed;
    private readonly Dictionary<ulong, int> builtBy = new Dictionary<ulong, int>();
    private readonly List<EnemyAI> toSpawn = new List<EnemyAI>();
    private List<Wave> waves;
    private int waveIndex;
    private BossSquare boss;
    private float challengeEnds;
    // Until the door shuts, or the next wave
    private float countdown;
    private float untilNext;
    private float nextLostCheck;
    private float clearedAt;
    private float side;
    private int spawned;

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;
    private bool HasControl => IsCoop ? IsSpawned && IsServer : true;
    private Status Current => IsCoop ? status.Value : soloStatus;

    public int AreasCleared => Current.Phase == Phase.Cleared ? Current.Area : Mathf.Max(0, Current.Area - 1);

    private void Awake()
    {
        Instance = this;
        ownPurse = new EndlessPurse(rules.scrap);
        RunProgress.IsEndless = true;
        // For the messages, story levels have one of their own
        gameObject.AddComponent<ObjectiveDisplay>();

        if (rooms == null || rooms.rooms.Length == 0)
        {
            Debug.LogError("Endless has no rooms yet. Run ZombSquare > Build Endless Rooms.");
            enabled = false;
            return;
        }
        if (rooms.chest == null || rooms.relic == null) Debug.LogError("Endless has no chests yet. Run ZombSquare > Build Endless Rooms.");
        shapes = rooms.rooms.Select(room => room.Shape()).ToList();
        GoOn();
        if (saved == null) plans.Add(AreaPlanner.Start(shapes));
        BuildStart();
    }

    // The first safe room is the same in each run, but one that goes on has its own. It is there before anybody needs a place to stand.
    private void BuildStart()
    {
        int area = Current.Area;
        Placed start = new Placed { Area = area, Plan = saved != null ? PlanOf(area).Safe : plans[0].Safe };
        Build(start);
        Transform[] spawnPoints = FindFirstObjectByType<NetworkGameManager>().spawnPoints;
        for (int i = 0; i < spawnPoints.Length; i++)
            spawnPoints[i].position = start.Room.InWorld(start.Room.players[i % start.Room.players.Length]);
    }

    private void Start()
    {
        shownLevel = RunProgress.Level;
    }

    public override void OnDestroy()
    {
        if (Instance == this) Instance = null;
        base.OnDestroy();
    }

    private void Update()
    {
        if (HasControl) Direct();
        if (Current.Seed != 0)
        {
            if (!hasArrived) Arrive();
            news = score.Follow(Current.Area, Current.Phase == Phase.Cleared, Health.Players.Count);
            Arrange();
            Report();
        }
        ShowChanges();
        BringInside();
        ShowPanel();
        ShowLevelUp();
    }

    // On every machine, as soon as it knows which run this is
    private void Arrive()
    {
        hasArrived = true;
        Status now = Current;
        score = new EndlessScore(now.Start, now.Day, now.IsTest == 0);
        if (saved != null)
        {
            score.Load(saved);
            ObjectiveDisplay.ShowMessage($"AREA {now.Area} CLEARED\nYour run goes on from here.", TIP_SECONDS);
            return;
        }

        // The room everybody is in was built before that was known
        firstRoom = placed[0].Area = now.Start;
        RunProgress.StartLater(now.Start);
        shownLevel = RunProgress.Level;
        if (now.Start > 0) ObjectiveDisplay.ShowMessage($"START IN AREA {now.Start + 1}\nYou have {Scrap} scrap and {Points} points. Spend them at the terminal.", TIP_SECONDS);
        else if (now.Day > 0) ObjectiveDisplay.ShowMessage("DAILY RUN\nThe same rooms, chests and shops for everybody today.", TIP_SECONDS);
    }

    // Only in the editor, nothing in it counts
    public bool IsTest => Current.IsTest != 0;

    // For the Game Over screen
    public List<(string, string)> Results => score != null ? score.Results(ClearedHere) : new List<(string, string)>();

    // Whether the lockdown of an area is behind the team
    public bool IsOver(int area) => area <= AreasCleared;

    // The rooms of an area without light, see FuseBox. Not the lockdown.
    public static bool IsDark(Vector2 position)
    {
        EndlessDirector director = Instance;
        if (director == null || !(director.TwistOf(director.Current)?.isDark ?? false)) return false;
        Status now = director.Current;
        int area = now.Phase == Phase.Cleared ? now.Area + 1 : now.Area;
        foreach (Placed one in director.placed)
            if (one.Area == area && one.Room.kind == RoomKind.Explore && one.Room.Area.Contains(position)) return true;
        return false;
    }

    // Null without one
    private AreaTwist TwistOf(Status now) => TwistAt(now.Twist);

    private AreaTwist TwistAt(int twist) => twist >= 0 && twist < rules.waves.twists.Length ? rules.waves.twists[twist] : null;

    private float ScrapFactor(Status now) => TwistOf(now)?.scrap ?? 1f;

    private bool HasBoss(int area) => Current.Seed != 0 && area > 0 && PlanOf(area).HasBoss && rules.bosses.Length > 0;

    private BossSquare BossOf(int area) => rules.bosses[(area / AreaPlanner.AreasInSector - 1) % rules.bosses.Length];

    private int ScrapFor(Status now) => Mathf.RoundToInt(rules.scrap.ForArea(now.Area) * ScrapFactor(now) * (HasBoss(now.Area) ? rules.scrapForBoss : 1)
        * (PlanOf(now.Area).Extra == WayExtra.MoreScrap || PlanOf(now.Area).Extra == WayExtra.Both ? rules.scrapBehindDoor : 1));

    // ---- What happens: server or solo

    private void Direct()
    {
        // Nobody is here yet, or it is over
        if (EnemyPool.instance == null || !Health.Players.Any(player => !player.IsDead)) return;
        if (run == null)
        {
            // The rest has to know the run first
            Begin();
            return;
        }

        Status now = Current;
        switch (now.Phase)
        {
            case Phase.Warning:
                countdown -= Time.deltaTime;
                now.Seconds = Mathf.Max(0, Mathf.CeilToInt(countdown));
                if (countdown <= 0f) ShutDoor(ref now);
                break;
            case Phase.Lockdown:
                RunLockdown(ref now);
                break;
            case Phase.Cleared:
                if (now.IsOpen == 0 && IsNextAreaReady(now)) OpenGate(ref now);
                else if (now.IsOpen != 0 && IsSomebodyBehind(now)) Enter(ref now);
                break;
        }
        RunMantraps(ref now);
        Tell(now);
    }

    // Only writes what changed, or it would be sent every time
    private void Tell(Status now)
    {
        if (now.Equals(Current)) return;
        if (IsCoop) status.Value = now;
        else soloStatus = now;
    }

    private void Begin()
    {
        if (saved != null)
        {
            run = new EndlessRun(rules.waves, rules.enemies.Select(enemy => enemy.wave), saved.seed);
            RestoreBooks();
            clearedAt = Time.time;
            return;
        }

        int day = EndlessStart.IsDaily ? EndlessStart.Today : 0;
        int seed = rules.sameRun != 0 ? rules.sameRun : day > 0 ? DailyRun.SeedOf(day) : Random.Range(1, int.MaxValue);
        Debug.Log($"Endless run {seed}. Set Same Run in the Endless rules to this to play it again.");
        run = new EndlessRun(rules.waves, rules.enemies.Select(enemy => enemy.wave), seed);
        clearedAt = Time.time;
        Status now = Current;
        now.Seed = seed;
        // Everybody else gets it from here, so only the host needs to set it
        now.FirstLook = LookToTest();
        now.IsTest = rules.sameRun != 0 || now.FirstLook != 0 ? 1 : 0;
        // Not the usual one, so it does not count for that day
        now.Day = now.IsTest != 0 ? 0 : day;
        now.Start = now.Area = EndlessStart.LeftOut;
        now.Scrap = rules.scrap.perSkippedArea * now.Start;
        Tell(now);
    }

    // Set in ZombSquare > Endless Test Settings. Only in the editor, no build can start anywhere else than all others.
#if UNITY_EDITOR
    public const string TEST_LOOK = "ZombSquare.EndlessTestLook";

    private int LookToTest()
    {
        string wanted = UnityEditor.SessionState.GetString(TEST_LOOK, "");
        if (wanted == "") return 0;
        int look = AreaPlanner.LooksOf(shapes).IndexOf(wanted);
        if (look < 0) Debug.LogWarning($"There are no rooms for {wanted} yet, so the run starts as usual. Run ZombSquare > Build Endless Rooms.");
        else Debug.Log($"Test: this run starts in {wanted}, see ZombSquare > Endless Test Settings.");
        return Mathf.Max(0, look);
    }
#else
    private int LookToTest() => 0;
#endif

    // At most two safe rooms are there at once, one after the other. Two bits for each of their mantraps.
    private static int PlaceOf(int area, int door) => (area % 2 * MOST_DOORS + door) * 2;

    private static Mantrap.Door OpenDoor(Status now, int area, int door) => (Mantrap.Door)(now.Mantraps >> PlaceOf(area, door) & 3);

    private void RunMantraps(ref Status now)
    {
        now.Mantraps = 0;
        foreach (Placed one in placed)
        {
            if (one.Room.kind != RoomKind.Safe) continue;
            for (int door = 0; door < one.Room.doors.Length; door++)
            {
                if (!one.Room.HasMantrap(door) || !IsWayOpen(now, one, door)) continue;
                Vector2 outer = one.Room.GateAt(door);
                Mantrap trap = one.Mantraps[door] = one.Mantraps[door] ?? new Mantrap(one.Room.InnerGateAt(door).x, outer.x, outer.y);
                Mantrap.Door before = trap.Open;
                Mantrap.Door open = trap.Step(Health.Players.Where(player => !player.IsDead).Select(player => (player.transform.position.x, player.transform.position.y)), Time.deltaTime);
                if (before == Mantrap.Door.Outer && open != before) ClearDoorway(outer, one.Room.doors[door].place.side);
                now.Mantraps |= (int)open << PlaceOf(one.Area, door);
            }
        }
    }

    // In the east once the next area is there, in the west once the lockdown in front of it is over
    private bool IsWayOpen(Status now, Placed safe, int door)
    {
        bool isEast = safe.Room.doors[door].place.side == Side.East;
        if (safe.Area > now.Area || (safe.Area == now.Area && now.Phase != Phase.Cleared)) return false;
        // Nothing is behind the one everybody starts in
        if (!isEast) return safe.Area > firstRoom;
        return (safe.Area < now.Area || now.IsOpen != 0) && !IsOtherWay(safe.Area, door);
    }

    // ---- Two doors at the end of a sector

    private List<WayOut> WaysOutOf(int area) => PlanOf(area).Ways;

    // Whether the way into an area is decided, only then anybody knows its rooms
    private bool IsKnown(int area) => area <= 1 || WaysOutOf(area - 1).Count == 0 || Current.Choices > AreaPlanner.ChoiceBefore(area);

    // The choice that leads into an area, one bit for each. They start again after so many that nothing of the first ones is left.
    private static ulong BitFor(int area) => 1ul << (AreaPlanner.ChoiceBefore(area) % 64);

    private int WayInto(int area) => AreaPlanner.ChoiceBefore(area) >= 0 && (Current.Ways & BitFor(area)) != 0 ? 1 : 0;

    // The door the team did not choose
    private bool IsOtherWay(int area, int door) => WaysOutOf(area).Count > 0 && (!IsKnown(area + 1) || WaysOutOf(area)[WayInto(area + 1)].Door != door);

    // Which of the two of this area it stands at, or -1
    private int IndexOf(EndlessWay way)
    {
        if (Current.Seed == 0 || Current.Phase != Phase.Cleared || Current.Area == 0) return -1;
        EndlessRoom safe = RoomOf(Current.Area, PlanOf(Current.Area).Safe);
        return safe == null || way.GetComponentInParent<EndlessRoom>() != safe ? -1 : WaysOutOf(Current.Area).FindIndex(one => one.Door == way.door);
    }

    public bool CanChoose(EndlessWay way) => IndexOf(way) >= 0 && !IsKnown(Current.Area + 1);

    // Any player can ask for it, also from another machine. Only the first one counts.
    public void Choose(EndlessWay way)
    {
        if (!HasControl || !CanChoose(way)) return;
        int index = IndexOf(way);
        Status now = Current;
        int next = now.Area + 1;
        now.Ways = index == 1 ? now.Ways | BitFor(next) : now.Ways & ~BitFor(next);
        now.Choices = AreaPlanner.ChoiceBefore(next) + 1;
        run.ChooseTwist(next, index == 1 ? now.SecondTwist : now.FirstTwist);
        // The rooms are only built now
        clearedAt = Time.time;
        Tell(now);
    }

    public EndlessWay.State StateOf(EndlessWay way)
    {
        return CanChoose(way) ? EndlessWay.State.Waiting : IsOtherWay(Current.Area, way.door) ? EndlessWay.State.Shut : EndlessWay.State.Open;
    }

    // Empty while there is nothing to choose
    public string TextOn(EndlessWay way)
    {
        int index = IndexOf(way);
        if (index < 0) return "";
        WayOut one = WaysOutOf(Current.Area)[index];
        AreaTwist twist = TwistAt(index == 1 ? Current.SecondTwist : Current.FirstTwist);
        return $"{TitleOf(one.Look)}\n{(twist != null ? $"{twist.name}, scrap x{Number(twist.scrap)}" : "Nothing unusual")}\n{TextFor(one.Extra)}";
    }

    private string TitleOf(string look) => rules.looks.FirstOrDefault(one => one.look == look)?.title ?? look.ToUpperInvariant();

    private string TextFor(WayExtra extra)
    {
        switch (extra)
        {
            case WayExtra.BetterChest: return "A better chest";
            case WayExtra.MoreScrap: return $"Scrap x{rules.scrapBehindDoor} for clearing it";
            case WayExtra.Both: return $"A better chest, scrap x{rules.scrapBehindDoor}";
            case WayExtra.Supplies: return "More ammo and health";
            default: return "";
        }
    }

    // The door only waits for players. Zombies in it are put back in front of it, or they would be stuck in there.
    private static void ClearDoorway(Vector2 door, Side side)
    {
        float outwards = side == Side.East ? 1f : -1f;
        foreach (EnemyAI enemy in EnemyPool.instance.Active)
        {
            Vector2 position = enemy.transform.position;
            if (Mathf.Abs(position.x - door.x) < 1.1f && Mathf.Abs(position.y - door.y) < 2f)
                enemy.agent.Warp(new Vector3(door.x + outwards * 1.6f, position.y, enemy.transform.position.z));
        }
    }

    // On all machines, or somebody would run into a room that is not there
    private bool IsNextAreaReady(Status now)
    {
        if (reportedArea <= now.Area) return false;
        if (!IsCoop || Time.time - clearedAt > MOST_SECONDS_TO_WAIT) return true;
        return NetworkManager.ConnectedClientsIds.All(client => client == NetworkManager.LocalClientId
            || (builtBy.TryGetValue(client, out int area) && area > now.Area));
    }

    private void OpenGate(ref Status now)
    {
        now.IsOpen = 1;
        int area = now.Area + 1;
        EnemyPool.instance.healthScale = run.HealthIn(area);
        now.Twist = run.TwistIn(area);

        List<Placed> explore = PlanOf(area).Explore.Select(plan => placed.First(p => p.Plan == plan)).ToList();
        List<int>[] zombies = run.Rooms(area, explore.Count);
        for (int i = 0; i < explore.Count; i++) AddEncounter(explore[i].Room, zombies[i]);
        AddSleepers(explore.SelectMany(e => e.Room.sleepers), area);
    }

    // Where only some types come, those who sleep are one of them, too
    private void AddSleepers(IEnumerable<SleepingZombie> sleepers, int area)
    {
        int type = run.SleeperIn(area);
        foreach (SleepingZombie sleeper in sleepers) sleeper.enemy = rules.enemies[type].prefab;
    }

    private void AddEncounter(EndlessRoom room, List<int> zombies)
    {
        List<Vector3> places = room.enemies.OrderBy(place => Random.value).ToList();
        GameObject holder = new GameObject("Encounter");
        holder.transform.SetParent(room.transform, false);
        Encounter encounter = holder.AddComponent<Encounter>();
        encounter.room = room.Inside;
        encounter.mostAround = rules.mostAlive;
        encounter.spawns = zombies.Select((enemy, i) => new Encounter.Spawn
        {
            position = room.InWorld(places[i % places.Count]),
            enemy = rules.enemies[enemy].prefab
        }).ToArray();
    }

    private bool IsSomebodyBehind(Status now)
    {
        float border = RoomOf(now.Area, PlanOf(now.Area).Safe).Area.xMax;
        return Health.Players.Any(player => !player.IsDead && player.transform.position.x > border);
    }

    private void Enter(ref Status now)
    {
        // From here on it can be lost again. Another run may be saved there, that one stays.
        if (saved != null) EndlessStart.DeleteSavedRun();
        saved = null;
        openedChests.Clear();
        now.Area++;
        now.Phase = Phase.Explore;
        now.IsOpen = 0;
        now.NewEnemy = run.NewIn(now.Area);
        now.Challenge = Challenge.None;
    }

    public bool CanStartLockdown(EndlessTerminal terminal) => Current.Phase == Phase.Explore && RoomOf(terminal) != null;

    // Null unless it is the one of this area
    private EndlessRoom RoomOf(EndlessTerminal terminal)
    {
        EndlessRoom room = LockdownRoom;
        return room != null && terminal.GetComponentInParent<EndlessRoom>() == room ? room : null;
    }

    // Any player can ask for it, also from another machine. Only once in each area, and only at the right terminal.
    public void StartLockdown(EndlessTerminal terminal)
    {
        if (!HasControl || !CanStartLockdown(terminal)) return;
        countdown = rules.secondsBeforeLockdown;
        Status now = Current;
        int team = Health.Players.Count;
        waves = HasBoss(now.Area) ? run.WithBoss(now.Area, team, BossOf(now.Area).Phases) : run.Lockdown(now.Area, team);
        PickChallenge(ref now, team);
        now.Phase = Phase.Warning;
        now.Seconds = Mathf.CeilToInt(countdown);
        Tell(now);
    }

    private void PickChallenge(ref Status now, int team)
    {
        now.Challenge = run.ChallengeIn(now.Area, team);
        // Nobody is asked for what has already failed
        if (now.Challenge == Challenge.NobodyDown && Health.Players.Any(player => player.IsDead)) now.Challenge = Challenge.Quick;
        if (now.Challenge == Challenge.Careful && Health.Players.Any(player => player.PartLeft < HEALTHY)) now.Challenge = Challenge.Quick;
        now.ChallengeState = ChallengeState.Running;
        now.ChallengeSeconds = now.Challenge == Challenge.Quick ? run.QuickSeconds(waves) : 0;
    }

    private void WatchChallenge(ref Status now)
    {
        if (now.Challenge == Challenge.None || now.ChallengeState != ChallengeState.Running) return;
        bool hasFailed = false;
        switch (now.Challenge)
        {
            case Challenge.Quick:
                now.ChallengeSeconds = Mathf.Max(0, Mathf.CeilToInt(challengeEnds - Time.time));
                hasFailed = now.ChallengeSeconds == 0;
                break;
            case Challenge.NobodyDown: hasFailed = Health.Players.Any(player => player.IsDead); break;
            case Challenge.Careful: hasFailed = Health.Players.Any(player => player.PartLeft < CAREFUL); break;
        }
        if (hasFailed) now.ChallengeState = ChallengeState.Failed;
    }

    private void ShutDoor(ref Status now)
    {
        // Its room goes now, too
        RemoveBoss();

        // Those who are behind the team stay out, their rooms are about to go
        Rect inside = LockdownRoom.Inside;
        foreach (EnemyAI enemy in EnemyPool.instance.Active.ToArray())
            if (!inside.Contains((Vector2)enemy.transform.position)) EnemyPool.instance.Release(enemy);

        // Nobody can go back for it
        CollectScrap(ref now);

        waveIndex = HasBoss(now.Area) ? -1 : 0;
        countdown = rules.secondsBetweenWaves;
        challengeEnds = Time.time + countdown + now.ChallengeSeconds;
        toSpawn.Clear();
        now.Phase = Phase.Lockdown;
        now.Seconds = 0;
        now.Wave = 0;
        now.Waves = waves.Count;
        now.Kind = -1;
        now.Left = 0;
    }

    private void RunLockdown(ref Status now)
    {
        if (countdown > 0f)
        {
            countdown -= Time.deltaTime;
            if (countdown > 0f) return;
            if (HasBoss(now.Area)) WakeBoss(now.Area);
            else StartWave(ref now);
        }

        WatchChallenge(ref now);
        if (HasBoss(now.Area))
        {
            RunBoss(ref now);
            return;
        }
        SpawnNext();
        if (Time.time >= nextLostCheck) BringBackLost();
        now.Left = toSpawn.Count + EnemyPool.instance.CountActive;
        if (now.Left > 0) return;

        waveIndex++;
        countdown = rules.secondsBetweenWaves;
        if (waveIndex >= waves.Count) Clear(ref now);
    }

    private void WakeBoss(int area)
    {
        EndlessRoom room = LockdownRoom;
        EnemyPool pool = EnemyPool.instance;
        // It gets its health the moment it is there
        float usual = pool.healthScale;
        pool.healthScale = usual * rules.waves.bossHealth;
        boss = pool.Spawn(BossOf(area).GetComponent<EnemyAI>(), room.InWorld(room.boss[0])).GetComponent<BossSquare>();
        pool.healthScale = usual;
        boss.Begin(room.Inside);
    }

    // A wave comes with each phase. Once it is down no more of them come, but those that are here go on.
    private void RunBoss(ref Status now)
    {
        bool isOver = boss == null || boss.IsDown;
        if (isOver) toSpawn.Clear();
        else if (waveIndex < boss.Phase && waveIndex + 1 < waves.Count)
        {
            waveIndex++;
            StartWave(ref now);
        }
        if (waveIndex >= 0) SpawnNext();
        if (Time.time >= nextLostCheck) BringBackLost();
        now.Left = toSpawn.Count + EnemyPool.instance.CountActive;
        if (isOver && now.Left == 0) Clear(ref now);
    }

    // It stays where it fell until its room goes
    private void RemoveBoss()
    {
        if (boss == null) return;
        if (IsCoop) boss.NetworkObject.Despawn(true);
        else Destroy(boss.gameObject);
        boss = null;
    }

    private void StartWave(ref Status now)
    {
        toSpawn.AddRange(waves[waveIndex].Enemies.Select(enemy => rules.enemies[enemy].prefab));
        side = Random.Range(0f, 360f);
        spawned = 0;
        untilNext = 0f;
        now.Wave = waveIndex + 1;
        now.Kind = waves[waveIndex].Kind;
    }

    private void SpawnNext()
    {
        untilNext -= Time.deltaTime;
        if (toSpawn.Count == 0 || untilNext > 0f || EnemyPool.instance.CountActive >= Mathf.Max(1, rules.mostAlive)) return;

        Wave wave = waves[waveIndex];
        EnemyPool.instance.Spawn(toSpawn[0], FindPlace(wave.Pattern)).Chase();
        toSpawn.RemoveAt(0);
        spawned++;
        if (wave.Pattern == WavePattern.Groups && spawned % GROUP_SIZE == 0) side = Random.Range(0f, 360f);
        untilNext = wave.SecondsBetweenEnemies;
    }

    // One of the places along the walls, on the side the wave comes from, and not right on top of somebody
    private Vector3 FindPlace(WavePattern pattern)
    {
        EndlessRoom room = LockdownRoom;
        List<Vector3> places = room.waveSpawns.Select(room.InWorld).ToList();
        List<Vector3> away = places.Where(place => Health.Players.All(player => player.IsDead || Vector2.Distance(player.transform.position, place) > CLOSEST)).ToList();
        if (away.Count > 0) places = away;

        Vector2 center = room.Inside.center;
        float angle = Direction(pattern);
        return places.OrderBy(place => Vector2.Angle((Vector2)place - center, Quaternion.Euler(0f, 0f, angle) * Vector2.right)).First();
    }

    private float Direction(WavePattern pattern)
    {
        switch (pattern)
        {
            case WavePattern.OneSide: return side + Random.Range(-35f, 35f);
            case WavePattern.TwoSides: return side + 180f * Random.Range(0, 2) + Random.Range(-25f, 25f);
            case WavePattern.Groups: return side;
            default: return Random.Range(0f, 360f);
        }
    }

    // A lockdown could never end with one that got pushed out of the room
    private void BringBackLost()
    {
        nextLostCheck = Time.time + LOST_CHECK_SECONDS;
        Rect inside = LockdownRoom.Inside;
        foreach (EnemyAI enemy in EnemyPool.instance.Active.ToArray())
        {
            // That one has its own way to walk
            if (boss != null && enemy.gameObject == boss.gameObject) continue;
            if (enemy.agent.isOnNavMesh && inside.Contains((Vector2)enemy.transform.position)) continue;
            toSpawn.Add(enemy.sourcePrefab);
            EnemyPool.instance.Release(enemy);
        }
    }

    // The only moment that brings back who is down
    private void Clear(ref Status now)
    {
        if (now.Challenge != Challenge.None && now.ChallengeState == ChallengeState.Running) now.ChallengeState = ChallengeState.Done;
        now.Phase = Phase.Cleared;
        now.IsOpen = 0;
        now.Left = 0;
        now.Kind = -1;
        now.NewEnemy = -1;
        CollectScrap(ref now);
        now.Scrap += ScrapFor(now);
        clearedAt = Time.time;
        List<WayOut> ways = WaysOutOf(now.Area);
        if (ways.Count > 0)
        {
            (int hard, int other) = run.TwistsBehindDoors(now.Area + 1);
            now.FirstTwist = ways[0].IsHard ? hard : other;
            now.SecondTwist = ways[1].IsHard ? hard : other;
        }
        foreach (Health player in Health.Players.ToArray())
            if (player.IsDead) player.GetFullHP();
    }

    // ---- The rooms: on every peer

    // Only for areas that are known, see IsKnown
    private PlannedArea PlanOf(int area)
    {
        if (planner == null)
        {
            Status now = Current;
            planner = new AreaPlanner(shapes, Current.Seed, now.FirstLook, now.Start);
            // Nobody asks for those that were left out, they only keep the place
            if (plans.Count == 0) plans.Add(AreaPlanner.Start(shapes, now.Start));
            plans[0].Number = now.Start;
            while (plans.Count <= now.Start) plans.Add(plans[0]);
        }
        while (plans.Count <= area) plans.Add(planner.Next(WayInto(plans.Count)));
        return plans[area];
    }

    private EndlessRoom RoomOf(int area, PlannedRoom plan) => placed.FirstOrDefault(p => p.Area == area && p.Plan == plan)?.Room;

    private EndlessRoom LockdownRoom => Current.Area > 0 && Current.Seed != 0 ? RoomOf(Current.Area, PlanOf(Current.Area).Lockdown) : null;

    // Only follows the status, so it also comes out right on a machine that was slow
    private void Arrange()
    {
        Status now = Current;
        // From the moment the door shuts there is no way back, and the next area takes the place of this one
        bool isLocked = now.Phase == Phase.Lockdown || now.Phase == Phase.Cleared;
        if (arrangedFor != (now.Area, isLocked, now.Choices))
        {
            arrangedFor = (now.Area, isLocked, now.Choices);
            List<(int area, PlannedRoom plan)> wanted = Wanted(now.Area, isLocked);
            foreach (Placed old in placed.Where(p => !wanted.Contains((p.Area, p.Plan))).ToList())
            {
                placed.Remove(old);
                // Also out of the way of the navigation right now, destroying waits for the end of the frame
                old.Room.gameObject.SetActive(false);
                Destroy(old.Room.gameObject);
                needsNavMesh = true;
            }
            toBuild.Clear();
            toBuild.AddRange(wanted.Where(w => RoomOf(w.area, w.plan) == null).Select(w => new Placed { Area = w.area, Plan = w.plan }));
        }

        // One in each frame, so nobody notices in the middle of a fight
        if (toBuild.Count > 0)
        {
            Build(toBuild[0]);
            toBuild.RemoveAt(0);
        }
        MoveGates(now);
        if (now.Phase == Phase.Cleared && now.Challenge != Challenge.None && now.ChallengeState == ChallengeState.Done)
        {
            EndlessRoom safe = RoomOf(now.Area, PlanOf(now.Area).Safe);
            if (safe != null && safe.AddBonus(now.Area, rooms)) ShutOpened(safe, now.Area);
        }
        if (toBuild.Count > 0 || !needsNavMesh) return;

        needsNavMesh = false;
        Rect all = placed[0].Room.Area;
        foreach (Rect room in placed.Select(p => p.Room.Area))
            all = Rect.MinMaxRect(Mathf.Min(all.xMin, room.xMin), Mathf.Min(all.yMin, room.yMin), Mathf.Max(all.xMax, room.xMax), Mathf.Max(all.yMax, room.yMax));
        LevelNavMesh.Cover(all);
    }

    private List<(int, PlannedRoom)> Wanted(int area, bool isLocked)
    {
        List<(int, PlannedRoom)> wanted = new List<(int, PlannedRoom)>();
        int behind = isLocked ? area : area - 1;
        if (PlanOf(behind).Lockdown != null && behind > firstRoom) wanted.Add((behind, PlanOf(behind).Lockdown));
        wanted.Add((behind, PlanOf(behind).Safe));
        // After a boss only once the team has chosen a door
        if (IsKnown(behind + 1)) wanted.AddRange(PlanOf(behind + 1).Rooms.Select(plan => (behind + 1, plan)));
        return wanted;
    }

    private void Build(Placed what)
    {
        // Below this, so it is in the right scene also while that one is still loading
        what.Room = Instantiate(rooms.rooms[what.Plan.Shape], transform);
        what.Room.MoveTo(what.Plan);
        int index = plans[what.Area].Rooms.IndexOf(what.Plan);
        what.Room.SetUp(what.Plan, plans[what.Area], rooms, new Dice(Current.Seed, what.Area, (int)Purpose.Room + index));
        ShutOpened(what.Room, what.Area);
        placed.Add(what);
        needsNavMesh = true;
    }

    private void MoveGates(Status now)
    {
        foreach (Placed one in placed)
        {
            bool isOver = IsOver(one.Area);
            if (one.Room.kind == RoomKind.Lockdown)
            {
                MoveGate(one.Room, Side.West, isOver || (one.Area == now.Area && now.Phase == Phase.Lockdown));
                MoveGate(one.Room, Side.East, !isOver);
            }
            else if (one.Room.kind == RoomKind.Safe)
                for (int door = 0; door < one.Room.doors.Length; door++) MoveSafeGates(now, one, door);
        }
    }

    private void MoveSafeGates(Status now, Placed safe, int door)
    {
        if (!safe.Room.HasMantrap(door))
        {
            MoveGate(safe.Room, safe.Room.doors[door].place.side, !IsWayOpen(now, safe, door));
            return;
        }
        Mantrap.Door open = OpenDoor(now, safe.Area, door);
        // Zombies cannot walk behind the inner one anyway
        if (safe.Room.SetInnerGate(door, open != Mantrap.Door.Inner)) PlayDoor(safe.Room.InnerGateAt(door), open != Mantrap.Door.Inner, 0.5f);
        if (!safe.Room.SetGate(door, open != Mantrap.Door.Outer)) return;
        PlayDoor(safe.Room.GateAt(door), open != Mantrap.Door.Outer, 0.5f);
        LevelNavMesh.Rebuild();
    }

    private static void PlayDoor(Vector3 at, bool isShut, float volume) => Sounds.Play("door", at, volume, isShut ? 0.7f : 1f);

    private static void MoveGate(EndlessRoom room, Side side, bool isShut)
    {
        if (!room.SetGate(side, isShut)) return;
        PlayDoor(room.GateAt(side), isShut, 0.8f);
        LevelNavMesh.Rebuild();
    }

    // Tells the server once this machine has the next area
    private void Report()
    {
        Status now = Current;
        int newest = placed.Max(p => p.Area);
        if (toBuild.Count > 0 || needsNavMesh || newest <= reportedArea || !LevelNavMesh.IsReady) return;
        reportedArea = newest;
        if (IsCoop && !IsServer) AreaBuiltRpc(newest);
    }

    [Rpc(SendTo.Server)]
    private void AreaBuiltRpc(int area, RpcParams rpcParams = default)
    {
        builtBy[rpcParams.Receive.SenderClientId] = area;
    }

    // Nobody can be left where there is no room anymore, or outside of the fight. Each machine moves its own player.
    private void BringInside()
    {
        Health player = Health.Local;
        EndlessRoom lockdown = LockdownRoom;
        if (player == null || player.IsDead || lockdown == null) return;

        Phase phase = Current.Phase;
        Vector3 position = player.transform.position;
        if (phase == Phase.Lockdown ? lockdown.Inside.Contains((Vector2)position)
            : phase != Phase.Cleared || placed.Any(p => p.Room.Area.Contains((Vector2)position))) return;

        // One tile away from the walls, the closest spot to where the player was
        Rect inside = lockdown.Inside;
        player.transform.position = new Vector3(
            Mathf.Clamp(position.x, inside.xMin + 1f, inside.xMax - 1f),
            Mathf.Clamp(position.y, inside.yMin + 1f, inside.yMax - 1f),
            position.z);
    }

    // ---- Crates, barrels and cars

    // On the machine of the player who shot it
    public void StrikeProp(RoomProp prop, int damage)
    {
        if (IsCoop) StrikePropRpc(prop.transform.position, damage);
        else HurtProp(prop, damage, 0);
    }

    [Rpc(SendTo.Server)]
    private void StrikePropRpc(Vector2 position, int damage, RpcParams rpcParams = default)
    {
        RoomProp prop = RoomProp.At(position);
        if (prop != null) HurtProp(prop, Mathf.Min(damage, MOST_DAMAGE), rpcParams.Receive.SenderClientId);
        // Somebody missed that it is gone
        else ShowPropRpc(position, 0);
    }

    // Server in coop, local in solo. By is the player who gets the kills of a barrel.
    public void HurtProp(RoomProp prop, int damage, ulong by)
    {
        if (damage <= 0 || prop.IsBroken) return;
        Vector3 position = prop.transform.position;
        prop.Show(prop.Left - damage);
        if (IsCoop) ShowPropRpc(position, prop.Left);
        if (!prop.IsBroken || prop.CatchFire(by)) return;
        if (prop.isBarrel) NetworkGameManager.Instance.Explode(position, by);
        else AddDrop(position, rules.scrap.perCrate);
    }

    [Rpc(SendTo.NotServer, InvokePermission = RpcInvokePermission.Server)]
    private void ShowPropRpc(Vector2 position, int left)
    {
        RoomProp prop = RoomProp.At(position);
        if (prop != null) prop.Show(left);
    }

    // ---- Scrap

    // Server in coop, local in solo. For a zombie, by its XP.
    public void DropScrap(Vector2 position, int xp)
    {
        // A team meets more zombies, but should not be richer than somebody alone
        AddDrop(position, xp * rules.scrap.perXP * ScrapFactor(Current) / Encounter.TeamFactor);
    }

    private void AddDrop(Vector2 position, float worth)
    {
        scrapOwed += worth;
        if (scrapOwed < Mathf.Max(1, rules.scrap.smallestDrop)) return;
        int amount = Mathf.FloorToInt(scrapOwed);
        scrapOwed -= amount;
        drops++;
        scrapAround[drops] = amount;
        if (IsCoop) DropScrapRpc(drops, position);
        else ScrapDrop.Drop(transform, rules.scrapPicture, drops, position);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void DropScrapRpc(int number, Vector2 position)
    {
        ScrapDrop.Drop(transform, rules.scrapPicture, number, position);
    }

    // On the machine of the player it flew to
    public void TakeScrap(int number)
    {
        if (IsCoop) TakeScrapRpc(number);
        else PayScrap(number);
    }

    [Rpc(SendTo.Server)]
    private void TakeScrapRpc(int number)
    {
        PayScrap(number);
    }

    // Only once for each drop, and only what the server knows it is worth
    private void PayScrap(int number)
    {
        if (!scrapAround.TryGetValue(number, out int amount)) return;
        scrapAround.Remove(number);
        Status now = Current;
        now.Scrap += amount;
        Tell(now);
        if (IsCoop) ScrapTakenRpc(number);
        else ScrapDrop.Take(number);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void ScrapTakenRpc(int number)
    {
        ScrapDrop.Take(number);
    }

    // Everything that lies around
    private void CollectScrap(ref Status now)
    {
        if (scrapAround.Count == 0) return;
        now.Scrap += scrapAround.Values.Sum();
        scrapAround.Clear();
        if (IsCoop) AllScrapTakenRpc();
        else ScrapDrop.TakeAll();
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void AllScrapTakenRpc()
    {
        ScrapDrop.TakeAll();
    }

    // ---- Supplies

    // Of the player on this machine
    public int Scrap => ownPurse.Left(Current.Scrap);
    public int PriceOf(Supply supply) => ownPurse.PriceOf(supply, Current.Area);
    public int ArmorPerPlate => rules.scrap.armorAmount;

    // Whether there is any use for it, not whether there is enough scrap
    public bool IsOfUse(Supply supply)
    {
        switch (supply)
        {
            case Supply.Ammo: return PlayerWeapons.Local != null && PlayerWeapons.Local.NeedsAmmo;
            case Supply.NewOffers: return own.HasOthers(Offers, UsesAmmo);
            default: return Health.Local != null && CanUse(Health.Local, supply);
        }
    }

    // The server knows about health and armor, but every machine keeps its own ammo and offers
    private static bool CanUse(Health player, Supply supply)
    {
        if (player.IsDead) return false;
        switch (supply)
        {
            case Supply.Health: return player.IsHurt;
            case Supply.Armor: return player.TryGetComponent(out PlayerArmor armor) && !armor.IsFull;
            default: return true;
        }
    }

    // For the player on this machine
    public void Buy(Supply supply)
    {
        if (IsBuying || Scrap < PriceOf(supply) || !IsOfUse(supply)) return;
        IsBuying = true;
        if (IsCoop) BuySupplyRpc((int)supply);
        else
        {
            bool isSold = Sell(0, supply, out int price);
            TakeSupply(supply, isSold, price, Current.Area);
        }
    }

    [Rpc(SendTo.Server)]
    private void BuySupplyRpc(int supply, RpcParams rpcParams = default)
    {
        ulong client = rpcParams.Receive.SenderClientId;
        bool isSold = Sell(client, (Supply)supply, out int price);
        BoughtSupplyRpc(supply, isSold, price, Current.Area, RpcTarget.Single(client, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
    private void BoughtSupplyRpc(int supply, bool isSold, int price, int area, RpcParams rpcParams)
    {
        TakeSupply((Supply)supply, isSold, price, area);
    }

    // Server in coop, local in solo. It knows the prices and what everybody has spent.
    private bool Sell(ulong client, Supply supply, out int price)
    {
        price = 0;
        Health player = PlayerOf(client);
        if (!IsShopOpen || player == null || !CanUse(player, supply)) return false;

        if (!PurseOf(client).Buy(supply, Current.Scrap, Current.Area, out price)) return false;
        if (supply == Supply.Health) player.GetFullHP();
        else if (supply == Supply.Armor) player.GetComponent<PlayerArmor>().Add(rules.scrap.armorAmount);
        return true;
    }

    private void TakeSupply(Supply supply, bool isSold, int price, int area)
    {
        IsBuying = false;
        if (!isSold) return;
        ownPurse.Pay(supply, price, area);
        switch (supply)
        {
            case Supply.Ammo:
                if (PlayerWeapons.Local != null) PlayerWeapons.Local.TakeAmmoBox();
                Sounds.PlayHere("pickup", 0.6f);
                break;
            case Supply.Health:
                Sounds.PlayHere("heal", 0.6f);
                break;
            case Supply.Armor:
                Sounds.PlayHere("upgrade-taken", 0.5f);
                break;
            case Supply.NewOffers:
                own.Replace(offers, OFFERS, UsesAmmo, offerDice);
                Sounds.PlayHere("beep", 0.5f);
                break;
        }
    }

    // Only used by the server or a solo player
    private EndlessPurse PurseOf(ulong client)
    {
        if (!purses.TryGetValue(client, out EndlessPurse purse)) purses[client] = purse = new EndlessPurse(rules.scrap);
        return purse;
    }

    private static Health PlayerOf(ulong client) => Health.Players.FirstOrDefault(player => !IsCoop || player.OwnerClientId == client);

    // ---- Weapons
    // The server throws the dice for chests, sells, and keeps in mind what everybody has. Each machine then changes its own player.

    private EndlessArsenal ArsenalOf(ulong client)
    {
        if (!arsenals.TryGetValue(client, out EndlessArsenal arsenal)) arsenals[client] = arsenal = new EndlessArsenal(rooms.weapons.Length);
        return arsenal;
    }

    // Server in coop, local in solo. Also for those who are down.
    public void OpenChest(EndlessChest chest)
    {
        if (chest.IsLocked) return;
        // Of the one before nothing is saved
        if (chest.isForLockdown && chest.area == Current.Area) openedChests.Add(chest.number);
        foreach (Health player in Health.Players.ToArray())
        {
            ulong client = IsCoop ? player.OwnerClientId : 0;
            Dice dice = new Dice(Current.Seed, chest.area, (int)Purpose.Chest + chest.number * MOST_PLAYERS + (int)(client % MOST_PLAYERS));
            (int weapon, WeaponTier tier) = ArsenalOf(client).OpenChest(rules.scrap.SectorOf(chest.area), chest.better, dice);
            Give(client, weapon, tier);
            if (IsCoop) FoundWeaponRpc(weapon, (int)tier, RpcTarget.Single(client, RpcTargetUse.Temp));
            else TakeWeapon(weapon, tier);
        }
    }

    [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
    private void FoundWeaponRpc(int weapon, int tier, RpcParams rpcParams)
    {
        TakeWeapon(weapon, (WeaponTier)tier);
    }

    // In the books of the server
    private void Give(ulong client, int weapon, WeaponTier tier)
    {
        WeaponTier? leftOver = ArsenalOf(client).Stock.Take(weapon, tier);
        if (leftOver != null) PurseOf(client).Add(WorthOf(leftOver.Value));
    }

    private int WorthOf(WeaponTier tier) => ScrapRules.Of(rules.scrap.weaponWorth, tier);

    // For the player on this machine
    private void TakeWeapon(int index, WeaponTier tier)
    {
        if (PlayerWeapons.Local == null || index < 0 || index >= rooms.weapons.Length || !WeaponTiers.Exists((int)tier)) return;
        Weapon weapon = rooms.weapons[index];
        Hand? hand = PlayerWeapons.Local.Take(weapon, tier, out WeaponTier? leftOver);
        string text = $"{NameOf(weapon, tier)}\n";
        if (hand != null) text += hand == Hand.Left ? "In your left hand." : "In your right hand.";
        else if (leftOver != null)
        {
            int worth = WorthOf(leftOver.Value);
            ownPurse.Add(worth);
            text += leftOver == tier ? $"Yours are as good or better: +{worth} scrap." : $"Takes the place of your {leftOver} one: +{worth} scrap.";
        }
        if (tier == WeaponTier.Legendary && leftOver != tier) text += $"\n{UpgradeTexts.SpecialOf(weapon.special)}.";
        ObjectiveDisplay.ShowMessage(text, 5f);
    }

    public static string NameOf(Weapon weapon, WeaponTier tier) => $"{tier} {weapon.displayName}".ToUpperInvariant();

    // The same number for everybody who comes from the same area
    private int Shop => AreasCleared;

    public (Weapon weapon, WeaponTier tier) ForSale
    {
        get
        {
            (int weapon, WeaponTier tier) = SaleIn(Shop);
            return (rooms.weapons[weapon], tier);
        }
    }

    private (int weapon, WeaponTier tier) SaleIn(int shop)
    {
        return WeaponLoot.ForSale(rules.scrap.SectorOf(shop), rooms.weapons.Length, new Dice(Current.Seed, shop, (int)Purpose.Shop));
    }

    // The first of which the player has two of the same tier, or null
    public Weapon ToMerge => PlayerWeapons.Local == null ? null : rooms.weapons.FirstOrDefault(PlayerWeapons.Local.CanMerge);

    public bool WasBoughtHere => boughtIn == Shop;

    public int PriceOf(Ware ware)
    {
        PlayerWeapons weapons = PlayerWeapons.Local;
        switch (ware)
        {
            case Ware.Weapon: return ScrapRules.Of(rules.scrap.weaponPrices, ForSale.tier);
            case Ware.Blaster: return ScrapRules.Of(rules.scrap.blasterPrices, WeaponTiers.Better(weapons.BlasterTier));
            default: return ToMerge == null ? 0 : ScrapRules.Of(rules.scrap.mergePrices, WeaponTiers.Better(weapons.BestOf(ToMerge)));
        }
    }

    public bool IsOfUse(Ware ware)
    {
        PlayerWeapons weapons = PlayerWeapons.Local;
        if (weapons == null) return false;
        switch (ware)
        {
            case Ware.Weapon: return !WasBoughtHere && weapons.CanUse(ForSale.weapon, ForSale.tier);
            case Ware.Blaster: return weapons.CanImproveBlaster;
            default: return ToMerge != null;
        }
    }

    // For the player on this machine
    public void Buy(Ware ware)
    {
        if (IsBuying || !IsOfUse(ware) || Scrap < PriceOf(ware)) return;
        IsBuying = true;
        int toMerge = ware == Ware.Merge ? System.Array.IndexOf(rooms.weapons, ToMerge) : 0;
        if (IsCoop) BuyWareRpc((int)ware, toMerge);
        else
        {
            bool isSold = Sell(0, ware, toMerge, out int price);
            TakeWare(ware, toMerge, isSold, price, Shop);
        }
    }

    [Rpc(SendTo.Server)]
    private void BuyWareRpc(int ware, int toMerge, RpcParams rpcParams = default)
    {
        ulong client = rpcParams.Receive.SenderClientId;
        bool isSold = Sell(client, (Ware)ware, toMerge, out int price);
        BoughtWareRpc(ware, toMerge, isSold, price, Shop, RpcTarget.Single(client, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
    private void BoughtWareRpc(int ware, int toMerge, bool isSold, int price, int shop, RpcParams rpcParams)
    {
        TakeWare((Ware)ware, toMerge, isSold, price, shop);
    }

    // Server in coop, local in solo. Everything but the wish comes from its own books.
    private bool Sell(ulong client, Ware ware, int toMerge, out int price)
    {
        price = 0;
        Health player = PlayerOf(client);
        if (!IsShopOpen || player == null || player.IsDead) return false;

        EndlessArsenal arsenal = ArsenalOf(client);
        ScrapRules scrap = rules.scrap;
        switch (ware)
        {
            case Ware.Weapon:
                (int weapon, WeaponTier tier) = SaleIn(Shop);
                price = ScrapRules.Of(scrap.weaponPrices, tier);
                if (arsenal.HasBoughtIn(Shop) || !arsenal.Stock.CanUse(weapon, tier) || !PurseOf(client).Pay(price, Current.Scrap)) return false;
                arsenal.BoughtIn(Shop);
                Give(client, weapon, tier);
                return true;
            case Ware.Blaster:
                price = ScrapRules.Of(scrap.blasterPrices, WeaponTiers.Better(arsenal.Stock.Of(0)[0]));
                if (!arsenal.Stock.CanImproveFirst || !PurseOf(client).Pay(price, Current.Scrap)) return false;
                arsenal.Stock.ImproveFirst();
                return true;
            case Ware.Merge:
                if (!arsenal.Stock.CanMerge(toMerge)) return false;
                price = ScrapRules.Of(scrap.mergePrices, WeaponTiers.Better(arsenal.Stock.Of(toMerge)[0]));
                if (!PurseOf(client).Pay(price, Current.Scrap)) return false;
                arsenal.Stock.Merge(toMerge);
                return true;
            // It can come from another machine
            default: return false;
        }
    }

    private void TakeWare(Ware ware, int merged, bool isSold, int price, int shop)
    {
        IsBuying = false;
        if (!isSold) return;
        // The server has agreed. It may know about scrap that is still on its way here.
        ownPurse.Pay(price, int.MaxValue / 2);
        switch (ware)
        {
            case Ware.Weapon:
                boughtIn = shop;
                (int weapon, WeaponTier tier) = SaleIn(shop);
                TakeWeapon(weapon, tier);
                break;
            case Ware.Blaster:
                if (PlayerWeapons.Local != null) PlayerWeapons.Local.ImproveBlaster();
                break;
            case Ware.Merge:
                if (PlayerWeapons.Local != null) PlayerWeapons.Local.Merge(rooms.weapons[merged]);
                break;
        }
        Sounds.PlayHere(ware == Ware.Weapon ? "new-weapon" : "upgrade-taken", 0.5f);
    }

    // ---- What only legendary weapons do

    // Server in coop, local in solo
    public bool HasSpecial(ulong client, WeaponSpecial special)
    {
        if (special == WeaponSpecial.None || !arsenals.TryGetValue(client, out EndlessArsenal arsenal)) return false;
        for (int i = 0; i < rooms.weapons.Length; i++)
            if (rooms.weapons[i].special == special && arsenal.Stock.HasLegendary(i)) return true;
        return false;
    }

    // Server in coop, local in solo. Ammo and heat are only known on the machine of the player.
    public void RewardKill(ulong client, WeaponSpecial special)
    {
        if (special != WeaponSpecial.CoolsWithKills && special != WeaponSpecial.GivesShotsBack) return;
        if (IsCoop) RewardKillRpc((byte)special, RpcTarget.Single(client, RpcTargetUse.Temp));
        else if (PlayerWeapons.Local != null) PlayerWeapons.Local.RewardKill(special);
    }

    [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
    private void RewardKillRpc(byte special, RpcParams rpcParams)
    {
        if (PlayerWeapons.Local != null) PlayerWeapons.Local.RewardKill((WeaponSpecial)special);
    }

    // On the machine of the player who shot
    public void ExplodeShot(Vector2 position)
    {
        if (IsCoop) ExplodeShotRpc(position);
        else BlowUp(0, position);
    }

    [Rpc(SendTo.Server)]
    private void ExplodeShotRpc(Vector2 position, RpcParams rpcParams = default)
    {
        BlowUp(rpcParams.Receive.SenderClientId, position);
    }

    // Nobody can blow up what they want: only with the weapon, not too often, and not too far away
    private void BlowUp(ulong client, Vector2 position)
    {
        Health player = PlayerOf(client);
        if (player == null || !HasSpecial(client, WeaponSpecial.Explodes)) return;
        if (nextBlast.TryGetValue(client, out float next) && Time.time < next) return;
        // Written like this it is also false for something that is no number
        if (!(((Vector2)player.transform.position - position).sqrMagnitude < FARTHEST_BLAST * FARTHEST_BLAST)) return;
        nextBlast[client] = Time.time + SECONDS_BETWEEN_BLASTS;
        NetworkGameManager.Instance.Explode(position, client, 0);
    }

    // ---- Upgrades

    // Server in coop, local in solo
    public void FindRelic()
    {
        Status now = Current;
        now.Relics++;
        Tell(now);
    }

    // As if everybody had gone up a level for each relic
    private int PointLevel => RunProgress.Level + Current.Relics;

    // Not while the door is about to shut, or behind it
    public bool IsShopOpen => Current.Phase == Phase.Explore || Current.Phase == Phase.Cleared;
    public int Points => own.PointsAt(PointLevel);
    public int Bought(UpgradeKind kind) => own.Bought(kind);
    // Waiting for the server
    public bool IsBuying { get; private set; }

    public IReadOnlyList<UpgradeKind> Offers
    {
        get
        {
            offerDice = offerDice ?? new Dice(Current.Seed, IsCoop ? (int)NetworkManager.LocalClientId : 0, (int)Purpose.Offers);
            own.Refill(offers, OFFERS, UsesAmmo, offerDice);
            return offers;
        }
    }

    private static bool UsesAmmo => PlayerWeapons.Local != null && PlayerWeapons.Local.UsesAmmo;

    // For the player on this machine
    public void Buy(UpgradeKind kind)
    {
        if (IsBuying || Points == 0 || !own.IsLeft(kind)) return;
        IsBuying = true;
        if (IsCoop) BuyRpc((int)kind);
        else TakeUpgrade(kind, Sell(0, kind));
    }

    [Rpc(SendTo.Server)]
    private void BuyRpc(int kind, RpcParams rpcParams = default)
    {
        ulong client = rpcParams.Receive.SenderClientId;
        BoughtRpc(kind, Sell(client, (UpgradeKind)kind), RpcTarget.Single(client, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
    private void BoughtRpc(int kind, bool isSold, RpcParams rpcParams)
    {
        TakeUpgrade((UpgradeKind)kind, isSold);
    }

    // Server in coop, local in solo. It counts the points itself, whatever the other machine thinks it has.
    private bool Sell(ulong client, UpgradeKind kind)
    {
        Health player = PlayerOf(client);
        if (!IsShopOpen || player == null || player.IsDead) return false;

        if (!upgrades.TryGetValue(client, out EndlessUpgrades of)) upgrades[client] = of = new EndlessUpgrades();
        if (!of.Buy(kind, PointLevel)) return false;
        if (kind == UpgradeKind.MaxHealth) player.RaiseMaxHealth();
        return true;
    }

    private void TakeUpgrade(UpgradeKind kind, bool isSold)
    {
        IsBuying = false;
        // The server may know about a level up that is still on its way here, so the level does not matter anymore
        if (isSold && own.Buy(kind, int.MaxValue))
        {
            offers.Remove(kind);
            Sounds.PlayHere("upgrade-taken", 0.5f);
            switch (kind)
            {
                case UpgradeKind.FireRate: RunProgress.ImproveFireRate(); break;
                case UpgradeKind.MoveSpeed: RunProgress.ImproveMoveSpeed(); break;
                case UpgradeKind.SlowMo: SlowMo.Improve(); break;
                case UpgradeKind.HeatCapacity: RunProgress.ImproveHeatCapacity(); break;
                case UpgradeKind.Cooling: RunProgress.ImproveCooling(); break;
                case UpgradeKind.AmmoReserve: if (PlayerWeapons.Local != null) PlayerWeapons.Local.ImproveAmmoReserve(); break;
                // The server did it
                case UpgradeKind.MaxHealth: break;
            }
        }
    }

    // ---- What players see: on every peer

    private void ShowChanges()
    {
        Status now = Current;
        if (now.Phase != shown.Phase)
        {
            if (now.Phase == Phase.Warning) ObjectiveDisplay.ShowMessage(HasBoss(now.Area) ? $"{BossOf(now.Area).displayName} IS AWAKE\nThe door is about to shut. Everybody is brought in."
                : $"LOCKDOWN\nThe door is about to shut. Everybody is brought in.{TextFor(now.Challenge, now.ChallengeSeconds)}", rules.secondsBeforeLockdown);
            if (now.Phase == Phase.Cleared) ObjectiveDisplay.ShowMessage($"AREA {now.Area} CLEARED\n+{ScrapFor(now)} scrap. {(IsBonusEarned(now) ? "Two chests wait" : "A chest waits")} in the safe room.{(IsKnown(now.Area + 1) ? "" : "\nTwo doors lead on. The first one you open counts.")}{news}", news == "" ? 4f : TIP_SECONDS);
        }
        if (now.ChallengeState == ChallengeState.Failed && shown.ChallengeState != ChallengeState.Failed && now.Challenge != Challenge.None)
            ObjectiveDisplay.ShowMessage("The second chest is gone. Nothing else is lost.", 3f);
        if (now.Phase == Phase.Cleared && now.IsOpen != 0 && shown.IsOpen == 0) ShowNextArea(now);
        if (now.Relics > shown.Relics) ObjectiveDisplay.ShowMessage("A RELIC\nIt gives everybody a point for an upgrade.", 5f);
        shown = now;

        EndlessRoom lockdown = LockdownRoom;
        bool isLoud = lockdown != null && (now.Phase == Phase.Warning || now.Phase == Phase.Lockdown);
        if (isLoud && alarm == null) alarm = LockdownAlarm.Sound(lockdown.transform, lockdown.Inside, MusicFor(now.Area));
        else if (!isLoud && alarm != null)
        {
            alarm.Stop();
            alarm = null;
        }

        if (now.Phase != Phase.Explore || now.NewEnemy < 0 || now.NewEnemy >= rules.enemies.Length || tipShownIn == now.Area) return;
        tipShownIn = now.Area;
        ObjectiveDisplay.ShowMessage(rules.enemies[now.NewEnemy].wave.tip, TIP_SECONDS);
    }

    private void ShowNextArea(Status now)
    {
        AreaTwist twist = TwistOf(now);
        string text = twist == null ? "" : $"\n{twist.name}: {twist.tip} {MoreScrap(now)}";
        EndlessRules.Look look = NewLookAfter(now.Area);
        WayExtra extra = PlanOf(now.Area + 1).Extra;
        if (extra != WayExtra.None) text += $"\n{TextFor(extra)}";
        if (look != null) text = $"\n{look.tip}{text}";
        if (text != "") ObjectiveDisplay.ShowMessage($"AREA {now.Area + 1}{(look != null ? $": {look.title}" : "")}{text}", TIP_SECONDS);
    }

    // Null where it goes on as before
    private EndlessRules.Look NewLookAfter(int area)
    {
        string next = PlanOf(area + 1).Look;
        return next == PlanOf(area).Look ? null : rules.looks.FirstOrDefault(look => look.look == next);
    }

    private AudioManager.Moment MusicFor(int area)
    {
        return !HasBoss(area) ? AudioManager.Moment.Fight : BossOf(area).isFinal ? AudioManager.Moment.FinalBoss : AudioManager.Moment.Boss;
    }

    private static bool IsBonusEarned(Status now) => now.Challenge != Challenge.None && now.ChallengeState == ChallengeState.Done;

    private string MoreScrap(Status now) => $"Scrap x{Number(ScrapFactor(now))}";

    private static string Number(float number) => number.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);

    private static string TextFor(Challenge challenge, int seconds)
    {
        switch (challenge)
        {
            case Challenge.Quick: return $"\nA second chest if it is over within {seconds} seconds.";
            case Challenge.NobodyDown: return "\nA second chest if nobody goes down.";
            case Challenge.Careful: return "\nA second chest if you stay above half health.";
            default: return "";
        }
    }

    // Behind the number of zombies
    private static string ShortTextFor(Status now)
    {
        if (now.Challenge == Challenge.None || now.ChallengeState != ChallengeState.Running) return "";
        switch (now.Challenge)
        {
            case Challenge.Quick: return $"   Bonus: {now.ChallengeSeconds} s";
            case Challenge.NobodyDown: return "   Bonus: nobody down";
            default: return "   Bonus: above half health";
        }
    }

    // The menu comes when a player wants it, so this has to tell about it
    private void ShowLevelUp()
    {
        if (RunProgress.Level <= shownLevel) return;
        shownLevel = RunProgress.Level;
        Sounds.PlayHere("upgrade", 0.7f);
        ObjectiveDisplay.ShowMessage($"LEVEL {shownLevel}: 10% health and a point.\nSpend it in a safe room.", LEVEL_UP_SECONDS);
    }

    private void ShowPanel()
    {
        if (panel == null)
        {
            Canvas canvas = ObjectiveDisplay.FindHud();
            if (canvas == null) return;
            panel = HudPanel.Create(canvas.transform, "Area", Vector2.up, Vector2.up, new Vector2(30f, -30f), 640f, 24f)
                .WithFixedSize(PANEL_SIZE, "ObjectivePanel");
        }

        string text = TextFor(Current);
        if (text != "") text += $"\nScrap: {Scrap}";
        if (text != "" && Points > 0) text += $"\n{Points} {(Points == 1 ? "point" : "points")} to spend";
        if (text == shownText) return;
        shownText = text;
        panel.Show(text);
    }

    private string TextFor(Status now)
    {
        if (now.Seed == 0) return "";
        switch (now.Phase)
        {
            case Phase.Explore: 
                string twist = TwistOf(now) != null ? $": {TwistOf(now).name}" : "";
                return HasBoss(now.Area) ? $"Area {now.Area}\nSomething big waits in the east" : $"Area {now.Area}{twist}\nFind the lockdown terminal in the east";
            case Phase.Warning: return $"Area {now.Area}\nLockdown in {now.Seconds}";
            case Phase.Lockdown when HasBoss(now.Area): return now.Left > 0 ? $"{BossOf(now.Area).displayName}\nZombies left: {now.Left}" : $"Area {now.Area}\nLockdown";
            case Phase.Lockdown:
                string kind = now.Kind >= 0 && now.Kind < rules.waves.kinds.Length ? $": {rules.waves.kinds[now.Kind].name}" : "";
                return now.Left > 0 ? $"Wave {now.Wave} of {now.Waves}{kind}\nZombies left: {now.Left}{ShortTextFor(now)}" : $"Area {now.Area}\nLockdown";
            default:
                string next = now.IsOpen != 0 ? $"The way to area {now.Area + 1} is open{(TwistOf(now) != null ? $": {TwistOf(now).name}" : "")}" : IsKnown(now.Area + 1) ? $"Area {now.Area + 1} opens in a moment" : "Choose a door in the safe room";
                return now.Area > now.Start ? $"Area {now.Area} cleared\n{next}" : next;
        }
    }
}
