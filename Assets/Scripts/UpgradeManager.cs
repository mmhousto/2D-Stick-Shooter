using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    private const float TIME_TO_CHOOSE = 25f;

    private static UpgradeButtonManager upgradeMenu;
    private static int upgradesOwed;
    private static float timeLeft;
    private TextMeshProUGUI statusLabel;

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;

    private void Awake()
    {
        upgradesOwed = 0;
        upgradeMenu = FindFirstObjectByType<UpgradeButtonManager>(FindObjectsInactive.Include);
    }

    private void Start()
    {
        upgradeMenu.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (upgradesOwed > 0)
        {
            // Also reopens the menu when several level ups were earned at once
            if (!upgradeMenu.gameObject.activeSelf)
                upgradeMenu.Open();

            TickTimer();
        }

        if (upgradesOwed > 0)
            ShowStatus($"Choose an upgrade: {Mathf.CeilToInt(timeLeft)}", TextAlignmentOptions.Bottom);
        else if (IsCoop && GameTime.IsFrozen && !EndScreen.IsOpen)
            ShowStatus("Waiting for other players...", TextAlignmentOptions.Center);
        else
            ShowStatus("", TextAlignmentOptions.Center);
    }

    private void TickTimer()
    {
        // The pause menu stops a solo game, so it stops the timer too. Coop keeps counting for the others.
        if (!IsCoop && PauseManager.isPaused) return;

        timeLeft = Mathf.Max(0, timeLeft - Time.unscaledDeltaTime);
        if (timeLeft > 0) return;

        int owed = upgradesOwed;
        upgradeMenu.First.GetComponent<Button>().onClick.Invoke();

        // Never hold up the game because a button is not hooked up
        if (upgradesOwed == owed) UpgradeChosen();
    }

    public static void OfferUpgrade()
    {
        if (upgradesOwed == 0) timeLeft = TIME_TO_CHOOSE;
        upgradesOwed++;
        Sounds.PlayHere("upgrade", 0.7f);
        if (!IsCoop) GameTime.SetUpgradePause(true);
    }

    // Called by every upgrade the menu buttons trigger
    public static void UpgradeChosen()
    {
        if (upgradesOwed == 0) return;
        Sounds.PlayHere("upgrade-taken", 0.5f);
        upgradesOwed--;
        timeLeft = TIME_TO_CHOOSE;
        upgradeMenu.gameObject.SetActive(false);

        if (IsCoop)
            NetworkGameManager.Instance.UpgradeChosenRpc();
        else if (upgradesOwed == 0)
            GameTime.SetUpgradePause(false);
    }

    private void ShowStatus(string text, TextAlignmentOptions alignment)
    {
        if (statusLabel == null)
        {
            if (text == "") return;

            Canvas canvas = upgradeMenu.GetComponentInParent<Canvas>(true).rootCanvas;
            statusLabel = new GameObject("Upgrade Status").AddComponent<TextMeshProUGUI>();
            statusLabel.transform.SetParent(canvas.transform, false);
            statusLabel.rectTransform.anchorMin = Vector2.zero;
            statusLabel.rectTransform.anchorMax = Vector2.one;
            statusLabel.rectTransform.sizeDelta = Vector2.zero;
            statusLabel.margin = new Vector4(0, 40, 0, 40);
            statusLabel.font = upgradeMenu.GetComponentInChildren<TextMeshProUGUI>(true).font;
            statusLabel.raycastTarget = false;
        }

        if (statusLabel.text == text) return;
        statusLabel.text = text;
        statusLabel.alignment = alignment;
    }
}
