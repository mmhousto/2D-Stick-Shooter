using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The first test subject. Three phases, each a third of its health, each with more to dodge than the one before.
// The server moves it and picks the attacks. Every peer shows them and decides about its own player.
//
// It does not find its way like other enemies: it walks straight at a player, and through the pillars after a while.
// Losing all health does not remove it. It stays where it fell, and does not count as a kill, because it is not one.
public class BossSquare : NetworkBehaviour
{
    public const int PHASES = 3;
    // It is three tiles wide
    private const float HALF = 1.5f;
    private static readonly float[] SPEED = { 2.2f, 2.8f, 3.4f };
    private static readonly float[] SECONDS_BETWEEN_ATTACKS = { 2.2f, 1.7f, 1.2f };
    // The same order every time, so it can be learned
    private static readonly Attack[][] ATTACKS =
    {
        new[] { Attack.Fan, Attack.Fan, Attack.Ring },
        new[] { Attack.Charge, Attack.Fan, Attack.Ring },
        new[] { Attack.Charge, Attack.Charge, Attack.Spiral, Attack.Fan }
    };

    private const float SECONDS_AWAKE_BEFORE_FIGHTING = 2f;
    private const float SECONDS_OF_WARNING = 0.6f;
    private const int FAN_SHOTS = 5;
    private const float FAN_DEGREES = 14f;
    private const int RING_SHOTS = 18;
    private const int SPIRAL_SHOTS = 48;
    private const float SPIRAL_DEGREES = 23f;
    private const float SECONDS_BETWEEN_SPIRAL_SHOTS = 0.05f;

    private const float SECONDS_BEFORE_CHARGE = 0.9f;
    private const float CHARGE_SPEED = 24f;
    private const int CHARGE_DAMAGE = 35;
    // It aims this far past the player
    private const float CHARGE_PAST = 4f;
    private const float SECONDS_AFTER_CHARGE = 0.7f;
    // How long a pillar holds it up while it walks
    private const float SECONDS_TO_BREAK_COVER = 1.5f;

    private enum Attack { Fan, Ring, Spiral, Charge }

    public string displayName = "SUBJECT ZERO";
    [Tooltip("How it looks on the floor")]
    public Sprite fallen;
    public Shot.Look shot;
    [Tooltip("A square, stretched to show where it is going to charge")]
    public Sprite warning;

    private Health health;
    private EnemyAI enemy;
    private SpriteRenderer look;
    private Light2D glow;
    private Rect arena;
    private bool isFighting;
    private bool isBusy;
    private float heldUp;
    private bool hasFallen;

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;

    // False until its health has arrived, in coop that is when it is spawned
    private bool IsReady => !IsCoop || IsSpawned;
    public bool IsDown => IsReady && health.IsDead;
    public int Phase => Mathf.Clamp(Mathf.FloorToInt((1f - health.PartLeft) * PHASES), 0, PHASES - 1);

    private void Awake()
    {
        health = GetComponent<Health>();
        enemy = GetComponent<EnemyAI>();
        look = GetComponent<SpriteRenderer>();

        glow = gameObject.AddComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(1f, 0.25f, 0.15f);
        glow.pointLightOuterRadius = 7f;
        glow.shadowsEnabled = false;
        glow.intensity = 0.6f;
    }

    private void Start()
    {
        BossBar.Create(this, health);
    }

    // Server in coop, local in solo. The arena is where it can go.
    public void Begin(Rect room)
    {
        enemy.agent.enabled = false;
        arena = new Rect(room.xMin + HALF, room.yMin + HALF, room.width - 2f * HALF, room.height - 2f * HALF);
        isFighting = true;
        StartCoroutine(Fight());
    }

    private void Update()
    {
        if (IsDown && !hasFallen) Fall();
        if (isFighting && !isBusy && !hasFallen) Walk();
    }

    // Runs on every peer
    private void Fall()
    {
        hasFallen = true;
        isFighting = false;
        StopAllCoroutines();
        look.sprite = fallen;
        // Players walk over it
        look.sortingOrder = -1;
        glow.enabled = false;
        foreach (Collider2D part in GetComponentsInChildren<Collider2D>()) part.enabled = false;
        ObjectiveDisplay.ShowMessage($"{displayName} is down.", 5f);
    }

    private void Walk()
    {
        if (enemy.player == null) return;
        Vector2 position = transform.position;
        Vector2 way = (Vector2)enemy.player.position - position;
        if (way.magnitude < HALF) return;

        Vector2 next = Inside(position + way.normalized * SPEED[Phase] * Time.deltaTime);
        BossCover cover = CoverAt(next);
        if (cover == null)
        {
            heldUp = 0f;
            MoveTo(next);
            return;
        }
        heldUp += Time.deltaTime;
        if (heldUp >= SECONDS_TO_BREAK_COVER) Break(cover);
    }

