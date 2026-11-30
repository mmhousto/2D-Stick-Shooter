using UnityEngine;

// Single place that touches Time.timeScale.
// Coop never freezes: one player opening a menu must not stop the simulation for everyone else.
public static class GameTime
{
    private static bool frozen;

    public static void Freeze()
    {
        if (MainManager.players == MainManager.Players.Coop) return;
        frozen = true;
        Time.timeScale = 0f;
    }

    public static void Resume()
    {
        frozen = false;
        Refresh();
    }

    public static void Refresh()
    {
        if (frozen) return;
        Time.timeScale = SlowMo.AnyActive ? 0.5f : 1f;
    }
}
