using UnityEngine;

// Players cannot open it, something else in the level does
public class RemoteDoor : InteractableObject
{
    public GameObject door;
    [Tooltip("Optional: a second door that opens with it")]
    public GameObject otherDoor;

    protected override bool CanInteract() => false;

    protected override void OnActivated()
    {
        OpenDoor(door);
        if (otherDoor != null) OpenDoor(otherDoor);
    }
}
