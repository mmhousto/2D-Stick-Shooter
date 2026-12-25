using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Name and health of a boss at the top of the screen, for everybody
public class BossBar : MonoBehaviour
{
    private const float WIDTH = 760f;
    private const float HEIGHT = 74f;
    private const float PADDING = 14f;
    private const float BAR_WIDTH = WIDTH - 2f * PADDING;
    private const float SECONDS_AFTER = 2f;
    private static readonly Color HEALTH = new Color(0.9f, 0.12f, 0.1f);
    private static readonly Color HEALTH_LOST = new Color(0.12f, 0.05f, 0.05f);

    private BossSquare boss;
    private Health health;
    private Image bar;

    public static void Create(BossSquare boss, Health health)
    {
        Canvas canvas = ObjectiveDisplay.FindHud();
        if (canvas == null) return;

        Image background = HudPanel.Add<Image>("Boss", canvas.transform, Vector2.zero, new Vector2(WIDTH, HEIGHT));
        background.color = HudPanel.BACKGROUND;
        background.raycastTarget = false;
        RectTransform rect = background.rectTransform;
        // Behind the pause and upgrade menus
        rect.SetAsFirstSibling();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -30f);
        rect.localScale = Vector3.one * GameSettings.TextScale;

        TextMeshProUGUI label = HudPanel.Add<TextMeshProUGUI>("Name", rect, new Vector2(0f, 14f), new Vector2(BAR_WIDTH, 30f));
        TMP_FontAsset font = canvas.GetComponentInChildren<TextMeshProUGUI>(true)?.font;
        if (font != null) label.font = font;
        label.fontSize = 24f;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.text = boss.displayName;

        BossBar shown = background.gameObject.AddComponent<BossBar>();
        shown.boss = boss;
        shown.health = health;
        AddBar(rect, HEALTH_LOST);
        shown.bar = AddBar(rect, HEALTH);
        // Where the next phase begins
        for (int i = 1; i < BossSquare.PHASES; i++)
        {
            Image mark = HudPanel.Add<Image>("Phase", rect, new Vector2(BAR_WIDTH * ((float)i / BossSquare.PHASES - 0.5f), -17f), new Vector2(4f, 22f));
            mark.color = Color.black;
            mark.raycastTarget = false;
        }
    }

    // Shrinks toward the left
    private static Image AddBar(Transform parent, Color color)
    {
        Image image = HudPanel.Add<Image>("Bar", parent, new Vector2(-BAR_WIDTH / 2f, -17f), new Vector2(BAR_WIDTH, 22f));
        image.rectTransform.pivot = new Vector2(0f, 0.5f);
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private void Update()
    {
        if (boss == null)
        {
            Destroy(gameObject);
            return;
        }
        bar.rectTransform.sizeDelta = new Vector2(BAR_WIDTH * health.PartLeft, bar.rectTransform.sizeDelta.y);
        if (!boss.IsDown) return;
        Destroy(gameObject, SECONDS_AFTER);
        enabled = false;
    }
}
