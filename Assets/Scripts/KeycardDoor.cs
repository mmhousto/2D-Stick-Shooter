using UnityEngine;

// A door that opens once the team has the Keycard
public class KeycardDoor : InteractableObject
{
    public GameObject door;

    protected override bool CanInteract() => Keycard.Collected;

    protected override void OnActivated()
    {
        if (door != null) Destroy(door);
        RebuildNavMesh();
        gameObject.SetActive(false);
    }
}
