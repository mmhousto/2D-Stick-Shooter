using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.UI;

// Every player of a coop game in the top left corner, below the objective: name, health and slow motion
public class TeamDisplay : MonoBehaviour
{
    private const float WIDTH = 330f;
    private const float HEIGHT = 66f;
    private const float GAP = 6f;
    private const float MARGIN = 30f;
    private const float BELOW_OBJECTIVE = 12f;
    private const float PADDING = 12f;
    private const float BAR_WIDTH = WIDTH - 2f * PADDING;
    // The same as the bars of the player on this machine, in the bottom left corner
    private static readonly Color HEALTH = new Color(0.15f, 1f, 0f);
    private static readonly Color HEALTH_LOST = new Color(1f, 0f, 0f);
    private static readonly Color SLOWMO = new Color(0f, 0.75f, 1f);
    private static readonly Color SLOWMO_USED = new Color(0f, 0.38f, 0.51f);

    private class Row
    {
        public GameObject root;
        public TextMeshProUGUI name;
        public Image health, armor, slowMo, voice;
        public Health player;
        public PlayerManager manager;
        public SlowMo slowMotion;
        public PlayerArmor protection;
    }

    private readonly List<Row> rows = new List<Row>();
    private RectTransform rect;
    private TextMeshProUGUI hint;

    public static void Create()
    {
        Canvas canvas = ObjectiveDisplay.FindHud();
        if (canvas == null) return;

        RectTransform rect = HudPanel.Add<RectTransform>("Team", canvas.transform, Vector2.zero, Vector2.zero);
        // Behind the pause and upgrade menus
        rect.SetAsFirstSibling();
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        TeamDisplay team = rect.gameObject.AddComponent<TeamDisplay>();
        team.rect = rect;
    }

    // After the objective got its size
    private void LateUpdate()
    {
        float above = HudPanel.TopLeftHeight;
        rect.anchoredPosition = new Vector2(MARGIN, -MARGIN - (above > 0f ? above + BELOW_OBJECTIVE : 0f));
        rect.localScale = Vector3.one * GameSettings.TextScale;

        // Alone, the bars in the bottom left corner say it all
        int count = Health.Players.Count > 1 ? Health.Players.Count : 0;
        if (rows.Count(row => row.root.activeSelf) != count || rows.Take(count).Any(row => !Health.Players.Contains(row.player))) Assign(count);
        for (int i = 0; i < count; i++) Show(rows[i]);
        ShowHint(count);
    }

    // Below the last one. That is where voices are muted, nobody would look for it.
    private void ShowHint(int count)
    {
        if (hint == null)
        {
            hint = HudPanel.Add<TextMeshProUGUI>("Hint", rect, Vector2.zero, new Vector2(WIDTH, 24f));
            TopLeft(hint.rectTransform);
            HudFont.Use(hint);
            hint.fontSize = 13f;
            hint.alignment = TextAlignmentOptions.Left;
            hint.raycastTarget = false;
        }
        hint.enabled = count > 0;
        if (count == 0) return;
        hint.rectTransform.anchoredPosition = new Vector2(PADDING, -count * (HEIGHT + GAP));
        string text = Controls.Fill("{Leaderboard} Leaderboard");
        if (hint.text != text) hint.text = text;
    }

    // You first, the others in the order they joined
    private void Assign(int count)
    {
        while (rows.Count < count) rows.Add(AddRow(rows.Count));
        List<Health> players = Health.Players.OrderBy(p => p == Health.Local ? 0 : 1).ThenBy(p => p.OwnerClientId).ToList();
        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].root.SetActive(i < count);
            if (i >= count) continue;
            rows[i].player = players[i];
            rows[i].manager = players[i].GetComponent<PlayerManager>();
            rows[i].slowMotion = players[i].GetComponent<SlowMo>();
            rows[i].protection = players[i].GetComponent<PlayerArmor>();
        }
    }

    private static void Show(Row row)
    {
        bool isDead = row.player.IsDead;
        string text = row.manager.DisplayName + (isDead ? " - DOWN" : row.player == Health.Local ? " (you)" : "");
        if (row.name.text != text) row.name.text = text;
        row.name.color = isDead ? MenuUI.RED : Color.white;
        Fill(row.health, row.player.PartLeft);
        // Over the health, in the same bar
        Fill(row.armor, isDead ? 0f : (float)row.protection.Amount / PlayerArmor.MOST);
        Fill(row.slowMo, row.slowMotion.PartLeft);

        string id = row.manager.RoomId;
        VivoxParticipant participant = id != "" ? VoiceChat.ParticipantOf(id) : null;
        bool isMuted = row.player == Health.Local ? VoiceChat.IsMicrophoneMuted : VoiceChat.IsMuted(id);
        row.voice.enabled = participant != null && (isMuted || participant.SpeechDetected);
        if (row.voice.enabled) MenuUI.Dress(row.voice, isMuted ? "VoiceMuted" : "VoiceSpeaking");
        row.voice.type = Image.Type.Simple;
    }

    private static void Fill(Image bar, float part)
    {
        bar.rectTransform.sizeDelta = new Vector2(BAR_WIDTH * part, bar.rectTransform.sizeDelta.y);
    }

    private Row AddRow(int index)
    {
        Image background = HudPanel.Add<Image>("Player", rect, new Vector2(0f, -index * (HEIGHT + GAP)), new Vector2(WIDTH, HEIGHT));
        background.color = HudPanel.BACKGROUND;
        background.raycastTarget = false;
        TopLeft(background.rectTransform);

        TextMeshProUGUI label = HudPanel.Add<TextMeshProUGUI>("Name", background.transform, new Vector2(PADDING, -7f), new Vector2(BAR_WIDTH - 28f, 22f));
        TopLeft(label.rectTransform);
        HudFont.Use(label);
        // Long names get smaller instead of running out of their place
        label.enableAutoSizing = true;
        label.fontSizeMax = 16f;
        label.fontSizeMin = 8f;
        label.alignment = TextAlignmentOptions.Left;
        label.raycastTarget = false;

        // Who talks right now, in the corner next to the name
        Image talking = HudPanel.Add<Image>("Voice", background.transform, new Vector2(WIDTH - PADDING - 22f, -6f), new Vector2(22f, 22f));
        TopLeft(talking.rectTransform);
        talking.raycastTarget = false;

        return new Row
        {
            root = background.gameObject,
            name = label,
            voice = talking,
            health = AddBar(background.transform, -32f, 14f, HEALTH, HEALTH_LOST),
            armor = AddImage(background.transform, -32f, 14f, PlayerArmor.COLOR),
            slowMo = AddBar(background.transform, -50f, 8f, SLOWMO, SLOWMO_USED)
        };
    }

    private static Image AddBar(Transform parent, float y, float height, Color color, Color behind)
    {
        AddImage(parent, y, height, behind);
        // Shrinks toward the left
        return AddImage(parent, y, height, color);
    }

    private static Image AddImage(Transform parent, float y, float height, Color color)
    {
        Image image = HudPanel.Add<Image>("Bar", parent, new Vector2(PADDING, y), new Vector2(BAR_WIDTH, height));
        TopLeft(image.rectTransform);
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static void TopLeft(RectTransform target)
    {
        Vector2 position = target.anchoredPosition;
        target.anchorMin = target.anchorMax = target.pivot = Vector2.up;
        target.anchoredPosition = position;
    }
}
