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
    private const float LEVEL_COMPLETE_SECONDS = 4f;

    // Server only: how many upgrades each player still has to pick
    private readonly Dictionary<ulong, int> pendingUpgrades = new Dictionary<ulong, int>();
    private NetworkVariable<bool> upgradePause = new NetworkVariable<bool>();

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;

    private void Awake()
    {
        Instance = this;
        GameTime.Reset();
    }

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
            GameOver();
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
        GameOverRpc();
    }

    [Rpc(SendTo.Everyone)]
    private void GameOverRpc()
    {
        GameOver();
    }

    // Runs on every peer. TODO: show the game over screen here (stats, Go Home, Restart)
    private void GameOver()
    {
        GameSession.GoHome();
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

        if (IsCoop) LevelCompleteRpc();
        else LevelComplete();
    }

    [Rpc(SendTo.Everyone)]
    private void LevelCompleteRpc()
    {
        LevelComplete();
    }

    // Runs on every peer. TODO: results screen
    private void LevelComplete()
    {
        isGameOver = true;
        ObjectiveDisplay.SetObjective("");
        ObjectiveDisplay.ShowMessage(StoryLevels.EndingOf(gameObject.scene.name), LEVEL_COMPLETE_SECONDS);
        StartCoroutine(ContinueStory());
    }

    private IEnumerator ContinueStory()
    {
        yield return new WaitForSecondsRealtime(LEVEL_COMPLETE_SECONDS);
        // The last kills may have brought upgrades, those come along to the next level
        yield return new WaitWhile(() => GameTime.IsFrozen);

        string next = StoryLevels.After(gameObject.scene.name);
        if (next == null || !Application.CanStreamedLevelBeLoaded(next)) GameSession.GoHome();
        else if (!IsCoop) SceneManager.LoadScene(next);
        // The clients follow
        else if (IsServer) NetworkManager.SceneManager.LoadScene(next, LoadSceneMode.Single);
    }
}
