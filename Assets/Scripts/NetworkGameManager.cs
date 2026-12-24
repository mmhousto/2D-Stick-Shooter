using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkGameManager : NetworkBehaviour
{
    public static NetworkGameManager Instance { get; private set; }

    public GameObject playerPrefab;
    public Transform[] spawnPoints;
    public Transform[] enemySpawnPoints;
    private int spawnedPlayerCount = 0;
    private bool isGameOver;
    private bool loadingLevel;

    // Counted by the server in coop, local in solo
    private LevelStats stats;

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
    }

    private string LevelName => gameObject.scene.name;
    private bool IsHostOrSolo => !IsCoop || IsServer;

    // Real time without the pauses. Slow motion is no way to get a better time.
    private void Update()
    {
        if (!isGameOver && !GameTime.IsFrozen) stats.Seconds += Mathf.Min(Time.unscaledDeltaTime, Time.maximumDeltaTime);
    }

    public void CountKill() => stats.Kills++;
    public void CountDeath() => stats.Deaths++;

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

            // Not earlier: the host's scene objects spawn before clients are told to load the scene
            if (NetworkManager.IsServer) SpawnPlayer(NetworkManager.LocalClientId);
            return;
        }

        GameObject player = Instantiate(playerPrefab, spawnPoints[0].position, Quaternion.identity);
        AttachEnemySpawnPoints(player.transform, 0);
    }

    // Clients ask for their player once their copy of the scene is spawned
    protected override void OnInSceneObjectsSpawned()
    {
        if (IsCoop && !IsServer) RequestPlayerRpc();
    }

    [Rpc(SendTo.Server)]
    private void RequestPlayerRpc(RpcParams rpcParams = default)
    {
        SpawnPlayer(rpcParams.Receive.SenderClientId);
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId) != null) return;

        Vector3 position = spawnPoints[spawnedPlayerCount % spawnPoints.Length].position;
        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId, true);
        AttachEnemySpawnPoints(player.transform, spawnedPlayerCount);
        spawnedPlayerCount++;
    }

    private void AttachEnemySpawnPoints(Transform player, int index)
    {
        if (MainManager.mode != MainManager.Mode.Endless || index >= enemySpawnPoints.Length) return;
        if (enemySpawnPoints[index] == null) return;

        enemySpawnPoints[index].SetParent(player);
        enemySpawnPoints[index].localPosition = Vector3.zero;
        enemySpawnPoints[index].gameObject.SetActive(true);
    }

    // Kills give XP to the whole team
    public void AwardXP(int amount)
    {
        bool leveledUp = RunProgress.AddXP(amount);
        if (IsCoop) ShowXPRpc(RunProgress.Level, RunProgress.Xp);
        if (!leveledUp) return;

        if (IsCoop)
        {
            LevelUpTeam();
        }
        else if (Health.Local != null)
        {
            Health.Local.GetFullHP();
            UpgradeManager.OfferUpgrade();
        }
    }

    // Server: heals everyone, which respawns the dead, and holds the game until each player picked an upgrade
    private void LevelUpTeam()
    {
        foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
        {
            if (client.PlayerObject == null || !client.PlayerObject.IsSpawned) continue;

            client.PlayerObject.GetComponent<Health>().GetFullHP();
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
        GameOverRpc(stats.Seconds, stats.Kills, stats.Deaths);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void GameOverRpc(float seconds, int kills, int deaths)
    {
        GameOver(new LevelStats { Seconds = seconds, Kills = kills, Deaths = deaths });
    }

    // Runs on every peer
    private void GameOver(LevelStats result)
    {
        isGameOver = true;
        List<(string, string)> lines = Lines(result);
        lines.Add(("Team level", RunProgress.Level.ToString()));
        EndScreen.Show("GAME OVER", IsCoop ? "Nobody is left standing." : "The virus got you.", lines,
            "RESTART", IsHostOrSolo ? Restart : (System.Action)null, "Waiting for the host to restart...");
    }

    private static List<(string, string)> Lines(LevelStats result) => new List<(string, string)>
    {
        ("Time", result.Time), ("Kills", result.Kills.ToString()), ("Deaths", result.Deaths.ToString())
    };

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

    // Server in coop, local in solo
    public void Explode(Vector3 position)
    {
        if (IsCoop) ExplodeRpc(position);
        else Explosion.Show(position);
        Explosion.Damage(position);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void ExplodeRpc(Vector3 position)
    {
        Explosion.Show(position);
    }

    // Server in coop, local in solo
    public void CompleteLevel()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (IsCoop) LevelCompleteRpc(stats.Seconds, stats.Kills, stats.Deaths);
        else LevelComplete(stats);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void LevelCompleteRpc(float seconds, int kills, int deaths)
    {
        LevelComplete(new LevelStats { Seconds = seconds, Kills = kills, Deaths = deaths });
    }

    // Runs on every peer
    private void LevelComplete(LevelStats result)
    {
        isGameOver = true;
        ObjectiveDisplay.SetObjective("");
        StartCoroutine(ShowResults(result));
    }

    private IEnumerator ShowResults(LevelStats result)
    {
        // The last kills may have brought upgrades, those come along to the next level
        yield return new WaitWhile(() => GameTime.IsFrozen);

        List<(string, string)> lines = Lines(result);
        AddLogs(lines, "Notes found", areNotes: true);
        AddLogs(lines, "Terminals read", areNotes: false);

        string next = StoryLevels.After(LevelName);
        bool hasNext = next != null && Application.CanStreamedLevelBeLoaded(next);
        System.Action goOn = null;
        if (hasNext && IsHostOrSolo) goOn = () => LoadLevel(next);
        EndScreen.Show("LEVEL COMPLETE", StoryLevels.EndingOf(LevelName), lines,
            "NEXT LEVEL", goOn, hasNext ? "Waiting for the host to go on..." : null);
    }

    // What one player reads counts for the team, so this is the same for everybody
    private static void AddLogs(List<(string, string)> lines, string name, bool areNotes)
    {
        int found = 0, all = 0;
        foreach (StoryTerminal log in FindObjectsByType<StoryTerminal>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (log.isNote != areNotes) continue;
            all++;
            if (log.WasUsed) found++;
        }
        if (all > 0) lines.Add((name, $"{found} / {all}"));
    }
}
