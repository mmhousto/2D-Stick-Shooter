using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

// Walks up like the others. Once it sees a player close by its fuse is lit: it charges, flashes and beeps faster and faster.
// At the end it leaps to where the player is right then, follows no more, and blows up.
// The fuse never goes out. Shot down, it blows up right there, also among its own.
// The server lights the fuse and decides when it is over, every peer shows it.
[RequireComponent(typeof(EnemyAI))]
public class BlastSquare : NetworkBehaviour
{
    public const float FUSE_SECONDS = 2.4f;
    // More than a barrel, this one comes to you
    public const int PLAYER_DAMAGE = 35;
    private const float LIGHTS_WITHIN = 6f;
    private const float SECONDS_BETWEEN_LOOKS = 0.15f;
    // In tiles per second, a player runs 5
    private const float CHARGE_SPEED = 3f;
    private const float CHARGE_ACCELERATION = 12f;
    // How much of the fuse is left when it leaps. What remains after that is the time to get away.
    private const float LEAPS_BEFORE_END = 1f;
    private const float LEAP_SECONDS = 0.45f;
    // In tiles. Lands a step in front of the player.
    private const float LEAP_REACH = 3f;
    private const float LANDS_BEFORE = 1.6f;

    private const float FIRST_BEEP_SECONDS = 0.45f;
    private const float LAST_BEEP_SECONDS = 0.07f;
    private const float FIRST_PITCH = 1f;
    private const float LAST_PITCH = 1.7f;
    private const float BEEP_VOLUME = 0.35f;
    private const float BRIGHTNESS = 1.6f;

    [Tooltip("How it looks while it flashes")]
    public Sprite lit;
    public AudioClip beep;

    private EnemyAI enemy;
    private Collider2D body;
    private SpriteRenderer look;
    private Sprite unlit;
    private AudioSource sound;
    private Light2D glow;
    private bool isLit;
    private float nextLook;
    private float walkSpeed;
    private float walkAcceleration;

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;
    private bool HasControl => !IsCoop || (IsSpawned && IsServer);

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();
        body = GetComponent<Collider2D>();
        look = GetComponent<SpriteRenderer>();
        unlit = look.sprite;

        sound = gameObject.AddComponent<AudioSource>();
        sound.playOnAwake = false;
        sound.volume = BEEP_VOLUME;
        SoundVolume.Follow(sound, GameSettings.Sfx);

        glow = gameObject.AddComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(1f, 0.16f, 0.11f);
        glow.pointLightOuterRadius = Explosion.RADIUS;
        glow.enabled = false;
    }

    // Enemies are reused, each life starts with a new fuse
    private void OnDisable()
    {
        if (isLit && enemy.agent != null)
        {
            enemy.agent.updatePosition = true;
            enemy.agent.speed = walkSpeed;
            enemy.agent.acceleration = walkAcceleration;
        }
        isLit = false;
        IsDefused = false;
        Flash(0f, false);
    }

    private void Update()
    {
        if (!HasControl || isLit || Time.time < nextLook) return;
        nextLook = Time.time + SECONDS_BETWEEN_LOOKS;
        if (!enemy.IsFollowing) return;

        // Not through a wall
        Vector2 target = enemy.player.position;
        if (Vector2.Distance(target, transform.position) > LIGHTS_WITHIN || !Shot.IsFree(transform.position, target, body)) return;

        if (IsCoop) LightFuseRpc();
        else LightFuse();
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void LightFuseRpc()
    {
        LightFuse();
    }

    private void LightFuse()
    {
        if (isLit || !gameObject.activeInHierarchy) return;
        isLit = true;
        walkSpeed = enemy.agent.speed;
        walkAcceleration = enemy.agent.acceleration;
        enemy.agent.speed = Mathf.Max(CHARGE_SPEED, walkSpeed);
        enemy.agent.acceleration = CHARGE_ACCELERATION;
        StartCoroutine(BurnDown());
    }

    // Runs on every peer
    private IEnumerator BurnDown()
    {
        float nextBeep = 0f, lightsOut = 0f;
        bool hasLeapt = false;
        for (float time = 0f; time < FUSE_SECONDS; time += Time.deltaTime)
        {
            float progress = time / FUSE_SECONDS;
            if (time >= nextBeep)
            {
                float pause = Mathf.Lerp(FIRST_BEEP_SECONDS, LAST_BEEP_SECONDS, progress);
                nextBeep = time + pause;
                lightsOut = time + pause / 2f;
                sound.pitch = Mathf.Lerp(FIRST_PITCH, LAST_PITCH, progress);
                sound.PlayOneShot(beep, SoundVolume.At(transform.position));
            }
            if (HasControl && !hasLeapt && time >= FUSE_SECONDS - LEAPS_BEFORE_END)
            {
                hasLeapt = true;
                StartCoroutine(Leap());
            }
            // Heats up evenly for people who react to flashing lights
            if (GameSettings.ReduceFlashes.IsOn) Flash(progress * 0.7f, progress > 0.5f);
            else Flash(time < lightsOut ? BRIGHTNESS : 0f, time < lightsOut);
            yield return null;
        }

        // Clients wait for the server to remove it
        Flash(GameSettings.ReduceFlashes.IsOn ? 0.7f : BRIGHTNESS, true);
        if (!HasControl) yield break;
        Vector3 position = transform.position;
        EnemyPool.instance.Release(enemy);
        BlowUp(position, LevelStats.NOBODY);
    }

    // Server in coop, local in solo, the others see it move. Runs until it blows up, so nothing else moves it anymore:
    // the agent would keep the speed of the leap and slide on.
    private IEnumerator Leap()
    {
        NavMeshAgent agent = enemy.agent;
        agent.updatePosition = false;
        agent.speed = 0f;
        agent.velocity = Vector3.zero;

        Vector3 from = transform.position, to = from;
        if (enemy.player != null && agent.isOnNavMesh)
        {
            Vector2 way = enemy.player.position - from;
            to += (Vector3)(way.normalized * Mathf.Clamp(way.magnitude - LANDS_BEFORE, 0f, LEAP_REACH));
            // Walls stop it
            if (agent.Raycast(to, out NavMeshHit wall)) to = new Vector3(wall.position.x, wall.position.y, from.z);
        }

        for (float time = 0f; ; time += Time.deltaTime)
        {
            // Fast at first, then it lands
            float left = 1f - Mathf.Clamp01(time / LEAP_SECONDS);
            transform.position = Vector3.Lerp(from, to, 1f - left * left);
            if (agent.isOnNavMesh) agent.nextPosition = transform.position;
            yield return null;
        }
    }

    private void Flash(float brightness, bool isBright)
    {
        glow.enabled = brightness > 0f;
        glow.intensity = brightness;
        look.sprite = isBright ? lit : unlit;
    }

    // Server in coop, local in solo. It can still go down after this, but quietly.
    public void Defuse() => IsDefused = true;

    public bool IsDefused { get; private set; }

    // Server in coop, local in solo. Once it is out of the way, so it does not hit itself.
    public static void BlowUp(Vector3 position, ulong by)
    {
        NetworkGameManager.Instance.Explode(position, by, PLAYER_DAMAGE);
    }
}
