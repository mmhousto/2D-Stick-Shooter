using UnityEngine;
using UnityEngine.UI;

// The hero in the picture of the main menu is the own character. The picture has an empty place for it, and the guns come on top.
public class MenuHero : MonoBehaviour
{
    // In pixels of the picture, from its top left corner. See Tools/Art/Hud/MainMenuScreen.svg.
    private static readonly Vector2 PICTURE = new Vector2(1920f, 1080f);
    private static readonly Rect BODY = new Rect(1000.6f, 460.6f, 658.8f, 658.8f);
    private static readonly Rect GUNS = new Rect(890f, 620f, 960f, 340f);
    private static readonly Rect LEFT_HAND = new Rect(1139f, 765f, 90f, 90f), RIGHT_HAND = new Rect(1432.500f, 768.5f, 90f, 90f);

    private AvatarPicture hero;
    private Image[] hands;

    private void Awake()
    {
        hero = AvatarPicture.Create(transform, Vector2.zero, 0f);
        Place((RectTransform)hero.transform, BODY);
        AddImage("Guns", GUNS).sprite = Resources.Load<Sprite>("Hud/MainMenuGuns");
        hands = new[] { AddImage("Hand", LEFT_HAND), AddImage("Hand", RIGHT_HAND) };
        foreach (Image hand in hands) hand.sprite = AvatarArt.Find("Hand");
        OwnAvatar.Changed += Show;
        Show();
    }

    private void OnDestroy() => OwnAvatar.Changed -= Show;

    private void Show()
    {
        hero.Show(OwnAvatar.Look);
        foreach (Image hand in hands) hand.color = AvatarArt.ColorOf(AvatarParts.Colors[OwnAvatar.Look[AvatarSlot.Color]].Value);
    }

    private Image AddImage(string name, Rect place)
    {
        Image image = HudPanel.Add<Image>(name, transform, Vector2.zero, Vector2.zero);
        image.raycastTarget = false;
        Place(image.rectTransform, place);
        return image;
    }

    // As parts of the picture, which is cut off differently on every shape of screen
    private static void Place(RectTransform rect, Rect place)
    {
        rect.anchorMin = new Vector2(place.xMin / PICTURE.x, 1f - place.yMax / PICTURE.y);
        rect.anchorMax = new Vector2(place.xMax / PICTURE.x, 1f - place.yMin / PICTURE.y);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
