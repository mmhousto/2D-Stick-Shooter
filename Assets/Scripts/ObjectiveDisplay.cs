using System.Collections;
using TMPro;
using UnityEngine;

// Story text for a level: the current objective in the top left corner, and messages in the bottom quarter
public class ObjectiveDisplay : MonoBehaviour
{
    [TextArea(2, 5)] public string intro;
    public float introSeconds = 6f;
    public string firstObjective;

    // Room for three lines, the longest objective has that many
    private static readonly Vector2 OBJECTIVE_SIZE = new Vector2(640f, 150f);

    // The health bar ends at 156, the weapons at 160
    private const float MESSAGE_BOTTOM = 176f;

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

        objectivePanel = HudPanel.Create(canvas.transform, "Objective", Vector2.up, Vector2.up, new Vector2(30f, -30f), 600f, 24f)
            .WithFixedSize(OBJECTIVE_SIZE, "ObjectivePanel");
        // Stands on a line above the interact prompt, the player's bars and the weapons, and grows upward. A long note never reaches them.
        messagePanel = HudPanel.Create(canvas.transform, "Story Message", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, MESSAGE_BOTTOM), 840f, 24f)
            .WithPicture("MessagePanel");

        SetObjective(firstObjective);
        // Once is enough, trying again goes straight into the level
        Comic opening = StoryLevels.OpeningOf(gameObject.scene.name);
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

    // Without a frame it goes on the panel for messages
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
