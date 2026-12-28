using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The results of a level, and game over. The game stands still behind it. The next scene takes it away.
// First how it went, for every player. After a story level also what the team found, on a second page.
public class EndScreen : MonoBehaviour
{
    public class Content
    {
        public string title, text;
        public Color titleColor = Color.white;
        // What its pictures in Tools/Art/Hud start with: the panel, the emblem and what is behind it all
        public string look = "Results";
        public LevelStats stats;
        // Which of the players is on this machine
        public ulong you;
        // More lines below the stats, and the ones for the second page. No second page without any.
        public List<(string name, string value)> more = new List<(string, string)>();
        public List<(string name, string value)> found = new List<(string, string)>();
        // What the host or a solo player goes on with. Null for the others, they wait and read why.
        public string mainName;
        public Action main;
        public string waiting;
    }

    private const int ORDER = 100;
    // Nobody should choose something with the click that was meant to be a shot
    private const float SECONDS_BEFORE_BUTTONS = 0.8f;
    // A double click must not go through two pages
    private const float SECONDS_BETWEEN_PAGES = 0.3f;
    private const float TOP = 280f;
    // The lines share this, so a full team still fits
    private const float LINES_HEIGHT = 480f;
    private const float MAX_LINE = 52f;
    private const float TEXT_SIZE = 25f;
    private const float LEFT = -430f;
    // The picture behind the panel stays in the background
    private static readonly Color DIMMED = new Color(0.65f, 0.65f, 0.65f);
    // Behind every other line, to follow it from the name to the number
    private static readonly Color STRIPE = new Color(1f, 1f, 1f, 0.06f);
    private static readonly Vector2 EMBLEM = new Vector2(120f, 120f);

    private static EndScreen instance;

    private readonly List<Button> buttons = new List<Button>();
    private Content content;
    private RectTransform root, page;

    public static bool IsOpen => instance != null;

    public static void Show(Content content)
    {
        if (instance != null) return;
        OptionsMenu.Close();
        PauseManager.Close();
        GameTime.SetEnded(true);

        PauseHandler handler = FindFirstObjectByType<PauseHandler>();
        if (handler != null) MenuUI.CopyLook(handler.resumeButton);
        RectTransform root = MenuUI.Screen(content.title, ORDER, new Color(0f, 0f, 0f, 0.8f));
        instance = root.gameObject.AddComponent<EndScreen>();
        instance.root = root;
        instance.content = content;
        AddScenery(root, content.look + "Screen");
        MenuUI.Panel(root, Vector2.zero, new Vector2(1100f, 960f), content.look + "Panel");
        MenuUI.Picture(root, new Vector2(0f, 415f), new Vector2(800f, 96f), "TitlePlate");
        MenuUI.Picture(root, new Vector2(-460f, 405f), EMBLEM, content.look + "Emblem");
        MenuUI.Picture(root, new Vector2(460f, 405f), EMBLEM, content.look + "Emblem");
        MenuUI.Label(content.title, root, new Vector2(0f, 415f), new Vector2(690f, 80f), 48f).color = content.titleColor;
        instance.ShowStats();
        instance.WaitForButtons(SECONDS_BEFORE_BUTTONS);
    }

    // Fills the whole screen, whatever shape that has. What does not fit is cut off, not squeezed.
    private static void AddScenery(Transform root, string picture)
    {
        Image scenery = MenuUI.Picture(root, Vector2.zero, Vector2.zero, picture);
        if (scenery.sprite == null) return;
        scenery.color = DIMMED;
        AspectRatioFitter fitter = scenery.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = scenery.sprite.rect.width / scenery.sprite.rect.height;
    }

