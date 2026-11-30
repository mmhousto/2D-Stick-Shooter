using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static GameObject upgradeMenu;

    private void Start()
    {
        upgradeMenu = GameObject.FindWithTag("UpgradeManager");
        upgradeMenu.SetActive(false);
    }

    public static void ShowUpgradeMenu()
    {
        GameTime.Freeze();
        upgradeMenu.SetActive(true);
        
    }

}
