using System.Linq;
using UnityEngine;

// Opens for good once all of its plates are down at the same time. Two players can do that, or one with something heavy.
public class PlateDoor : InteractableObject
{
    public GameObject door;
    public PressurePlate[] plates = new PressurePlate[0];

    protected override bool CanInteract() => false;

    private void Update()
    {
        if (HasControl && !WasUsed && plates.All(plate => plate.IsDown)) ActivateForEveryone();
    }

    protected override void OnActivated()
    {
        OpenDoor(door);
    }
}
