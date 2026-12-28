using UnityEngine;

// In the safe rooms of Endless. Opens the upgrades only for the player who uses it, the game goes on for everybody.
public class UpgradeTerminal : MonoBehaviour, IInteractable
{
    // Nobody but the interface needs to set it
    public bool Interactable
    {
        get => !UpgradeShop.IsOpen && EndlessDirector.Instance != null && EndlessDirector.Instance.IsShopOpen;
        set { }
    }

    public bool NeedsButton => true;

    public void Interact()
    {
        if (Interactable) UpgradeShop.Open();
    }
}
