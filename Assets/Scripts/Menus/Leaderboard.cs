using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Services.Multiplayer;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Everybody in the game with kills and deaths, on top of a level that goes on. Voices are muted and blocked here.
// The player can still walk and aim meanwhile, so the stick does not go through the list, only the d-pad does.
public class Leaderboard : MonoBehaviour
{
    // Below the pause menu's options and the end screen
    private const int ORDER = 90;
    private const float SECONDS_BETWEEN_LOOKS = 0.15f;
    private const float WIDTH = 1240f, ROW_HEIGHT = 70f, ROW_STEP = 78f;
    // Title and names of the columns, and the buttons and the hint below
    private const float ABOVE = 170f, BELOW = 130f;
    private const float NAME_X = -320f, KILLS_X = -55f, DEATHS_X = 95f, MUTE_X = 285f, BLOCK_X = 475f;
    private static readonly Vector2 BUTTON = new Vector2(180f, 54f);
    // The same as in the lobby, where green is ready
    private static readonly Color STANDING = new Color(0.13f, 0.52f, 0.22f), DOWN = new Color(0.62f, 0.12f, 0.12f);

    private class Entry
    {
        public string Id, Name;
        public PlayerManager Manager;
        public bool IsMe;
    }

    private class Row
    {
        public GameObject Root;
        public Image Panel, Voice;
        public TextMeshProUGUI Name, Kills, Deaths, MuteLabel, BlockLabel;
        public Button Mute, Block;
        public string Id;
        public bool IsMe;
    }

    private static Leaderboard instance;

    private readonly List<Row> rows = new List<Row>();
    private RectTransform root, panel;
    private TextMeshProUGUI title, hint, voiceLabel;
    private Button voice;
    private float nextLook;

    public static bool IsOpen => instance != null;

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;

    // Every other menu goes first
    private static bool CanBeOpen => !PauseManager.isPaused && !GameTime.IsFrozen && !OptionsMenu.IsOpen && !UpgradeShop.IsOpen
        && !EndScreen.IsOpen && !StoryCard.IsOpen;

    public static void Switch()
    {
        // Alt and Tab goes to another window
        if (Keyboard.current != null && Keyboard.current.altKey.isPressed) return;
        if (IsOpen) Close();
        else if (CanBeOpen && NetworkGameManager.Instance != null) Open();
    }

    private static void Open()
    {
        GameObject pause = GameObject.FindWithTag("PauseHandler");
        if (pause != null) MenuUI.CopyLook(pause.GetComponent<PauseHandler>().resumeButton);
        RectTransform root = MenuUI.Screen("Leaderboard", ORDER, new Color(0f, 0f, 0f, 0.35f));
        instance = root.gameObject.AddComponent<Leaderboard>();
        instance.root = root;
        instance.Build();
        if (EventSystem.current == null) return;
        // Walking would also walk through the buttons
        EventSystem.current.sendNavigationEvents = false;
        EventSystem.current.SetSelectedGameObject(null);
    }

    public static void Close()
    {
        if (instance == null) return;
        Destroy(instance.gameObject);
        instance.LetGo();
    }

    // The scene can go away with it still open
    private void OnDestroy()
    {
        if (instance == this) LetGo();
    }

    private void LetGo()
    {
        instance = null;
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
    }

    private void Build()
    {
        panel = MenuUI.Panel(root, Vector2.zero, new Vector2(WIDTH, 0f), "ListPanel").rectTransform;
        title = Text(panel, 0f, WIDTH - 120f, 34f, TextAlignmentOptions.Center);
        AddHeading("KILLS", KILLS_X);
        AddHeading("DEATHS", DEATHS_X);
        FromTop(title.rectTransform, 58f);

        if (IsCoop)
        {
            voice = MenuUI.Button("JOIN VOICE CHAT", panel, Vector2.zero, new Vector2(420f, 60f), 24f, VoiceChat.JoinOrLeave);
            voiceLabel = voice.GetComponentInChildren<TextMeshProUGUI>();
            FromBottom((RectTransform)voice.transform, 90f);
        }
        hint = Text(panel, 0f, WIDTH - 120f, 18f, TextAlignmentOptions.Center);
        FromBottom(hint.rectTransform, 38f);
        Show();
    }

