using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Shows a Comic: one panel after the other, then the whole page until it is read.
// Any button goes on to the next panel, Esc or Start skips the rest. Real time, the game may stand still behind it.
public class ComicPage : MonoBehaviour
{
    // The page is this large on a screen of 1920 by 1080, a little above the middle to leave room for the hint
    private static readonly Vector2 SIZE = new Vector2(1800f, 950f);
    private static readonly Vector2 MIDDLE = new Vector2(0f, 35f);
    // Left, top, width and height of the pictures, in the order of Comic.Layout. They overlap, their edges are slanted.
    private static readonly Rect[][] PLACES =
    {
        new[] { new Rect(-8, -8, 1816, 520), new Rect(-8, 482, 920, 480), new Rect(854, 452, 960, 512) },
        new[] { new Rect(-8, -8, 656, 968), new Rect(616, -8, 1192, 496), new Rect(574, 444, 1240, 520) },
        new[] { new Rect(-8, -8, 1200, 496), new Rect(-8, 444, 1240, 520), new Rect(1154, -8, 656, 968) },
        new[] { new Rect(-8, -8, 1016, 512), new Rect(956, -8, 856, 480), new Rect(-8, 480, 840, 480), new Rect(774, 448, 1040, 512) }
    };

    private static readonly Color PAPER = new Color(0.95f, 0.93f, 0.85f);
    private static readonly Color INK = new Color(0.055f, 0.07f, 0.094f);

    private const float SECONDS_PER_PANEL = 2.2f;
    private const float SECONDS_PER_LETTER = 0.045f;
    private const float SECONDS_AT_THE_END = 2f;
    // The button that started the level may still be down
    private const float SECONDS_BEFORE_NEXT = 0.3f;
    private const float SECONDS_TO_APPEAR = 0.25f;
    private const float STARTS_LARGER = 0.08f;

    private const float FONT_SIZE = 30f;
    private const float BORDER = 5f;
    private static readonly Vector2 PADDING = new Vector2(22f, 14f);
    private static readonly Vector2 INSET = new Vector2(44f, 34f);

    private Comic comic;
    private CanvasGroup panel;
    private int shown;
    private float age, endAt;

    public bool IsRead { get; private set; }

    public static ComicPage Create(Transform parent, Comic comic)
    {
        RectTransform root = HudPanel.Add<RectTransform>($"Comic {comic.name}", parent, Vector2.zero, SIZE);
        ComicPage page = root.gameObject.AddComponent<ComicPage>();
        page.comic = comic;
        MenuUI.Label("Any button: next          Esc or Start: skip", root, new Vector2(0f, -497f), new Vector2(1200f, 50f), 26f);
        page.ShowNext();
        return page;
    }

    // Esc and Start, those that also open the pause menu
    private static bool SkipButton()
    {
        return (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
    }

    private void Update()
    {
        // The first frame of a level is a long one
        age += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        float appeared = Mathf.Clamp01(age / SECONDS_TO_APPEAR);
        panel.alpha = appeared;
        panel.transform.localScale = Vector3.one * (1f + STARTS_LARGER * (1f - appeared) * (1f - appeared));
        if (IsRead || age < SECONDS_BEFORE_NEXT) return;

        if (SkipButton()) IsRead = true;
        else if (age >= endAt || StoryCard.AnyButton())
        {
            if (shown < comic.panels.Length) ShowNext();
            else IsRead = true;
        }
    }

    private void ShowNext()
    {
        // Pressed before the last one was all there
        if (panel != null)
        {
            panel.alpha = 1f;
            panel.transform.localScale = Vector3.one;
        }

        Comic.Panel next = comic.panels[shown];
        Rect place = PLACES[(int)comic.layout][shown];
        shown++;
        Vector2 position = new Vector2(place.center.x - SIZE.x / 2f, SIZE.y / 2f - place.center.y) + MIDDLE;
        Image picture = HudPanel.Add<Image>($"Panel {shown}", transform, position, place.size);
        picture.sprite = Resources.Load<Sprite>($"Comics/{comic.name}{shown}");
        // The text is still there to read
        if (picture.sprite == null) picture.color = INK;
        picture.raycastTarget = false;
        panel = picture.gameObject.AddComponent<CanvasGroup>();
        panel.alpha = 0f;
        AddText(picture.rectTransform, next);

        age = 0f;
        endAt = (SECONDS_PER_PANEL + next.text.Length * SECONDS_PER_LETTER) * GameSettings.MessageTimeScale;
        if (shown == comic.panels.Length) endAt += SECONDS_AT_THE_END;
        if (next.sound != null) Sounds.PlayHere(next.sound, 0.5f);
        else Sounds.PlayHere("paper", 0.4f);
    }

    // Dark on light, in a box that is as large as the text
    private static void AddText(RectTransform picture, Comic.Panel content)
    {
        Image border = HudPanel.Add<Image>("Caption", picture, Vector2.zero, Vector2.zero);
        border.color = INK;
        border.raycastTarget = false;
        Image paper = HudPanel.Add<Image>("Paper", border.transform, Vector2.zero, Vector2.zero);
        paper.color = PAPER;
        paper.raycastTarget = false;

        float size = FONT_SIZE * GameSettings.TextScale;
        TextMeshProUGUI label = MenuUI.Label(content.text, border.transform, Vector2.zero, Vector2.zero, size, TextAlignmentOptions.Left);
        label.enableAutoSizing = false;
        label.fontSize = size;
        label.color = INK;

        float part = content.width > 0f ? content.width : content.text.Length > 150 ? 0.85f : content.text.Length > 90 ? 0.68f : 0.5f;
        float most = picture.sizeDelta.x - 2f * (INSET.x + PADDING.x);
        Vector2 needed = label.GetPreferredValues(content.text, Mathf.Min(picture.sizeDelta.x * part * GameSettings.TextScale, most), 0f);
        // A little more, or the last word may wrap after all
        needed.x += 4f;
        label.rectTransform.sizeDelta = needed;
        paper.rectTransform.sizeDelta = needed + 2f * PADDING;

        bool isRight = content.corner == Comic.Corner.TopRight || content.corner == Comic.Corner.BottomRight;
        bool isTop = content.corner == Comic.Corner.TopLeft || content.corner == Comic.Corner.TopRight;
        Vector2 corner = new Vector2(isRight ? 1f : 0f, isTop ? 1f : 0f);
        RectTransform box = border.rectTransform;
        box.anchorMin = box.anchorMax = box.pivot = corner;
        box.sizeDelta = paper.rectTransform.sizeDelta + 2f * BORDER * Vector2.one;
        box.anchoredPosition = new Vector2(isRight ? -INSET.x : INSET.x, isTop ? -INSET.y : INSET.y);
    }
}
