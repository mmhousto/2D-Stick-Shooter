using UnityEngine;

// Opens a door
public class MyButton : InteractableObject
{
    public GameObject door;

    protected override void OnActivated()
    {
        Sounds.Play("button", transform.position, 0.6f);
        OpenDoor(door);
    }
}
