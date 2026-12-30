using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Where a player dresses the own character, and sees every achievement with what it brings. Made in code, exists only while it is open.
// Whatever is selected is shown on the character, also what is still locked. Nothing is kept until SAVE.
public class CustomizeMenu : MonoBehaviour
{
    private const int ORDER = 150;
    private const float WIDTH = 1800f, HEIGHT = 1000f;
    // The left edge of the pictures to choose from, and the top of all three columns
    private const float GRID_LEFT = -530f, GRID_WIDTH = 818f, TOP = 350f;
    // The part of the pictures that can be seen, the rest scrolls. The edge is for hats and wings that are larger than their tile.
    private const float VIEW_BOTTOM = -302f, EDGE = 10f;
    // Four rows of these fit
    private const int PARTS_PER_ROW = 5;
    private const float PART = 154f, PART_STEP = 166f;
    private const float TABS_X = -705f, TAB_STEP = 76f, RIGHT_X = 585f;
    private static readonly Vector2 TAB_SIZE = new Vector2(270f, 66f), HALF_BUTTON = new Vector2(246f, 72f);
    private static readonly Color TILE = new Color(0.16f, 0.2f, 0.24f), BACK = new Color(0.08f, 0.1f, 0.13f), GRAY = new Color(0.62f, 0.69f, 0.75f);
    private static readonly Color LOCKED = new Color(0.45f, 0.47f, 0.52f);

    private static readonly (string name, AvatarSlot[] slots)[] TABS =
    {
        ("COLORS", new[] { AvatarSlot.Color, AvatarSlot.Second, AvatarSlot.Cloth }),
        ("PATTERN", new[] { AvatarSlot.Pattern }), ("EYES", new[] { AvatarSlot.Eyes }), ("MOUTH", new[] { AvatarSlot.Mouth }),
        ("FACE", new[] { AvatarSlot.Face }), ("HAT", new[] { AvatarSlot.Hat }), ("OUTFIT", new[] { AvatarSlot.Outfit }),
        ("GEAR", new[] { AvatarSlot.Gear }), ("ACHIEVEMENTS", new AvatarSlot[0])
    };
    private static readonly (string name, string use)[] COLOR_TABS =
        { ("FIRST", "The body and the hands"), ("SECOND", "The pattern on the body"), ("THIRD", "Hoodie, cape and hero suit") };
    private static readonly Vector2 COLOR_TAB = new Vector2(266f, 66f);

    // Something in the middle to choose: a part, or only to read about an achievement
    private class Tile
    {
        public Button Button;
        public AvatarSlot Slot;
        public int Number;
        public Achievement Achievement;
    }

    private static CustomizeMenu instance;

    private readonly List<Button> tabs = new List<Button>();
    // Only while the colors are open
    private readonly List<Button> colorTabs = new List<Button>();
    private readonly List<Tile> tiles = new List<Tile>();
    private RectTransform root, content, grid;
    private ScrollRect scroll;
    private AvatarPicture preview;
    private TextMeshProUGUI title, detail, backLabel, tabHint;
    private Button random, reset, save, back;
    private GameObject opener, menuBehind, shownFor;
    private AvatarLook look;
    private int openTab, openColor, columns, openedInFrame;
    // Asked once before changes are thrown away
    private bool wasAsked;

    public static void Open(GameObject opener, GameObject menuBehind)
    {
        if (instance != null) return;
        MenuUI.CopyLook(opener);
        RectTransform root = MenuUI.Screen("Customize", ORDER, new Color(0f, 0f, 0f, 0.8f));
        instance = root.gameObject.AddComponent<CustomizeMenu>();
        instance.root = root;
        instance.opener = opener;
        instance.menuBehind = menuBehind;
        instance.openedInFrame = Time.frameCount;
        instance.look = OwnAvatar.Look.Copy();
        menuBehind.SetActive(false);
        instance.Build();
    }

