using UnityEngine;

// Single place that touches Time.timeScale
public static class GameTime
{
    private static bool menuPaused;
    private static bool upgradePaused;

    public static bool IsFrozen => menuPaused || upgradePaused;

    // One player's pause menu must not stop a coop game
    public static void SetMenuPause(bool paused)
    {
        menuPaused = paused && MainManager.players == MainManager.Players.Solo;
        Refresh();
    }

    // In coop this follows the server, see NetworkGameManager
    public static void SetUpgradePause(bool paused)
    {
        upgradePaused = paused;
        Refresh();
    }

    public static void Reset()
    {
        menuPaused = false;
        upgradePaused = false;
        Refresh();
    }

    public static void Refresh()
    {
        Time.timeScale = IsFrozen ? 0f : SlowMo.AnyActive ? 0.5f : 1f;
    }
}
