using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Base for anything a player can use with Interact. Handles coop: the activation runs on every peer.
public abstract class InteractableObject : MonoBehaviour, IInteractable
{
    [Tooltip("Optional: the objective shown once this has been used")]
    public string objectiveAfter;
    [Tooltip("Optional: the picture once this has been used")]
    public Sprite usedSprite;
    [Tooltip("The color its light changes to once used. Black turns the light off.")]
    public Color usedGlow = Color.black;

    private bool requested;
    private bool activated;

    // Cleared as soon as it is used, so a held interact key only asks once
    public bool Interactable
    {
        get => !requested && !activated && CanInteract();
        set => requested = !value;
    }

    // By anyone in the team
    public bool WasUsed => activated;

    public virtual bool NeedsButton => true;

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

        ShowUsed();
        OnActivated();
        if (!string.IsNullOrEmpty(objectiveAfter)) ObjectiveDisplay.SetObjective(objectiveAfter);
    }

    protected abstract void OnActivated();

    // Server in coop, local in solo: the machine that decides about enemies and health
    protected static bool HasControl => MainManager.players == MainManager.Players.Solo
        || (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer);

    private void ShowUsed()
    {
        if (usedSprite != null) GetComponent<SpriteRenderer>().sprite = usedSprite;
        if (TryGetComponent(out Light2D glow)) glow.color = usedGlow;
    }

    protected static void OpenDoor(GameObject door)
    {
        if (door != null) Destroy(door);
        LevelNavMesh.Rebuild();
    }
}
