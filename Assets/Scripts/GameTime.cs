using UnityEngine;

// Single place that touches Time.timeScale
public static class GameTime
{
    private static bool menuPaused;
    private static bool upgradePaused;
    private static bool storyPaused;
    private static bool ended;

    public static bool IsFrozen => menuPaused || upgradePaused || storyPaused || ended;
    private static bool IsSolo => MainManager.players == MainManager.Players.Solo;

    // One player's pause menu must not stop a coop game
    public static void SetMenuPause(bool paused)
    {
        menuPaused = paused && IsSolo;
        Refresh();
    }

    // In coop this follows the server, see NetworkGameManager
    public static void SetUpgradePause(bool paused)
    {
        upgradePaused = paused;
        Refresh();
    }

    // While reading what comes before a level. In coop the others may be done already.
    public static void SetStoryPause(bool paused)
    {
        storyPaused = paused && IsSolo;
        Refresh();
    }

    // Everybody sees the end of a level at the same time, so this stops a coop game too
    public static void SetEnded(bool hasEnded)
    {
        ended = hasEnded;
        Refresh();
    }

    public static void Reset()
    {
        menuPaused = false;
        upgradePaused = false;
        storyPaused = false;
        ended = false;
        Refresh();
    }

    public static void Refresh()
    {
        // Slower for players who want that, but in coop everybody has to run at the same speed
        float normal = IsSolo ? GameSettings.GameSpeedScale : 1f;
        Time.timeScale = IsFrozen ? 0f : SlowMo.AnyActive ? 0.5f * normal : normal;
    }
}