    private static void Close()
    {
        if (instance == null) return;
        CustomizeMenu closing = instance;
        instance = null;
        if (closing.menuBehind != null) closing.menuBehind.SetActive(true);
        if (closing.opener != null) Select(closing.opener);
        Destroy(closing.gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private bool IsChanged => !look.IsLike(OwnAvatar.Look);

    private void Build()
    {
        MenuUI.Panel(root, Vector2.zero, new Vector2(WIDTH, HEIGHT), "OptionsPanel");
        MenuUI.Label("CUSTOMIZE", root, new Vector2(0f, 430f), new Vector2(900f, 80f), 56f);

        for (int i = 0; i < TABS.Length; i++)
        {
            int tab = i;
            tabs.Add(MenuUI.Button(TABS[i].name, root, new Vector2(TABS_X, TOP - TAB_SIZE.y / 2f - i * TAB_STEP), TAB_SIZE, 26f, () => ShowTab(tab)));
        }
        tabHint = MenuUI.Label("", root, new Vector2(TABS_X, -365f), new Vector2(TAB_SIZE.x, 40f), 18f);
        tabHint.color = GRAY;

        float middle = GRID_LEFT + GRID_WIDTH / 2f;
        scroll = MenuUI.Scroll(root, new Vector2(middle, (TOP + VIEW_BOTTOM) / 2f), new Vector2(GRID_WIDTH, TOP - VIEW_BOTTOM) + 2f * EDGE * Vector2.one,
            GRID_LEFT + GRID_WIDTH + EDGE + 13f);
        HudPanel.Add<Image>("Info", root, new Vector2(middle, -372f), new Vector2(GRID_WIDTH, 104f)).color = BACK;
        title = MenuUI.Label("", root, new Vector2(middle, -347f), new Vector2(GRID_WIDTH - 40f, 40f), 26f);
        title.color = MenuUI.YELLOW;
        detail = MenuUI.Label("", root, new Vector2(middle, -392f), new Vector2(GRID_WIDTH - 40f, 48f), 20f);

        HudPanel.Add<Image>("Preview", root, new Vector2(RIGHT_X, 70f), new Vector2(510f, 560f)).color = TILE;
        preview = AvatarPicture.Create(root, new Vector2(RIGHT_X, 45f), 560f);
        random = MenuUI.Button("RANDOM", root, new Vector2(RIGHT_X - 132f, -266f), HALF_BUTTON, 26f, ChooseRandom);
        reset = MenuUI.Button("RESET", root, new Vector2(RIGHT_X + 132f, -266f), HALF_BUTTON, 26f, () => Change(new AvatarLook()));
        save = MenuUI.Button("SAVE", root, new Vector2(RIGHT_X - 132f, -372f), HALF_BUTTON, 30f, SaveAndClose);
        back = MenuUI.Button("BACK", root, new Vector2(RIGHT_X + 132f, -372f), HALF_BUTTON, 30f, Close);
        backLabel = back.GetComponentInChildren<TextMeshProUGUI>();

        ShowTab(0);
        Select(tabs[0].gameObject);
    }

    private void SaveAndClose()
    {
        if (OwnAvatar.Wear(look)) Sounds.PlayHere("upgrade-taken", 0.5f);
        Close();
    }

    // Only what is unlocked
    private void ChooseRandom()
    {
        AvatarLook chosen = new AvatarLook();
        foreach (AvatarSlot slot in AvatarParts.Slots)
        {
            int[] open = Enumerable.Range(0, AvatarParts.CountOf(slot)).Where(i => IsOpen(slot, i)).ToArray();
            chosen[slot] = open[UnityEngine.Random.Range(0, open.Length)];
        }
        // A pattern in the same color would not be seen
        if (chosen[AvatarSlot.Second] == chosen[AvatarSlot.Color]) chosen[AvatarSlot.Second] = (chosen[AvatarSlot.Color] + 1) % AvatarParts.Colors.Length;
        Change(chosen);
    }

    private void Change(AvatarLook chosen)
    {
        look = chosen;
        wasAsked = false;
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        int tile = tiles.FindIndex(one => one.Button.gameObject == selected);
        float scrolled = content.anchoredPosition.y;
        // Every picture shows the rest of the look
        ShowTab(openTab);
        content.anchoredPosition = new Vector2(0f, scrolled);
        if (tile >= 0) Select(tiles[tile].Button.gameObject);
    }

    private static bool IsOpen(AvatarSlot slot, int number)
    {
        string needs = AvatarParts.AchievementFor(slot, number);
        return needs == null || Achievements.IsDone(needs);
    }

    // ---- The pictures in the middle

    private void ShowTab(int tab)
    {
        if (content != null)
        {
            // Destroying waits for the end of the frame, until then nothing in it may be selected
            content.gameObject.SetActive(false);
            Destroy(content.gameObject);
        }
        content = HudPanel.Add<RectTransform>("Content", scroll.viewport, Vector2.zero, Vector2.zero);
        content.anchorMin = content.anchorMax = content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        scroll.content = content;
        // The tiles are counted from its top left corner
        grid = HudPanel.Add<RectTransform>("Grid", content, Vector2.zero, Vector2.zero);
        grid.anchorMin = grid.anchorMax = Vector2.up;
        grid.anchoredPosition = new Vector2(EDGE, -EDGE);
        tiles.Clear();
        colorTabs.Clear();
        shownFor = null;
        openTab = tab;

        AvatarSlot[] slots = TABS[tab].slots;
        if (slots.Length == 0) AddAchievements();
        else if (slots.Length > 1) AddColors(slots);
        else AddParts(slots[0]);

        RectTransform last = (RectTransform)tiles[tiles.Count - 1].Button.transform;
        content.sizeDelta = new Vector2(GRID_WIDTH + 2f * EDGE, BottomOf(last));
        scroll.velocity = Vector2.zero;

        for (int i = 0; i < tabs.Count; i++) MarkTab(tabs[i], i == tab);
        Connect();
        backLabel.text = IsChanged ? "DISCARD" : "BACK";
    }

    // How far below the top of the content, with the edge
    private static float BottomOf(RectTransform tile) => tile.sizeDelta.y / 2f - tile.anchoredPosition.y + 2f * EDGE;

    private static void MarkTab(Button tab, bool isOpen)
    {
        tab.GetComponentInChildren<TextMeshProUGUI>().color = isOpen ? MenuUI.YELLOW : Color.white;
    }

    private void AddParts(AvatarSlot slot)
    {
        columns = PARTS_PER_ROW;
        for (int i = 0; i < AvatarParts.CountOf(slot); i++)
        {
            Tile tile = AddTile(i, PART, PART_STEP, 0f, look[slot] == i);
            tile.Slot = slot;
            tile.Number = i;
            tile.Button.onClick.AddListener(() => Wear(tile));
            AvatarLook shown = look.Copy();
            // Hats and what is on the back would hide each other in a small picture
            shown[AvatarSlot.Hat] = shown[AvatarSlot.Gear] = shown[AvatarSlot.Face] = 0;
            shown[slot] = i;
            AddPicture(tile, shown, IsOpen(slot, i), PART);
        }
    }

    // One color at a time, with a tab for each of them on top
    private void AddColors(AvatarSlot[] slots)
    {
        columns = AvatarParts.HUES;
        AvatarSlot slot = slots[openColor];
        for (int i = 0; i < slots.Length; i++)
        {
            int color = i;
            Button tab = MenuUI.Button(COLOR_TABS[i].name, grid, new Vector2(COLOR_TAB.x / 2f + i * (COLOR_TAB.x + 10f), -COLOR_TAB.y / 2f), COLOR_TAB, 26f, () => ShowColor(color));
            MarkTab(tab, i == openColor);
            // What is chosen there, also for the two that are not open
            Image chosen = HudPanel.Add<Image>("Chosen", tab.transform, new Vector2(0f, 6f - COLOR_TAB.y / 2f), new Vector2(COLOR_TAB.x - 16f, 8f));
            chosen.color = AvatarArt.ColorOf(AvatarParts.Colors[look[slots[i]]].Value);
            chosen.raycastTarget = false;
            colorTabs.Add(tab);
        }
        for (int i = 0; i < AvatarParts.Palette.Length; i++)
        {
            int number = AvatarParts.Palette[i];
            Tile tile = AddTile(i, 85f, 91.5f, -82f, look[slot] == number);
            tile.Slot = slot;
            tile.Number = number;
            tile.Button.onClick.AddListener(() => Wear(tile));
            Inside(tile.Button, 85f).color = AvatarArt.ColorOf(AvatarParts.Colors[number].Value);
        }
    }

    private void ShowColor(int color)
    {
        openColor = color;
        ShowTab(openTab);
        Select(colorTabs[color].gameObject);
    }

    private void AddAchievements()
    {
        columns = PARTS_PER_ROW;
        for (int i = 0; i < AchievementList.All.Length; i++)
        {
            Achievement one = AchievementList.All[i];
            bool isDone = Achievements.IsDone(one.Id);
            Tile tile = AddTile(i, PART, PART_STEP, 0f, false);
            tile.Achievement = one;
            AvatarLook shown = new AvatarLook();
            foreach ((AvatarSlot slot, int number) in AvatarParts.RewardsOf(one.Id)) shown[slot] = number;
            AddPicture(tile, shown, isDone, PART);
            if (isDone) AddMark(tile, "Check", PART);
        }
    }

    // The outer part is the frame: red while selected, yellow for what is worn
    private Tile AddTile(int index, float size, float step, float top, bool isWorn)
    {
        Vector2 place = new Vector2(index % columns * step + size / 2f, top - index / columns * step - size / 2f);
        Image frame = HudPanel.Add<Image>("Tile", grid, place, Vector2.one * size);
        Tile tile = new Tile { Button = frame.gameObject.AddComponent<Button>() };
        MenuUI.Paint(tile.Button, frame);
        ColorBlock colors = tile.Button.colors;
        colors.normalColor = isWorn ? MenuUI.YELLOW : TILE;
        colors.highlightedColor = isWorn ? MenuUI.YELLOW : GRAY;
        colors.selectedColor = MenuUI.RED;
        tile.Button.colors = colors;
        tiles.Add(tile);
        return tile;
    }

    private static Image Inside(Button button, float size)
    {
        Image inside = HudPanel.Add<Image>("Inside", button.transform, Vector2.zero, Vector2.one * (size - 12f));
        inside.raycastTarget = false;
        return inside;
    }

    private static void AddPicture(Tile tile, AvatarLook shown, bool isOpen, float size)
    {
        Inside(tile.Button, size).color = TILE;
        // The hat is above the ball, so the ball goes down a little
        AvatarPicture.Create(tile.Button.transform, new Vector2(0f, -size * 0.1f), size * 1.35f).Show(shown, isOpen ? Color.white : LOCKED);
        if (!isOpen) AddMark(tile, "Lock", size);
    }

    private static void AddMark(Tile tile, string picture, float size)
    {
        float part = size * 0.26f;
        Image mark = HudPanel.Add<Image>(picture, tile.Button.transform, Vector2.one * (size / 2f - part * 0.8f), Vector2.one * part);
        mark.sprite = AvatarArt.Find(picture);
        mark.raycastTarget = false;
    }

    private void Wear(Tile tile)
    {
        if (!IsOpen(tile.Slot, tile.Number))
        {
            Sounds.PlayHere("empty", 0.5f);
            return;
        }
        AvatarLook chosen = look.Copy();
        chosen[tile.Slot] = tile.Number;
        Change(chosen);
    }

    // ---- With a controller

    // Nothing is left to Unity: it would find ways into rows that are not next to each other
    private void Connect()
    {
        Button first = colorTabs.Count > 0 ? colorTabs[openColor] : tiles[0].Button;
        for (int i = 0; i < tabs.Count; i++) tabs[i].navigation = Ways(i > 0 ? tabs[i - 1] : null, i < tabs.Count - 1 ? tabs[i + 1] : null, null, first);

        int perRow = columns;
        for (int i = 0; i < tiles.Count; i++)
        {
            int below = i + perRow;
            // Under the end of a longer row is the last one
            bool hasRowBelow = i / perRow < (tiles.Count - 1) / perRow;
            tiles[i].Button.navigation = Ways(
                i >= perRow ? tiles[i - perRow].Button : colorTabs.Count > 0 ? colorTabs[i * colorTabs.Count / perRow] : null,
                hasRowBelow ? tiles[Mathf.Min(below, tiles.Count - 1)].Button : null,
                i % perRow > 0 ? tiles[i - 1].Button : tabs[openTab],
                i % perRow < perRow - 1 && i < tiles.Count - 1 ? tiles[i + 1].Button : random);
        }
        for (int i = 0; i < colorTabs.Count; i++)
            colorTabs[i].navigation = Ways(null, tiles[(2 * i + 1) * perRow / (2 * colorTabs.Count)].Button, i > 0 ? colorTabs[i - 1] : tabs[openTab],
                i < colorTabs.Count - 1 ? colorTabs[i + 1] : random);
        ConnectRight(tiles[Mathf.Min(perRow, tiles.Count) - 1].Button);
    }

    // Left of the buttons on the right is the tile somebody came from, so a long page does not jump
    private void ConnectRight(Button end)
    {
        random.navigation = Ways(null, save, end, reset);
        reset.navigation = Ways(null, back, random, null);
        save.navigation = Ways(random, null, end, back);
        back.navigation = Ways(reset, null, save, null);
    }

    private static Navigation Ways(Selectable up, Selectable down, Selectable left, Selectable right)
    {
        return new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = up, selectOnDown = down, selectOnLeft = left, selectOnRight = right };
    }

    private void Update()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        // Clicking next to something selects nothing, a controller could not go on from there
        if (selected == null) Select(selected = tabs[openTab].gameObject);
        if (selected != shownFor)
        {
            shownFor = selected;
            Tile tile = tiles.Find(one => one.Button.gameObject == selected);
            Explain(tile);
            Follow(selected);
            if (tile != null) ConnectRight(tile.Button);
        }

        Gamepad pad = Gamepad.current;
        string hint = pad != null ? "LB / RB: next tab" : "";
        if (tabHint.text != hint) tabHint.text = hint;

        // Not with the press that opened it
        if (Time.frameCount == openedInFrame) return;
        if (pad != null && pad.leftShoulder.wasPressedThisFrame) StepTab(-1);
        else if (pad != null && pad.rightShoulder.wasPressedThisFrame) StepTab(1);
        else if ((Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame)) Leave();
    }

