using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Coop: the server owns every health value, clients only request damage and display the result.
// Solo: nothing is spawned on the network, so a local value is used instead.
public class Health : NetworkBehaviour
{
    private const float CONTACT_INTERVAL = 0.5f;

    // Health of the player controlled on this machine
    public static Health Local { get; private set; }

    // Every player in the game, dead ones included
    public static readonly List<Health> Players = new List<Health>();

    public NetworkVariable<int> HealthAmount = new NetworkVariable<int>();
    private NetworkVariable<int> maxHealthAmount = new NetworkVariable<int>();
    public int maxHealth = 100;

    private Slider healthBar;
    private EnemyAI enemy;
    private Armor armor;
    private PlayerManager playerManager;
    private int soloHealth;
    private readonly Dictionary<Collider2D, float> nextContactHit = new Dictionary<Collider2D, float>();

    public bool IsDead => CurrentHealth <= 0;
    public bool IsHurt => CurrentHealth < CurrentMaxHealth;
    public int CurrentHealth => IsSpawned ? HealthAmount.Value : soloHealth;
    private int CurrentMaxHealth => IsSpawned ? maxHealthAmount.Value : maxHealth;
    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;
    private bool IsPlayer => CompareTag("Player");
    private bool IsLocal => IsCoop ? IsLocalPlayer : IsPlayer;

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();
        armor = GetComponent<Armor>();
        playerManager = GetComponent<PlayerManager>();

