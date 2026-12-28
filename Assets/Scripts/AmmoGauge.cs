using TMPro;
using UnityEngine;
using UnityEngine.UI;

// What each hand holds and how many shots it has left, in the bottom right corner.
// For a weapon that never runs out the bar shows how hot it is.
public class AmmoGauge : MonoBehaviour
{
    private const float WIDTH = 230f;
    private const float HEIGHT = 130f;
    private const float GAP = 10f;
    private const float MARGIN = 30f;
    // The places for these are drawn into the panel, see Tools/Art/Hud/WeaponPanel.svg
    private const float BAR_WIDTH = 198f, BAR_HEIGHT = 12f, BAR_Y = -43f;
    private const float TITLE_Y = 47f;
    private const float NUMBERS_X = 53f, NUMBERS_WIDTH = 86f;
    private const float STARS_Y = -22f, STAR_SIZE = 15f, STAR_STEP = 16f;
    private const int MOST_STARS = 5;
    private const float LOW = 0.25f;
    private static readonly Color FULL_COLOR = new Color(1f, 0.6f, 0.18f);
    private static readonly Color LOW_COLOR = new Color(1f, 0.3f, 0.25f);
    // Fills up instead of running out, so it does not look like ammo
    private static readonly Color COLD_COLOR = new Color(0.85f, 0.88f, 0.92f);

    private class Side
    {
        public Image icon;
        public Image unlimited;
        public Image bar;
        public TextMeshProUGUI count;
        public int shownAmmo = -1;
        public int shownMax = -1;
        public float shownHeat = -1f;
        public bool shownOverheated;
        public readonly Image[] stars = new Image[MOST_STARS];
        public int shownStars;
    }

    // In the order of Hand
    private readonly Side[] sides = new Side[2];

    public static AmmoGauge Create(Canvas canvas, Sprite unlimited)
    {
        RectTransform rect = HudPanel.Add<RectTransform>("Ammo Gauge", canvas.transform, new Vector2(-MARGIN, MARGIN), new Vector2(WIDTH * 2f + GAP, HEIGHT));
        // Behind the pause and upgrade menus
        rect.SetAsFirstSibling();
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.right;

        AmmoGauge gauge = rect.gameObject.AddComponent<AmmoGauge>();
        gauge.sides[(int)Hand.Left] = AddSide(rect, "LEFT", -(WIDTH + GAP) / 2f, unlimited);
        gauge.sides[(int)Hand.Right] = AddSide(rect, "RIGHT", (WIDTH + GAP) / 2f, unlimited);
        return gauge;
    }

    private static Side AddSide(RectTransform parent, string title, float x, Sprite unlimited)
    {
        Image background = AddImage("Hand", parent, new Vector2(x, 0f), new Vector2(WIDTH, HEIGHT), HudPanel.BACKGROUND);
        MenuUI.Dress(background, "WeaponPanel");
        RectTransform panel = background.rectTransform;
        Side side = new Side();

        AddText(panel, 16f, new Vector2(0f, TITLE_Y)).text = title;
        side.icon = AddImage("Weapon", panel, new Vector2(-43f, -2f), new Vector2(94f, 52f), Color.white);
        side.icon.preserveAspect = true;
        side.count = AddText(panel, 26f, new Vector2(NUMBERS_X, 9f));
        side.count.rectTransform.sizeDelta = new Vector2(NUMBERS_WIDTH, 50f);
        side.unlimited = AddImage("Unlimited", panel, new Vector2(NUMBERS_X, 6f), new Vector2(60f, 30f), Color.white);
        side.unlimited.sprite = unlimited;
        side.unlimited.preserveAspect = true;

        side.bar = AddImage("Bar", panel, new Vector2(-BAR_WIDTH / 2f, BAR_Y), new Vector2(BAR_WIDTH, BAR_HEIGHT), FULL_COLOR);
        for (int i = 0; i < MOST_STARS; i++)
        {
            side.stars[i] = AddImage("Star", panel, Vector2.zero, Vector2.one * STAR_SIZE, Color.white);
            MenuUI.Dress(side.stars[i], "Star");
            side.stars[i].enabled = false;
        }
        // Shrinks toward the left
        side.bar.rectTransform.pivot = new Vector2(0f, 0.5f);
        return side;
    }

    private static Image AddImage(string name, RectTransform parent, Vector2 position, Vector2 size, Color color)
    {
        Image image = HudPanel.Add<Image>(name, parent, position, size);
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static TextMeshProUGUI AddText(RectTransform parent, float size, Vector2 position)
    {
        TextMeshProUGUI text = HudPanel.Add<TextMeshProUGUI>("Text", parent, position, new Vector2(WIDTH, 30f));
        HudFont.Use(text);
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    // How good the weapon is, below its ammo. Cheap to call every frame as well.
    public void ShowStars(Hand hand, int count)
    {
        Side side = sides[(int)hand];
        if (side.shownStars == count) return;
        side.shownStars = count;
        for (int i = 0; i < MOST_STARS; i++)
        {
            side.stars[i].enabled = i < count;
            side.stars[i].rectTransform.anchoredPosition = new Vector2(NUMBERS_X + (i - (count - 1) / 2f) * STAR_STEP, STARS_Y);
        }
    }

    // Cheap to call every frame, it only does something when a number changed.
    public void Show(Hand hand, Weapon weapon, int ammo, int max)
    {
        Side side = sides[(int)hand];
        side.icon.sprite = weapon.icon;
        if (side.shownAmmo == ammo && side.shownMax == max) return;
        side.shownAmmo = ammo;
        side.shownMax = max;
        side.shownHeat = -1f;

        // Max 0 means unlimited
        bool isUnlimited = max == 0;
        side.unlimited.enabled = isUnlimited;
        side.count.enabled = !isUnlimited;

        float left = isUnlimited ? 1f : (float)ammo / max;
        Color color = left <= LOW ? LOW_COLOR : FULL_COLOR;
        side.count.text = $"{ammo}\n<size=50%>/ {max}</size>";
        side.count.color = left <= LOW ? LOW_COLOR : Color.white;
        ShowBar(side, left, color);
    }

    // From 0 to 1. An overheated weapon does not fire until the bar is empty.
    public void ShowHeat(Hand hand, Weapon weapon, float heat, bool isOverheated)
    {
        Side side = sides[(int)hand];
        side.icon.sprite = weapon.icon;
        if (side.shownHeat == heat && side.shownOverheated == isOverheated) return;
        side.shownHeat = heat;
        side.shownOverheated = isOverheated;
        side.shownAmmo = side.shownMax = -1;

        side.unlimited.enabled = !isOverheated;
        side.count.enabled = isOverheated;
        side.count.text = "<size=50%>COOLING</size>";
        side.count.color = LOW_COLOR;
        ShowBar(side, heat, isOverheated ? LOW_COLOR : Color.Lerp(COLD_COLOR, LOW_COLOR, heat));
    }

    private static void ShowBar(Side side, float part, Color color)
    {
        side.bar.color = color;
        side.bar.rectTransform.sizeDelta = new Vector2(BAR_WIDTH * part, BAR_HEIGHT);
    }
}
