using TMPro;
using UnityEngine;
using UnityEngine.UI;

// XP is tracked locally. In coop NetworkGameManager.AwardXP gives every peer the same amounts.
public class XPManager : MonoBehaviour
{
    public Slider xpBar;
    public TextMeshProUGUI levelLabel;
    public static int level;
    public static int xp;
    private static int minXP;
    private static int maxXP;

    private void Awake()
    {
        level = 1;
        xp = 0;
        minXP = 0;
        maxXP = (int)(100 * Mathf.Pow(1.9f, level - 1));
    }

    // Start is called before the first frame update
    void Start()
    {
        xpBar.minValue = minXP;
        SetLevelAndXP();
    }

    // Update is called once per frame
    void Update()
    {
        SetLevelAndXP();
    }

    private void SetLevelAndXP()
    {
        if (levelLabel.text != level.ToString())
            levelLabel.text = level.ToString();

        if (xpBar.maxValue != maxXP)
            xpBar.maxValue = maxXP;

        if (xpBar.value != xp)
            xpBar.value = xp;
    }

    public static void IncreaseXP(int xpToIncrease)
    {
        xp += xpToIncrease;
        if (xp > maxXP)
        {
            level++;
            xp = minXP;
            maxXP = (int)(100 * Mathf.Pow(1.9f, level - 1));

            // A dead player keeps levelling with the team but has nothing to upgrade
            if (Health.Local == null) return;
            Health.Local.GetFullHP();
            UpgradeManager.ShowUpgradeMenu();
        }
    }
}
