using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// ArmorSquare: plates that take every hit until they come off. The health below only starts to go down after that.
// Like Health, the server owns the value in coop, and solo uses a local one.
[RequireComponent(typeof(Health))]
public class Armor : NetworkBehaviour
{
    private const float BAR_ABOVE_HEALTH = 0.15f;
    private static readonly Color BAR_COLOR = new Color(0.2f, 0.6f, 1f);

    public SpriteRenderer[] plates = new SpriteRenderer[0];

    private readonly NetworkVariable<int> armorAmount = new NetworkVariable<int>();
    private int soloArmor;
    private int shown;
    private Slider bar;
    private EnemyAI enemy;

    private int Full => EnemyPool.Toughen(enemy.data.armor);
    private int Current => IsSpawned ? armorAmount.Value : soloArmor;

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();

        // A second bar just like the one for health, in blue. Added after it, so Health still finds its own first.
        Slider healthBar = GetComponentInChildren<Slider>(true);
        bar = Instantiate(healthBar, healthBar.transform.parent);
        bar.name = "Armor Bar";
        ((RectTransform)bar.transform).anchoredPosition += Vector2.up * BAR_ABOVE_HEALTH;
        bar.fillRect.GetComponent<Image>().color = BAR_COLOR;
    }

    // Enemies are reused, each life starts with new plates
    private void OnEnable()
    {
        soloArmor = Full;
        StartWith(soloArmor);
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer) armorAmount.Value = Full;
        armorAmount.OnValueChanged += OnArmorChanged;
        StartWith(armorAmount.Value);
    }

    private void StartWith(int amount)
    {
        bar.maxValue = amount;
        shown = amount;
        Show(amount);
    }

    public override void OnNetworkDespawn()
    {
        armorAmount.OnValueChanged -= OnArmorChanged;
    }

    private void OnArmorChanged(int previous, int current)
    {
        Show(current);
    }

    // Server in coop, local in solo. True when the plates took the hit, also the last one, which breaks them.
    public bool Soak(int damage)
    {
        if (Current <= 0) return false;

        int left = Mathf.Max(0, Current - damage);
        if (IsSpawned) armorAmount.Value = left;
        else
        {
            soloArmor = left;
            Show(left);
        }
        return true;
    }

    // Runs on every peer
    private void Show(int amount)
    {
        if (amount < shown) enemy.Flash();
        bool breaks = amount <= 0 && shown > 0;
        shown = amount;

        foreach (SpriteRenderer plate in plates)
        {
            if (breaks) FallingPlate.Drop(plate, transform.position);
            plate.enabled = amount > 0;
        }

        bar.value = amount;
        bar.gameObject.SetActive(amount > 0 && amount < bar.maxValue);
    }
}