    private IEnumerator Fight()
    {
        isBusy = true;
        yield return new WaitForSeconds(SECONDS_AWAKE_BEFORE_FIGHTING);
        isBusy = false;

        int phase = 0, next = 0;
        while (true)
        {
            yield return new WaitForSeconds(SECONDS_BETWEEN_ATTACKS[Phase]);
            if (enemy.player == null) continue;

            if (phase != Phase)
            {
                phase = Phase;
                next = 0;
            }
            Attack attack = ATTACKS[phase][next++ % ATTACKS[phase].Length];

            isBusy = true;
            if (attack == Attack.Charge)
            {
                yield return Charge();
            }
            else
            {
                Vector2 aim = enemy.player.position - transform.position;
                float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
                if (IsCoop) ShootRpc((byte)attack, angle);
                else StartCoroutine(Shoot(attack, angle));
                yield return new WaitForSeconds(SECONDS_OF_WARNING + (attack == Attack.Spiral ? SPIRAL_SHOTS * SECONDS_BETWEEN_SPIRAL_SHOTS : 0f));
            }
            isBusy = false;
        }
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void ShootRpc(byte attack, float angle)
    {
        if (!hasFallen) StartCoroutine(Shoot((Attack)attack, angle));
    }

    // Runs on every peer
    private IEnumerator Shoot(Attack attack, float angle)
    {
        for (float time = 0f; time < SECONDS_OF_WARNING; time += Time.deltaTime)
        {
            glow.intensity = Mathf.Lerp(0.6f, GameSettings.ReduceFlashes.IsOn ? 1.2f : 2.5f, time / SECONDS_OF_WARNING);
            yield return null;
        }
        glow.intensity = 0.6f;

        switch (attack)
        {
            case Attack.Fan:
                for (int i = 0; i < FAN_SHOTS; i++) FireAt(angle + (i - (FAN_SHOTS - 1) / 2f) * FAN_DEGREES);
                break;
            case Attack.Ring:
                for (int i = 0; i < RING_SHOTS; i++) FireAt(angle + i * 360f / RING_SHOTS);
                break;
            case Attack.Spiral:
                for (int i = 0; i < SPIRAL_SHOTS; i++)
                {
                    FireAt(angle + i * SPIRAL_DEGREES);
                    yield return new WaitForSeconds(SECONDS_BETWEEN_SPIRAL_SHOTS);
                }
                break;
        }
    }

    private void FireAt(float angle)
    {
        Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        Shot.Fire(shot, (Vector2)transform.position + direction * HALF, direction, false);
    }

    // Server in coop, local in solo
    private IEnumerator Charge()
    {
        Vector2 from = transform.position;
        Vector2 way = (Vector2)enemy.player.position - from;
        Vector2 to = Inside(from + way.normalized * (way.magnitude + CHARGE_PAST));
        float seconds = Vector2.Distance(from, to) / CHARGE_SPEED;
        if (IsCoop) ChargeRpc(from, to);
        else StartCoroutine(ShowCharge(from, to));

        yield return new WaitForSeconds(SECONDS_BEFORE_CHARGE);
        for (float time = 0f; time < seconds; time += Time.deltaTime)
        {
            MoveTo(Vector2.Lerp(from, to, time / seconds));
            BossCover cover = CoverAt(transform.position);
            if (cover != null) Break(cover);
            yield return null;
        }
        MoveTo(to);
        // The moment to shoot at it
        yield return new WaitForSeconds(SECONDS_AFTER_CHARGE);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void ChargeRpc(Vector2 from, Vector2 to)
    {
        if (!hasFallen) StartCoroutine(ShowCharge(from, to));
    }

    // Runs on every peer: a red path first, then whoever is on it gets hit once
    private IEnumerator ShowCharge(Vector2 from, Vector2 to)
    {
        SpriteRenderer path = new GameObject("Charge Warning").AddComponent<SpriteRenderer>();
        Vector2 way = to - from;
        path.sprite = warning;
        path.sharedMaterial = shot.material;
        path.sortingOrder = -1;
        path.transform.position = (from + to) / 2f;
        path.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
        path.transform.localScale = new Vector3(way.magnitude + 2f * HALF, 2f * HALF, 1f);
        Destroy(path.gameObject, SECONDS_BEFORE_CHARGE);
        for (float time = 0f; time < SECONDS_BEFORE_CHARGE; time += Time.deltaTime)
        {
            path.color = new Color(1f, 0.15f, 0.1f, Mathf.Lerp(0.1f, 0.45f, time / SECONDS_BEFORE_CHARGE));
            yield return null;
        }

        // Reads its real place, which arrives a little later on clients
        float seconds = way.magnitude / CHARGE_SPEED + 0.2f;
        for (float time = 0f; time < seconds; time += Time.deltaTime)
        {
            Health player = Health.Local;
            if (player != null && !player.IsDead)
            {
                Vector2 apart = player.transform.position - transform.position;
                if (Mathf.Abs(apart.x) < HALF + 0.6f && Mathf.Abs(apart.y) < HALF + 0.6f)
                {
                    player.TakeDamage(CHARGE_DAMAGE);
                    yield break;
                }
            }
            yield return null;
        }
    }

    private void Break(BossCover cover)
    {
        heldUp = 0f;
        if (IsCoop) BreakCoverRpc(cover.transform.position);
        else BossCover.BreakAt(cover.transform.position);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void BreakCoverRpc(Vector2 position)
    {
        BossCover.BreakAt(position);
    }

    private static BossCover CoverAt(Vector2 position)
    {
        foreach (BossCover cover in BossCover.All)
        {
            Vector2 apart = (Vector2)cover.Area.center - position;
            if (Mathf.Abs(apart.x) < HALF + cover.Area.size.x / 2f && Mathf.Abs(apart.y) < HALF + cover.Area.size.y / 2f) return cover;
        }
        return null;
    }

    private Vector2 Inside(Vector2 position)
    {
        return new Vector2(Mathf.Clamp(position.x, arena.xMin, arena.xMax), Mathf.Clamp(position.y, arena.yMin, arena.yMax));
    }

    private void MoveTo(Vector2 position)
    {
        transform.position = new Vector3(position.x, position.y, transform.position.z);
    }
}
