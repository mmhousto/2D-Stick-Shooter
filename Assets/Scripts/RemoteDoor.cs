using UnityEngine;

// Players cannot open it, something else in the level does
public class RemoteDoor : InteractableObject
{
    public GameObject door;

    protected override bool CanInteract() => false;

    protected override void OnActivated()
    {
        OpenDoor(door);
    }
}
