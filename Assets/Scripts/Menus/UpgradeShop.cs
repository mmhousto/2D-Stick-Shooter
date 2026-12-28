using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The shop of Endless: supplies for scrap on the left, upgrades for points from level ups on the right.
// The game goes on behind it, so it is only on the screen of who opened it.
public class UpgradeShop : MonoBehaviour
{
    // Below the pause menu and everything else
    private const int ORDER = 40;
    private const float WIDTH = 1620f, HEIGHT = 760f, COLUMN = 760f, ROW_HEIGHT = 104f, TOP = 130f;
    private const float LEFT = -395f, RIGHT = 395f;
    private static readonly Color SHADE = new Color(0f, 0f, 0f, 0.35f);
    private static readonly Color ROW = new Color(0.09f, 0.1f, 0.12f, 1f);
    // Of a name that cannot be bought right now
    private static readonly Color DULL = new Color(0.55f, 0.3f, 0.28f);

    private class Row
    {
        public Button button;
        public TextMeshProUGUI name, state, price;
        public Func<string> stateNow, priceNow;
        public Func<bool> canBuy;
    }

    private static UpgradeShop instance;

    private readonly List<Row> supplies = new List<Row>();
    private readonly List<Row> upgrades = new List<Row>();
    private readonly List<UpgradeKind> shown = new List<UpgradeKind>();
    private RectTransform root;
    private RectTransform list;
    private TextMeshProUGUI scrap, points;
    private int selected;
    private Button close;

    public static bool IsOpen => instance != null;

    public static void Open()
    {
        if (instance != null || Health.Local == null || Health.Local.IsDead) return;
        PauseHandler handler = FindFirstObjectByType<PauseHandler>(FindObjectsInactive.Include);
        if (handler != null) MenuUI.CopyLook(handler.resumeButton);

        RectTransform root = MenuUI.Screen("Shop", ORDER, SHADE);
        instance = root.gameObject.AddComponent<UpgradeShop>();
        instance.root = root;
        instance.Build();
        // The map of the dead has nothing in it but the pause button
        SetControls("Dead");
        Sounds.PlayHere("beep", 0.5f);
    }

    public static void Close()
    {
        if (instance == null) return;
        GameObject closing = instance.gameObject;
        instance = null;
        // Who went down meanwhile already has other controls, see PlayerManager.SetAlive
        if (Health.Local != null && !Health.Local.IsDead) SetControls("Player");
        Destroy(closing);
    }

