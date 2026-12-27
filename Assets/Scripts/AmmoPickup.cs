// A box with ammo for every weapon the team carries. Picked up by walking over it, and stays while there is no use for it.
public class AmmoPickup : InteractableObject
{
    public override bool NeedsButton => false;

    protected override bool CanInteract() => PlayerWeapons.Local != null && PlayerWeapons.Local.NeedsAmmo;

    protected override void OnActivated()
    {
        Sounds.Play("pickup", transform.position, 0.6f);
        if (PlayerWeapons.Local != null) PlayerWeapons.Local.TakeAmmoBox();
        gameObject.SetActive(false);
    }
}
