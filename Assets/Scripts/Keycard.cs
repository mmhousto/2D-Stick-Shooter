using UnityEngine;

// Picked up once for the whole team, unlocks every KeycardDoor in the level
public class Keycard : InteractableObject
{
    public static bool Collected { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        Collected = false;
    }

    private void Awake()
    {
        Collected = false;
    }

    protected override void OnActivated()
    {
        Sounds.Play("pickup", transform.position, 0.7f, 1.2f);
        Collected = true;
        gameObject.SetActive(false);
    }
}
