using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ContextPrompt : MonoBehaviour
{
    [Tooltip("The interact button, shown in the prompt")]
    public Sprite keyboardButton;
    public Sprite gamepadButton;

    private GetPlayerInput input;
    private PlayerInput playerInput;
    private GameObject contextPrompt;
    private TextMeshProUGUI context;
    private Image contextImage;
    private GameObject panel;

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || GetComponent<NetworkObject>().IsLocalPlayer;

    // Start is called before the first frame update
    void Start()
    {
        if (!IsLocal) return;
        input = GetComponent<GetPlayerInput>();
        playerInput = GetComponent<PlayerInput>();
        contextPrompt = GameObject.FindWithTag("ContextPrompt");
        context = contextPrompt.GetComponentInChildren<TextMeshProUGUI>(true);
        contextImage = contextPrompt.GetComponentInChildren<Image>(true);
        AddPanel();
    }

    // Gray background behind the prompt, sized for the text and the key icon in it
    private void AddPanel()
    {
        RectTransform prompt = context.rectTransform;
        Image background = new GameObject("Panel").AddComponent<Image>();
        background.color = HudPanel.BACKGROUND;
        background.raycastTarget = false;
        panel = background.gameObject;

        RectTransform rect = background.rectTransform;
        rect.SetParent(prompt.parent, false);
        rect.SetAsFirstSibling();
        rect.anchorMin = prompt.anchorMin;
        rect.anchorMax = prompt.anchorMax;
        rect.anchoredPosition = prompt.anchoredPosition;
        rect.sizeDelta = new Vector2(420f, 64f);
        panel.SetActive(false);
    }

    private void ShowPrompt(bool show)
    {
        if (show) contextImage.sprite = playerInput.currentControlScheme == "Gamepad" ? gamepadButton : keyboardButton;
        context.gameObject.SetActive(show);
        panel.SetActive(show);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (context == null) return;
        if (collision.TryGetComponent(out IInteractable interactable))
        {
            if (interactable.NeedsButton && interactable.Interactable)
                ShowPrompt(true);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (input == null) return;
        if (collision.TryGetComponent(out IInteractable interactable) && (input.isInteracting || !interactable.NeedsButton))
        {
            if (interactable.Interactable)
            {
                interactable.Interact();
                // Used up, so there is nothing left to press the key for
                if (context != null && interactable.NeedsButton && !interactable.Interactable) ShowPrompt(false);
            }
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (context == null) return;
        if (collision.TryGetComponent(out IInteractable interactable) && interactable.NeedsButton)
        {
            ShowPrompt(false);
        }
    }
}