    private static void SetControls(string map)
    {
        Health player = Health.Local;
        player.GetComponent<PlayerInput>().SwitchCurrentActionMap(map);
        player.GetComponent<GetPlayerInput>().ClearInput();
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void Update()
    {
        EndlessDirector director = EndlessDirector.Instance;
        if (instance != this) return;
        if (director == null || !director.IsShopOpen || Health.Local == null || Health.Local.IsDead)
        {
            Close();
            return;
        }
        if (!director.Offers.SequenceEqual(shown)) ShowOffers();
        ShowState();
        KeepSelected();
    }

    private void Build()
    {
        EndlessDirector director = EndlessDirector.Instance;
        MenuUI.Panel(root, Vector2.zero, new Vector2(WIDTH + 60f, HEIGHT + 60f), "ShopPanel");
        MenuUI.Label("SHOP", root, new Vector2(0f, 320f), new Vector2(700f, 70f), 54f);
        scrap = MenuUI.Label("", root, new Vector2(LEFT, 225f), new Vector2(COLUMN, 50f), 30f);
        points = MenuUI.Label("", root, new Vector2(RIGHT, 225f), new Vector2(COLUMN, 50f), 30f);
        points.color = MenuUI.YELLOW;

        AddSupply(0, Supply.Ammo, "AMMO", "A box for all your weapons", () => director.IsOfUse(Supply.Ammo) ? "" : "Full");
        AddSupply(1, Supply.Health, "HEALTH", "Heals you to full", () => $"{Mathf.CeilToInt(Health.Local.PartLeft * 100f)}%");
        PlayerArmor armor = Health.Local.GetComponent<PlayerArmor>();
        AddSupply(2, Supply.Armor, "ARMOR", $"{director.ArmorPerPlate} more. Takes the damage first", () => $"{armor.Amount} / {PlayerArmor.MOST}");
        AddSupply(3, Supply.NewOffers, "OTHER UPGRADES", "Changes what is offered on the right", () => "");

        close = MenuUI.Button("CLOSE", root, new Vector2(0f, -300f), new Vector2(420f, 74f), 32f, Close);
        ShowOffers();
        ShowState();
        KeepSelected();
    }

    private void AddSupply(int index, Supply supply, string title, string effect, Func<string> state)
    {
        EndlessDirector director = EndlessDirector.Instance;
        Row row = AddRow(root, LEFT, index, title, effect, () => director.Buy(supply));
        row.stateNow = state;
        row.priceNow = () => $"{director.PriceOf(supply)} scrap";
        row.canBuy = () => director.Scrap >= director.PriceOf(supply) && director.IsOfUse(supply);
        supplies.Add(row);
    }

    // Only when they are other ones, or a click could hit a button that is just being replaced
    private void ShowOffers()
    {
        EndlessDirector director = EndlessDirector.Instance;
        if (list != null)
        {
            // Destroying waits for the end of the frame
            list.gameObject.SetActive(false);
            Destroy(list.gameObject);
        }
        list = HudPanel.Add<RectTransform>("Offers", root, Vector2.zero, Vector2.zero);
        upgrades.Clear();
        shown.Clear();
        shown.AddRange(director.Offers);

        for (int i = 0; i < shown.Count; i++)
        {
            int index = i;
            UpgradeKind kind = shown[i];
            Row row = AddRow(list, RIGHT, i, UpgradeTexts.NameOf(kind), UpgradeTexts.EffectOf(kind), () =>
            {
                selected = index;
                director.Buy(kind);
            });
            row.stateNow = () => $"{director.Bought(kind)} / {EndlessUpgrades.LimitOf(kind)}";
            row.priceNow = () => "1 point";
            row.canBuy = () => director.Points > 0;
            upgrades.Add(row);
        }
    }

    private static Row AddRow(Transform parent, float x, int index, string title, string effect, Action onClick)
    {
        Vector2 size = new Vector2(COLUMN, ROW_HEIGHT - 12f);
        Button button = MenuUI.Button("", parent, new Vector2(x, TOP - index * ROW_HEIGHT), size, 32f, onClick);
        ((Image)button.targetGraphic).color = ROW;
        MenuUI.Frame(button, "Selection");
        float textWidth = size.x - 230f, middle = -size.x / 2f + 25f + textWidth / 2f;
        MenuUI.Label(effect, button.transform, new Vector2(middle, -20f), new Vector2(textWidth, 34f), 24f, TextAlignmentOptions.Left);
        Row row = new Row
        {
            button = button,
            name = MenuUI.Label(title, button.transform, new Vector2(middle, 17f), new Vector2(textWidth, 44f), 32f, TextAlignmentOptions.Left),
            state = MenuUI.Label("", button.transform, new Vector2(size.x / 2f - 105f, 18f), new Vector2(170f, 40f), 28f, TextAlignmentOptions.Right),
            price = MenuUI.Label("", button.transform, new Vector2(size.x / 2f - 105f, -20f), new Vector2(170f, 34f), 24f, TextAlignmentOptions.Right)
        };
        row.price.color = MenuUI.YELLOW;
        return row;
    }

    // The others go on earning, and zombies may go on biting
    private void ShowState()
    {
        EndlessDirector director = EndlessDirector.Instance;
        SetText(scrap, $"{director.Scrap} scrap to spend");
        SetText(points, shown.Count == 0 ? "You have every upgrade there is"
            : director.Points > 0 ? $"{director.Points} {(director.Points == 1 ? "point" : "points")} to spend" : "Each level up brings a point");
        foreach (Row row in supplies.Concat(upgrades))
        {
            SetText(row.state, row.stateNow());
            SetText(row.price, row.priceNow());
            bool canBuy = row.canBuy();
            if (row.button.interactable != canBuy) row.button.interactable = canBuy;
            row.name.color = canBuy ? MenuUI.RED : DULL;
        }
    }

    private static void SetText(TextMeshProUGUI label, string text)
    {
        if (label.text != text) label.text = text;
    }

    // A button that cannot be used anymore loses the selection, and a gamepad would be stuck
    private void KeepSelected()
    {
        EventSystem events = EventSystem.current;
        if (events == null || (events.currentSelectedGameObject != null && events.currentSelectedGameObject.activeInHierarchy)) return;
        Row next = upgrades.Skip(selected).Concat(upgrades).Concat(supplies).FirstOrDefault(row => row.button.interactable);
        events.SetSelectedGameObject(next != null ? next.button.gameObject : close.gameObject);
    }
}
