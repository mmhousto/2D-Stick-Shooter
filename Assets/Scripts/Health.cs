using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Coop: the server owns every health value, clients only request damage and display the result.
// Solo: nothing is spawned on the network, so a local value is used instead.
public class Health : NetworkBehaviour
{
    private const float CONTACT_INTERVAL = 0.5f;
    // Of all the health a player can have
    private const float LEVEL_UP_HEALS = 0.1f, AFTER_GETTING_UP = 0.5f;

    // Health of the player controlled on this machine
    public static Health Local { get; private set; }

    // Every player in the game, dead ones included
    public static readonly List<Health> Players = new List<Health>();

    public NetworkVariable<int> HealthAmount = new NetworkVariable<int>();
    private NetworkVariable<int> maxHealthAmount = new NetworkVariable<int>();
    [Tooltip("Enemies have theirs in their data")]
    public int maxHealth = 100;

    private Slider healthBar;
    private RectTransform armorPart;
    private EnemyAI enemy;
    private Armor armor;
    private PlayerArmor playerArmor;
    private Shield shield;
    private PlayerManager playerManager;
    private int soloHealth;
    private readonly Dictionary<EnemyAI, float> nextContactHit = new Dictionary<EnemyAI, float>();

    public bool IsDead => CurrentHealth <= 0;
    public bool IsHurt => CurrentHealth < CurrentMaxHealth;
    public int CurrentHealth => IsSpawned ? HealthAmount.Value : soloHealth;
    public float PartLeft => CurrentMaxHealth > 0 ? Mathf.Clamp01((float)CurrentHealth / CurrentMaxHealth) : 0f;
    public int CurrentMaxHealth => IsSpawned ? maxHealthAmount.Value : maxHealth;
    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;
    private bool IsPlayer => CompareTag("Player");
    private bool IsLocal => IsCoop ? IsLocalPlayer : IsPlayer;

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();
        armor = GetComponent<Armor>();
        playerArmor = GetComponent<PlayerArmor>();
        shield = GetComponent<Shield>();
        playerManager = GetComponent<PlayerManager>();

