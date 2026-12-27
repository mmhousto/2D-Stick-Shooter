using UnityEngine;

// Turns the turrets and searchlights of its room against the zombies
public class TurretTerminal : InteractableObject
{
    public Turret[] turrets = new Turret[0];
    public Searchlight[] lights = new Searchlight[0];

    protected override void OnActivated()
    {
        Sounds.Play("beep", transform.position, 0.6f);
        foreach (Turret turret in turrets) turret.ChangeSides();
        foreach (Searchlight light in lights) light.ChangeSides();
        ObjectiveDisplay.ShowMessage(lights.Length > 0 ? "The guns and the lights are on your side." : turrets.Length == 1 ? "The turret is on your side." : "The turrets are on your side.", 4f);
    }
}