    private void ShowStats()
    {
        StartPage(content.text);
        LevelStats stats = content.stats;
        List<string[]> lines = new List<string[]> { new[] { "Time", "", stats.Time } };
        int yours = -1;
        if (stats.IsTeam)
        {
            lines.Add(new[] { "", "Kills", "Deaths" });
            foreach (LevelStats.Player player in stats.Players)
            {
                if (player.Id == content.you) yours = lines.Count;
                lines.Add(new[] { player.Id == content.you ? player.Name + " (you)" : player.Name, player.Kills.ToString(),
                    player.Id == LevelStats.NOBODY ? "" : player.Deaths.ToString() });
            }
            lines.Add(new[] { "Total", stats.Kills.ToString(), stats.Deaths.ToString() });
        }
        else
        {
            lines.Add(new[] { "Kills", "", stats.Kills.ToString() });
            lines.Add(new[] { "Deaths", "", stats.Deaths.ToString() });
        }
        foreach ((string name, string value) in content.more) lines.Add(new[] { name, "", value });
        AddLines(lines, yours);

        if (content.found.Count > 0) AddButton("CONTINUE", 0f, -285f, 560f, () => Turn(ShowFound));
        else AddMain();
        AddButton("GO HOME", 0f, -390f, 560f, GoHome);
        SelectFirst();
    }

    private void ShowFound()
    {
        StartPage(content.stats.IsTeam ? "What your team found" : "What you found");
        List<string[]> lines = new List<string[]>();
        foreach ((string name, string value) in content.found) lines.Add(new[] { name, "", value });
        AddLines(lines);

        AddMain();
        AddButton("BACK", -145f, -390f, 270f, () => Turn(ShowStats));
        AddButton("GO HOME", 145f, -390f, 270f, GoHome);
        SelectFirst();
    }

    private void Turn(Action toPage)
    {
        toPage();
        WaitForButtons(SECONDS_BETWEEN_PAGES);
    }

    private void WaitForButtons(float seconds)
    {
        SetButtons(false);
        StartCoroutine(TurnOnButtons(seconds));
    }

    private void StartPage(string text)
    {
        if (page != null)
        {
            // Destroying waits for the end of the frame, until then nothing on it may be selected
            page.gameObject.SetActive(false);
            Destroy(page.gameObject);
        }
        buttons.Clear();
        page = HudPanel.Add<RectTransform>("Page", root, Vector2.zero, Vector2.zero);
        MenuUI.Label(text, page, new Vector2(0f, 328f), new Vector2(1000f, 80f), 24f);
    }

    // A name and two numbers. The middle one is empty where there is only one. Yours is red, to find it among the others.
    private void AddLines(List<string[]> lines, int yours = -1)
    {
        float height = Mathf.Min(MAX_LINE, LINES_HEIGHT / lines.Count);
        float size = Mathf.Min(TEXT_SIZE, height * 0.6f);
        for (int i = 0; i < lines.Count; i++)
        {
            float y = TOP - (i + 0.5f) * height;
            if (i % 2 == 0) HudPanel.Add<Image>("Stripe", page, new Vector2(0f, y), new Vector2(920f, height)).color = STRIPE;
            Color color = i == yours ? MenuUI.RED : Color.white;
            MenuUI.Label(lines[i][0], page, new Vector2(LEFT + 260f, y), new Vector2(520f, height), size, TextAlignmentOptions.Left).color = color;
            MenuUI.Label(lines[i][1], page, new Vector2(170f, y), new Vector2(160f, height), size, TextAlignmentOptions.Right).color = color;
            MenuUI.Label(lines[i][2], page, new Vector2(340f, y), new Vector2(180f, height), size, TextAlignmentOptions.Right).color = color;
        }
    }

    private void AddMain()
    {
        if (content.main != null) AddButton(content.mainName, 0f, -285f, 560f, () => Leave(content.main));
        else if (content.waiting != null) MenuUI.Label(content.waiting, page, new Vector2(0f, -285f), new Vector2(1000f, 60f), 24f);
    }

    private void GoHome() => Leave(GameSession.GoHome);

    // Once is enough, loading takes a moment
    private void Leave(Action action)
    {
        SetButtons(false);
        action();
    }

    private void AddButton(string text, float x, float y, float width, Action action)
    {
        buttons.Add(MenuUI.Button(text, page, new Vector2(x, y), new Vector2(width, 84f), 32f, action));
    }

    private IEnumerator TurnOnButtons(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        SetButtons(true);
        SelectFirst();
    }

    private void SelectFirst()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
    }

    private void SetButtons(bool on)
    {
        foreach (Button button in buttons) button.interactable = on;
    }

    // The host could not load the scene and can try again
    public static void AllowAnotherTry()
    {
        if (instance != null) instance.SetButtons(true);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
