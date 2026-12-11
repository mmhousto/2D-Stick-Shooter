using UnityEngine;

// Opens a door
public class MyButton : InteractableObject
{
    public GameObject door;

    protected override void OnActivated()
    {
        if (door != null) Destroy(door);
        RebuildNavMesh();
    }
}
