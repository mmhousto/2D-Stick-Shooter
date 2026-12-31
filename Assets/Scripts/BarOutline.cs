using UnityEngine;
using UnityEngine.UI;

// Dark around the bars above enemies and crates, like around everything else that is drawn
public static class BarOutline
{
    private const string NAME = "Outline";
    // In tiles, a bar is one wide
    private const float WIDTH = 0.05f;
    private static readonly Color INK = new Color(0.055f, 0.07f, 0.094f);

    // Armor copies the bar of the health, with or without it
    public static void Draw(Slider bar)
    {
        if (bar.transform.Find(NAME) != null) return;
        Image edge = new GameObject(NAME, typeof(RectTransform)).AddComponent<Image>();
        edge.color = INK;
        edge.raycastTarget = false;
        RectTransform area = edge.rectTransform;
        area.SetParent(bar.transform, false);
        area.SetAsFirstSibling();
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = Vector2.one * -WIDTH;
        area.offsetMax = Vector2.one * WIDTH;
    }
}
