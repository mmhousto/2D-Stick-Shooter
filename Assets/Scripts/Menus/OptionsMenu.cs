using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Controls, controller, audio, quality and accessibility. Exists only while it is open. Every change counts at once and is kept.
public class OptionsMenu : MonoBehaviour
{
    private const int ORDER = 200;
    private static readonly string[] TABS = { "CONTROLS", "CONTROLLER", "AUDIO", "QUALITY", "ACCESSIBILITY" };
    private const int CONTROLS = 0, CONTROLLER = 1, AUDIO = 2, QUALITY = 3;
    private static readonly string[] OFF_ON = { "Off", "On" };
    private static readonly string[] HOLD_TAP = { "Hold", "Tap on and off" };

    private const float WIDTH = 1370f, HEIGHT = 1040f;
    private const float TABS_Y = 352f, TAB_HEIGHT = 66f, TAB_GAP = 10f;
    private static readonly Vector2 ROW_SIZE = new Vector2(1200f, 70f);
    private const float ROW_STEP = 82f;
    private const float KEY_STEP = 62f;
    // The part of the page that can be seen, the rest scrolls
    private const float VIEW_TOP = 300f, VIEW_BOTTOM = -335f;
    private const float SCROLLBAR = 18f;
    private const float HEADING = 50f;
    // Further to the right, it belongs to the row above
    private const string PART = "<indent=8%>";
    private const float WHEEL_SPEED = 45f;
    // Clicking through a list of resolutions should not switch the screen at every one of them
    private const float RESOLUTION_WAIT = 0.8f;
    // The key that was just chosen must not also press something in here
    private const float WAIT_AFTER_KEY = 0.25f;

    private static OptionsMenu instance;
    private static int closedInFrame = -1;

    private GameObject opener, menuBehind;
    private RectTransform root, content, page;
    private ScrollRect scroll;
    private Button standard, back;
    // Where a controller comes onto the page, and leaves it
    private readonly List<Selectable> onPage = new List<Selectable>();
    private GameObject lastSelected;
    private readonly List<Button> tabs = new List<Button>();
    private readonly List<OptionRow> rows = new List<OptionRow>();
    private readonly List<(Controls.Row row, string device, TextMeshProUGUI label)> keys = new List<(Controls.Row, string, TextMeshProUGUI)>();
    private TextMeshProUGUI help, previousTab, nextTab;
    private Gamepad shownPad;
    private GameObject listeningPanel;
    private int openTab;
    private float ignoreBackUntil;
    private bool waitingAfterKey;

    private List<Vector2Int> resolutions;
    private int resolution;
    private bool windowed;
    private float applyScreenAt = -1f;

    // Also in the frame it closes: the key for that may be the one for the pause menu
    public static bool IsOpen => instance != null || closedInFrame == Time.frameCount;

    public static void Open(GameObject opener, GameObject menuBehind, InputActionAsset actions)
    {
        if (instance != null) return;
        Controls.Use(actions);
        MenuUI.CopyLook(opener);

        RectTransform root = MenuUI.Screen("Options", ORDER, new Color(0f, 0f, 0f, 0.85f));
        instance = root.gameObject.AddComponent<OptionsMenu>();
        instance.root = root;
        instance.opener = opener;
        instance.menuBehind = menuBehind;
        menuBehind.SetActive(false);
        instance.Build();
        VoiceChat.DevicesChanged += instance.OnDevicesChanged;
    }

