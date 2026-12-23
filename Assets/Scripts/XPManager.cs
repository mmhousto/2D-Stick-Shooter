using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the XP. RunProgress keeps it, in coop NetworkGameManager.AwardXP gives every peer the same.
public class XPManager : MonoBehaviour
{
    public Slider xpBar;
    public TextMeshProUGUI levelLabel;
    public static int level => RunProgress.Level;

    // Start is called before the first frame update
    void Start()
    {
        xpBar.minValue = 0;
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

        if (xpBar.maxValue != RunProgress.XpNeeded)
            xpBar.maxValue = RunProgress.XpNeeded;

        if (xpBar.value != RunProgress.Xp)
            xpBar.value = RunProgress.Xp;
    }
}
