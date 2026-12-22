using UnityEngine;

// A weapon lying around. The whole team gets it, like everything else players find.
public class WeaponPickup : InteractableObject
{
    public Weapon weapon;

    protected override bool CanInteract() => PlayerWeapons.Local != null && PlayerWeapons.Local.CanTake(weapon);

    protected override void OnActivated()
    {
        if (PlayerWeapons.Local != null) PlayerWeapons.Local.Take(weapon);
        gameObject.SetActive(false);
    }
}
