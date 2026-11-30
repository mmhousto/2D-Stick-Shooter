using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NavMeshPlus.Extensions;
using NavMeshPlus.Components;

public class MyButton : MonoBehaviour, IInteractable
{
    public bool Interactable { get; set; }
    public GameObject door;
    public NavMeshSurface surface;
    private bool pressed;

    private void Start()
    {
        Interactable = true;
    }

    private IEnumerator BuildNavMesh()
    {
        yield return null;
        AsyncOperation operation = surface.BuildNavMeshAsync();
        while (!operation.isDone)
        {
            yield return operation;
        }

    }

    // Cleared immediately so a held interact key only asks once
    public void Interact()
    {
        if (!Interactable) return;
        Interactable = false;

        if (MainManager.players == MainManager.Players.Coop)
            NetworkGameManager.Instance.PressButtonRpc(transform.position);
        else
            Press();
    }

    // Runs on every peer
    public void Press()
    {
        if (pressed) return;
        pressed = true;
        Interactable = false;
        Destroy(door);
        StartCoroutine(BuildNavMesh());
    }
}
