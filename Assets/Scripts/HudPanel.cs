using TMPro;
using UnityEngine;

// Text on a see-through gray panel that is only as big as the text, or on a drawn one that always has the same size.
// Hidden while there is nothing to say.
public class HudPanel : MonoBehaviour
{
    public static readonly Color BACKGROUND = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    private static readonly Vector2 PADDING = new Vector2(20f, 12f);
    // Keeps the text clear of the edge of a frame
    private static readonly Vector2 FRAME_PADDING = new Vector2(52f, 34f);

    private static readonly Vector2 PICTURE_PADDING = new Vector2(56f, 30f);
    private static readonly Vector2 FIXED_PADDING = new Vector2(30f, 18f);

    // The objective or the wave. The team list goes below it.
    private static HudPanel topLeft;
    public static float TopLeftHeight => topLeft != null && topLeft.gameObject.activeSelf ? ((RectTransform)topLeft.transform).sizeDelta.y : 0f;

    private UnityEngine.UI.Image background;
    private TextMeshProUGUI label;
    private float maxWidth;
    private float fontSize;
    // Instead of plain gray, for text without a frame of its own
    private Sprite picture;
    private Sprite shownFrame;
    private Color? shownColor;
    // Zero for one that is as big as its text
    private Vector2 fixedSize;

    // The corner is where the panel is attached to the screen, from (0, 0) bottom left to (1, 1) top right.
    // The pivot is the point of the panel that goes there.
    public static HudPanel Create(Transform parent, string name, Vector2 corner, Vector2 pivot, Vector2 offset, float maxWidth, float fontSize)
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
        HudFont.Use(text);
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        HudPanel panel = background.gameObject.AddComponent<HudPanel>();
        panel.background = background;
        panel.label = text;
        panel.maxWidth = maxWidth;
        panel.fontSize = fontSize;
        if (corner == Vector2.up) topLeft = panel;
        GameSettings.Changed += panel.Refresh;
        panel.Show("");
        return panel;
    }

    // Still as big as its text
    public HudPanel WithPicture(string name)
    {
        MenuUI.Dress(background, name);
        picture = background.sprite;
        return this;
    }

    // The size only changes with the text size in the options. Text that is too long for it gets smaller.
    public HudPanel WithFixedSize(Vector2 size, string picture)
    {
        fixedSize = size;
        MenuUI.Dress(background, picture);
        label.enableAutoSizing = true;
        label.alignment = TextAlignmentOptions.Left;
        return this;
    }

    private void OnDestroy()
    {
        GameSettings.Changed -= Refresh;
    }

    // The text size can change while something is shown
    private void Refresh()
    {
        if (gameObject.activeSelf) Show(label.text, shownFrame, shownColor);
    }

    // The frame is a sprite with borders, stretched around the text
    public void Show(string text, Sprite frame = null, Color? textColor = null)
    {
        bool hasText = !string.IsNullOrEmpty(text);
        gameObject.SetActive(hasText);
        if (!hasText) return;

        shownFrame = frame;
        shownColor = textColor;
        if (fixedSize != Vector2.zero)
        {
            ShowFixed(text);
            return;
        }
        label.fontSize = fontSize * GameSettings.TextScale;
        Sprite back = frame != null ? frame : picture;
        background.sprite = back;
        background.type = UnityEngine.UI.Image.Type.Sliced;
        background.color = back != null ? Color.white : BACKGROUND;

        Vector2 padding = frame != null ? FRAME_PADDING : picture != null ? PICTURE_PADDING : PADDING;
        label.rectTransform.offsetMin = padding;
        label.rectTransform.offsetMax = -padding;
        label.color = textColor ?? Color.white;
        label.text = text;
        // One extra, so rounding never pushes the last word to a new line
        Vector2 size = label.GetPreferredValues(text, maxWidth * GameSettings.TextScale, float.PositiveInfinity) + Vector2.one;
        ((RectTransform)transform).sizeDelta = size + padding * 2f;
    }

    private void ShowFixed(string text)
    {
        float scale = GameSettings.TextScale;
        ((RectTransform)transform).sizeDelta = fixedSize * scale;
        label.rectTransform.offsetMin = FIXED_PADDING * scale;
        label.rectTransform.offsetMax = -FIXED_PADDING * scale;
        label.fontSizeMax = fontSize * scale;
        label.fontSizeMin = fontSize * scale / 2f;
        label.color = Color.white;
        label.text = text;
    }

    // A new object under a UI object, centered on it
    public static T Add<T>(string name, Transform parent, Vector2 position, Vector2 size) where T : Component
    {
        GameObject added = new GameObject(name, typeof(RectTransform));
        RectTransform rect = (RectTransform)added.transform;
        rect.SetParent(parent, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return typeof(T) == typeof(RectTransform) ? rect as T : added.AddComponent<T>();
    }
}
