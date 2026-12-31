using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

// Pictures of keys and buttons in the middle of a text. For the controller that is plugged in, or the one chosen in the options.
public static class Glyphs
{
    private const string ASSET = "Buttons";
    // Sony, in the numbers that every USB device has. A browser puts it in the name.
    private const string SONY = "054c";

    // Steam can make a PlayStation controller look like one for Xbox, so the options can say it too
    public static bool IsPlayStation => GameSettings.ButtonIcons.Value == 2 || (GameSettings.ButtonIcons.Value == 0 && LooksLikePlayStation(Gamepad.current));

    private static bool LooksLikePlayStation(Gamepad pad)
    {
        if (pad == null) return false;
        if (pad is DualShockGamepad) return true;
        string product = (pad.description.product ?? "").ToLowerInvariant();
        return product.Contains(SONY) || product.Contains("dualsense") || product.Contains("dualshock");
    }

    // Name is written when there is no picture
    public static string Sign(string path, string name)
    {
        string picture = GlyphNames.Of(path, name, IsPlayStation);
        return picture != null ? $"<sprite=\"{ASSET}\" name=\"{picture}\">" : name;
    }
}
