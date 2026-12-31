using UnityEngine;

// Single place that touches Time.timeScale
public static class GameTime
{
    private static bool menuPaused;
    private static bool upgradePaused;
    private static bool storyPaused;
    private static bool ended;
    // A blink at a hard hit, see Juice. In real time, 0 while the game goes on.
    private static float stoppedUntil;
    private const float WHILE_STOPPED = 0.02f;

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
        stoppedUntil = 0f;
        Refresh();
    }

    // Only alone, in coop everybody has to run at the same speed
    public static void StopFor(float seconds)
    {
        if (!IsSolo || IsFrozen) return;
        stoppedUntil = Time.unscaledTime + seconds;
        Refresh();
    }

    public static void GoOnAfterHit()
    {
        if (stoppedUntil <= 0f || Time.unscaledTime < stoppedUntil) return;
        stoppedUntil = 0f;
        Refresh();
    }

    public static void Refresh()
    {
        // Slower for players who want that, but in coop everybody has to run at the same speed
        float normal = IsSolo ? GameSettings.GameSpeedScale : 1f;
        Time.timeScale = IsFrozen ? 0f : stoppedUntil > 0f ? WHILE_STOPPED : SlowMo.AnyActive ? 0.5f * normal : normal;
    }
}
