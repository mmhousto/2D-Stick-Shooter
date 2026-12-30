using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// How to begin a run of Endless, next to the records. For who plays alone, and for the host of a team.
// Exists only while it is open. The menu behind it stays, in coop it still has to follow the room.
public class EndlessMenu : MonoBehaviour
{
    private const int ORDER = 150;
    private const float WIDTH = 1720f, HEIGHT = 960f, COLUMN = 680f, TABLE = 800f;
    private const float LEFT = -440f, RIGHT = 370f;
    private const float TOP = 250f, STEP = 118f, BUTTON_HEIGHT = 96f, TEXT_SIZE = 36f;
    private const float LINE = 58f, LINE_TEXT = 26f;
    private static readonly Color STRIPE = new Color(1f, 1f, 1f, 0.06f);

    private static EndlessMenu instance;

    private readonly List<Selectable> targets = new List<Selectable>();
    // Those that begin a run
    private readonly List<Button> starts = new List<Button>();
    private RectTransform root, board;
    private TextMeshProUGUI help;
    private GameObject opener;
    private Action play;
    private EndlessSave saved;
    private bool isTeam;
    private int leftOutSectors;
    private int openedInFrame;

    // Play loads the level, once EndlessStart knows what was chosen
    public static void Open(GameObject opener, bool isTeam, Action play)
    {
        if (instance != null) return;
        MenuUI.CopyLook(opener);
        RectTransform root = MenuUI.Screen("Endless", ORDER, new Color(0f, 0f, 0f, 0.85f));
        instance = root.gameObject.AddComponent<EndlessMenu>();
        instance.root = root;
        instance.opener = opener;
        instance.isTeam = isTeam;
        instance.play = play;
        instance.openedInFrame = Time.frameCount;
        instance.Build();
    }

