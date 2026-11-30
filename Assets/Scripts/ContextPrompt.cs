using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ContextPrompt : MonoBehaviour
{
    private GetPlayerInput input;
    private GameObject contextPrompt;
    private TextMeshProUGUI context;
    private Image contextImage;

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || GetComponent<NetworkObject>().IsLocalPlayer;

    // Start is called before the first frame update
    void Start()
    {
        if (!IsLocal) return;
        input = GetComponent<GetPlayerInput>();
        contextPrompt = GameObject.FindWithTag("ContextPrompt");
        context = contextPrompt.GetComponentInChildren<TextMeshProUGUI>(true);
        contextImage = contextPrompt.GetComponentInChildren<Image>(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (context == null) return;
        if (collision.TryGetComponent(out IInteractable interactable))
        {
            if(interactable.Interactable)
                context.gameObject.SetActive(true);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (input == null) return;
        if (collision.TryGetComponent(out IInteractable interactable) && input.isInteracting)
        {
            if (interactable.Interactable)
                interactable.Interact();
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (context == null) return;
        if (collision.TryGetComponent(out IInteractable interactable))
        {
            context.gameObject.SetActive(false);
        }
    }
}