    private void AddHeading(string text, float x)
    {
        TextMeshProUGUI heading = Text(panel, x, 140f, 18f, TextAlignmentOptions.Center);
        heading.text = text;
        FromTop(heading.rectTransform, ABOVE - 46f);
    }

    private static TextMeshProUGUI Text(Transform parent, float x, float width, float size, TextAlignmentOptions alignment)
    {
        TextMeshProUGUI label = MenuUI.Label("", parent, new Vector2(x, 0f), new Vector2(width, 50f), size, alignment);
        HudFont.Use(label);
        return label;
    }

    private static void FromTop(RectTransform target, float distance)
    {
        target.anchorMin = target.anchorMax = new Vector2(0.5f, 1f);
        target.anchoredPosition = new Vector2(target.anchoredPosition.x, -distance);
    }

    private static void FromBottom(RectTransform target, float distance)
    {
        target.anchorMin = target.anchorMax = new Vector2(0.5f, 0f);
        target.anchoredPosition = new Vector2(target.anchoredPosition.x, distance);
    }

    private void Update()
    {
        if (!CanBeOpen)
        {
            Close();
            return;
        }
        if (Time.unscaledTime >= nextLook) Show();
        WalkWithPad();
    }

    private void Show()
    {
        nextLook = Time.unscaledTime + SECONDS_BETWEEN_LOOKS;
        List<Entry> entries = Find();
        while (rows.Count < entries.Count) rows.Add(AddRow(rows.Count));
        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].Root.SetActive(i < entries.Count);
            if (i < entries.Count) Show(rows[i], entries[i]);
        }
        panel.sizeDelta = new Vector2(WIDTH, ABOVE + entries.Count * ROW_STEP + BELOW);

        NetworkGameManager game = NetworkGameManager.Instance;
        string level = StoryLevels.NameOf(game.gameObject.scene.name) ?? "Endless";
        title.text = $"{level}   {LevelStats.TextFor(game.Seconds)}   Level {RunProgress.Level}";
        hint.text = Controls.Fill("{Leaderboard} to close")
            + (IsCoop ? ".  Mute: only for you.  Block: both ways, until you unblock." : "");
        if (voice == null) return;
        VoiceChat.RoomState state = VoiceChat.State;
        voice.interactable = state == VoiceChat.RoomState.Joined || state == VoiceChat.RoomState.NotJoined;
        voiceLabel.text = VoiceChat.JoinText;
    }

    // You first, the others always in the same order: nobody should mute the wrong one because somebody got a kill.
    // The room says who is there and which voice is whose, the game says how they are doing.
    private static List<Entry> Find()
    {
        List<PlayerManager> managers = Health.Players.OrderBy(p => p.OwnerClientId).Select(p => p.GetComponent<PlayerManager>()).ToList();
        List<Entry> entries = new List<Entry>();
        ISession session = IsCoop ? GameSession.Current : null;
        if (session != null)
            foreach (IReadOnlyPlayer player in session.Players)
            {
                PlayerManager manager = managers.Find(m => m.RoomId == player.Id);
                managers.Remove(manager);
                string name = LevelStats.CleanName(GameSession.NameOf(player));
                entries.Add(new Entry { Id = player.Id, Name = name != "" ? name : "Player", Manager = manager, IsMe = player.Id == GameSession.PlayerId });
            }
        // Alone, or not known in the room
        foreach (PlayerManager manager in managers)
            entries.Add(new Entry { Id = "", Name = IsCoop ? manager.DisplayName : "You", Manager = manager, IsMe = Health.Local != null && manager.gameObject == Health.Local.gameObject });
        return entries.OrderBy(entry => entry.IsMe ? 0 : 1).ToList();
    }

    private static void Show(Row row, Entry entry)
    {
        row.Id = entry.Id;
        row.IsMe = entry.IsMe;
        bool isDown = entry.Manager != null && entry.Manager.TryGetComponent(out Health health) && health.IsDead;
        row.Panel.color = isDown ? DOWN : STANDING;
        row.Name.text = entry.Name + (entry.IsMe && IsCoop ? " (you)" : "");
        row.Kills.text = entry.Manager != null ? entry.Manager.Kills.ToString() : "-";
        row.Deaths.text = entry.Manager != null ? entry.Manager.Deaths.ToString() : "-";

        VivoxParticipant participant = entry.Id != "" ? VoiceChat.ParticipantOf(entry.Id) : null;
        bool isBlocked = !entry.IsMe && VoiceChat.IsBlocked(entry.Id);
        bool isMuted = entry.IsMe ? VoiceChat.IsMicrophoneMuted : VoiceChat.IsMuted(entry.Id);
        row.Voice.enabled = participant != null || isBlocked;
        MenuUI.Dress(row.Voice, isMuted ? "VoiceMuted" : participant != null && participant.SpeechDetected ? "VoiceSpeaking" : "VoiceQuiet");
        row.Voice.type = Image.Type.Simple;

        // Blocking counts for more, and it also works for who is not in voice chat right now
        row.Mute.gameObject.SetActive(participant != null && !isBlocked);
        row.MuteLabel.text = isMuted ? "Unmute" : "Mute";
        row.Block.gameObject.SetActive(entry.Id != "" && !entry.IsMe);
        row.BlockLabel.text = isBlocked ? "Unblock" : "Block";
    }

    private Row AddRow(int index)
    {
        Image back = MenuUI.Box("Player", panel, Vector2.zero, new Vector2(WIDTH - 90f, ROW_HEIGHT), STANDING);
        MenuUI.Dress(back, "ListRow");
        FromTop(back.rectTransform, ABOVE + (index + 0.5f) * ROW_STEP - 8f);

        Row row = new Row { Root = back.gameObject, Panel = back };
        row.Voice = MenuUI.Picture(back.transform, new Vector2(-505f, 0f), new Vector2(40f, 40f), "VoiceQuiet");
        // Names come from other players, so nothing in them is formatting
        row.Name = Text(back.transform, NAME_X, 300f, 24f, TextAlignmentOptions.Left);
        row.Name.richText = false;
        row.Kills = Text(back.transform, KILLS_X, 120f, 26f, TextAlignmentOptions.Center);
        row.Deaths = Text(back.transform, DEATHS_X, 120f, 26f, TextAlignmentOptions.Center);
        row.Mute = MenuUI.Button("Mute", back.transform, new Vector2(MUTE_X, 0f), BUTTON, 22f, () => VoiceChat.SwitchMute(row.Id, row.IsMe));
        row.Block = MenuUI.Button("Block", back.transform, new Vector2(BLOCK_X, 0f), BUTTON, 22f, () => VoiceChat.SwitchBlock(row.Id));
        row.MuteLabel = row.Mute.GetComponentInChildren<TextMeshProUGUI>();
        row.BlockLabel = row.Block.GetComponentInChildren<TextMeshProUGUI>();
        // Seen at once, not after the next look
        row.Mute.onClick.AddListener(Show);
        row.Block.onClick.AddListener(Show);
        return row;
    }

    private void WalkWithPad()
    {
        Gamepad pad = Gamepad.current;
        EventSystem events = EventSystem.current;
        if (pad == null || events == null) return;
        if (pad.buttonEast.wasPressedThisFrame)
        {
            Close();
            return;
        }

        GameObject selected = events.currentSelectedGameObject;
        Selectable now = selected != null && selected.activeInHierarchy && selected.transform.IsChildOf(root) ? selected.GetComponent<Selectable>() : null;
        bool up = pad.dpad.up.wasPressedThisFrame, down = pad.dpad.down.wasPressedThisFrame;
        bool left = pad.dpad.left.wasPressedThisFrame, right = pad.dpad.right.wasPressedThisFrame;
        if (now == null)
        {
            Button first = up || down || left || right ? root.GetComponentsInChildren<Button>().FirstOrDefault(button => button.interactable) : null;
            if (first != null) events.SetSelectedGameObject(first.gameObject);
        }
        else if (pad.buttonSouth.wasPressedThisFrame)
            ExecuteEvents.Execute(selected, new BaseEventData(events), ExecuteEvents.submitHandler);
        else
        {
            Selectable next = up ? now.FindSelectableOnUp() : down ? now.FindSelectableOnDown()
                : left ? now.FindSelectableOnLeft() : right ? now.FindSelectableOnRight() : null;
            if (next != null && next.transform.IsChildOf(root)) events.SetSelectedGameObject(next.gameObject);
        }
    }
}
