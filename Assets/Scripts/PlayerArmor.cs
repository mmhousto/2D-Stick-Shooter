using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Armor of a player, bought in Endless. It takes the damage first and does not come back by itself.
// Enemies have plates instead, see Armor. Like Health, the server owns the value in coop, and solo uses a local one.
public class PlayerArmor : NetworkBehaviour
{
    public const int MOST = 100;
    private const float BAR_ABOVE_HEALTH = 50f;
    // Darker than slow motion, which is close to it
    public static readonly Color COLOR = new Color(0.25f, 0.45f, 1f);

    private readonly NetworkVariable<int> amount = new NetworkVariable<int>();
    private int soloAmount;
    private Slider bar;

    public int Amount => IsSpawned ? amount.Value : soloAmount;
    public bool IsFull => Amount >= MOST;
    public float PartLeft => (float)Amount / MOST;

    public override void OnNetworkSpawn()
    {
        amount.OnValueChanged += OnChanged;
    }

    public override void OnNetworkDespawn()
    {
        amount.OnValueChanged -= OnChanged;
    }

    // Server in coop, local in solo. Returns what is left of the damage.
    public int Soak(int damage)
    {
        int soaked = Mathf.Min(damage, Amount);
        if (soaked > 0) Set(Amount - soaked);
        return damage - soaked;
    }

    // Server in coop, local in solo
    public void Add(int more) => Set(Mathf.Min(MOST, Amount + more));

    private void Set(int now)
    {
        if (IsSpawned)
        {
            amount.Value = now;
            return;
        }
        int previous = soloAmount;
        soloAmount = now;
        OnChanged(previous, now);
    }

    // Runs on every peer
    private void OnChanged(int previous, int current)
    {
        if (current < previous) Sounds.Play(current > 0 ? "armor-hit" : "armor-breaks", transform.position, current > 0 ? 0.5f : 0.7f);
        if (Health.Local != null && Health.Local.gameObject == gameObject) ShowBar(current);
    }

    // Only there while there is armor
    private void ShowBar(int current)
    {
        if (bar == null)
        {
            GameObject health = GameObject.FindWithTag("Health");
            if (current == 0 || health == null) return;
            bar = Instantiate(health.GetComponent<Slider>(), health.transform.parent);
            bar.name = "Armor Bar";
            // Or somebody could take it for the one of the health
            bar.tag = "Untagged";
            bar.transform.SetSiblingIndex(health.transform.GetSiblingIndex());
            ((RectTransform)bar.transform).anchoredPosition += Vector2.up * BAR_ABOVE_HEALTH;
            bar.fillRect.GetComponent<Image>().color = COLOR;
            bar.maxValue = MOST;
        }
        bar.value = current;
        bar.gameObject.SetActive(current > 0);
    }
}