        // Enemies and breakables carry their own world space bar. Players use the HUD bar, see SetupLocalPlayer.
        if (!IsPlayer)
        {
            healthBar = GetComponentInChildren<Slider>(true);
            if (healthBar != null) BarOutline.Draw(healthBar);
        }
    }

    private void OnEnable()
    {
        if (!IsPlayer && healthBar != null)
            healthBar.gameObject.SetActive(false);

        if (IsPlayer) Players.Add(this);
        // Enemies are reused, and can be tougher in their next life
        if (enemy != null) maxHealth = EnemyPool.Toughen(enemy.data.health, enemy.data.healthPerExtraPlayer);
        if (IsCoop) return;

        if (IsPlayer) maxHealth = RunProgress.MaxHealthOf(0, maxHealth);
        soloHealth = maxHealth;
        if (IsPlayer) SetupLocalPlayer();
        UpdateBar();
    }

    private void OnDisable()
    {
        Players.Remove(this);
        // Every peer loses it by itself. Not when the whole level goes.
        if (!IsPlayer && enemy == null && gameObject.scene.isLoaded) PlayBroken();
    }

    private void PlayBroken()
    {
        // These blow up instead
        if (TryGetComponent(out ExplosiveBarrel _) || TryGetComponent(out Car _)) return;
        string sound = TryGetComponent(out Nest _) ? "nest-dies" : name.StartsWith("Laser Emitter") ? "armor-breaks" : "crate-breaks";
        Sounds.Play(sound, transform.position, 0.7f);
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
        if (current < previous && enemy != null)
        {
            enemy.Flash();
            DamageNumbers.Show(enemy, previous - current);
        }
        if (current > previous && previous > 0 && enemy != null) DamageNumbers.ShowHealed(enemy, current - previous);
        // Lower when somebody goes down
        if (current < previous && IsPlayer) Sounds.Play("hurt", transform.position, current > 0 ? 0.5f : 0.8f, current > 0 ? 1f : 0.7f);
        if (current <= 0 && previous > 0 && IsPlayer) Sounds.Play("down", transform.position, 0.7f);
        if (current < previous && IsPlayer && this == Local)
        {
            Achievements.Hurt();
            Juice.Shake(current > 0 ? 0.4f : 0.8f);
            Juice.Pause(current > 0 ? 0.03f : 0.12f);
            if (current <= 0) Achievements.Add("it-happens");
        }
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

    // Also when the armor changed
    public void UpdateBar()
    {
        // Remote players have no bar on this machine, so they can never move the local HUD
        if (healthBar == null) return;

        int armorLeft = playerArmor != null ? playerArmor.Amount : 0;
        healthBar.maxValue = CurrentMaxHealth;
        healthBar.value = CurrentHealth;
        if (IsPlayer) ShowArmor(armorLeft);

        if (!IsPlayer)
            healthBar.gameObject.SetActive(CurrentHealth > 0 && CurrentHealth < CurrentMaxHealth);
    }

    // Lies over the health, and covers all of the bar when it is full
    private void ShowArmor(int armorLeft)
    {
        if (armorPart == null)
        {
            if (armorLeft == 0) return;
            armorPart = Instantiate(healthBar.fillRect, healthBar.fillRect.parent);
            armorPart.name = "Armor";
            armorPart.GetComponent<Image>().color = PlayerArmor.COLOR;
        }
        armorPart.gameObject.SetActive(armorLeft > 0);
        armorPart.anchorMin = Vector2.zero;
        armorPart.anchorMax = new Vector2((float)armorLeft / PlayerArmor.MOST, 1f);
    }

    // For what the local player does or notices. Call once per hit, on the machine that detected it.
    public void TakeDamage(int damage) => TakeShot(damage, WeaponSpecial.None);

    // For what an enemy does to the local player. The enemy is healed by as much as it really took.
    public void TakeDamageFrom(Health attacker, int damage)
    {
        if (!IsCoop) TakeDamageFrom(attacker, damage, 0);
        else if (!IsSpawned || CurrentHealth <= 0) return;
        // May have been killed in this very moment
        else if (attacker != null && attacker.IsSpawned) TakeDamageFromRpc(attacker, damage);
        else TakeDamage(damage);
    }

    // Everybody only for themselves, so nobody can heal an enemy with the health of somebody else
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void TakeDamageFromRpc(NetworkBehaviourReference attacker, int damage)
    {
        attacker.TryGet(out Health found);
        TakeDamageFrom(found, damage, OwnerClientId);
    }

    // Server in coop, local in solo. Armor counts too, and what is more than the player had left does not.
    public void TakeDamageFrom(Health attacker, int damage, ulong by)
    {
        int before = LeftWithArmor;
        TakeDamage(damage, by);
        if (attacker != null) attacker.HealFromHit(before - LeftWithArmor);
    }

    private int LeftWithArmor => CurrentHealth + (playerArmor != null ? playerArmor.Amount : 0);

    // Server in coop, local in solo. Never more than it started with, and it brings nobody back. Plates and shields stay broken.
    private void HealFromHit(int amount)
    {
        if (enemy == null || amount <= 0 || IsDead) return;
        int most = TryGetComponent(out BossSquare boss) ? boss.MostHealthInPhase : CurrentMaxHealth;
        int healed = Mathf.Min(most, CurrentHealth + amount);
        if (healed > CurrentHealth) SetHealth(healed);
    }

    // Like TakeDamage, with what the weapon can do besides that
    public void TakeShot(int damage, WeaponSpecial special)
    {
        if (IsShielded)
        {
            shield.Pulse();
            return;
        }
        if (!IsCoop) TakeShot(damage, special, 0);
        else if (IsSpawned && CurrentHealth > 0) TakeDamageRpc(damage, (byte)special);
    }

    // The kill belongs to whoever sent this, nobody can report one for somebody else
    [Rpc(SendTo.Server)]
    private void TakeDamageRpc(int damage, byte special, RpcParams rpcParams = default)
    {
        if (!IsShielded) TakeShot(damage, (WeaponSpecial)special, rpcParams.Receive.SenderClientId);
    }

    // Server in coop, local in solo. It knows who has a legendary weapon, whatever the other machine says.
    private void TakeShot(int damage, WeaponSpecial special, ulong by)
    {
        EndlessDirector director = EndlessDirector.Instance;
        if (enemy == null || director == null || !director.HasSpecial(by, special)) special = WeaponSpecial.None;
        bool wasAlive = CurrentHealth > 0;
        bool burns = special == WeaponSpecial.Burns;
        TakeDamage(damage, by, !burns);
        if (!wasAlive || special == WeaponSpecial.None) return;

        if (CurrentHealth <= 0) director.RewardKill(by, special);
        else if (burns && Burning.Light(this, by, true) && IsCoop) BurnRpc();
    }

    [Rpc(SendTo.NotServer, InvokePermission = RpcInvokePermission.Server)]
    private void BurnRpc()
    {
        Burning.Light(this, 0, false);
    }

    private bool IsShielded => shield != null && shield.IsUp;

    // Server in coop, local in solo. By is the player who gets the kill, or LevelStats.NOBODY.
    public void TakeDamage(int damage, ulong by, bool pushesBack = true)
    {
        if (IsCoop && !(IsSpawned && IsServer)) return;
        if (damage <= 0 || CurrentHealth <= 0) return;
        if ((shield != null && shield.Soak(damage)) || SoakedByArmor(damage, pushesBack)) return;
        if (playerArmor != null) damage = playerArmor.Soak(damage);
        if (damage == 0) return;

        int previous = CurrentHealth;
        int left = Mathf.Max(0, previous - damage);
        if (IsCoop) HealthAmount.Value = left;
        else soloHealth = left;
        if (enemy != null) React(pushesBack);
        // The network value tells about it by itself
        if (!IsCoop) OnHealthChanged(previous, left);
        if (left == 0) Die(by);
    }

    // Server in coop, local in solo
    private bool SoakedByArmor(int damage, bool pushesBack)
    {
        if (armor == null || !armor.Soak(damage)) return false;
        React(pushesBack);
        return true;
    }

    // Both make it notice where the shot came from
    private void React(bool pushesBack)
    {
        if (pushesBack) enemy.Knockback();
        else enemy.Alert();
    }

    // Server in coop, local in solo
    private void Die(ulong by)
    {
        if (TryGetComponent(out BossSquare boss))
        {
            // Stays where it fell. The first time that is no kill, see BossSquare.
            if (boss.isFinal) NetworkGameManager.Instance.CountKill(by);
            NetworkGameManager.Instance.AwardXP(enemy.data.xp);
            EnemyPool.instance.Retire(enemy);
        }
        else if (enemy != null)
        {
            Vector3 position = transform.position;
            bool blowsUp = TryGetComponent(out BlastSquare _);
            NetworkGameManager.Instance.CountKill(by);
            // Read before it goes back to its pool, that resets it
            bool givesXP = enemy.GivesXP;
            if (givesXP)
            {
                NetworkGameManager.Instance.AwardXP(enemy.data.xp);
                if (EndlessDirector.Instance != null) EndlessDirector.Instance.DropScrap(position, enemy.data.xp);
            }
            EnemyPool.instance.Release(enemy);
            if (TryGetComponent(out SplitOnDeath split)) split.Split(position, givesXP);
            if (blowsUp) BlastSquare.BlowUp(position, by);
        }
        else if (IsPlayer)
        {
            // Kept for respawning, the health reaching 0 already disabled it (see OnHealthChanged)
            NetworkGameManager.Instance.CountDeath(IsCoop ? OwnerClientId : 0);
            NetworkGameManager.Instance.CheckGameOver();
        }
        else if (TryGetComponent(out Car car))
        {
            // Burns first, and the wreck stays
            car.CatchFire(by);
        }
        else
        {
            if (TryGetComponent(out ExplosiveBarrel barrel)) barrel.Explode(by);
            if (TryGetComponent(out Nest _)) NetworkGameManager.Instance.AwardXP(Nest.XP);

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
        // Not when only the small one on top of it is gone
        if (collision.collider.TryGetComponent(out EnemyAI attacker)) nextContactHit.Remove(attacker);
    }

    private void ContactDamage(Collision2D collision)
    {
        if (!IsPlayer || !IsLocal || !collision.collider.CompareTag("Enemy")) return;
        // Also touching the small one on top of an enemy
        EnemyAI attacker = collision.collider.GetComponentInParent<EnemyAI>();
        if (attacker == null || (nextContactHit.TryGetValue(attacker, out float nextHit) && Time.time < nextHit)) return;

        nextContactHit[attacker] = Time.time + CONTACT_INTERVAL;
        TakeDamageFrom(attacker.GetComponent<Health>(), attacker.data.contactDamage);
    }

    // Server only in coop. Brings a dead player back where they died.
    public void GetFullHP() => SetHealth(CurrentMaxHealth);

    // Server only in coop, for a new level. Whoever is down gets up again, but with more than that: they would be down at once.
    public void HealForLevelUp()
    {
        float part = IsDead ? AFTER_GETTING_UP : LEVEL_UP_HEALS;
        SetHealth(Mathf.Min(CurrentMaxHealth, CurrentHealth + Mathf.CeilToInt(CurrentMaxHealth * part)));
    }

    // Only solo, for a run that goes on
    public void Restore(int health) => SetHealth(Mathf.Clamp(health, 1, CurrentMaxHealth));

    private void SetHealth(int now)
    {
        if (!IsCoop)
        {
            int previous = soloHealth;
            soloHealth = now;
            OnHealthChanged(previous, soloHealth);
        }
        else if (IsServer)
        {
            HealthAmount.Value = now;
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
        if (!IsCoop) RaiseMaxHealth();
        else if (IsSpawned) IncreaseMaxHPRpc();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void IncreaseMaxHPRpc()
    {
        // Costs a point there, see EndlessDirector.Buy
        if (EndlessDirector.Instance == null) RaiseMaxHealth();
    }

    // Server in coop, local in solo. Also heals, but brings nobody back.
    public void RaiseMaxHealth()
    {
        if (IsDead) return;
        int raised = CurrentMaxHealth + (int)(CurrentMaxHealth * 0.1f);
        if (IsCoop) maxHealthAmount.Value = raised;
        else maxHealth = raised;
        RunProgress.SetMaxHealth(IsCoop ? OwnerClientId : 0, raised);
        GetFullHP();
    }
}
