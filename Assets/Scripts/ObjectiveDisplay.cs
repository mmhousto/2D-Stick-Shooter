using System.Collections;
using TMPro;
using UnityEngine;

// Story text for a level: the current objective in the top left corner, and messages in the bottom quarter
public class ObjectiveDisplay : MonoBehaviour
{
    [TextArea(2, 5)] public string intro;
    public float introSeconds = 6f;
    public string firstObjective;

    private static ObjectiveDisplay instance;
    private HudPanel objectivePanel;
    private HudPanel messagePanel;
    private Coroutine hideMessage;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        Canvas canvas = FindHud();
        if (canvas == null) return;

        TMP_FontAsset font = canvas.GetComponentInChildren<TextMeshProUGUI>(true)?.font;
        objectivePanel = HudPanel.Create(canvas.transform, "Objective", Vector2.up, Vector2.up, new Vector2(30f, -30f), 600f, 30f, font);
        // Hangs down from a quarter of the screen height. The interact prompt goes below it, the player's bars to the left.
        messagePanel = HudPanel.Create(canvas.transform, "Story Message", new Vector2(0.5f, 0.25f), new Vector2(0.5f, 1f), Vector2.zero, 840f, 28f, font);

        SetObjective(firstObjective);
        // Once is enough, trying again goes straight into the level
        string opening = StoryLevels.OpeningOf(gameObject.scene.name);
        if (opening == null) ShowMessage(intro, introSeconds);
        else if (!NetworkGameManager.IsNewTry) StoryCard.Show(opening);
    }

    public static void SetObjective(string objective)
    {
        if (instance == null || instance.objectivePanel == null) return;
        // Not for the one a level starts with
        if (!string.IsNullOrEmpty(objective) && Time.timeSinceLevelLoad > 1f) Sounds.PlayHere("objective", 0.45f);
        instance.objectivePanel.Show(string.IsNullOrEmpty(objective) ? "" : $"Objective: {objective}");
    }

    // Without a frame it goes on the plain gray panel
    public static void ShowMessage(string message, float seconds, Sprite frame = null, Color? textColor = null)
    {
        if (instance == null || instance.messagePanel == null) return;

        instance.messagePanel.Show(message, frame, textColor);
        if (instance.hideMessage != null) instance.StopCoroutine(instance.hideMessage);
        instance.hideMessage = instance.StartCoroutine(instance.HideMessage(seconds));
    }

    // Real time, so it still clears while an upgrade menu has the game paused
    private IEnumerator HideMessage(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds * GameSettings.MessageTimeScale);
        messagePanel.Show("");
        hideMessage = null;
    }

    public static Canvas FindHud()
    {
        XPManager xp = FindFirstObjectByType<XPManager>();
        if (xp != null && xp.xpBar != null) return xp.xpBar.GetComponentInParent<Canvas>(true).rootCanvas;
        return FindFirstObjectByType<Canvas>();
    }
}
