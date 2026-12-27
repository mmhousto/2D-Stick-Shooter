using UnityEngine;

// Down while somebody alive or something heavy is on it, see PlateDoor
public class PressurePlate : MonoBehaviour
{
    public SpriteRenderer picture;
    public Sprite up;
    public Sprite down;
    [Tooltip("In the world")]
    public Rect area;
    [Tooltip("The things that can roll onto it")]
    public Dumpster[] weights = new Dumpster[0];

    public bool IsDown { get; private set; }

    // Every peer looks for itself, only the server opens the door
    private void Update()
    {
        bool wasDown = IsDown;
        IsDown = HasWeight();
        if (IsDown != wasDown) Sounds.Play("plate", area.center, 0.6f, IsDown ? 1f : 1.2f);
        picture.sprite = IsDown ? down : up;
    }

    private bool HasWeight()
    {
        foreach (Health player in Health.Players)
            if (!player.IsDead && area.Contains((Vector2)player.transform.position)) return true;
        foreach (Dumpster weight in weights)
            if (area.Contains((Vector2)weight.body.transform.position)) return true;
        return false;
    }
}