        // Enemies and breakables carry their own world space bar. Players use the HUD bar, see SetupLocalPlayer.
        if (!IsPlayer)
            healthBar = GetComponentInChildren<Slider>(true);
    }

    private void OnEnable()
    {
        if (!IsPlayer && healthBar != null)
            healthBar.gameObject.SetActive(false);

        if (IsPlayer) Players.Add(this);
        if (IsCoop) return;

        if (IsPlayer) maxHealth = RunProgress.MaxHealthOf(0, maxHealth);
        soloHealth = maxHealth;
        if (IsPlayer) SetupLocalPlayer();
        UpdateBar();
    }

    private void OnDisable()
    {
        Players.Remove(this);
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            maxHealthAmount.Value = IsPlayer ? RunProgress.MaxHealthOf(OwnerClientId, maxHealth) : maxHealth;
            HealthAmount.Value = maxHealthAmount.Value;
        }

        HealthAmount.OnValueChanged += OnHealthChanged;
        maxHealthAmount.OnValueChanged += OnMaxHealthChanged;

        if (IsPlayer && IsLocalPlayer) SetupLocalPlayer();
        UpdateBar();
    }

    public override void OnNetworkDespawn()
    {
        HealthAmount.OnValueChanged -= OnHealthChanged;
        maxHealthAmount.OnValueChanged -= OnMaxHealthChanged;

        if (Local == this)
        {
            if (healthBar != null) healthBar.value = 0;
            Local = null;
        }
    }

    private void SetupLocalPlayer()
    {
        Local = this;
        GameObject bar = GameObject.FindWithTag("Health");
        if (bar != null) healthBar = bar.GetComponent<Slider>();
    }

    private void OnHealthChanged(int previous, int current)
    {
        if (current < previous && enemy != null) enemy.Flash();
        if (playerManager != null)
        {
            playerManager.SetAlive(current > 0);
            if (current <= 0) nextContactHit.Clear();
        }
        UpdateBar();
    }

    private void OnMaxHealthChanged(int previous, int current)
    {
        UpdateBar();
    }

    private void UpdateBar()
    {
        // Remote players have no bar on this machine, so they can never move the local HUD
        if (healthBar == null) return;

        healthBar.maxValue = CurrentMaxHealth;
        healthBar.value = CurrentHealth;

        if (!IsPlayer)
            healthBar.gameObject.SetActive(CurrentHealth > 0 && CurrentHealth < CurrentMaxHealth);
    }

    // Call once per hit, on the machine that detected it
    public void TakeDamage(int damage)
    {
        if (IsCoop)
        {
            if (IsSpawned && CurrentHealth > 0) TakeDamageRpc(damage);
            return;
        }

        if (soloHealth <= 0 || SoakedByArmor(damage)) return;
        int previous = soloHealth;
        soloHealth = Mathf.Max(0, soloHealth - damage);
        if (enemy != null) enemy.Knockback();
        OnHealthChanged(previous, soloHealth);
        if (soloHealth == 0) Die();
    }

    [Rpc(SendTo.Server)]
    private void TakeDamageRpc(int damage)
    {
        if (damage <= 0 || HealthAmount.Value <= 0 || SoakedByArmor(damage)) return;

        HealthAmount.Value = Mathf.Max(0, HealthAmount.Value - damage);
        if (enemy != null) enemy.Knockback();
        if (HealthAmount.Value == 0) Die();
    }

    // Server in coop, local in solo
    private bool SoakedByArmor(int damage)
    {
        if (armor == null || !armor.Soak(damage)) return false;
        enemy.Knockback();
        return true;
    }

    // Server in coop, local in solo
    private void Die()
    {
        if (enemy != null)
        {
            Vector3 position = transform.position;
            NetworkGameManager.Instance.CountKill();
            NetworkGameManager.Instance.AwardXP(enemy.xp);
            EnemyPool.instance.Release(enemy);
            if (TryGetComponent(out SplitOnDeath split)) split.Split(position);
        }
        else if (IsPlayer)
        {
            // Kept for respawning, the health reaching 0 already disabled it (see OnHealthChanged)
            NetworkGameManager.Instance.CountDeath();
            NetworkGameManager.Instance.CheckGameOver();
        }
        else
        {
            if (TryGetComponent(out ExplosiveBarrel barrel)) barrel.Explode();

            if (IsSpawned) NetworkObject.Despawn(true);
            else Destroy(gameObject);
            LevelNavMesh.Rebuild();
        }
    }

    // Each player detects enemy contact on their own machine
    private void OnCollisionEnter2D(Collision2D collision)
    {
        ContactDamage(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ContactDamage(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        nextContactHit.Remove(collision.collider);
    }

    private void ContactDamage(Collision2D collision)
    {
        if (!IsPlayer || !IsLocal || !collision.gameObject.TryGetComponent(out EnemyAI attacker)) return;
        if (nextContactHit.TryGetValue(collision.collider, out float nextHit) && Time.time < nextHit) return;

        nextContactHit[collision.collider] = Time.time + CONTACT_INTERVAL;
        TakeDamage(attacker.contactDamage);
    }

    // Server only in coop. Brings a dead player back where they died.
    public void GetFullHP()
    {
        if (!IsCoop)
        {
            int previous = soloHealth;
            soloHealth = maxHealth;
            OnHealthChanged(previous, soloHealth);
        }
        else if (IsServer)
        {
            HealthAmount.Value = maxHealthAmount.Value;
        }
    }

    // Hooked to the upgrade menu, whose buttons reference the disabled scene player
    public void IncreaseMaxHP()
    {
        if (Local != null) Local.ApplyMaxHPUpgrade();
        UpgradeManager.UpgradeChosen();
    }

    private void ApplyMaxHPUpgrade()
    {
        if (IsCoop)
        {
            if (IsSpawned) IncreaseMaxHPRpc();
            return;
        }

        maxHealth += (int)(maxHealth * 0.1f);
        RunProgress.SetMaxHealth(0, maxHealth);
        GetFullHP();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void IncreaseMaxHPRpc()
    {
        if (HealthAmount.Value <= 0) return;
        maxHealthAmount.Value += (int)(maxHealthAmount.Value * 0.1f);
        RunProgress.SetMaxHealth(OwnerClientId, maxHealthAmount.Value);
        HealthAmount.Value = maxHealthAmount.Value;
    }
}
