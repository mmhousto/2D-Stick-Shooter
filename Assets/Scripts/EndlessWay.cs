using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Next to each of the two doors at the end of a sector. It says what is behind that door, and opens it for the whole team.
// The first one somebody uses counts, the other door stays shut. Which one that was only comes from the EndlessDirector.
public class EndlessWay : InteractableObject
{
    public enum State { Waiting, Open, Shut }

    private const float FONT_SIZE = 4f;
    // To the left of it, in tiles
    private const float TEXT_AT = 0.8f;
    private static readonly Vector2 TEXT_SIZE = new Vector2(9f, 3f);
    private static readonly Color OPEN = new Color(0.45f, 1f, 0.6f), SHUT = new Color(0.45f, 0.45f, 0.45f);

    [Tooltip("The place of its door in the list of the room")]
    public int door;
    public Sprite openPicture, shutPicture;

    private TextMeshPro label;
    private State? shown;

    protected override bool CanInteract() => EndlessDirector.Instance != null && EndlessDirector.Instance.CanChoose(this);

    protected override void OnActivated()
    {
        Sounds.Play("beep", transform.position, 0.6f);
        if (HasControl && EndlessDirector.Instance != null) EndlessDirector.Instance.Choose(this);
    }

    private void Update()
    {
        EndlessDirector director = EndlessDirector.Instance;
        // Nobody knows before the lockdown is over
        string text = director == null ? "" : director.TextOn(this);
        if (text == "") return;
        State state = director.StateOf(this);
        if (state == shown) return;
        shown = state;

        if (label == null) label = CreateLabel();
        label.text = state == State.Shut ? $"{text}\nSHUT" : state == State.Open ? $"{text}\nOPEN" : text;
        label.color = state == State.Open ? OPEN : state == State.Shut ? SHUT : Color.white;
        if (state == State.Waiting) return;
        GetComponent<SpriteRenderer>().sprite = state == State.Open ? openPicture : shutPicture;
        if (TryGetComponent(out Light2D glow)) glow.color = state == State.Open ? OPEN : Color.black;
    }

    private TextMeshPro CreateLabel()
    {
        TextMeshPro text = new GameObject("Text").AddComponent<TextMeshPro>();
        HudFont.Use(text);
        text.rectTransform.SetParent(transform, false);
        text.rectTransform.sizeDelta = TEXT_SIZE;
        text.rectTransform.pivot = new Vector2(1f, 0.5f);
        text.rectTransform.localPosition = Vector3.left * TEXT_AT;
        text.fontSize = FONT_SIZE;
        text.alignment = TextAlignmentOptions.Right;
        // Lies on the floor, players walk over it
        text.GetComponent<MeshRenderer>().sortingOrder = GetComponent<SpriteRenderer>().sortingOrder - 1;
        return text;
    }
}
