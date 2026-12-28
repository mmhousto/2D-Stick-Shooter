using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The upgrades to choose from. When there are more than fit, some are left out at random every time.
public class UpgradeButtonManager : MonoBehaviour
{
    private const int SHOWN = 3;

    public GameObject[] upgradeButtons;
    [Tooltip("Only offered to players with a weapon that can run out of ammo")]
    public GameObject ammoReserve;

    private const float BADGE_SIZE = 190f, ICON_SIZE = 116f, BADGE_BELOW_TOP = 125f;
    private const float EFFECT_BELOW_TOP = 410f, EFFECT_HEIGHT = 200f, EFFECT_SIZE = 24f;

    // By what the button calls, so a card always tells about the upgrade it really gives
    private static readonly Dictionary<string, UpgradeKind> KINDS = new Dictionary<string, UpgradeKind>
    {
        { nameof(PlayerShoot.IncreaseFireRate), UpgradeKind.FireRate },
        { nameof(PlayerMovement.IncreaseMovementSpeed), UpgradeKind.MoveSpeed },
        { nameof(Health.IncreaseMaxHP), UpgradeKind.MaxHealth },
        { nameof(SlowMo.IncreaseMaxSlowMo), UpgradeKind.SlowMo },
        { nameof(IncreaseHeatCapacity), UpgradeKind.HeatCapacity },
        { nameof(IncreaseCooling), UpgradeKind.Cooling },
        { nameof(IncreaseAmmoReserve), UpgradeKind.AmmoReserve }
    };

    private List<GameObject> shown;
    private bool hasCards;

    // Also what a player gets who does not choose in time
    public GameObject First => shown != null ? shown[0] : upgradeButtons[0];

    public void Open()
    {
        if (!hasCards)
        {
            hasCards = true;
            foreach (GameObject button in upgradeButtons) MakeCard(button.GetComponent<Button>());
        }

        shown = new List<GameObject>(upgradeButtons);
        if (PlayerWeapons.Local == null || !PlayerWeapons.Local.UsesAmmo) shown.Remove(ammoReserve);
        while (shown.Count > SHOWN) shown.RemoveAt(Random.Range(0, shown.Count));

        // Before the menu itself, so it never opens with too many
        foreach (GameObject button in upgradeButtons) button.SetActive(shown.Contains(button));
        gameObject.SetActive(true);
    }

    // The prefab brings the back and the name. The picture and what it does come on top.
    private static void MakeCard(Button button)
    {
        MenuUI.Frame(button, "CardSelection");
        if (button.onClick.GetPersistentEventCount() == 0 || !KINDS.TryGetValue(button.onClick.GetPersistentMethodName(0), out UpgradeKind kind)) return;

        TextMeshProUGUI title = button.GetComponentInChildren<TextMeshProUGUI>(true);
        title.text = UpgradeTexts.NameOf(kind);
        title.color = MenuUI.RED;

        FromTop(MenuUI.Picture(button.transform, Vector2.zero, new Vector2(BADGE_SIZE, BADGE_SIZE), "UpgradeBadge").rectTransform, BADGE_BELOW_TOP);
        FromTop(MenuUI.Picture(button.transform, Vector2.zero, new Vector2(ICON_SIZE, ICON_SIZE), "Upgrade" + kind).rectTransform, BADGE_BELOW_TOP);

        TextMeshProUGUI effect = MenuUI.Label(UpgradeTexts.EffectOf(kind), button.transform, Vector2.zero, new Vector2(370f, EFFECT_HEIGHT), EFFECT_SIZE);
        effect.font = title.font;
        FromTop(effect.rectTransform, EFFECT_BELOW_TOP);
    }

    // The menu decides how large a card is
    private static void FromTop(RectTransform part, float distance)
    {
        part.anchorMin = part.anchorMax = new Vector2(0.5f, 1f);
        part.anchoredPosition = new Vector2(0f, -distance);
    }

    private void Update()
    {
        // Leave the selection to the pause menu while it is open
        if (PauseManager.isPaused || shown == null) return;

        if (!shown.Contains(EventSystem.current.currentSelectedGameObject))
            EventSystem.current.SetSelectedGameObject(First);
    }

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(First);
    }

    // Each hooked to its button
    public void IncreaseHeatCapacity()
    {
        RunProgress.ImproveHeatCapacity();
        UpgradeManager.UpgradeChosen();
    }

    public void IncreaseCooling()
    {
        RunProgress.ImproveCooling();
        UpgradeManager.UpgradeChosen();
    }

    public void IncreaseAmmoReserve()
    {
        if (PlayerWeapons.Local != null) PlayerWeapons.Local.ImproveAmmoReserve();
        UpgradeManager.UpgradeChosen();
    }
}
