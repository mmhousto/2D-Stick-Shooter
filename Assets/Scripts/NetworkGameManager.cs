using Unity.Netcode;
using UnityEngine;

public class NetworkGameManager : NetworkBehaviour
{
    public static NetworkGameManager Instance { get; private set; }

    public GameObject playerPrefab;
    public Transform[] spawnPoints;
    public Transform[] enemySpawnPoints;
    private int spawnedPlayerCount = 0;

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;

    private void Awake()
    {
        Instance = this;
        GameTime.Resume();
    }

    void Start()
    {
        if (IsCoop)
        {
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
        if (IsCoop) AwardXPRpc(amount);
        else XPManager.IncreaseXP(amount);
    }

    [Rpc(SendTo.Everyone)]
    private void AwardXPRpc(int amount)
    {
        XPManager.IncreaseXP(amount);
    }

    // Buttons are not network objects, but their position is identical on every peer
    [Rpc(SendTo.Everyone)]
    public void PressButtonRpc(Vector3 position)
    {
        foreach (MyButton button in FindObjectsByType<MyButton>(FindObjectsSortMode.None))
        {
            if ((button.transform.position - position).sqrMagnitude < 0.01f)
                button.Press();
        }
    }
}
