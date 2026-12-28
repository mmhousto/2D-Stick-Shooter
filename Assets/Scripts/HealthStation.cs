using UnityEngine;

// Heals the whole team once, and brings back teammates who are down. In Endless only the end of a lockdown does that.
public class HealthStation : InteractableObject
{
    protected override bool CanInteract()
    {
        foreach (Health player in Health.Players)
            if (player.IsHurt && Heals(player)) return true;
        return false;
    }

    protected override void OnActivated()
    {
        Sounds.Play("heal", transform.position, 0.6f);
        if (!HasControl) return;
        foreach (Health player in Health.Players)
            if (Heals(player)) player.GetFullHP();
    }

    private static bool Heals(Health player) => EndlessDirector.Instance == null || !player.IsDead;
}
