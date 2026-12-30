using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The shop of Endless: supplies for scrap on the left, upgrades for points from level ups on the right, weapons for scrap below.
// The game goes on behind it, so it is only on the screen of who opened it.
public class UpgradeShop : MonoBehaviour
{
    // Below the pause menu and everything else
    private const int ORDER = 40;
    private const float WIDTH = 1620f, HEIGHT = 920f, COLUMN = 760f, ROW_HEIGHT = 98f, TOP = 245f;
    private const float LEFT = -395f, RIGHT = 395f;
    // The weapons, three next to each other below the rest
    private const float WEAPONS_Y = -230f, CARD_WIDTH = 505f, CARD_HEIGHT = 184f, CARD_STEP = 522f;
    private const float STAR_SIZE = 26f, STAR_STEP = 29f;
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

    // A weapon with its stars. One button for all that comes after each other, so a gamepad never loses it.
    private class Card
    {
        public Button button;
        public Image icon;
        public Image[] stars;
        public TextMeshProUGUI title, tier, name, effect, price;
        public Ware ware;
    }

    private static UpgradeShop instance;

    private readonly List<Card> cards = new List<Card>();

    private readonly List<Row> supplies = new List<Row>();
    private readonly List<Row> upgrades = new List<Row>();
    private readonly List<UpgradeKind> shown = new List<UpgradeKind>();
    private RectTransform root;
    private RectTransform list;
    private TextMeshProUGUI scrap, points;
    private int selected;
    private Button close;
    private int openedInFrame;

    public static bool IsOpen => instance != null;

    public static void Open()
    {
        if (instance != null || Health.Local == null || Health.Local.IsDead) return;
        PauseHandler handler = FindFirstObjectByType<PauseHandler>(FindObjectsInactive.Include);
        if (handler != null) MenuUI.CopyLook(handler.resumeButton);

        RectTransform root = MenuUI.Screen("Shop", ORDER, SHADE);
        instance = root.gameObject.AddComponent<UpgradeShop>();
        instance.root = root;
        instance.openedInFrame = Time.frameCount;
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
        if (director == null || !director.IsShopOpen || Health.Local == null || Health.Local.IsDead || WantsToClose())
        {
            Close();
            return;
        }
        if (!director.Offers.SequenceEqual(shown)) ShowOffers();
        ShowState();
        KeepSelected();
    }

    // Not with the press that opened it, and not from the options or the pause menu above it
    private bool WantsToClose()
    {
        return Time.frameCount > openedInFrame && !PauseManager.isPaused && !OptionsMenu.IsOpen
            && Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
    }

