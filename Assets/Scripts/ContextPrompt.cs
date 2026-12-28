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
    private RectTransform panel;
    private string standardText;
    private const float STANDARD_WIDTH = 470f;
    private const float MARGIN = 70f;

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
        standardText = context.text;
        AddPanel();
    }

    // Background behind the prompt, sized for the text and the key icon in it
    private void AddPanel()
    {
        RectTransform prompt = context.rectTransform;
        Image background = new GameObject("Panel").AddComponent<Image>();
        background.color = HudPanel.BACKGROUND;
        MenuUI.Dress(background, "PromptPanel");
        background.raycastTarget = false;

        RectTransform rect = background.rectTransform;
        panel = rect;
        rect.SetParent(prompt.parent, false);
        rect.SetAsFirstSibling();
        rect.anchorMin = prompt.anchorMin;
        rect.anchorMax = prompt.anchorMax;
        rect.anchoredPosition = prompt.anchoredPosition;
        rect.sizeDelta = new Vector2(STANDARD_WIDTH, 72f);
        panel.gameObject.SetActive(false);
    }

    private void ShowPrompt(bool show)
    {
        if (show)
        {
            // There is only a picture of the standard button, any other one is written
            bool isStandard = Controls.IsStandard("Interact");
            contextImage.gameObject.SetActive(isStandard);
            contextImage.sprite = playerInput.currentControlScheme == "Gamepad" ? gamepadButton : keyboardButton;
            context.text = isStandard ? standardText : $"Press {Controls.NameOf("Interact")} to Interact";
            float width = isStandard ? STANDARD_WIDTH : Mathf.Max(STANDARD_WIDTH, context.preferredWidth + MARGIN);
            panel.sizeDelta = new Vector2(width, panel.sizeDelta.y);
            panel.localScale = context.rectTransform.localScale = Vector3.one * GameSettings.TextScale;
        }
        context.gameObject.SetActive(show);
        panel.gameObject.SetActive(show);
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
        if (input == null || !collision.TryGetComponent(out IInteractable interactable)) return;
        // What can be used again, like the upgrades after closing them
        if (context != null && interactable.NeedsButton && interactable.Interactable && !context.gameObject.activeSelf) ShowPrompt(true);
        if (input.isInteracting || !interactable.NeedsButton)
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
