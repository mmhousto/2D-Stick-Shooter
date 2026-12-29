using UnityEngine;

// Turns the turrets of its room against the zombies
public class TurretTerminal : InteractableObject
{
    public Turret[] turrets = new Turret[0];

    protected override void OnActivated()
    {
        Sounds.Play("beep", transform.position, 0.6f);
        foreach (Turret turret in turrets) turret.ChangeSides();
        ObjectiveDisplay.ShowMessage(turrets.Length == 1 ? "The turret is on your side." : "The turrets are on your side.", 4f);
    }
}