    private void Build()
    {
        EndlessDirector director = EndlessDirector.Instance;
        MenuUI.Panel(root, Vector2.zero, new Vector2(WIDTH + 60f, HEIGHT + 60f), "ShopPanel");
        MenuUI.Label("SHOP", root, new Vector2(0f, 412f), new Vector2(700f, 70f), 54f);
        scrap = MenuUI.Label("", root, new Vector2(LEFT, 330f), new Vector2(COLUMN, 50f), 30f);
        points = MenuUI.Label("", root, new Vector2(RIGHT, 330f), new Vector2(COLUMN, 50f), 30f);
        points.color = MenuUI.YELLOW;

        AddSupply(0, Supply.Ammo, "AMMO", "A box for all your weapons", () => director.IsOfUse(Supply.Ammo) ? "" : "Full");
        AddSupply(1, Supply.Health, "HEALTH", "Heals you to full", () => $"{Mathf.CeilToInt(Health.Local.PartLeft * 100f)}%");
        PlayerArmor armor = Health.Local.GetComponent<PlayerArmor>();
        AddSupply(2, Supply.Armor, "ARMOR", $"{director.ArmorPerPlate} more. Takes the damage first", () => $"{armor.Amount} / {PlayerArmor.MOST}");
        AddSupply(3, Supply.NewOffers, "OTHER UPGRADES", "Changes what is offered on the right", () => "");

        AddCard(Ware.Weapon, "FOR SALE", -CARD_STEP);
        AddCard(Ware.Blaster, "BETTER BLASTER", 0f);
        AddCard(Ware.Merge, "TWO INTO ONE", CARD_STEP);

        close = MenuUI.Button("CLOSE", root, new Vector2(0f, -390f), new Vector2(420f, 74f), 32f, Close);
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

    private void AddCard(Ware ware, string title, float x)
    {
        Vector2 size = new Vector2(CARD_WIDTH, CARD_HEIGHT);
        Button button = MenuUI.Button("", root, new Vector2(x, WEAPONS_Y), size, 32f, () => EndlessDirector.Instance.Buy(ware));
        ((Image)button.targetGraphic).color = ROW;
        MenuUI.Frame(button, "Selection");
        Transform on = button.transform;
        const float TextX = 82f, TextWidth = 300f;
        Card card = new Card { ware = ware, button = button, stars = new Image[WeaponTiers.StarsOf(WeaponTier.Legendary)] };
        card.title = MenuUI.Label(title, on, new Vector2(-155f, 64f), new Vector2(170f, 28f), 18f);
        card.icon = MenuUI.Picture(on, new Vector2(-155f, 4f), new Vector2(150f, 70f), "Star");
        card.icon.type = Image.Type.Simple;
        card.icon.preserveAspect = true;
        for (int i = 0; i < card.stars.Length; i++)
            card.stars[i] = MenuUI.Picture(on, new Vector2(-155f + (i - (card.stars.Length - 1) / 2f) * STAR_STEP, -60f), Vector2.one * STAR_SIZE, "Star");
        card.tier = MenuUI.Label("", on, new Vector2(TextX, 66f), new Vector2(TextWidth, 28f), 20f, TextAlignmentOptions.Left);
        card.name = MenuUI.Label("", on, new Vector2(TextX, 35f), new Vector2(TextWidth, 34f), 26f, TextAlignmentOptions.Left);
        card.effect = MenuUI.Label("", on, new Vector2(TextX, -12f), new Vector2(TextWidth, 52f), 20f, TextAlignmentOptions.Left);
        card.price = MenuUI.Label("", on, new Vector2(TextX, -62f), new Vector2(TextWidth, 30f), 24f, TextAlignmentOptions.Left);
        card.price.color = MenuUI.YELLOW;
        cards.Add(card);
    }

    // The tier colors are only used in menus. On the floor blue, green and purple mean something else.
    private static Color ColorOf(WeaponTier tier)
    {
        switch (tier)
        {
            case WeaponTier.Common: return new Color(0.75f, 0.78f, 0.8f);
            case WeaponTier.Uncommon: return new Color(0.4f, 0.85f, 0.4f);
            case WeaponTier.Rare: return new Color(0.35f, 0.65f, 1f);
            case WeaponTier.Epic: return new Color(0.75f, 0.45f, 1f);
            default: return new Color(1f, 0.6f, 0.18f);
        }
    }

    private static void ShowCard(Card card)
    {
        EndlessDirector director = EndlessDirector.Instance;
        PlayerWeapons weapons = PlayerWeapons.Local;
        if (weapons == null) return;
        bool isOfUse = director.IsOfUse(card.ware);
        Weapon weapon;
        WeaponTier tier;
        string effect;
        switch (card.ware)
        {
            case Ware.Weapon:
                (weapon, tier) = director.ForSale;
                effect = director.WasBoughtHere ? "Sold. The next safe room has another one" : isOfUse ? EffectOf(weapon, tier) : "Yours are as good or better";
                break;
            case Ware.Blaster:
                weapon = director.rooms.weapons[0];
                tier = WeaponTiers.Better(weapons.BlasterTier);
                effect = isOfUse ? EffectOf(weapon, tier) : "The best there is";
                break;
            default:
                weapon = director.ToMerge;
                tier = weapon != null ? WeaponTiers.Better(weapons.BestOf(weapon)) : WeaponTier.Common;
                effect = weapon != null ? "Out of your two of the tier below" : "Two of a kind with the same stars become one with a star more";
                break;
        }

        bool canBuy = isOfUse && director.Scrap >= director.PriceOf(card.ware);
        card.icon.enabled = weapon != null;
        if (weapon != null) card.icon.sprite = weapon.icon;
        for (int i = 0; i < card.stars.Length; i++)
        {
            card.stars[i].enabled = weapon != null && i < WeaponTiers.StarsOf(tier);
            card.stars[i].color = ColorOf(tier);
        }
        SetText(card.tier, weapon != null ? tier.ToString().ToUpperInvariant() : "");
        card.tier.color = ColorOf(tier);
        SetText(card.name, weapon != null ? weapon.displayName.ToUpperInvariant() : "NOTHING TO MERGE");
        SetText(card.effect, effect);
        SetText(card.price, isOfUse ? $"{director.PriceOf(card.ware)} scrap" : "");
        if (card.button.interactable != canBuy) card.button.interactable = canBuy;
        card.name.color = canBuy ? MenuUI.RED : DULL;
    }

    private static string EffectOf(Weapon weapon, WeaponTier tier)
    {
        if (tier == WeaponTier.Legendary && weapon.special != WeaponSpecial.None) return UpgradeTexts.SpecialOf(weapon.special);
        int damage = WeaponTiers.DamageOf(100, tier) - 100;
        return damage == 0 ? "The usual damage" : $"{Mathf.Abs(damage)}% {(damage > 0 ? "more" : "less")} damage than usual";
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
        foreach (Card card in cards) ShowCard(card);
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
        Button next = upgrades.Skip(selected).Concat(upgrades).Concat(supplies).Select(row => row.button).Concat(cards.Select(card => card.button)).FirstOrDefault(button => button.interactable);
        events.SetSelectedGameObject((next != null ? next : close).gameObject);
    }
}
