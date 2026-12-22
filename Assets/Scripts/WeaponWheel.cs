using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A ring with one part per weapon. Exists only while it is open.
public class WeaponWheel : MonoBehaviour
{
    private const float SIZE = 520f;
    // The hole in the ring, and the middle of the ring itself, from the center
    private const float HOLE = 110f;
    private const float ICON_DISTANCE = 185f;
    private const float GAP_DEGREES = 3f;
    private static readonly Color SELECTED = new Color(0.2f, 0.55f, 0.8f, 0.95f);
    private static readonly Color SELECTED_BLOCKED = new Color(0.55f, 0.2f, 0.2f, 0.95f);
    private const float BLOCKED_ALPHA = 0.3f;

    public class Entry
    {
        public Weapon weapon;
        // Ammo, or why it cannot be chosen
        public string detail;
        public bool isBlocked;
    }

    private readonly List<Image> parts = new List<Image>();
    private IReadOnlyList<Entry> entries;
    private TextMeshProUGUI label;
    private RectTransform rect;
    private Canvas canvas;
    private string title;

    // The place in the list of weapons it was opened with
    public int Selected { get; private set; }

    public static WeaponWheel Open(Canvas canvas, Sprite ring, string title, IReadOnlyList<Entry> entries, int selected)
    {
        RectTransform rect = HudPanel.Add<RectTransform>("Weapon Wheel", canvas.transform, Vector2.zero, Vector2.one * SIZE);
        WeaponWheel wheel = rect.gameObject.AddComponent<WeaponWheel>();
        wheel.rect = rect;
        wheel.canvas = canvas;
        wheel.title = title;
        wheel.entries = entries;
        wheel.Build(ring);
        wheel.Select(selected);
        return wheel;
    }

    private void Build(Sprite ring)
    {
        float partDegrees = 360f / entries.Count;
        float gap = entries.Count > 1 ? GAP_DEGREES : 0f;
        for (int i = 0; i < entries.Count; i++)
        {
            float middle = i * partDegrees;

            Image part = HudPanel.Add<Image>("Part", rect, Vector2.zero, Vector2.one * SIZE);
            part.sprite = ring;
            part.raycastTarget = false;
            part.type = Image.Type.Filled;
            part.fillMethod = Image.FillMethod.Radial360;
            part.fillOrigin = (int)Image.Origin360.Top;
            part.fillClockwise = true;
            part.fillAmount = (partDegrees - gap) / 360f;
            // Filling starts at the top and goes clockwise, turning is counterclockwise
            part.rectTransform.localRotation = Quaternion.Euler(0f, 0f, partDegrees / 2f - gap / 2f - middle);
            parts.Add(part);
        }

        // After all parts, so none of them covers a picture
        for (int i = 0; i < entries.Count; i++)
        {
            float middle = i * partDegrees * Mathf.Deg2Rad;
            Vector2 position = new Vector2(Mathf.Sin(middle), Mathf.Cos(middle)) * ICON_DISTANCE;
            Image icon = HudPanel.Add<Image>("Icon", rect, position, new Vector2(136f, 72f));
            icon.sprite = entries[i].weapon.icon;
            if (entries[i].isBlocked) icon.color = new Color(1f, 1f, 1f, BLOCKED_ALPHA);
            icon.preserveAspect = true;
            icon.raycastTarget = false;
        }

        label = HudPanel.Add<TextMeshProUGUI>("Label", rect, Vector2.zero, new Vector2(HOLE * 1.8f, HOLE * 1.6f));
        TMP_FontAsset font = canvas.GetComponentInChildren<TextMeshProUGUI>(true)?.font;
        if (font != null) label.font = font;
        label.fontSize = 26f;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
    }

    private void Select(int index)
    {
        Selected = index;
        for (int i = 0; i < parts.Count; i++)
            parts[i].color = i != index ? HudPanel.BACKGROUND : entries[i].isBlocked ? SELECTED_BLOCKED : SELECTED;
        label.text = $"<size=70%>{title}</size>\n{entries[index].weapon.displayName}\n<size=70%>{entries[index].detail}</size>";
    }

    // Both in pixels on the screen. Moved further in where it would not fit.
    public void MoveTo(Vector2 screenPosition)
    {
        Vector2 room = ((RectTransform)canvas.transform).rect.size / 2f - Vector2.one * SIZE / 2f;
        Vector2 position = OnCanvas(screenPosition);
        rect.anchoredPosition = new Vector2(Mathf.Clamp(position.x, -room.x, room.x), Mathf.Clamp(position.y, -room.y, room.y));
    }

    public void PointAt(Vector2 screenPosition)
    {
        Vector2 direction = OnCanvas(screenPosition) - rect.anchoredPosition;
        if (direction.magnitude >= HOLE) Point(direction);
    }

    public void Point(Vector2 direction)
    {
        int index = WeaponLoadout.WheelPart(direction.x, direction.y, entries.Count);
        if (index != Selected) Select(index);
    }

    // From the center of the canvas, where the wheel is attached
    private Vector2 OnCanvas(Vector2 screenPosition)
    {
        RectTransform area = (RectTransform)canvas.transform;
        Camera view = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPosition, view, out Vector2 position);
        return position - area.rect.center;
    }
}
