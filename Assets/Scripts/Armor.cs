using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Plates that take every hit until they come off. The health below only starts to go down after that.
// Any enemy can wear them: add this to its prefab and set the armor in its data.
// Like Health, the server owns the value in coop, and solo uses a local one.
[RequireComponent(typeof(Health))]
public class Armor : NetworkBehaviour
{
    private const float BAR_ABOVE_HEALTH = 0.15f;
    private static readonly Color BAR_COLOR = new Color(0.2f, 0.6f, 1f);

    // Of the middle of a plate, as far out as possible without hiding the face
    private const float PLATE_DISTANCE = 0.46f;

    [Tooltip("The top one, the bottom one is the same upside down")]
    public Sprite plate;
    [Tooltip("Lit by the lights of the level")]
    public Material plateMaterial;

    private readonly NetworkVariable<int> armorAmount = new NetworkVariable<int>();
    private int soloArmor;
    private int shown;
    private Slider bar;
    private EnemyAI enemy;
    private SpriteRenderer[] plates;

    private int Full => EnemyPool.Toughen(enemy.data.armor);
    private int Current => IsSpawned ? armorAmount.Value : soloArmor;

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();
        plates = new[] { AddPlate("Top Plate", PLATE_DISTANCE, false), AddPlate("Bottom Plate", -PLATE_DISTANCE, true) };

        // A second bar just like the one for health, in blue. Added after it, so Health still finds its own first.
        Slider healthBar = GetComponentInChildren<Slider>(true);
        bar = Instantiate(healthBar, healthBar.transform.parent);
        bar.name = "Armor Bar";
        BarOutline.Draw(bar);
        ((RectTransform)bar.transform).anchoredPosition += Vector2.up * BAR_ABOVE_HEALTH;
        bar.fillRect.GetComponent<Image>().color = BAR_COLOR;
    }

    private SpriteRenderer AddPlate(string label, float height, bool isUpsideDown)
    {
        SpriteRenderer body = GetComponent<SpriteRenderer>();
        SpriteRenderer added = new GameObject(label).AddComponent<SpriteRenderer>();
        added.transform.SetParent(transform, false);
        added.transform.localPosition = new Vector3(0f, height, 0f);
        added.sprite = plate;
        added.flipY = isUpsideDown;
        // The enemy itself may glow
        added.sharedMaterial = plateMaterial;
        added.sortingLayerID = body.sortingLayerID;
        added.sortingOrder = body.sortingOrder + 1;
        return added;
    }

    // The picture of the enemy moves while it walks, and these with it
    public void WearOn(Transform body)
    {
        foreach (SpriteRenderer worn in plates) worn.transform.SetParent(body, false);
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
        if (amount < shown) Sounds.Play(breaks ? "armor-breaks" : "armor-hit", transform.position, breaks ? 0.7f : 0.4f);
        shown = amount;

        foreach (SpriteRenderer worn in plates)
        {
            if (breaks) FallingPlate.Drop(worn, transform.position);
            worn.enabled = amount > 0;
        }

        bar.value = amount;
        bar.gameObject.SetActive(amount > 0 && amount < bar.maxValue);
    }
}