    // A controller goes from row to row, the pictures have to follow
    private void Follow(GameObject selected)
    {
        if (!selected.transform.IsChildOf(grid)) return;
        RectTransform tile = (RectTransform)selected.transform;
        float bottom = BottomOf(tile);
        MenuUI.ScrollTo(scroll, bottom - tile.sizeDelta.y - 2f * EDGE, bottom);
    }

    private void StepTab(int direction)
    {
        ShowTab((openTab + direction + tabs.Count) % tabs.Count);
        Select(tabs[openTab].gameObject);
    }

    // Easy to press by mistake, so it does not throw anything away the first time
    private void Leave()
    {
        if (!IsChanged || wasAsked)
        {
            Close();
            return;
        }
        wasAsked = true;
        Select(save.gameObject);
        shownFor = save.gameObject;
        Say("Save your new look?", "Press again to leave without saving it.");
    }

    // ---- What is selected

    private void Explain(Tile tile)
    {
        AvatarLook shown = look;
        int color = colorTabs.FindIndex(tab => tab.gameObject == shownFor);
        if (color >= 0) Say(COLOR_TABS[color].name + " COLOR", COLOR_TABS[color].use);
        else if (tile == null)
        {
            Say("", openTab == TABS.Length - 1 ? $"{Achievements.Records.Done} of {AchievementList.All.Length} achievements done"
                : "Achievements unlock more to wear.");
        }
        else if (tile.Achievement != null)
        {
            List<(AvatarSlot slot, int number)> rewards = AvatarParts.RewardsOf(tile.Achievement.Id);
            shown = look.Copy();
            foreach ((AvatarSlot slot, int number) in rewards) shown[slot] = number;
            Say(tile.Achievement.Name, $"{HowTo(tile.Achievement)}\n{(Achievements.IsDone(tile.Achievement.Id) ? "Done. You have" : "Unlocks")}: "
                + string.Join(", ", rewards.Select(reward => AvatarParts.NameOf(reward.slot, reward.number))));
        }
        else
        {
            shown = look.Copy();
            shown[tile.Slot] = tile.Number;
            string needs = AvatarParts.AchievementFor(tile.Slot, tile.Number);
            string name = AvatarParts.NameOf(tile.Slot, tile.Number);
            if (IsOpen(tile.Slot, tile.Number)) Say(name, look[tile.Slot] == tile.Number ? "You wear this." : AvatarParts.IsColor(tile.Slot) ? COLOR_TABS[openColor].use : "");
            else
            {
                Achievement one = AchievementList.Find(needs);
                Say(name, $"Locked. {one.Name}:\n{HowTo(one)}");
            }
        }
        preview.Show(shown);
    }

    private static string HowTo(Achievement one)
    {
        return one.Goal > 1 ? $"{one.Text}: {Achievements.Records.Of(one.Id):N0} of {one.Goal:N0}" : one.Text;
    }

    private void Say(string name, string text)
    {
        title.text = name.ToUpperInvariant();
        detail.text = text;
    }

    private static void Select(GameObject target)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(target);
    }
}
