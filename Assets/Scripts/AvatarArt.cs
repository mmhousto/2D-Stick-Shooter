using System.Collections.Generic;
using UnityEngine;

// The pictures of the characters, loaded by name. Drawn in Tools/Art/Avatar.
public static class AvatarArt
{
    private const string FOLDER = "Avatar/";

    private static readonly Dictionary<string, Sprite> loaded = new Dictionary<string, Sprite>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState() => loaded.Clear();

    // Null when there is none
    public static Sprite Find(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        // Unity takes pictures away that nothing in a scene uses
        if (loaded.TryGetValue(name, out Sprite known) && known != null) return known;
        return loaded[name] = Resources.Load<Sprite>(FOLDER + name);
    }

    public static Color ColorOf(int value) => new Color32((byte)(value >> 16), (byte)(value >> 8), (byte)value, 255);
}
