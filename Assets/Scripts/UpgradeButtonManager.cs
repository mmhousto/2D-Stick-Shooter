using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// The upgrades to choose from. When there are more than fit, some are left out at random every time.
public class UpgradeButtonManager : MonoBehaviour
{
    private const int SHOWN = 3;

    public GameObject[] upgradeButtons;
    [Tooltip("Only offered to players with a weapon that can run out of ammo")]
    public GameObject ammoReserve;

    private List<GameObject> shown;

    // Also what a player gets who does not choose in time
    public GameObject First => shown != null ? shown[0] : upgradeButtons[0];

    public void Open()
    {
        shown = new List<GameObject>(upgradeButtons);
        if (PlayerWeapons.Local == null || !PlayerWeapons.Local.UsesAmmo) shown.Remove(ammoReserve);
        while (shown.Count > SHOWN) shown.RemoveAt(Random.Range(0, shown.Count));

        // Before the menu itself, so it never opens with too many
        foreach (GameObject button in upgradeButtons) button.SetActive(shown.Contains(button));
        gameObject.SetActive(true);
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
