using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ContextPrompt : MonoBehaviour
{
    private GetPlayerInput input;
    private bool usedGamepad;
    private GameObject contextPrompt;
    private TextMeshProUGUI context;
    private RectTransform panel;
    private const float STANDARD_WIDTH = 470f;
    private const float MARGIN = 70f;
    // Smaller than in other texts, so it stays inside the border, and up a little to the middle of the letters
    private const string SMALLER = "<voffset=0.05em><size=70%>{0}</size></voffset>";

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || GetComponent<NetworkObject>().IsLocalPlayer;

    // Start is called before the first frame update
    void Start()
    {
        if (!IsLocal) return;
        input = GetComponent<GetPlayerInput>();
        contextPrompt = GameObject.FindWithTag("ContextPrompt");
        context = contextPrompt.GetComponentInChildren<TextMeshProUGUI>(true);
        context.alignment = TextAlignmentOptions.Midline;
        // Its picture of the key, the text has one of its own now
        contextPrompt.GetComponentInChildren<Image>(true).gameObject.SetActive(false);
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
            usedGamepad = Controls.UsingGamepad;
            string sign = Controls.SignOf("Interact");
            // Not the name of a key without a picture
            if (sign.StartsWith("<sprite")) sign = string.Format(SMALLER, sign);
            context.text = $"Press {sign} to Interact";
            float width = Mathf.Max(STANDARD_WIDTH, context.preferredWidth + MARGIN);
            panel.sizeDelta = new Vector2(width, panel.sizeDelta.y);
            panel.localScale = context.rectTransform.localScale = Vector3.one * GameSettings.TextScale;
        }
        context.gameObject.SetActive(show);
        panel.gameObject.SetActive(show);
    }

    // Somebody can take the controller while standing there
    private void Update()
    {
        if (context != null && context.gameObject.activeSelf && usedGamepad != Controls.UsingGamepad) ShowPrompt(true);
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
        if ((input.isInteracting && !Leaderboard.IsOpen) || !interactable.NeedsButton)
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