    public static void Close()
    {
        if (instance == null) return;
        EndlessMenu closing = instance;
        instance = null;
        if (closing.opener != null && closing.opener.activeInHierarchy) Select(closing.opener);
        Destroy(closing.gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void Build()
    {
        // A run of a team cannot be saved, the others would not have theirs
        saved = isTeam ? null : EndlessStart.SavedRun();
        MenuUI.Panel(root, Vector2.zero, new Vector2(WIDTH, HEIGHT), "OptionsPanel");
        MenuUI.Label("ENDLESS", root, new Vector2(0f, 365f), new Vector2(800f, 80f), 60f);

        float y = TOP;
        if (saved != null)
        {
            AddStart($"GO ON IN AREA {saved.area + 1}", ref y, EndlessStart.ChooseSaved);
        }
        int sectors = EndlessStart.Records.sectors;
        if (sectors > 0)
        {
            string[] areas = Enumerable.Range(0, sectors + 1).Select(sector => $"Area {sector * AreaPlanner.AreasInSector + 1}").ToArray();
            targets.Add(OptionRow.Create(root, new Vector2(LEFT, y), new Vector2(COLUMN, BUTTON_HEIGHT), "Start in", "", areas, () => leftOutSectors, value =>
            {
                leftOutSectors = value;
                ShowBoard();
            }, row => { }));
            y -= STEP;
        }
        AddStart("NEW RUN", ref y, () => EndlessStart.Choose(leftOutSectors * AreaPlanner.AreasInSector));
        AddStart("DAILY RUN", ref y, EndlessStart.ChooseDaily);
        targets.Add(MenuUI.Button("BACK", root, new Vector2(LEFT, y), new Vector2(COLUMN, BUTTON_HEIGHT), TEXT_SIZE, Close));

        // Nothing behind this menu can be reached with a controller
        for (int i = 0; i < targets.Count; i++)
            targets[i].navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = targets[(i + targets.Count - 1) % targets.Count],
                selectOnDown = targets[(i + 1) % targets.Count]
            };

        help = MenuUI.Label("", root, new Vector2(0f, -375f), new Vector2(WIDTH - 160f, 80f), 26f);
        ShowBoard();
        Select(starts[0].gameObject);
    }

    private void AddStart(string text, ref float y, Action choose)
    {
        Button button = MenuUI.Button(text, root, new Vector2(LEFT, y), new Vector2(COLUMN, BUTTON_HEIGHT), TEXT_SIZE, () =>
        {
            choose();
            play();
        });
        y -= STEP;
        starts.Add(button);
        targets.Add(button);
    }

    // Alone and in a team, what this menu is not for is there to compare
    private void ShowBoard()
    {
        if (board != null)
        {
            // Destroying waits for the end of the frame
            board.gameObject.SetActive(false);
            Destroy(board.gameObject);
        }
        board = HudPanel.Add<RectTransform>("Records", root, new Vector2(RIGHT, TOP), Vector2.zero);

        EndlessRecords records = EndlessStart.Records;
        List<(string name, Func<bool, string> value)> lines = new List<(string, Func<bool, string>)>
        {
            ("Most areas", team => Number(records.Of(team).most)),
            ("Fastest five areas", team => records.Of(team).fastestSector > 0f ? LevelStats.TextFor(records.Of(team).fastestSector) : "-"),
            ("Daily run, today", team => Number(records.Best(team, 0, EndlessStart.Today))),
            ("Daily run, best", team => Number(records.Of(team).bestDaily))
        };
        int start = leftOutSectors * AreaPlanner.AreasInSector;
        if (start > 0) lines.Add(($"From area {start + 1} on", team => Number(records.Best(team, start, 0))));

        AddLine(0, "RECORDS", "Alone", "Team", MenuUI.YELLOW);
        for (int i = 0; i < lines.Count; i++) AddLine(i + 1, lines[i].name, lines[i].value(false), lines[i].value(true), Color.white);
    }

    private static string Number(int areas) => areas > 0 ? areas.ToString() : "-";

    private void AddLine(int index, string name, string alone, string team, Color color)
    {
        float y = -index * LINE;
        if (index % 2 == 1) HudPanel.Add<Image>("Stripe", board, new Vector2(0f, y), new Vector2(TABLE, LINE)).color = STRIPE;
        MenuUI.Label(name, board, new Vector2(-165f, y), new Vector2(430f, LINE), LINE_TEXT, TextAlignmentOptions.Left).color = color;
        MenuUI.Label(alone, board, new Vector2(135f, y), new Vector2(150f, LINE), LINE_TEXT, TextAlignmentOptions.Right).color = color;
        MenuUI.Label(team, board, new Vector2(300f, y), new Vector2(150f, LINE), LINE_TEXT, TextAlignmentOptions.Right).color = color;
    }

    private string HelpFor(GameObject selected)
    {
        int place = targets.FindIndex(target => target.gameObject == selected);
        if (place < 0 || place == targets.Count - 1) return "";
        int daily = targets.Count - 2, fresh = targets.Count - 3;
        if (place == daily)
        {
            int hours = DailyRun.HoursLeft(DateTime.UtcNow);
            return $"The same rooms, chests and shops for everybody today.\nThe next one comes in {hours} {(hours == 1 ? "hour" : "hours")}.";
        }
        if (place == fresh)
            return leftOutSectors > 0 ? "You start with scrap and points for the areas you leave out.\nIt has a record of its own."
                : saved != null ? "Your saved run stays, until you save another one." : "Rooms, chests and shops are different each time.";
        if (saved != null && place == 0) return $"Level {saved.level}, {LevelStats.TextFor(saved.seconds)} played{(saved.day > 0 ? $", daily run of {DailyRun.TextFor(saved.day)}" : "")}.\nIt can be lost once you walk into area {saved.area + 1}.";
        return "Behind every boss you have beaten, you can start there.";
    }

    private void Update()
    {
        // Nothing can start anymore once the room is gone, and only with everybody ready
        if (isTeam && (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost || !GameSession.IsInRoom))
        {
            Close();
            return;
        }
        bool canStart = !isTeam || GameSession.IsEverybodyReady;
        foreach (Button start in starts)
            if (start.interactable != canStart) start.interactable = canStart;

        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        // Clicking next to something selects nothing, a controller could not go on from there
        if (selected == null) Select(targets[0].gameObject);
        string text = canStart ? HelpFor(selected) : "Waiting until everybody is ready.";
        if (help.text != text) help.text = text;

        // Not with the press that opened it
        if (Time.frameCount == openedInFrame) return;
        if ((Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)) Close();
    }

    private static void Select(GameObject target)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(target);
    }
}
