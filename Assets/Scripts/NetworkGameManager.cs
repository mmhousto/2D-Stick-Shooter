using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

// Before the others: what players had has to be put back before anything reads it
[DefaultExecutionOrder(-100)]
public class NetworkGameManager : NetworkBehaviour
{
    public static NetworkGameManager Instance { get; private set; }

    public GameObject playerPrefab;
    public Transform[] spawnPoints;
    [Header("Explosions")]
    public AudioClip boom;
    private int spawnedPlayerCount = 0;
    private bool isGameOver;
    private bool loadingLevel;

    // Counted by the server in coop, local in solo
    private readonly LevelStats stats = new LevelStats();

    // True when the team failed this level and started it again
    public static bool IsNewTry { get; private set; }

    // Server only: how many upgrades each player still has to pick
    private readonly Dictionary<ulong, int> pendingUpgrades = new Dictionary<ulong, int>();
    private NetworkVariable<bool> upgradePause = new NetworkVariable<bool>();

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;

    private void Awake()
    {
        Instance = this;
        GameTime.Reset();
        IsNewTry = RunProgress.EnterLevel(LevelName);
        Achievements.EnterLevel(LevelName, IsNewTry);
    }

    private string LevelName => gameObject.scene.name;
    private bool IsHostOrSolo => !IsCoop || IsServer;

    // Real time without the pauses. Slow motion is no way to get a better time.
    private void Update()
    {
        if (!isGameOver && !GameTime.IsFrozen) stats.Seconds += Mathf.Min(Time.unscaledDeltaTime, Time.maximumDeltaTime);
    }

    // Of the player on this machine, for the achievements. A client hears about its kills at the end.
    private int countedKills;

    public void CountKill(ulong player)
    {
        stats.CountKill(player);
        TellStats(player);
        if (player != LocalPlayer) return;
        countedKills++;
        Achievements.Kill(1);
    }

    private void CountOtherKills(LevelStats result)
    {
        int kills = result.KillsOf(LocalPlayer);
        Achievements.Kill(kills - countedKills);
        countedKills = kills;
    }

    public void SaveStats(EndlessSave into) => stats.Save(into);
    public void LoadStats(EndlessSave from)
    {
        stats.Load(from);
        // Those counted before the run was stopped
        countedKills = from.kills;
    }

    public void CountDeath(ulong player)
    {
        stats.CountDeath(player);
        TellStats(player);
    }

    // For the leaderboard, so everybody sees it while playing
    private void TellStats(ulong player)
    {
        if (!IsCoop || player == LevelStats.NOBODY) return;
        NetworkObject found = NetworkManager.SpawnManager.GetPlayerNetworkObject(player);
        if (found != null) found.GetComponent<PlayerManager>().SetStats(stats.KillsOf(player), stats.DeathsOf(player));
    }

    public float Seconds => stats.Seconds;
    // Only of somebody who plays alone, the others are on their PlayerManager
    public int SoloKills => stats.KillsOf(0);
    public int SoloDeaths => stats.DeathsOf(0);

    public override void OnNetworkSpawn()
    {
        upgradePause.OnValueChanged += OnUpgradePauseChanged;
        GameTime.SetUpgradePause(upgradePause.Value);
        if (IsServer) NetworkManager.OnClientDisconnectCallback += OnClientDisconnected;
    }

    public override void OnNetworkDespawn()
    {
        upgradePause.OnValueChanged -= OnUpgradePauseChanged;
        GameTime.SetUpgradePause(false);
        if (IsServer) NetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;
    }

    private void OnUpgradePauseChanged(bool previous, bool current)
    {
        GameTime.SetUpgradePause(current);
    }

    void Start()
    {
        if (IsCoop)
        {
            GameSession.ReturnHomeWhenStopped(NetworkManager);
            TeamDisplay.Create();

            // Not earlier: the host's scene objects spawn before clients are told to load the scene
            if (NetworkManager.IsServer) SpawnPlayer(NetworkManager.LocalClientId, GameSession.PlayerName, GameSession.PlayerId);
            return;
        }

        Instantiate(playerPrefab, spawnPoints[0].position, Quaternion.identity);
    }

    // Clients ask for their player once their copy of the scene is spawned
    protected override void OnInSceneObjectsSpawned()
    {
        if (IsCoop && !IsServer) RequestPlayerRpc(LevelStats.CleanName(GameSession.PlayerName), GameSession.PlayerId);
    }

