using System.Collections;
using NavMeshPlus.Components;
using UnityEngine;

// Base for anything a player can use with Interact. Handles coop: the activation runs on every peer.
public abstract class InteractableObject : MonoBehaviour, IInteractable
{
    [Tooltip("Rebuilt after activation, when the interactable changes where enemies can walk")]
    public NavMeshSurface surface;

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

    protected void RebuildNavMesh()
    {
        if (surface != null) StartCoroutine(BuildNavMesh());
    }

    // A frame later, so objects destroyed this frame are gone
    private IEnumerator BuildNavMesh()
    {
        yield return null;
        yield return surface.BuildNavMeshAsync();
    }
}
