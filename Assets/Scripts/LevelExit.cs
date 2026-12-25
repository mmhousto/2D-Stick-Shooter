using Unity.Netcode;
using UnityEngine;

// Completes the level once every living player stands inside
[RequireComponent(typeof(Collider2D))]
public class LevelExit : MonoBehaviour
{
    [Tooltip("Optional: what has to be used before anybody can leave")]
    public InteractableObject needs;

    private Collider2D area;

    private void Awake()
    {
        area = GetComponent<Collider2D>();
        area.isTrigger = true;
    }

    private void Update()
    {
        // The server decides in coop
        if (MainManager.players == MainManager.Players.Coop && !NetworkManager.Singleton.IsServer) return;

        if (needs != null && !needs.WasUsed) return;

        int alive = 0;
        foreach (Health player in Health.Players)
        {
            if (player.IsDead) continue;
            if (!area.OverlapPoint(player.transform.position)) return;
            alive++;
        }

        if (alive > 0) NetworkGameManager.Instance.CompleteLevel();
    }
}
