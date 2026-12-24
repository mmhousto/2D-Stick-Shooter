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

    private const float WIDTH = 1300f;
    private const float TOP = 270f;
    private static readonly Vector2 ROW_SIZE = new Vector2(1240f, 64f);
    private const float ROW_STEP = 72f;
    private const float KEY_STEP = 42f;
    // Clicking through a list of resolutions should not switch the screen at every one of them
    private const float RESOLUTION_WAIT = 0.8f;
    // The key that was just chosen must not also press something in here
    private const float WAIT_AFTER_KEY = 0.25f;

    private static OptionsMenu instance;
    private static int closedInFrame = -1;

    private GameObject opener, menuBehind;
    private RectTransform root, page;
    private readonly List<Button> tabs = new List<Button>();
    private readonly List<OptionRow> rows = new List<OptionRow>();
    private readonly List<(Controls.Row row, string device, TextMeshProUGUI label)> keys = new List<(Controls.Row, string, TextMeshProUGUI)>();
    private TextMeshProUGUI help;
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
        MenuUI.Panel(root, Vector2.zero, new Vector2(WIDTH, 1000f));
        MenuUI.Label("OPTIONS", root, new Vector2(0f, 445f), new Vector2(600f, 80f), 60f);

        float width = ROW_SIZE.x / TABS.Length;
        for (int i = 0; i < TABS.Length; i++)
        {
            int tab = i;
            Vector2 position = new Vector2((i - (TABS.Length - 1) / 2f) * width, 350f);
            tabs.Add(MenuUI.Button(TABS[i], root, position, new Vector2(width - 10f, 66f), 28f, () => ShowTab(tab)));
        }

        help = MenuUI.Label("", root, new Vector2(0f, -372f), new Vector2(ROW_SIZE.x, 50f), 26f);
        MenuUI.Button("STANDARD SETTINGS", root, new Vector2(-315f, -443f), new Vector2(610f, 74f), 32f, ResetTab);
        MenuUI.Button("BACK", root, new Vector2(315f, -443f), new Vector2(610f, 74f), 32f, Close);

        ShowTab(0);
        Select(tabs[0].gameObject);
    }

    private void ShowTab(int tab)
    {
        ApplyScreen();
        if (page != null)
        {
            // Destroying waits for the end of the frame, until then nothing on it may be selected
            page.gameObject.SetActive(false);
            Destroy(page.gameObject);
        }
        page = HudPanel.Add<RectTransform>("Page", root, Vector2.zero, Vector2.zero);
        rows.Clear();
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
    }

    private void ShowControls()
    {
        const float NAME_WIDTH = 480f, KEY_WIDTH = 370f;
        float left = -ROW_SIZE.x / 2f;
        float[] columns = { left + NAME_WIDTH + KEY_WIDTH / 2f, left + NAME_WIDTH + KEY_WIDTH * 1.5f + 20f };
        MenuUI.Label("Keyboard and mouse", page, new Vector2(columns[0], TOP + 10f), new Vector2(KEY_WIDTH, 40f), 26f);
        MenuUI.Label("Controller", page, new Vector2(columns[1], TOP + 10f), new Vector2(KEY_WIDTH, 40f), 26f);
        help.text = "Choose a key or button, then press the new one. If something else uses it, the two swap.";

        for (int i = 0; i < Controls.ROWS.Length; i++)
        {
            Controls.Row row = Controls.ROWS[i];
            float y = TOP - 35f - i * KEY_STEP;
            MenuUI.Label(row.label, page, new Vector2(left + NAME_WIDTH / 2f + 20f, y), new Vector2(NAME_WIDTH - 40f, 40f), 28f, TextAlignmentOptions.Left);
            AddKey(row, Controls.KEYBOARD, new Vector2(columns[0], y), new Vector2(KEY_WIDTH, 38f));
            AddKey(row, Controls.GAMEPAD, new Vector2(columns[1], y), new Vector2(KEY_WIDTH, 38f));
        }
        ShowKeys();
    }

    private void AddKey(Controls.Row row, string device, Vector2 position, Vector2 size)
    {
        Button button = MenuUI.Button(" ", page, position, size, 26f, () => Listen(row, device));
        button.interactable = Controls.CanChange(row, device);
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
        MenuUI.Panel(cover.transform, Vector2.zero, new Vector2(900f, 260f));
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
        AddSetting("Sound effects", "Shots and hits", null, GameSettings.Sfx);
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
        ShowTab(AUDIO);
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
        Vector2 position = new Vector2(0f, TOP - 20f - rows.Count * ROW_STEP);
        rows.Add(OptionRow.Create(page, position, ROW_SIZE, name, helpText, choices, read, write, row => help.text = row.Help));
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

        if (Controls.IsListening || Time.unscaledTime < ignoreBackUntil) return;
        if (waitingAfterKey)
        {
            waitingAfterKey = false;
            Destroy(listeningPanel);
            if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
        }

        bool back = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);
        if (back) Close();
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
