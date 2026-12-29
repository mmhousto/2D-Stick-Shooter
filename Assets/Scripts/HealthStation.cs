using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Heals each player once. In the story it also brings back teammates who are down, which uses up theirs.
// In Endless only the end of a lockdown does that.
public class HealthStation : InteractableObject
{
    // A bit more than its trigger, the server sees players where they were a moment ago
    private const float REACH = 4f;

    // Server only in coop
    private readonly HashSet<ulong> users = new HashSet<ulong>();

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;
    private static bool BringsBack => EndlessDirector.Instance == null;

    protected override bool IsForEachPlayer => true;

    protected override bool CanInteract()
    {
        if (Health.Local == null || Health.Local.IsDead) return false;
        if (Health.Local.IsHurt) return true;
        foreach (Health player in Health.Players)
            if (player.IsDead && BringsBack) return true;
        return false;
    }

    protected override void UseAlone()
    {
        if (IsCoop)
        {
            NetworkGameManager.Instance.UseHealthStationRpc(transform.position);
            return;
        }
        Health.Local.GetFullHP();
        Activate();
    }

    protected override void OnActivated()
    {
        Sounds.Play("heal", transform.position, 0.6f);
    }

    public static HealthStation At(Vector3 position)
    {
        foreach (HealthStation station in FindObjectsByType<HealthStation>(FindObjectsSortMode.None))
            if ((station.transform.position - position).sqrMagnitude < 0.01f) return station;
        return null;
    }

    // Server. Whoever asks has to stand there, and nobody gets it twice.
    public void Heal(Health user)
    {
        if (user.IsDead || users.Contains(user.OwnerClientId)) return;
        if (Vector2.Distance(user.transform.position, transform.position) > REACH) return;

        HealOnce(user);
        if (!BringsBack) return;
        foreach (Health player in Health.Players)
            if (player.IsDead) HealOnce(player);
    }

    private void HealOnce(Health player)
    {
        if (!users.Add(player.OwnerClientId)) return;
        player.GetFullHP();
        NetworkGameManager game = NetworkGameManager.Instance;
        game.HealthStationUsedRpc(transform.position, game.RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Temp));
    }
}
