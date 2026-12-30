using UnityEngine;
using UnityEngine.UI;

// A character in a menu, from the same pictures as in the level
public class AvatarPicture : MonoBehaviour
{
    // The pictures are four half tiles high, the ball is one tile
    private const float TILES = 2f;

    private readonly Image[] layers = new Image[AvatarLayers.COUNT];

    // Size: of the whole picture with room for hats, the ball is about half of it
    public static AvatarPicture Create(Transform parent, Vector2 position, float size)
    {
        RectTransform rect = HudPanel.Add<RectTransform>("Avatar", parent, position, Vector2.one * size);
        return rect.gameObject.AddComponent<AvatarPicture>();
    }

    private void Awake()
    {
        for (int i = 0; i < layers.Length; i++)
        {
            layers[i] = HudPanel.Add<Image>(((AvatarLayers.Place)i).ToString(), transform, Vector2.zero, Vector2.zero);
            layers[i].raycastTarget = false;
            // As large as this, also when this changes its size
            layers[i].rectTransform.anchorMin = Vector2.zero;
            layers[i].rectTransform.anchorMax = Vector2.one;
        }
    }

    // Shade: white as it is, darker for what is locked
    public void Show(AvatarLook look, Color? shade = null, AvatarMood mood = AvatarMood.None)
    {
        AvatarLayers.Layer[] drawn = AvatarLayers.Of(look, mood);
        for (int i = 0; i < layers.Length; i++)
        {
            Sprite picture = AvatarArt.Find(drawn[i].File);
            layers[i].enabled = picture != null;
            layers[i].sprite = picture;
            layers[i].color = AvatarArt.ColorOf(drawn[i].Color) * (shade ?? Color.white);
            // Part of the size, so it fits every size
            float lift = drawn[i].IsFace ? AvatarLayers.FACE_LIFT / TILES : 0f;
            layers[i].rectTransform.anchorMin = new Vector2(0f, lift);
            layers[i].rectTransform.anchorMax = new Vector2(1f, 1f + lift);
        }
    }
}
