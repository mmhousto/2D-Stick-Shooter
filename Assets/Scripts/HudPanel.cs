using TMPro;
using UnityEngine;

// Text on a see-through gray panel that is only as big as the text. Hidden while there is nothing to say.
public class HudPanel : MonoBehaviour
{
    public static readonly Color BACKGROUND = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    private static readonly Vector2 PADDING = new Vector2(20f, 12f);

    private TextMeshProUGUI label;
    private float maxWidth;

    // The corner is where the panel is attached to the screen, from (0, 0) bottom left to (1, 1) top right.
    // The pivot is the point of the panel that goes there.
    public static HudPanel Create(Transform parent, string name, Vector2 corner, Vector2 pivot, Vector2 offset, float maxWidth, float fontSize, TMP_FontAsset font)
    {
        UnityEngine.UI.Image background = new GameObject(name).AddComponent<UnityEngine.UI.Image>();
        background.color = BACKGROUND;
        background.raycastTarget = false;

        RectTransform rect = background.rectTransform;
        rect.SetParent(parent, false);
        // Behind the pause and upgrade menus
        rect.SetAsFirstSibling();
        rect.anchorMin = corner;
        rect.anchorMax = corner;
        rect.pivot = pivot;
        rect.anchoredPosition = offset;

        TextMeshProUGUI text = new GameObject("Text").AddComponent<TextMeshProUGUI>();
        text.rectTransform.SetParent(rect, false);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = PADDING;
        text.rectTransform.offsetMax = -PADDING;
        if (font != null) text.font = font;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        HudPanel panel = background.gameObject.AddComponent<HudPanel>();
        panel.label = text;
        panel.maxWidth = maxWidth;
        panel.Show("");
        return panel;
    }

    public void Show(string text)
    {
        bool hasText = !string.IsNullOrEmpty(text);
        gameObject.SetActive(hasText);
        if (!hasText) return;

        label.text = text;
        // One extra, so rounding never pushes the last word to a new line
        Vector2 size = label.GetPreferredValues(text, maxWidth, float.PositiveInfinity) + Vector2.one;
        ((RectTransform)transform).sizeDelta = size + PADDING * 2f;
    }
}