    public static void Close()
    {
        if (instance == null) return;
        OptionsMenu closing = instance;
        instance = null;
        closedInFrame = Time.frameCount;

        Controls.StopListening();
        closing.ApplyScreen();
        PlayerPrefs.Save();
        if (closing.menuBehind != null) closing.menuBehind.SetActive(true);
        if (closing.opener != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(closing.opener);
        Destroy(closing.gameObject);
    }

    // The scene can go away with it still open, when a coop game ends
    private void OnDestroy()
    {
        VoiceChat.DevicesChanged -= OnDevicesChanged;
        if (instance != this) return;
        instance = null;
        Controls.StopListening();
    }

    private void Build()
    {
        ReadScreen();
        MenuUI.Panel(root, Vector2.zero, new Vector2(WIDTH, HEIGHT), "OptionsPanel");
        MenuUI.Label("OPTIONS", root, new Vector2(0f, 445f), new Vector2(600f, 80f), 60f);

        AddTabs();

        AddScroll();
        help = MenuUI.Label("", root, new Vector2(0f, -368f), new Vector2(ROW_SIZE.x, 50f), 26f);
        standard = MenuUI.Button("STANDARD SETTINGS", root, new Vector2(-305f, -438f), new Vector2(590f, 74f), 32f, ResetTab);
        back = MenuUI.Button("BACK", root, new Vector2(305f, -438f), new Vector2(590f, 74f), 32f, Close);

        ShowTab(0);
        Select(tabs[0].gameObject);
    }

    // Each as wide as its text needs, so all of them have the same size of text
    private void AddTabs()
    {
        for (int i = 0; i < TABS.Length; i++)
        {
            int tab = i;
            tabs.Add(MenuUI.Button(TABS[i], root, Vector2.zero, new Vector2(0f, TAB_HEIGHT), 28f, () => ShowTab(tab)));
        }

        TextMeshProUGUI[] labels = tabs.Select(tab => tab.GetComponentInChildren<TextMeshProUGUI>()).ToArray();
        float[] needed = labels.Select(label => label.GetPreferredValues(label.text, float.PositiveInfinity, float.PositiveInfinity).x).ToArray();
        float margins = 2f * MenuUI.MARGIN_X, all = Mathf.Max(1f, needed.Sum());
        float free = ROW_SIZE.x - (TABS.Length - 1) * TAB_GAP - TABS.Length * margins;
        float left = -ROW_SIZE.x / 2f;
        for (int i = 0; i < tabs.Count; i++)
        {
            float text = free * needed[i] / all;
            RectTransform button = (RectTransform)tabs[i].transform;
            button.sizeDelta = new Vector2(text + margins, TAB_HEIGHT);
            button.anchoredPosition = new Vector2(left + button.sizeDelta.x / 2f, TABS_Y);
            labels[i].rectTransform.sizeDelta = new Vector2(text, TAB_HEIGHT - 2f * MenuUI.MARGIN_Y);
            left += button.sizeDelta.x + TAB_GAP;
        }

        previousTab = MenuUI.Label("", root, new Vector2(-ROW_SIZE.x / 2f - 32f, TABS_Y), new Vector2(50f, 40f), 24f);
        nextTab = MenuUI.Label("", root, new Vector2(ROW_SIZE.x / 2f + 32f, TABS_Y), new Vector2(50f, 40f), 24f);
        ShowShoulders();
    }

    // What the buttons for it are called on this controller, nothing without one
    private void ShowShoulders()
    {
        Gamepad pad = Gamepad.current;
        if (pad == shownPad) return;
        shownPad = pad;
        previousTab.text = pad != null ? NameOf(pad.leftShoulder, "LB") : "";
        nextTab.text = pad != null ? NameOf(pad.rightShoulder, "RB") : "";
    }

    private static string NameOf(InputControl button, string usual) => string.IsNullOrEmpty(button.shortDisplayName) ? usual : button.shortDisplayName;

    // Goes on from the last tab to the first
    private void StepTab(int direction)
    {
        ShowTab((openTab + direction + TABS.Length) % TABS.Length);
        Select(tabs[openTab].gameObject);
    }

    // Everything on a page goes into this
    private void AddScroll()
    {
        float height = VIEW_TOP - VIEW_BOTTOM, middle = (VIEW_TOP + VIEW_BOTTOM) / 2f;
        Image view = HudPanel.Add<Image>("View", root, new Vector2(-SCROLLBAR, middle), new Vector2(ROW_SIZE.x + 10f, height));
        // Only there to feel the mouse
        view.color = Color.clear;
        view.gameObject.AddComponent<RectMask2D>();

        Image rail = HudPanel.Add<Image>("Scrollbar", root, new Vector2(ROW_SIZE.x / 2f + SCROLLBAR, middle), new Vector2(SCROLLBAR, height));
        rail.color = new Color(0.06f, 0.07f, 0.09f, 1f);
        Image handle = HudPanel.Add<Image>("Handle", rail.transform, Vector2.zero, Vector2.zero);
        Scrollbar bar = rail.gameObject.AddComponent<Scrollbar>();
        bar.handleRect = handle.rectTransform;
        bar.direction = Scrollbar.Direction.BottomToTop;
        bar.navigation = new Navigation { mode = Navigation.Mode.None };
        MenuUI.Paint(bar, handle);
        ColorBlock colors = bar.colors;
        colors.normalColor = new Color(0.55f, 0.6f, 0.65f, 1f);
        bar.colors = colors;

        scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = WHEEL_SPEED;
        scroll.viewport = view.rectTransform;
        scroll.verticalScrollbar = bar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
    }

    private void AddPage()
    {
        content = HudPanel.Add<RectTransform>("Content", scroll.viewport, Vector2.zero, Vector2.zero);
        content.anchorMin = content.anchorMax = content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        scroll.content = content;
        // The rows are counted down from its top, however high it is
        page = HudPanel.Add<RectTransform>("Page", content, Vector2.zero, Vector2.zero);
        page.anchorMin = page.anchorMax = new Vector2(0.5f, 1f);
    }

    // Once everything is on it
    private void FinishPage(float height)
    {
        content.sizeDelta = new Vector2(ROW_SIZE.x, height);
        // Rows that are scrolled away still lie behind the buttons above and below, and a controller would find them there
        Selectable first = onPage.Find(target => target.interactable), last = onPage.FindLast(target => target.interactable);
        for (int i = 0; i < tabs.Count; i++)
            tabs[i].navigation = Explicit(null, first, i > 0 ? tabs[i - 1] : null, i < tabs.Count - 1 ? tabs[i + 1] : null);
        standard.navigation = Explicit(last, null, null, back);
        back.navigation = Explicit(last, null, standard, null);
    }

    private static Navigation Explicit(Selectable up, Selectable down, Selectable left, Selectable right)
    {
        return new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = up, selectOnDown = down, selectOnLeft = left, selectOnRight = right };
    }

