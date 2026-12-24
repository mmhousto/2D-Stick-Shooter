using System;

// Compares keys and buttons as the Input System writes them, like <Keyboard>/leftShift
public static class ControlPaths
{
    // True when pressing one also counts as pressing the other
    public static bool Overlap(string first, string second)
    {
        if (string.IsNullOrEmpty(first) || string.IsNullOrEmpty(second)) return false;
        Split(first, out string firstDevice, out string firstKey);
        Split(second, out string secondDevice, out string secondKey);
        if (firstDevice != secondDevice) return false;

        return firstKey == secondKey || IsSideOf(firstKey, secondKey) || IsSideOf(secondKey, firstKey);
    }

    // The keyboard has a left and a right shift, ctrl and alt, and one name for both
    private static bool IsSideOf(string key, string pair)
    {
        return (pair == "shift" || pair == "ctrl" || pair == "alt") && (key == "left" + pair || key == "right" + pair);
    }

    private static void Split(string path, out string device, out string key)
    {
        int slash = path.IndexOf('/');
        device = slash < 0 ? "" : path.Substring(0, slash).ToLowerInvariant();
        key = path.Substring(slash + 1).ToLowerInvariant();
        // Every brand of controller has its own name
        if (device != "<keyboard>" && device != "<mouse>") device = "<gamepad>";
    }
}
