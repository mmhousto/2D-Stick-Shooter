using System;
using System.Collections.Generic;

// Which picture in Assets/TextMesh Pro/Resources/Sprite Assets/Buttons.asset shows a key or button. Tools/Art/glyphs.js draws
// them, and the names have to be the same there. Null for those without a picture, their name is written instead.
public static class GlyphNames
{
    private const string LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const string KEYBOARD = "<Keyboard>/", MOUSE = "<Mouse>/", GAMEPAD = "<Gamepad>/";

    // Left and right of the same key look the same
    private static readonly Dictionary<string, string> KEYS = new Dictionary<string, string>
    {
        { "space", "space" }, { "shift", "shift" }, { "leftShift", "shift" }, { "rightShift", "shift" },
        { "ctrl", "ctrl" }, { "leftCtrl", "ctrl" }, { "rightCtrl", "ctrl" }, { "alt", "alt" }, { "leftAlt", "alt" }, { "rightAlt", "alt" },
        { "tab", "tab" }, { "escape", "esc" }, { "enter", "enter" }, { "backspace", "back" }, { "capsLock", "caps" },
        { "upArrow", "up" }, { "downArrow", "down" }, { "leftArrow", "left" }, { "rightArrow", "right" }
    };

    private static readonly Dictionary<string, string> BUTTONS = new Dictionary<string, string>
    {
        { "leftButton", "mouse-left" }, { "rightButton", "mouse-right" }, { "middleButton", "mouse-middle" }
    };

    // The same place on both controllers
    private static readonly Dictionary<string, (string xbox, string playStation)> PADS = new Dictionary<string, (string, string)>
    {
        { "buttonSouth", ("xbox-a", "ps-cross") }, { "buttonEast", ("xbox-b", "ps-circle") },
        { "buttonWest", ("xbox-x", "ps-square") }, { "buttonNorth", ("xbox-y", "ps-triangle") },
        { "leftShoulder", ("xbox-lb", "ps-l1") }, { "rightShoulder", ("xbox-rb", "ps-r1") },
        { "leftTrigger", ("xbox-lt", "ps-l2") }, { "rightTrigger", ("xbox-rt", "ps-r2") },
        { "leftStickPress", ("xbox-ls", "ps-l3") }, { "rightStickPress", ("xbox-rs", "ps-r3") },
        { "select", ("xbox-view", "ps-create") }, { "start", ("xbox-menu", "ps-options") },
        { "leftStick", ("stick-left", "stick-left") }, { "rightStick", ("stick-right", "stick-right") },
        { "dpad/up", ("dpad-up", "dpad-up") }, { "dpad/down", ("dpad-down", "dpad-down") },
        { "dpad/left", ("dpad-left", "dpad-left") }, { "dpad/right", ("dpad-right", "dpad-right") }
    };

    // Path as the Input System writes it. Shown is what is printed on that key: on another keyboard than an American one,
    // <Keyboard>/w is not the key with a W on it.
    public static string Of(string path, string shown, bool isPlayStation)
    {
        if (string.IsNullOrEmpty(path)) return null;
        if (path.StartsWith(GAMEPAD, StringComparison.Ordinal))
            return PADS.TryGetValue(path.Substring(GAMEPAD.Length), out (string xbox, string playStation) pad) ? isPlayStation ? pad.playStation : pad.xbox : null;
        if (path.StartsWith(MOUSE, StringComparison.Ordinal))
            return BUTTONS.TryGetValue(path.Substring(MOUSE.Length), out string button) ? button : null;
        if (!path.StartsWith(KEYBOARD, StringComparison.Ordinal)) return null;

        if (KEYS.TryGetValue(path.Substring(KEYBOARD.Length), out string key)) return "key-" + key;
        string letter = shown != null ? shown.ToUpperInvariant() : "";
        return letter.Length == 1 && LETTERS.IndexOf(letter[0]) >= 0 ? "key-" + letter.ToLowerInvariant() : null;
    }

    // Every name there has to be a picture for
    public static IEnumerable<string> All
    {
        get
        {
            foreach (char letter in LETTERS) yield return "key-" + char.ToLowerInvariant(letter);
            foreach (string key in new HashSet<string>(KEYS.Values)) yield return "key-" + key;
            foreach (string button in BUTTONS.Values) yield return button;
            foreach ((string xbox, string playStation) in PADS.Values)
            {
                yield return xbox;
                if (playStation != xbox) yield return playStation;
            }
        }
    }
}
