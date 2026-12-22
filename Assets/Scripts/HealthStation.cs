using UnityEngine;

// Heals the whole team once, and brings back teammates who are down
public class HealthStation : InteractableObject
{
    protected override bool CanInteract()
    {
        foreach (Health player in Health.Players)
            if (player.IsHurt) return true;
        return false;
    }

    protected override void OnActivated()
    {
        Tint(Color.gray);
        if (!HasControl) return;
        foreach (Health player in Health.Players) player.GetFullHP();
    }
}