    // A controller goes from row to row, the page has to follow
    private void ScrollToSelected()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selected == lastSelected) return;
        lastSelected = selected;
        if (selected == null || !selected.transform.IsChildOf(page)) return;

        RectTransform row = (RectTransform)selected.transform;
        float half = row.sizeDelta.y / 2f + 6f, top = -row.anchoredPosition.y - half, bottom = -row.anchoredPosition.y + half;
        // The heading above the first one as well
        if (onPage.Count > 0 && row.anchoredPosition.y >= onPage[0].transform.localPosition.y - 1f) top = 0f;
        float height = scroll.viewport.rect.height, hidden = Mathf.Max(0f, content.sizeDelta.y - height);
        float now = content.anchoredPosition.y;
        content.anchoredPosition = new Vector2(0f, Mathf.Clamp(Mathf.Clamp(now, bottom - height, top), 0f, hidden));
        scroll.velocity = Vector2.zero;
    }

    private void ShowTab(int tab)
    {
        ApplyScreen();
        if (page != null)
        {
            // Destroying waits for the end of the frame, until then nothing on it may be selected
            content.gameObject.SetActive(false);
            Destroy(content.gameObject);
        }
        AddPage();
        rows.Clear();
        onPage.Clear();
        lastSelected = null;
        keys.Clear();
        openTab = tab;
        help.text = "";

        // The open one stays marked while something on its page is selected
        for (int i = 0; i < tabs.Count; i++)
        {
            ColorBlock colors = tabs[i].colors;
            colors.normalColor = i == tab ? new Color(0.45f, 0.45f, 0.45f, 1f) : MenuUI.ROW;
            tabs[i].colors = colors;
        }

        if (tab == CONTROLS) ShowControls();
        else if (tab == CONTROLLER) ShowController();
        else if (tab == AUDIO) ShowAudio();
        else if (tab == QUALITY) ShowQuality();
        else ShowAccessibility();
        FinishPage(tab == CONTROLS ? HEADING + Controls.ROWS.Length * KEY_STEP : rows.Count * ROW_STEP);
    }

    private void ShowControls()
    {
        const float NAME_WIDTH = 440f, KEY_WIDTH = 370f;
        float left = -ROW_SIZE.x / 2f;
        float[] columns = { left + NAME_WIDTH + KEY_WIDTH / 2f, left + NAME_WIDTH + KEY_WIDTH * 1.5f + 20f };
        MenuUI.Label("Keyboard and mouse", page, new Vector2(columns[0], -HEADING / 2f), new Vector2(KEY_WIDTH, 40f), 26f);
        MenuUI.Label("Controller", page, new Vector2(columns[1], -HEADING / 2f), new Vector2(KEY_WIDTH, 40f), 26f);
        help.text = "Choose a key or button, then press the new one. If something else uses it, the two swap.";

        for (int i = 0; i < Controls.ROWS.Length; i++)
        {
            Controls.Row row = Controls.ROWS[i];
            float y = -HEADING - (i + 0.5f) * KEY_STEP;
            MenuUI.Label(row.label, page, new Vector2(left + NAME_WIDTH / 2f + 20f, y), new Vector2(NAME_WIDTH - 40f, 40f), 28f, TextAlignmentOptions.Left);
            AddKey(row, Controls.KEYBOARD, new Vector2(columns[0], y), new Vector2(KEY_WIDTH, 52f));
            AddKey(row, Controls.GAMEPAD, new Vector2(columns[1], y), new Vector2(KEY_WIDTH, 52f));
        }
        ShowKeys();
    }

    private void AddKey(Controls.Row row, string device, Vector2 position, Vector2 size)
    {
        Button button = MenuUI.Button(" ", page, position, size, 26f, () => Listen(row, device));
        button.interactable = Controls.CanChange(row, device);
        onPage.Add(button);
        keys.Add((row, device, button.GetComponentInChildren<TextMeshProUGUI>()));
    }

    private void ShowKeys()
    {
        foreach ((Controls.Row row, string device, TextMeshProUGUI label) in keys)
            label.text = Controls.NameOf(row, device);
    }

    private void Listen(Controls.Row row, string device)
    {
        if (Controls.IsListening || waitingAfterKey) return;

        // Covers everything, so a mouse button can be chosen without clicking on something
        Image cover = HudPanel.Add<Image>("Listening", root, Vector2.zero, new Vector2(4000f, 4000f));
        cover.color = new Color(0f, 0f, 0f, 0.8f);
        MenuUI.Panel(cover.transform, Vector2.zero, new Vector2(960f, 300f), "OptionsPanel");
        string wanted = device == Controls.GAMEPAD ? "a button on the controller" : "a key or mouse button";
        string cancel = row.action == "Pause" ? "Or wait to keep the old one" : "Escape keeps the old one";
        MenuUI.Label($"{row.label}\n<size=70%>Press {wanted}\n{cancel}</size>", cover.transform, Vector2.zero, new Vector2(840f, 220f), 48f);
        listeningPanel = cover.gameObject;
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = false;

        Controls.Listen(row, device, () =>
        {
            // Closed meanwhile
            if (EventSystem.current != null && this == null) EventSystem.current.sendNavigationEvents = true;
            if (this == null) return;
            waitingAfterKey = true;
            ignoreBackUntil = Time.unscaledTime + WAIT_AFTER_KEY;
            ShowKeys();
        });
    }

    private void ShowController()
    {
        string[] sizes = { "Small", "Medium", "Large", "Very large" };
        AddSetting("Aim assist", "Turns the gun a little towards an enemy you almost aim at", new[] { "Off", "Light", "Medium", "Strong" }, GameSettings.AimAssist);
        AddSetting("Left stick dead zone", "Larger if you walk without touching the stick", sizes, GameSettings.LeftDeadZone);
        AddSetting("Right stick dead zone", "Larger if you aim without touching the stick", sizes, GameSettings.RightDeadZone);
    }

    private void ShowAudio()
    {
        AddSetting("Master volume", "Everything together", null, GameSettings.Master);
        AddSetting("Music", "", null, GameSettings.Music);
        AddSetting("Sound effects", "All of them together", null, GameSettings.Sfx);
        AddSetting(PART + "Weapons", "Your shots and hits, and those of the others", null, GameSettings.Weapons);
        AddSetting(PART + "Footsteps", "Steps, landing and wading", null, GameSettings.Footsteps);
        AddSetting(PART + "Zombies", "Growls and deaths. Also the beeps before one blows up, so better not off.", null, GameSettings.Zombies);
        AddSetting("Voice chat", VoiceChat.IsInBrowser ? "0 turns it off, otherwise your browser decides how loud it is" : "How loud you hear the other players", null, GameSettings.Voice);
        AddSetting("Auto join voice chat", "When you enter a room. The lobby also has a button for it.", OFF_ON, GameSettings.AutoJoinVoice);
        AddSetting("Push to talk", Controls.Fill("Hold {Talk} while you talk, or press it once to start and again to stop"), new[] { "Hold", "Toggle" }, GameSettings.TalkByTapping);
        if (VoiceChat.IsInBrowser) return;
        AddRow("Output (speaker / headset)", "Where you hear the other players. The sound of the game follows your system.",
            VoiceChat.Outputs, () => VoiceChat.Output, value => VoiceChat.Output = value);
        AddRow("Input (microphone)", "Off unless you push to talk",
            VoiceChat.Inputs, () => VoiceChat.Input, value => VoiceChat.Input = value);
        VoiceChat.FindDevices();
    }

    // The list came in, or a headset was plugged in. The player stays on the same line.
    private void OnDevicesChanged()
    {
        if (openTab != AUDIO) return;
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        int row = rows.FindIndex(r => r.gameObject == selected);
        float scrolled = content.anchoredPosition.y;
        ShowTab(AUDIO);
        content.anchoredPosition = new Vector2(0f, scrolled);
        if (row >= 0) Select(rows[row].gameObject);
    }

    private void ShowQuality()
    {
        AddSetting("Sharpness", "Lower is less sharp and much faster", new[] { "Low", "Medium", "High" }, GameSettings.Sharpness);
        AddSetting("Smooth edges", "Costs some speed", new[] { "Off", "2x", "4x" }, GameSettings.SmoothEdges);
        AddRow("Display", "A window can be moved to another screen", new[] { "Fullscreen", "Window" }, () => windowed ? 1 : 0, value =>
        {
            windowed = value == 1;
            ScreenChanged();
        });
        AddRow("Resolution", "", resolutions.Select(r => $"{r.x} x {r.y}").ToArray(), () => resolution, value =>
        {
            resolution = value;
            ScreenChanged();
        });
        AddSetting("V-Sync", "Stops the picture from tearing", OFF_ON, GameSettings.VSync);
        AddSetting("Frame limit", "Only counts with V-Sync off. Lower saves battery.",
            GameSettings.FRAME_LIMITS.Select(limit => limit < 0 ? "No limit" : limit.ToString()).ToArray(), GameSettings.FrameLimit);
    }

    private void ShowAccessibility()
    {
        AddSetting("Text size", "Objectives, messages, notes and prompts", new[] { "Normal", "Large", "Very large" }, GameSettings.TextSize);
        AddSetting("Messages stay", "How long you have to read them", new[] { "Normal", "Longer", "Twice as long" }, GameSettings.MessageTime);
        AddSetting("Enemy markings", "A sign under special enemies, so you do not need their color to tell them apart", OFF_ON, GameSettings.EnemyMarkings);
        AddSetting("Reduce flashes", "Softer explosions, hits and alarms", OFF_ON, GameSettings.ReduceFlashes);
        AddSetting("Firing", "Tap once to keep firing, tap again to stop", HOLD_TAP, GameSettings.FireByTapping);
        AddSetting("Stand still to aim", "Tap once to stand still, tap again to walk", HOLD_TAP, GameSettings.StopByTapping);
        AddSetting("Game speed", "Solo games only", new[] { "100%", "90%", "80%", "70%" }, GameSettings.GameSpeed);
    }

    private void AddSetting(string name, string helpText, string[] choices, GameSettings.Setting setting)
    {
        AddRow(name, helpText, choices, () => setting.Value, value => setting.Value = value);
    }

    private void AddRow(string name, string helpText, string[] choices, Func<int> read, Action<int> write)
    {
        Vector2 position = new Vector2(0f, -(rows.Count + 0.5f) * ROW_STEP);
        rows.Add(OptionRow.Create(page, position, ROW_SIZE, name, helpText, choices, read, write, row => help.text = row.Help));
        onPage.Add(rows[rows.Count - 1]);
    }

    private void ResetTab()
    {
        if (openTab == CONTROLS)
        {
            Controls.Reset();
            ShowKeys();
        }
        else if (openTab == CONTROLLER) GameSettings.Reset(GameSettings.ControllerPage);
        else if (openTab == AUDIO)
        {
            GameSettings.Reset(GameSettings.AudioPage);
            VoiceChat.ResetDevices();
        }
        else GameSettings.Reset(openTab == QUALITY ? GameSettings.QualityPage : GameSettings.AccessibilityPage);

        if (openTab == QUALITY)
        {
            windowed = false;
            // The last one is the largest, which is what the screen itself has
            resolution = resolutions.Count - 1;
            ScreenChanged();
        }
        foreach (OptionRow row in rows) row.Show();
    }

    private void Update()
    {
        if (applyScreenAt >= 0f && Time.unscaledTime >= applyScreenAt) ApplyScreen();
        ScrollToSelected();
        ShowShoulders();

        if (Controls.IsListening || Time.unscaledTime < ignoreBackUntil) return;
        if (waitingAfterKey)
        {
            waitingAfterKey = false;
            Destroy(listeningPanel);
            if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
        }

        bool isBack = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);
        if (isBack) Close();
        else if (Gamepad.current != null && Gamepad.current.leftShoulder.wasPressedThisFrame) StepTab(-1);
        else if (Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame) StepTab(1);
        // Clicking next to something selects nothing, a controller could not go on from there
        else if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null && Gamepad.current != null
            && Gamepad.current.wasUpdatedThisFrame) Select(tabs[openTab].gameObject);
    }

    private static void Select(GameObject target)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(target);
    }

    // Unity remembers the resolution and the window between games by itself
    private void ReadScreen()
    {
        resolutions = Screen.resolutions.Select(r => new Vector2Int(r.width, r.height)).Distinct().OrderBy(r => r.x * r.y).ToList();
        Vector2Int current = new Vector2Int(Screen.width, Screen.height);
        if (!resolutions.Contains(current))
        {
            resolutions.Add(current);
            resolutions = resolutions.OrderBy(r => r.x * r.y).ToList();
        }
        resolution = resolutions.IndexOf(current);
        windowed = !Screen.fullScreen;
    }

    private void ScreenChanged() => applyScreenAt = Time.unscaledTime + RESOLUTION_WAIT;

    private void ApplyScreen()
    {
        if (applyScreenAt < 0f) return;
        applyScreenAt = -1f;
        Vector2Int size = resolutions[resolution];
        Screen.SetResolution(size.x, size.y, windowed ? FullScreenMode.Windowed : FullScreenMode.FullScreenWindow);
    }
}
