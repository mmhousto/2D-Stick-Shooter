using System.Collections.Generic;
using UnityEngine;

// The door opens once every switch in the level is on
public class PowerSwitch : InteractableObject
{
    private static readonly List<PowerSwitch> all = new List<PowerSwitch>();

    public GameObject door;
    [Tooltip("The objective shown once every switch is on")]
    public string objectiveWhenPowered;

    private bool isOn;

    private void OnEnable()
    {
        all.Add(this);
    }

    private void OnDisable()
    {
        all.Remove(this);
    }

    protected override void OnActivated()
    {
        isOn = true;
        Tint(Color.green);

        int on = 0;
        foreach (PowerSwitch powerSwitch in all)
            if (powerSwitch.isOn) on++;

        if (on < all.Count)
        {
            ObjectiveDisplay.SetObjective($"Restore the power ({on}/{all.Count})");
            return;
        }
        OpenDoor(door);
        ObjectiveDisplay.SetObjective(objectiveWhenPowered);
    }
}
