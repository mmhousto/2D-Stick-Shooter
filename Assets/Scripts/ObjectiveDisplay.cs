using System.Collections;
using TMPro;
using UnityEngine;

// Story text for a level: the current objective at the top of the screen, and messages in the middle
public class ObjectiveDisplay : MonoBehaviour
{
    [TextArea(2, 5)] public string intro;
    public float introSeconds = 6f;
    public string firstObjective;

    private static ObjectiveDisplay instance;
    private TextMeshProUGUI objectiveLabel;
    private TextMeshProUGUI messageLabel;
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
        objectiveLabel = CreateLabel(canvas, font, "Objective", TextAlignmentOptions.Top, 36);
        messageLabel = CreateLabel(canvas, font, "Story Message", TextAlignmentOptions.Center, 44);

        SetObjective(firstObjective);
        if (!string.IsNullOrEmpty(intro)) ShowMessage(intro, introSeconds);
    }

    public static void SetObjective(string objective)
    {
        if (instance == null || instance.objectiveLabel == null) return;
        instance.objectiveLabel.text = string.IsNullOrEmpty(objective) ? "" : $"Objective: {objective}";
    }

    public static void ShowMessage(string message, float seconds)
    {
        if (instance == null || instance.messageLabel == null) return;

        instance.messageLabel.text = message;
        if (instance.hideMessage != null) instance.StopCoroutine(instance.hideMessage);
        instance.hideMessage = instance.StartCoroutine(instance.HideMessage(seconds));
    }

    // Real time, so it still clears while an upgrade menu has the game paused
    private IEnumerator HideMessage(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        messageLabel.text = "";
        hideMessage = null;
    }

    private static Canvas FindHud()
    {
        XPManager xp = FindFirstObjectByType<XPManager>();
        if (xp != null && xp.xpBar != null) return xp.xpBar.GetComponentInParent<Canvas>(true).rootCanvas;
        return FindFirstObjectByType<Canvas>();
    }

    private static TextMeshProUGUI CreateLabel(Canvas canvas, TMP_FontAsset font, string name, TextAlignmentOptions alignment, float size)
    {
        TextMeshProUGUI label = new GameObject(name).AddComponent<TextMeshProUGUI>();
        label.transform.SetParent(canvas.transform, false);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.sizeDelta = Vector2.zero;
        label.margin = new Vector4(80, 30, 80, 30);
        if (font != null) label.font = font;
        label.fontSize = size;
        label.alignment = alignment;
        label.raycastTarget = false;
        label.text = "";
        return label;
    }
}
