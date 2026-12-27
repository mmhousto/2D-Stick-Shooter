using System.Collections;
using Unity.Netcode;
using UnityEngine;

// ShieldedSquare: carries a small one on top. Nothing hurts the big one until the small one is gone.
// Bullets have to hit the small one itself. Explosions and gas reach both, and take the small one first.
// Like Health, the server owns the value in coop, and solo uses a local one.
[RequireComponent(typeof(Health))]
public class Shield : NetworkBehaviour
{
    private const float PULSE_SECONDS = 0.15f;
    private const float PULSE_SIZE = 1.35f;

    [Tooltip("The small one, with everything that belongs to it below it")]
    public Collider2D small;

    private readonly NetworkVariable<int> shieldAmount = new NetworkVariable<int>();
    private int soloShield;
    private int shown;
    private EnemyAI enemy;
    private SpriteRenderer[] pictures;
    private Vector3 size;
    private Coroutine pulse;

    private int Current => IsSpawned ? shieldAmount.Value : soloShield;
    public bool IsUp => Current > 0;

    private int Full => EnemyPool.Toughen(enemy.data.shield);

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();
        pictures = small.GetComponentsInChildren<SpriteRenderer>(true);
        size = small.transform.localScale;
    }

    // Enemies are reused, each life starts with a new one on top
    private void OnEnable()
    {
        pulse = null;
        small.transform.localScale = size;
        soloShield = Full;
        shown = soloShield;
        Show(soloShield);
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer) shieldAmount.Value = Full;
        shieldAmount.OnValueChanged += OnShieldChanged;
        shown = shieldAmount.Value;
        Show(shown);
    }

    public override void OnNetworkDespawn()
    {
        shieldAmount.OnValueChanged -= OnShieldChanged;
    }

    private void OnShieldChanged(int previous, int current)
    {
        Show(current);
    }

    // A bullet of the player on this machine hit the small one
    public void TakeDamage(int damage)
    {
        if (!IsUp) return;
        if (IsSpawned) TakeDamageRpc(damage);
        else Soak(damage);
    }

    [Rpc(SendTo.Server)]
    private void TakeDamageRpc(int damage)
    {
        Soak(damage);
    }

    // Server in coop, local in solo. True when the small one took the hit, also the last one.
    public bool Soak(int damage)
    {
        if (damage <= 0 || !IsUp) return false;

        int left = Mathf.Max(0, Current - damage);
        if (IsSpawned) shieldAmount.Value = left;
        else
        {
            soloShield = left;
            Show(left);
        }
        enemy.Knockback();
        return true;
    }

    // Runs on every peer
    private void Show(int amount)
    {
        bool isHit = amount < shown && amount > 0;
        bool breaks = amount <= 0 && shown > 0;
        shown = amount;

        if (breaks) Sounds.Play("armor-breaks", transform.position, 0.7f, 1.15f);
        if (breaks)
            foreach (SpriteRenderer picture in pictures) FallingPlate.Drop(picture, transform.position);
        small.gameObject.SetActive(amount > 0);
        if (isHit) Pulse();
    }

    // Also when somebody shoots the big one: this is what they have to hit
    public void Pulse()
    {
        if (!isActiveAndEnabled || !small.gameObject.activeSelf) return;
        Sounds.Play("armor-hit", transform.position, 0.4f, 1.15f);
        if (pulse != null) StopCoroutine(pulse);
        pulse = StartCoroutine(PulseCoroutine());
    }

    private IEnumerator PulseCoroutine()
    {
        for (float time = 0f; time < PULSE_SECONDS; time += Time.deltaTime)
        {
            small.transform.localScale = size * Mathf.Lerp(PULSE_SIZE, 1f, time / PULSE_SECONDS);
            yield return null;
        }
        small.transform.localScale = size;
        pulse = null;
    }
}
