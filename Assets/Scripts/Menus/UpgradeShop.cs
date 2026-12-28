using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Where points from level ups are spent in Endless. The game goes on behind it, so it is only on the screen of who opened it.
public class UpgradeShop : MonoBehaviour
{
    // Below the pause menu and everything else
    private const int ORDER = 40;
    private const float WIDTH = 940f, ROW_HEIGHT = 104f, TOP = 150f;
    private static readonly Color SHADE = new Color(0f, 0f, 0f, 0.35f);
    private static readonly Color YELLOW = new Color(1f, 0.85f, 0.29f);

    private static readonly Dictionary<UpgradeKind, (string name, string effect)> TEXTS = new Dictionary<UpgradeKind, (string, string)>
    {
        { UpgradeKind.FireRate, ("FIRE RATE", "All weapons fire 10% sooner") },
        { UpgradeKind.MoveSpeed, ("MOVEMENT SPEED", "10% faster") },
        { UpgradeKind.MaxHealth, ("MAX HEALTH", "10% more, and heals you now") },
        { UpgradeKind.SlowMo, ("SLOW MOTION", "Lasts 10% longer") },
        { UpgradeKind.HeatCapacity, ("HEAT CAPACITY", "A quarter more shots until the Blaster overheats") },
        { UpgradeKind.Cooling, ("COOLING", "The Blaster cools down a quarter faster") },
        { UpgradeKind.AmmoReserve, ("AMMO RESERVE", "Carry more ammo for every weapon") }
    };

    private static UpgradeShop instance;

    private RectTransform root;
    private RectTransform list;
    private TextMeshProUGUI points;
    private int shownPoints = -1;
    private int selected;
    private Button close;

    public static bool IsOpen => instance != null;

    public static void Open()
    {
        if (instance != null || Health.Local == null || Health.Local.IsDead) return;
        PauseHandler handler = FindFirstObjectByType<PauseHandler>(FindObjectsInactive.Include);
        if (handler != null) MenuUI.CopyLook(handler.resumeButton);

        RectTransform root = MenuUI.Screen("Upgrades", ORDER, SHADE);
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

    // After buying, or when the server said no
    public static void Refresh()
    {
        if (instance != null) instance.ShowOffers();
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
        // The others may have brought a level up
        if (director.Points != shownPoints) ShowOffers();
    }

    private void Build()
    {
        MenuUI.Panel(root, Vector2.zero, new Vector2(WIDTH, 760f));
        MenuUI.Label("UPGRADES", root, new Vector2(0f, 315f), new Vector2(700f, 70f), 54f);
        points = MenuUI.Label("", root, new Vector2(0f, 245f), new Vector2(WIDTH - 80f, 50f), 30f);
        points.color = YELLOW;
        close = MenuUI.Button("CLOSE", root, new Vector2(0f, -320f), new Vector2(420f, 74f), 32f, Close);
        ShowOffers();
    }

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
        shownPoints = director.Points;
        points.text = shownPoints > 0 ? $"{shownPoints} {(shownPoints == 1 ? "point" : "points")} to spend" : "Each level up brings a point";

        GameObject first = null;
        for (int i = 0; i < director.Offers.Count; i++)
        {
            int index = i;
            UpgradeKind kind = director.Offers[i];
            Vector2 size = new Vector2(WIDTH - 80f, ROW_HEIGHT - 12f);
            Button button = MenuUI.Button("", list, new Vector2(0f, TOP - i * ROW_HEIGHT), size, 32f, () =>
            {
                selected = index;
                director.Buy(kind);
            });
            button.interactable = shownPoints > 0 && !director.IsBuying;
            MenuUI.Label(TEXTS[kind].name, button.transform, new Vector2(-80f, 17f), new Vector2(size.x - 220f, 44f), 32f, TextAlignmentOptions.Left);
            MenuUI.Label(TEXTS[kind].effect, button.transform, new Vector2(-80f, -20f), new Vector2(size.x - 220f, 34f), 24f, TextAlignmentOptions.Left);
            MenuUI.Label($"{director.Bought(kind)} / {EndlessUpgrades.LimitOf(kind)}", button.transform, new Vector2(size.x / 2f - 90f, 0f), new Vector2(130f, 50f), 30f);
            if (button.interactable && (first == null || i == selected)) first = button.gameObject;
        }
        if (director.Offers.Count == 0) points.text = "You have every upgrade there is";
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(first != null ? first : close.gameObject);
    }
}
