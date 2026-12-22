using Unity.Netcode;
using UnityEngine;

// Base for anything a player can use with Interact. Handles coop: the activation runs on every peer.
public abstract class InteractableObject : MonoBehaviour, IInteractable
{
    [Tooltip("Optional: the objective shown once this has been used")]
    public string objectiveAfter;

    private bool requested;
    private bool activated;

    // Cleared as soon as it is used, so a held interact key only asks once
    public bool Interactable
    {
        get => !requested && !activated && CanInteract();
        set => requested = !value;
    }

    protected virtual bool CanInteract() => true;

    public void Interact()
    {
        if (!Interactable) return;
        requested = true;
        ActivateForEveryone();
    }

    public void ActivateForEveryone()
    {
        if (MainManager.players == MainManager.Players.Coop)
            NetworkGameManager.Instance.ActivateInteractableRpc(transform.position);
        else
            Activate();
    }

    // Runs on every peer
    public void Activate()
    {
        if (activated) return;
        activated = true;

        OnActivated();
        if (!string.IsNullOrEmpty(objectiveAfter)) ObjectiveDisplay.SetObjective(objectiveAfter);
    }

    protected abstract void OnActivated();

    // Server in coop, local in solo: the machine that decides about enemies and health
    protected static bool HasControl => MainManager.players == MainManager.Players.Solo
        || (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer);

    protected void Tint(Color color)
    {
        if (TryGetComponent(out SpriteRenderer sprite)) sprite.color = color;
    }

    protected static void OpenDoor(GameObject door)
    {
        if (door != null) Destroy(door);
        LevelNavMesh.Rebuild();
    }
}
