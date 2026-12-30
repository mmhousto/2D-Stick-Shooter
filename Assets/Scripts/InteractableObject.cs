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
    private Sprite freshSprite;
    private Color freshGlow;

    // Cleared as soon as it is used, so a held interact key only asks once
    public bool Interactable
    {
        get => !requested && !activated && CanInteract();
        set => requested = !value;
    }

    // By anyone in the team
    public bool WasUsed => activated;

    public virtual bool NeedsButton => true;

    // True for what every player gets for themselves: used here, it is still there for the others
    protected virtual bool IsForEachPlayer => false;

    protected virtual bool CanInteract() => true;

    public void Interact()
    {
        if (!Interactable) return;
        requested = true;
        if (IsForEachPlayer) UseAlone();
        else ActivateForEveryone();
    }

    public void ActivateForEveryone()
    {
        if (MainManager.players == MainManager.Players.Coop)
            NetworkGameManager.Instance.ActivateInteractableRpc(transform.position);
        else
            Activate();
    }

    // Only on the machine of who uses it
    protected virtual void UseAlone() => Activate();

    // Runs on every peer, for what is there for each player only on theirs
    public void Activate()
    {
        if (activated) return;
        activated = true;

        ShowUsed();
        OnActivated();
        if (!string.IsNullOrEmpty(objectiveAfter)) ObjectiveDisplay.SetObjective(objectiveAfter);
    }

    // For one that was used before the run was stopped. Nothing happens again.
    protected void ShowAsUsed()
    {
        if (activated) return;
        activated = true;
        ShowUsed();
    }

    protected abstract void OnActivated();

    // Server in coop, local in solo: the machine that decides about enemies and health
    public static bool HasControl => MainManager.players == MainManager.Players.Solo
        || (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer);

    private void ShowUsed()
    {
        if (usedSprite != null)
        {
            SpriteRenderer picture = GetComponent<SpriteRenderer>();
            freshSprite = picture.sprite;
            picture.sprite = usedSprite;
        }
        if (TryGetComponent(out Light2D glow))
        {
            freshGlow = glow.color;
            glow.color = usedGlow;
        }
    }

    // For things that work again and again. Call it on every peer, after the same time.
    protected void MakeUsableAgain()
    {
        if (!activated) return;
        requested = false;
        activated = false;
        if (usedSprite != null) GetComponent<SpriteRenderer>().sprite = freshSprite;
        if (TryGetComponent(out Light2D glow)) glow.color = freshGlow;
    }

    protected static void OpenDoor(GameObject door)
    {
        if (door != null)
        {
            Sounds.Play("door", Sounds.MiddleOf(door), 0.7f);
            Destroy(door);
        }
        LevelNavMesh.Rebuild();
    }
}