    [Rpc(SendTo.Server)]
    private void RequestPlayerRpc(FixedString64Bytes playerName, FixedString64Bytes roomId, RpcParams rpcParams = default)
    {
        SpawnPlayer(rpcParams.Receive.SenderClientId, playerName.ToString(), roomId.ToString());
    }

    private void SpawnPlayer(ulong clientId, string playerName, string roomId)
    {
        if (NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId) != null) return;
        stats.Name(clientId, playerName);

        Vector3 position = spawnPoints[spawnedPlayerCount % spawnPoints.Length].position;
        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);
        PlayerManager manager = player.GetComponent<PlayerManager>();
        manager.nameAtStart = stats.NameOf(clientId);
        manager.roomIdAtStart = IsFreeRoomId(roomId, clientId) ? roomId : "";
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId, true);
        spawnedPlayerCount++;
    }

    // Comes from another machine. It only says whose kills these are: muting goes by the list of the room, not by this.
    private static bool IsFreeRoomId(string roomId, ulong clientId)
    {
        return GameSession.Current is ISession session && session.Players.Any(p => p.Id == roomId)
            && !Health.Players.Any(p => p.OwnerClientId != clientId && p.GetComponent<PlayerManager>().RoomId == roomId);
    }

    // Kills give XP to the whole team
    public void AwardXP(int amount)
    {
        bool isEndless = EndlessDirector.Instance != null;
        // A team meets more zombies there, but should not have more points in each area than somebody alone
        if (isEndless) amount = Mathf.Max(1, Mathf.RoundToInt(amount / Encounter.TeamFactor));
        bool leveledUp = RunProgress.AddXP(amount);
        if (IsCoop) ShowXPRpc(RunProgress.Level, RunProgress.Xp);
        if (!leveledUp) return;

        // A point to spend later instead of a menu now. Nobody comes back to life in the middle of a fight.
        if (isEndless)
        {
            foreach (Health player in Health.Players)
                if (!player.IsDead) player.HealForLevelUp();
            return;
        }

        if (IsCoop)
        {
            LevelUpTeam();
        }
        else if (Health.Local != null)
        {
            Health.Local.HealForLevelUp();
            UpgradeManager.OfferUpgrade();
        }
    }

    // Server: heals everyone a little, which respawns the dead, and holds the game until each player picked an upgrade
    private void LevelUpTeam()
    {
        foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
        {
            if (client.PlayerObject == null || !client.PlayerObject.IsSpawned) continue;

            client.PlayerObject.GetComponent<Health>().HealForLevelUp();
            pendingUpgrades.TryGetValue(client.ClientId, out int owed);
            pendingUpgrades[client.ClientId] = owed + 1;
            OfferUpgradeRpc(RpcTarget.Single(client.ClientId, RpcTargetUse.Temp));
        }
        upgradePause.Value = pendingUpgrades.Count > 0;
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void OfferUpgradeRpc(RpcParams rpcParams)
    {
        UpgradeManager.OfferUpgrade();
    }

    [Rpc(SendTo.Server)]
    public void UpgradeChosenRpc(RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;
        if (!pendingUpgrades.TryGetValue(clientId, out int owed)) return;

        if (owed > 1) pendingUpgrades[clientId] = owed - 1;
        else pendingUpgrades.Remove(clientId);
        upgradePause.Value = pendingUpgrades.Count > 0;
    }

    // Nobody should be left waiting for a player who is gone
    private void OnClientDisconnected(ulong clientId)
    {
        if (clientId == NetworkManager.LocalClientId) return;
        if (pendingUpgrades.Remove(clientId)) upgradePause.Value = pendingUpgrades.Count > 0;
        if (isActiveAndEnabled) StartCoroutine(CheckGameOverNextFrame());
    }

    // The last living player may have left, their player object is still being removed
    private IEnumerator CheckGameOverNextFrame()
    {
        yield return null;
        CheckGameOver();
    }

    // Server in coop, local in solo
    public void CheckGameOver()
    {
        if (isGameOver) return;

        if (!IsCoop)
        {
            if (Health.Local != null && !Health.Local.IsDead) return;
            isGameOver = true;
            GameOver(stats);
            return;
        }

        if (!IsSpawned || !IsServer) return;

        foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
        {
            // Still loading, they will join alive
            if (client.PlayerObject == null) return;
            if (!client.PlayerObject.GetComponent<Health>().IsDead) return;
        }

        isGameOver = true;
        GameOverRpc(stats.Seconds, ToSend(stats));
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void GameOverRpc(float seconds, PlayerStats[] players)
    {
        GameOver(Received(seconds, players));
    }

    // Runs on every peer
    private void GameOver(LevelStats result)
    {
        isGameOver = true;
        CountOtherKills(result);
        List<(string, string)> more = new List<(string, string)> { ("Team level", RunProgress.Level.ToString()) };
        if (EndlessDirector.Instance != null) more.InsertRange(0, EndlessDirector.Instance.Results);
        else if (StoryLevels.NameOf(LevelName) is string level) more.Insert(0, ("Story level", level));
        EndScreen.Show(new EndScreen.Content
        {
            title = "GAME OVER",
            titleColor = MenuUI.RED,
            look = "GameOver",
            text = IsCoop ? "Nobody is left standing." : "The virus got you.",
            stats = result,
            you = LocalPlayer,
            more = more,
            mainName = "RESTART",
            main = IsHostOrSolo ? Restart : (System.Action)null,
            waiting = "Waiting for the host to restart..."
        });
    }

    private ulong LocalPlayer => IsCoop ? NetworkManager.LocalClientId : 0;

    // One player of LevelStats on the network
    public struct PlayerStats : INetworkSerializable
    {
        public ulong Id;
        public FixedString64Bytes Name;
        public int Kills;
        public int Deaths;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Id);
            serializer.SerializeValue(ref Name);
            serializer.SerializeValue(ref Kills);
            serializer.SerializeValue(ref Deaths);
        }
    }

    private static PlayerStats[] ToSend(LevelStats result) => result.Players
        .Select(p => new PlayerStats { Id = p.Id, Name = p.Name, Kills = p.Kills, Deaths = p.Deaths }).ToArray();

    private static LevelStats Received(float seconds, PlayerStats[] players)
    {
        LevelStats result = new LevelStats { Seconds = seconds };
        foreach (PlayerStats player in players) result.Add(player.Id, player.Name.ToString(), player.Kills, player.Deaths);
        return result;
    }

    // Everybody gets back what they had when the level started, see RunProgress.EnterLevel
    private void Restart() => LoadLevel(LevelName);

    // Host in coop, local in solo. The clients follow the host.
    private void LoadLevel(string scene)
    {
        if (!isGameOver || loadingLevel) return;

        if (!IsCoop)
        {
            loadingLevel = true;
            SceneManager.LoadScene(scene);
            return;
        }

        if (!IsServer) return;
        SceneEventProgressStatus status = NetworkManager.SceneManager.LoadScene(scene, LoadSceneMode.Single);
        loadingLevel = status == SceneEventProgressStatus.Started;
        if (loadingLevel) return;
        Debug.LogWarning($"Could not load {scene}: {status}");
        EndScreen.AllowAnotherTry();
    }

    // The totals, so a client that missed some while loading is right again
    [Rpc(SendTo.NotServer, InvokePermission = RpcInvokePermission.Server)]
    private void ShowXPRpc(int level, int xp)
    {
        RunProgress.SetXP(level, xp);
    }

    // Interactables are not network objects, but their position is identical on every peer
    [Rpc(SendTo.Everyone)]
    public void ActivateInteractableRpc(Vector3 position)
    {
        foreach (InteractableObject interactable in FindObjectsByType<InteractableObject>(FindObjectsSortMode.None))
        {
            if ((interactable.transform.position - position).sqrMagnitude < 0.01f)
                interactable.Activate();
        }
    }

    // Everybody can use a health station once. The server decides who is healed, and tells only them that theirs is used.
    [Rpc(SendTo.Server)]
    public void UseHealthStationRpc(Vector3 position, RpcParams rpcParams = default)
    {
        HealthStation station = HealthStation.At(position);
        NetworkObject player = NetworkManager.SpawnManager.GetPlayerNetworkObject(rpcParams.Receive.SenderClientId);
        if (station != null && player != null) station.Heal(player.GetComponent<Health>());
    }

    [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
    public void HealthStationUsedRpc(Vector3 position, RpcParams rpcParams)
    {
        HealthStation station = HealthStation.At(position);
        if (station != null) station.Activate();
    }

    // Call on the machine that detected the hit
    public static void StrikeCable(TornCable cable)
    {
        if (MainManager.players == MainManager.Players.Coop) Instance.StrikeCableRpc(cable.transform.position);
        else cable.GoOff();
    }

    [Rpc(SendTo.Everyone)]
    private void StrikeCableRpc(Vector3 position)
    {
        foreach (TornCable cable in FindObjectsByType<TornCable>(FindObjectsSortMode.None))
            if ((cable.transform.position - position).sqrMagnitude < 0.01f) cable.GoOff();
    }

    // Server in coop, local in solo
    public void SendTrain(Vector3 position)
    {
        if (IsCoop) SendTrainRpc(position);
        else SendTrainFrom(position);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void SendTrainRpc(Vector3 position)
    {
        SendTrainFrom(position);
    }

    private static void SendTrainFrom(Vector3 position)
    {
        foreach (Train train in FindObjectsByType<Train>(FindObjectsSortMode.None))
            if ((train.transform.position - position).sqrMagnitude < 0.01f) train.Come();
    }

    // Server in coop, local in solo
    public void SendStorm()
    {
        if (IsCoop) SendStormRpc();
        else AshStorm.Come();
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void SendStormRpc()
    {
        AshStorm.Come();
    }

    // Only the picture and the sound, for what every peer shows by itself
    public void ShowExplosion(Vector3 position) => Explosion.Show(position, boom);

    // Server in coop, local in solo
    public void Explode(Vector3 position, ulong by, int playerDamage = Explosion.PLAYER_DAMAGE, Health attacker = null)
    {
        if (IsCoop) ExplodeRpc(position);
        else Explosion.Show(position, boom);
        if (Explosion.Damage(position, by, playerDamage, attacker) >= AchievementList.BOOM_KILLS) TellAboutBigBoom(by);
    }

    // Only the server knows what an explosion killed
    private void TellAboutBigBoom(ulong player)
    {
        if (player == LocalPlayer) Achievements.Add("big-boom");
        else if (IsCoop && NetworkManager.ConnectedClientsIds.Contains(player)) BigBoomRpc(RpcTarget.Single(player, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
    private void BigBoomRpc(RpcParams rpcParams)
    {
        Achievements.Add("big-boom");
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void ExplodeRpc(Vector3 position)
    {
        Explosion.Show(position, boom);
    }

    // Server in coop, local in solo
    public void CompleteLevel()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (IsCoop) LevelCompleteRpc(stats.Seconds, ToSend(stats));
        else LevelComplete(stats);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void LevelCompleteRpc(float seconds, PlayerStats[] players)
    {
        LevelComplete(Received(seconds, players));
    }

    // Runs on every peer
    private void LevelComplete(LevelStats result)
    {
        isGameOver = true;
        ObjectiveDisplay.SetObjective("");
        CountOtherKills(result);
        StartCoroutine(ShowResults(result));
    }

    private IEnumerator ShowResults(LevelStats result)
    {
        // The last kills may have brought upgrades, those come along to the next level
        yield return new WaitWhile(() => GameTime.IsFrozen);

        // What one player finds counts for the team, so this is the same for everybody
        List<(string, string)> found = new List<(string, string)>();
        bool foundAll = AddFound<StoryTerminal>(found, "Notes", log => log.isNote);
        foundAll &= AddFound<StoryTerminal>(found, "Terminals", log => !log.isNote);
        foundAll &= AddFound<ResearchCache>(found, "Hidden research data", cache => true);
        foundAll &= AddFound<Relic>(found, "Relics", relic => true);
        Achievements.CompleteLevel(LevelName, result, foundAll);

        string next = StoryLevels.After(LevelName);
        bool hasNext = next != null && Application.CanStreamedLevelBeLoaded(next);
        System.Action goOn = null;
        if (hasNext && IsHostOrSolo) goOn = () => LoadLevel(next);
        // Everybody watches it on their own
        bool isTheEnd = StoryLevels.IsLast(LevelName);
        if (isTheEnd) goOn = StoryEnding.Show;
        EndScreen.Show(new EndScreen.Content
        {
            title = "LEVEL COMPLETE",
            text = StoryLevels.EndingOf(LevelName),
            stats = result,
            you = LocalPlayer,
            found = found,
            mainName = isTheEnd ? "SEE THE ENDING" : "NEXT LEVEL",
            main = goOn,
            waiting = hasNext ? "Waiting for the host to go on..." : null
        });
    }

    // False when something is still there to be found
    private static bool AddFound<T>(List<(string, string)> lines, string name, System.Predicate<T> counts) where T : InteractableObject
    {
        int found = 0, all = 0;
        foreach (T thing in FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!counts(thing)) continue;
            all++;
            if (thing.WasUsed) found++;
        }
        if (all > 0) lines.Add((name, $"{found} / {all}"));
        return found == all;
    }
}
