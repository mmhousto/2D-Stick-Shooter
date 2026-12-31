using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// One line in the options: a name, and a value to change with left and right, a click, or the bar
public class OptionRow : Selectable, ISubmitHandler, IDragHandler
{
    private const float VALUE_WIDTH = 440f;
    private const float ARROW_WIDTH = 60f;
    private const int BAR_STEP = 5;

    private string[] choices;
    private int max;
    private Func<int> read;
    private Action<int> write;
    private Action<OptionRow> selected;
    private TextMeshProUGUI valueLabel;
    private RectTransform value;
    private RectTransform fill;

    // Shown at the bottom of the options while this line is selected
    public string Help { get; private set; }

    // Without choices it is a bar from 0 to 100
    public static OptionRow Create(Transform parent, Vector2 position, Vector2 size, string name, string help,
        string[] choices, Func<int> read, Action<int> write, Action<OptionRow> selected)
    {
        Image image = MenuUI.Box(name, parent, position, size, Color.white);
        OptionRow row = image.gameObject.AddComponent<OptionRow>();
        MenuUI.Paint(row, image);
        row.Help = help;
        row.choices = choices;
        row.max = choices != null ? choices.Length - 1 : 100;
        row.read = read;
        row.write = write;
        row.selected = selected;

        float left = size.x - VALUE_WIDTH - 60f;
        MenuUI.Label(name, image.transform, new Vector2(-size.x / 2f + 30f + left / 2f, 0f), new Vector2(left, size.y - 8f), 32f, TextAlignmentOptions.Left);

        row.value = HudPanel.Add<RectTransform>("Value", image.transform, new Vector2(size.x / 2f - 15f - VALUE_WIDTH / 2f, 0f), new Vector2(VALUE_WIDTH, size.y));
        if (choices == null) row.AddBar();
        else row.AddArrows(size.y);
        row.Show();
        return row;
    }

    private void AddArrows(float height)
    {
        MenuUI.Label("<", value, new Vector2(-(VALUE_WIDTH - ARROW_WIDTH) / 2f, 0f), new Vector2(ARROW_WIDTH, height), 36f);
        MenuUI.Label(">", value, new Vector2((VALUE_WIDTH - ARROW_WIDTH) / 2f, 0f), new Vector2(ARROW_WIDTH, height), 36f);
        valueLabel = MenuUI.Label("", value, Vector2.zero, new Vector2(VALUE_WIDTH - 2f * ARROW_WIDTH, height - 2f * MenuUI.MARGIN_Y), 30f);
        // Names of headsets can be very long, they must not reach the border
        valueLabel.fontSizeMin = MenuUI.SMALLEST_TEXT;
        valueLabel.overflowMode = TextOverflowModes.Ellipsis;
    }

    private void AddBar()
    {
        float width = VALUE_WIDTH - 100f;
        Image back = HudPanel.Add<Image>("Bar", value, new Vector2(-50f, 0f), new Vector2(width, 20f));
        back.color = new Color(0.08f, 0.08f, 0.08f, 1f);
        back.raycastTarget = false;
        Image front = HudPanel.Add<Image>("Fill", back.transform, Vector2.zero, Vector2.zero);
        front.raycastTarget = false;
        fill = front.rectTransform;
        fill.anchorMin = Vector2.zero;
        valueLabel = MenuUI.Label("", value, new Vector2(VALUE_WIDTH / 2f - 45f, 0f), new Vector2(90f, 40f), 28f);
    }

    public void Show()
    {
        int current = Mathf.Clamp(read(), 0, max);
        valueLabel.text = choices != null ? choices[current] : current.ToString();
        if (fill != null) fill.anchorMax = new Vector2(current / 100f, 1f);
    }

    private void Set(int newValue)
    {
        write(Mathf.Clamp(newValue, 0, max));
        Show();
    }

    private void Step(int direction) => Set(read() + direction * (choices != null ? 1 : BAR_STEP));

    // The stick, the d-pad and the arrow keys
    public override void OnMove(AxisEventData eventData)
    {
        if (eventData.moveDir == MoveDirection.Left) Step(-1);
        else if (eventData.moveDir == MoveDirection.Right) Step(1);
        else base.OnMove(eventData);
    }

    // Goes on from the last choice to the first
    public void OnSubmit(BaseEventData eventData)
    {
        if (choices != null) Set(read() >= max ? 0 : read() + 1);
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (choices == null) PullBar(eventData);
        else if (TryFindOnValue(eventData, out float x)) Step(x < 0f ? -1 : 1);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (choices == null) PullBar(eventData);
    }

    private void PullBar(PointerEventData eventData)
    {
        RectTransform bar = (RectTransform)fill.parent;
        if (!TryFindOnValue(eventData, out float x)) return;
        float share = (x - bar.anchoredPosition.x) / bar.sizeDelta.x + 0.5f;
        Set(Mathf.RoundToInt(Mathf.Clamp01(share) * 100f / BAR_STEP) * BAR_STEP);
    }

    // From the middle of the value. A click on the name only selects the line.
    private bool TryFindOnValue(PointerEventData eventData, out float x)
    {
        bool found = RectTransformUtility.ScreenPointToLocalPointInRectangle(value, eventData.position, eventData.pressEventCamera, out Vector2 point);
        x = point.x;
        return found && (eventData.dragging || Mathf.Abs(x) <= VALUE_WIDTH / 2f);
    }

    public override void OnSelect(BaseEventData eventData)
    {
        base.OnSelect(eventData);
        selected?.Invoke(this);
    }
}
