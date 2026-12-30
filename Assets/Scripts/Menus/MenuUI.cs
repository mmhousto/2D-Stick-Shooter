using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Parts for the menus that are made in code. They look like the buttons made in the editor.
public static class MenuUI
{
    // Dark enough for white text, also for players who cannot tell red from gray
    public static readonly Color ROW = new Color(0.26f, 0.26f, 0.26f, 1f);
    public static readonly Color SELECTED = new Color(0.75f, 0.08f, 0.08f, 1f);
    // Text on a panel, brighter than the buttons so it stays readable
    public static readonly Color RED = new Color(1f, 0.25f, 0.2f, 1f);
    public static readonly Color YELLOW = new Color(1f, 0.85f, 0.29f);
    private static readonly Color PANEL = new Color(0.12f, 0.12f, 0.12f, 0.97f);

    private static TMP_FontAsset font;
    private static Sprite shape;
    // Between the edge of a button and its text, the same as for those made in the editor
    public const float MARGIN_X = 30f, MARGIN_Y = 10f;
    private const float SMALLEST_TEXT = 10f;
    // Where the pictures of panels are, loaded by name
    private const string PICTURES = "Hud/";

    // Takes the font and the shape from a button of the scene
    public static void CopyLook(GameObject button)
    {
        if (button == null) return;
        TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>(true);
        if (text != null) font = text.font;
        if (button.TryGetComponent(out Image image)) shape = image.sprite;
    }

    // On top of everything in the scene, and as large on every screen
    public static RectTransform Screen(string name, int order, Color shade, bool blocksClicks = true)
    {
        GameObject root = new GameObject(name, typeof(RectTransform));
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        // Always fits, also on a wide or a small screen
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        if (blocksClicks) root.AddComponent<GraphicRaycaster>();

        Image background = HudPanel.Add<Image>("Shade", root.transform, Vector2.zero, Vector2.zero);
        background.color = shade;
        background.raycastTarget = blocksClicks;
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        return (RectTransform)root.transform;
    }

    public static Image Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        Image box = HudPanel.Add<Image>(name, parent, position, size);
        box.sprite = shape;
        box.type = Image.Type.Sliced;
        box.color = color;
        return box;
    }

    // Plain without the name of a picture
    public static Image Panel(Transform parent, Vector2 position, Vector2 size, string picture = null)
    {
        Image panel = Box("Panel", parent, position, size, PANEL);
        if (picture != null) Dress(panel, picture);
        return panel;
    }

    // Only to look at, clicks go through it. Nothing is there when the picture is missing.
    public static Image Picture(Transform parent, Vector2 position, Vector2 size, string picture)
    {
        Image image = HudPanel.Add<Image>(picture, parent, position, size);
        image.color = Color.clear;
        image.raycastTarget = false;
        Dress(image, picture);
        return image;
    }

    // Red names cannot be read on the red that marks a button elsewhere, so this one gets a frame while it is selected
    public static Image Frame(Button button, string picture)
    {
        Image frame = Picture(button.transform, Vector2.zero, Vector2.zero, picture);
        frame.rectTransform.anchorMin = Vector2.zero;
        frame.rectTransform.anchorMax = Vector2.one;
        button.targetGraphic = frame;
        ColorBlock colors = button.colors;
        colors.normalColor = colors.disabledColor = Color.clear;
        colors.highlightedColor = colors.selectedColor = Color.white;
        colors.pressedColor = YELLOW;
        button.colors = colors;
        return frame;
    }

    // A drawn frame that is stretched around what is in it, see Tools/Art/Hud
    public static void Dress(Image image, string picture)
    {
        Sprite look = Resources.Load<Sprite>(PICTURES + picture);
        if (look == null) return;
        image.sprite = look;
        image.type = Image.Type.Sliced;
        image.color = Color.white;
    }

    public static TextMeshProUGUI Label(string text, Transform parent, Vector2 position, Vector2 size, float fontSize,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        TextMeshProUGUI label = HudPanel.Add<TextMeshProUGUI>("Text", parent, position, size);
        if (font != null) label.font = font;
        // Long names, like those of some keys, get smaller instead of running out of their place
        label.enableAutoSizing = true;
        label.fontSizeMax = fontSize;
        label.fontSizeMin = fontSize / 2f;
        label.alignment = alignment;
        label.color = Color.white;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    public static Button Button(string text, Transform parent, Vector2 position, Vector2 size, float fontSize, Action onClick)
    {
        Image image = Box(text, parent, position, size, Color.white);
        Button button = image.gameObject.AddComponent<Button>();
        Paint(button, image);
        button.onClick.AddListener(() => onClick());
        TextMeshProUGUI label = Label(text, image.transform, Vector2.zero, size - 2f * new Vector2(MARGIN_X, MARGIN_Y), fontSize);
        // As large as fits on one line
        label.fontSizeMin = SMALLEST_TEXT;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        return button;
    }

    public static void Paint(Selectable target, Image image)
    {
        image.color = Color.white;
        target.targetGraphic = image;
        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.normalColor = ROW;
        colors.highlightedColor = colors.selectedColor = SELECTED;
        colors.pressedColor = new Color(0.5f, 0.05f, 0.05f, 1f);
        colors.disabledColor = new Color(0.16f, 0.16f, 0.16f, 1f);
        // Real time, so it also works while the game stands still
        colors.fadeDuration = 0.05f;
        target.colors = colors;
    }
}
