using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// A crate, barrel or car in a room of Endless. Not a network object, those cannot be inside of a prefab: every machine has the same
// one in the same place, and the server says how much is left of it. The story levels use Health for theirs.
public class RoomProp : MonoBehaviour
{
    private static readonly List<RoomProp> all = new List<RoomProp>();

    public int maxHealth = 75;
    [Tooltip("Blows up when it is shot to pieces")]
    public bool isBarrel;

    // Null for all others
    private Car car;
    private Slider bar;
    private int left;

    public bool IsBroken => left <= 0;
    public int Left => left;

    private void Awake()
    {
        left = maxHealth;
        if (isBarrel) gameObject.AddComponent<JumpOver>();
        car = GetComponent<Car>();
        bar = GetComponentInChildren<Slider>(true);
        if (bar != null) bar.gameObject.SetActive(false);
    }

    private void OnEnable() => all.Add(this);
    private void OnDisable() => all.Remove(this);

    // Server in coop, local in solo. True for a car: it burns first, and its wreck stays.
    public bool CatchFire(ulong by)
    {
        if (car == null) return false;
        car.CatchFire(by);
        return true;
    }

    // Null if it is not there anymore, or never was
    public static RoomProp At(Vector2 position)
    {
        foreach (RoomProp prop in all)
            if (((Vector2)prop.transform.position - position).sqrMagnitude < 0.01f) return prop;
        return null;
    }

    // On the machine of the player who shot it
    public void Strike(int damage)
    {
        if (!IsBroken && EndlessDirector.Instance != null) EndlessDirector.Instance.StrikeProp(this, damage);
    }

    // Runs on every peer
    public void Show(int nowLeft)
    {
        if (IsBroken) return;
        left = Mathf.Clamp(nowLeft, 0, maxHealth);
        if (bar != null)
        {
            bar.maxValue = maxHealth;
            bar.value = left;
            bar.gameObject.SetActive(left > 0 && left < maxHealth);
        }
        if (!IsBroken || car != null) return;

        // Barrels have a sound of their own
        if (!isBarrel) Sounds.Play(name.StartsWith("Laser Emitter") ? "armor-breaks" : "crate-breaks", transform.position, 0.7f);
        Destroy(gameObject);
        LevelNavMesh.Rebuild();
    }
}
