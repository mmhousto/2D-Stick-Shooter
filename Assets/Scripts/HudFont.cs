using TMPro;
using UnityEngine;

// The font of everything that is shown while playing, menus have their own. Change it in Assets/Resources/Hud/HudFont.asset.
[CreateAssetMenu(menuName = "ZombSquare/Hud Font")]
public class HudFont : ScriptableObject
{
    private const string PLACE = "Hud/HudFont";

    public TMP_FontAsset font;

    private static HudFont chosen;

    // Without one the text keeps the font it has
    public static void Use(TextMeshProUGUI text)
    {
        if (chosen == null) chosen = Resources.Load<HudFont>(PLACE);
        if (chosen != null && chosen.font != null) text.font = chosen.font;
    }
}
