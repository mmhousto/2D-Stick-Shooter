using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The first test subject. Its phases are equal parts of its health, each with more to dodge than the one before.
// Three of them in the Cure Facility. In the Government Lab it is back, bigger: five phases, and the first is the last one from then.
// The server moves it and picks the attacks. Every peer shows them and decides about its own player.
//
// It does not find its way like other enemies: it walks straight at a player, and through the pillars after a while.
// The first time, losing all health does not remove it. It stays where it fell, and does not count as a kill, because it is not one.
public class BossSquare : NetworkBehaviour
{
    // The same order of attacks every time, so it can be learned
    private class Stage
    {
        public readonly float Speed, SecondsBetweenAttacks;
        public readonly Attack[] Attacks;
        // Shown when it begins
        public string Tip;
        // The arena puts up new pillars
        public bool HasNewCover;

        public Stage(float speed, float secondsBetweenAttacks, params Attack[] attacks)
        {
            Speed = speed;
            SecondsBetweenAttacks = secondsBetweenAttacks;
            Attacks = attacks;
        }
    }

    private static readonly Stage[] FIRST_FIGHT =
    {
        new Stage(2.2f, 2.2f, Attack.Fan, Attack.Fan, Attack.Ring),
        new Stage(2.8f, 1.7f, Attack.Charge, Attack.Fan, Attack.Ring),
        new Stage(3.4f, 1.2f, Attack.Charge, Attack.Charge, Attack.Spiral, Attack.Fan)
    };
    private static readonly Stage[] FINAL_FIGHT =
    {
        new Stage(3.4f, 1.2f, Attack.Charge, Attack.Charge, Attack.Spiral, Attack.Fan),
        new Stage(2.6f, 1.6f, Attack.Leap, Attack.Fan, Attack.Leap, Attack.Ring) { Tip = "It learned to jump. Get off the red square, then jump over the wave." },
        new Stage(2.6f, 1.5f, Attack.Beams, Attack.Leap, Attack.Fan) { Tip = "The beams stay low. Jump over them, or get behind a pillar.", HasNewCover = true },
        new Stage(3f, 1.4f, Attack.Rain, Attack.Charge, Attack.Beams, Attack.Rain, Attack.Leap) { Tip = "It tears open the gas lines. Get out of the red circles." },
        new Stage(3.6f, 1f, Attack.Leap, Attack.Rain, Attack.Charge, Attack.Spiral, Attack.Beams) { Tip = "It is changing. One side is not enough for it anymore.", HasNewCover = true }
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

    private const float SECONDS_IN_THE_AIR = 1.1f;
    private const float SECONDS_AFTER_LEAP = 0.9f;
    private const int LEAP_DAMAGE = 40;
    // A square that runs away from where it landed
    private const float WAVE_SPEED = 8f;
    private const float WAVE_REACH = 17f;
    private const float WAVE_WIDTH = 0.5f;
    private const int WAVE_DAMAGE = 15;

    private const int BEAMS = 4;
    private const float BEAM_REACH = 45f;
    private const float BEAM_WIDTH = 0.7f;
    private const float SECONDS_BEFORE_BEAMS = 1f;
    private const float SECONDS_OF_BEAMS = 4.5f;
    // Slow enough to walk along with them, close to it
    private const float BEAM_DEGREES_PER_SECOND = 24f;
    private const float SECONDS_BETWEEN_BEAM_HITS = 0.6f;
    private const int BEAM_DAMAGE = 12;

    // One below every player, and these somewhere
    private const int RAIN = 6;
    private const float SECONDS_BEFORE_RAIN = 1.2f;
    private const int RAIN_DAMAGE = 25;

    // The second time it does not stay on the floor
    private const float SECONDS_BEFORE_THE_END = 1.6f;
    private const int LAST_EXPLOSIONS = 6;

    private enum Attack { Fan, Ring, Spiral, Charge, Leap, Beams, Rain }

    public string displayName = "SUBJECT ZERO";
    [Tooltip("The one in the Government Lab: bigger, more phases, and dead when it is down")]
    public bool isFinal;
    [Tooltip("How it looks on the floor")]
    public Sprite fallen;
    public Shot.Look shot;
    [Tooltip("A square, stretched to show where it is going to charge")]
    public Sprite warning;
    [Header("Only the final one")]
    [Tooltip("How it looks in its last phase")]
    public Sprite changed;
    [Tooltip("What is left of it")]
    public Sprite remains;
    [Tooltip("A circle as big as an explosion")]
    public Sprite target;

    private Health health;
    private EnemyAI enemy;
    private SpriteRenderer look;
    private Light2D glow;
    private Rect arena;
    private bool isFighting;
    private bool isBusy;
    private float heldUp;
    private bool hasFallen;
    private int shownPhase;
    // What its attacks draw. Gone with it.
    private readonly List<GameObject> marks = new List<GameObject>();

    private Stage[] Stages => isFinal ? FINAL_FIGHT : FIRST_FIGHT;
    private float Half => isFinal ? 2f : 1.5f;
    public int Phases => Stages.Length;
    public static int PhasesOf(bool isFinal) => (isFinal ? FINAL_FIGHT : FIRST_FIGHT).Length;

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;

    // False until its health has arrived, in coop that is when it is spawned
    private bool IsReady => !IsCoop || IsSpawned;
    public bool IsDown => IsReady && health.IsDead;
    public int Phase => Mathf.Clamp(Mathf.FloorToInt((1f - health.PartLeft) * Phases), 0, Phases - 1);

    // It heals when it hurts players, but never back into the phase before: that would show the change twice
    public int MostHealthInPhase => Phase == 0 ? health.CurrentMaxHealth : Mathf.FloorToInt(health.CurrentMaxHealth * (1f - (float)Phase / Phases)) - 1;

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
        Sounds.PlayHere("boss-wakes");
        Juice.Shake(0.7f);
    }

    // Server in coop, local in solo. The arena is where it can go.
    public void Begin(Rect room)
    {
        enemy.agent.enabled = false;
        arena = new Rect(room.xMin + Half, room.yMin + Half, room.width - 2f * Half, room.height - 2f * Half);
        isFighting = true;
        StartCoroutine(Fight());
    }

    private void Update()
    {
        if (IsDown && !hasFallen) Fall();
        if (IsReady && !hasFallen && Phase != shownPhase) ShowPhase();
        if (isFighting && !isBusy && !hasFallen) Walk();
    }

    // Runs on every peer
    private void ShowPhase()
    {
        shownPhase = Phase;
        Stage stage = Stages[shownPhase];
        Sounds.PlayHere("boss-wakes", 1f, 0.9f);
        Juice.Shake(0.7f);
        if (stage.Tip != null) ObjectiveDisplay.ShowMessage(stage.Tip, 5f);
        if (stage.HasNewCover) BossCover.RiseAll(transform.position, Half);
        if (shownPhase == Phases - 1 && changed != null) look.sprite = changed;
    }

    // Runs on every peer
    private void Fall()
    {
        hasFallen = true;
        isFighting = false;
        Sounds.PlayHere("boss-falls");
        Juice.Shake(1f);
        Juice.Pause(0.15f);
        Achievements.Add("boss-buster");
        PlayerAvatar.CheerAll();
        StopAllCoroutines();
        foreach (GameObject mark in marks) Destroy(mark);
        marks.Clear();
        // It may have been in the air
        transform.localScale = Vector3.one;
        look.sprite = fallen;
        // Players walk over it
        look.sortingOrder = -1;
        glow.enabled = false;
        foreach (Collider2D part in GetComponentsInChildren<Collider2D>()) part.enabled = false;
        ObjectiveDisplay.ShowMessage($"{displayName} is down.", 5f);
        if (isFinal) StartCoroutine(ComeApart());
    }

    // This time for good. Only to look at, whoever came with it goes on.
    private IEnumerator ComeApart()
    {
        yield return new WaitForSeconds(SECONDS_BEFORE_THE_END);
        for (int i = 0; i < LAST_EXPLOSIONS; i++)
        {
            float angle = i * 2.4f;
            NetworkGameManager.Instance.ShowExplosion(transform.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * (Half * 0.7f));
            if (i == LAST_EXPLOSIONS - 2) look.sprite = remains;
            yield return new WaitForSeconds(0.35f);
        }
        ObjectiveDisplay.ShowMessage($"{displayName} is gone.", 5f);
    }

    private void Walk()
    {
        if (enemy.player == null) return;
        Vector2 position = transform.position;
        Vector2 way = (Vector2)enemy.player.position - position;
        if (way.magnitude < Half) return;

        Vector2 next = Inside(position + way.normalized * Stages[Phase].Speed * Time.deltaTime);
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
            yield return new WaitForSeconds(Stages[Phase].SecondsBetweenAttacks);
            if (enemy.player == null) continue;

            if (phase != Phase)
            {
                phase = Phase;
                next = 0;
            }
            Attack attack = Stages[phase].Attacks[next++ % Stages[phase].Attacks.Length];

            isBusy = true;
            if (attack == Attack.Charge)
            {
                yield return Charge();
            }
            else if (attack == Attack.Leap)
            {
                yield return Leap();
            }
            else if (attack == Attack.Rain)
            {
                // Goes on while they fall
                StartCoroutine(Rain());
                yield return new WaitForSeconds(SECONDS_OF_WARNING);
            }
            else
            {
                Vector2 aim = enemy.player.position - transform.position;
                float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
                if (IsCoop) ShootRpc((byte)attack, angle);
                else StartCoroutine(Shoot(attack, angle));
                yield return new WaitForSeconds(LengthOf(attack));
            }
            isBusy = false;
        }
    }

    private static float LengthOf(Attack attack)
    {
        switch (attack)
        {
            case Attack.Spiral: return SECONDS_OF_WARNING + SPIRAL_SHOTS * SECONDS_BETWEEN_SPIRAL_SHOTS;
            case Attack.Beams: return SECONDS_BEFORE_BEAMS + SECONDS_OF_BEAMS;
            default: return SECONDS_OF_WARNING;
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
        if (attack == Attack.Beams)
        {
            yield return ShowBeams(angle);
            yield break;
        }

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
        Sounds.Play("boss-shot", transform.position, 0.6f);
        Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        Shot.Fire(shot, (Vector2)transform.position + direction * Half, direction, false, null, health);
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
        Sounds.Play("boss-charge", from);
        SpriteRenderer path = new GameObject("Charge Warning").AddComponent<SpriteRenderer>();
        Vector2 way = to - from;
        path.sprite = warning;
        path.sharedMaterial = shot.material;
        path.sortingOrder = -1;
        path.transform.position = (from + to) / 2f;
        path.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
        path.transform.localScale = new Vector3(way.magnitude + 2f * Half, 2f * Half, 1f);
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
                if (Mathf.Abs(apart.x) < Half + 0.6f && Mathf.Abs(apart.y) < Half + 0.6f)
                {
                    player.TakeDamageFrom(health, CHARGE_DAMAGE);
                    yield break;
                }
            }
            yield return null;
        }
    }

    // Server in coop, local in solo
    private IEnumerator Leap()
    {
        Vector2 from = transform.position, to = Inside(enemy.player.position);
        if (IsCoop) LeapRpc(from, to);
        else StartCoroutine(ShowLeap(from, to));

        for (float time = 0f; time < SECONDS_IN_THE_AIR; time += Time.deltaTime)
        {
            MoveTo(Vector2.Lerp(from, to, time / SECONDS_IN_THE_AIR));
            yield return null;
        }
        MoveTo(to);
        // Breaking one takes it off the list
        foreach (BossCover cover in BossCover.All.ToArray())
            if (Touches(cover, to)) Break(cover);
        // The moment to shoot at it
        yield return new WaitForSeconds(SECONDS_AFTER_LEAP);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void LeapRpc(Vector2 from, Vector2 to)
    {
        if (!hasFallen) StartCoroutine(ShowLeap(from, to));
    }

    // Runs on every peer: the square it lands on, then the wave
    private IEnumerator ShowLeap(Vector2 from, Vector2 to)
    {
        Sounds.Play("boss-leap", from, 0.8f);
        SpriteRenderer landing = Mark(warning, -1);
        landing.transform.position = to;
        landing.transform.localScale = new Vector3(2f * Half, 2f * Half, 1f);
        // Nothing touches it up there
        Collider2D body = GetComponent<Collider2D>();
        body.enabled = false;
        int order = look.sortingOrder;
        look.sortingOrder = order + 6;
        for (float time = 0f; time < SECONDS_IN_THE_AIR; time += Time.deltaTime)
        {
            float part = time / SECONDS_IN_THE_AIR;
            transform.localScale = Vector3.one * (1f + 0.6f * Mathf.Sin(part * Mathf.PI));
            landing.color = new Color(1f, 0.15f, 0.1f, Mathf.Lerp(0.12f, 0.5f, part));
            yield return null;
        }
        transform.localScale = Vector3.one;
        look.sortingOrder = order;
        body.enabled = true;
        Erase(landing);
        Sounds.Play("boss-lands", to);
        Juice.ShakeAt(to, 0.8f);

        Health player = Health.Local;
        bool isHit = player != null && !player.IsDead && SquareDistance(player, to) < Half + 0.4f;
        if (isHit) player.TakeDamageFrom(health, LEAP_DAMAGE);

        SpriteRenderer[] sides = new SpriteRenderer[4];
        for (int i = 0; i < sides.Length; i++) sides[i] = Mark(warning, -1);
        for (float reach = Half; reach < WAVE_REACH; reach += WAVE_SPEED * Time.deltaTime)
        {
            for (int i = 0; i < sides.Length; i++)
            {
                bool isUpright = i < 2;
                float side = i % 2 == 0 ? reach : -reach;
                sides[i].transform.position = to + (isUpright ? new Vector2(side, 0f) : new Vector2(0f, side));
                sides[i].transform.localScale = isUpright ? new Vector3(WAVE_WIDTH, 2f * reach + WAVE_WIDTH, 1f) : new Vector3(2f * reach + WAVE_WIDTH, WAVE_WIDTH, 1f);
                sides[i].color = new Color(1f, 0.45f, 0.2f, Mathf.Lerp(0.75f, 0.15f, reach / WAVE_REACH));
            }
            // Once is enough, landing on somebody counts
            player = Health.Local;
            if (!isHit && player != null && !player.IsDead && Mathf.Abs(SquareDistance(player, to) - reach) < 0.5f && !IsJumping(player) && Shot.IsFree(to, player.transform.position))
            {
                isHit = true;
                player.TakeDamageFrom(health, WAVE_DAMAGE);
            }
            yield return null;
        }
        foreach (SpriteRenderer side in sides) Erase(side);
    }

    private static float SquareDistance(Health player, Vector2 from)
    {
        Vector2 apart = (Vector2)player.transform.position - from;
        return Mathf.Max(Mathf.Abs(apart.x), Mathf.Abs(apart.y));
    }

    private static bool IsJumping(Health player) => player.TryGetComponent(out PlayerMovement movement) && movement.IsInTheAir;

    // Runs on every peer: thin lines first, then they turn like the hands of a clock, the other way around
    private IEnumerator ShowBeams(float angle)
    {
        SpriteRenderer[] beams = new SpriteRenderer[BEAMS];
        for (int i = 0; i < BEAMS; i++) beams[i] = Mark(warning, 1);
        Sounds.Play("boss-beams-charge", transform.position, 0.8f);
        SoundLoop humming = SoundLoop.On(this, "boss-beams", 0.6f, 28f);
        humming.IsOn = false;
        // Also gone when it falls while they are on
        marks.Add(humming.gameObject);
        float nextHit = 0f;
        for (float time = -SECONDS_BEFORE_BEAMS; time < SECONDS_OF_BEAMS; time += Time.deltaTime)
        {
            bool isOn = time >= 0f;
            humming.IsOn = isOn;
            Health player = Health.Local;
            Vector2 center = transform.position;
            for (int i = 0; i < BEAMS; i++)
            {
                float turned = (angle + 45f + i * 360f / BEAMS + Mathf.Max(0f, time) * BEAM_DEGREES_PER_SECOND) * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Cos(turned), Mathf.Sin(turned));
                float length = Shot.Reach(center, direction, BEAM_REACH);
                Transform place = beams[i].transform;
                place.position = center + direction * (length / 2f);
                place.rotation = Quaternion.Euler(0f, 0f, turned * Mathf.Rad2Deg);
                place.localScale = new Vector3(length, isOn ? BEAM_WIDTH : 0.12f, 1f);
                beams[i].color = isOn ? new Color(1f, 0.3f, 0.15f, 0.8f) : new Color(1f, 0.15f, 0.1f, 0.45f);

                if (!isOn || time < nextHit || player == null || player.IsDead || IsJumping(player)) continue;
                Vector2 apart = (Vector2)player.transform.position - center;
                float along = Vector2.Dot(apart, direction);
                if (along < 0f || along > length || (apart - direction * along).magnitude > BEAM_WIDTH / 2f + 0.4f) continue;
                nextHit = time + SECONDS_BETWEEN_BEAM_HITS;
                player.TakeDamageFrom(health, BEAM_DAMAGE);
            }
            yield return null;
        }
        foreach (SpriteRenderer beam in beams) Erase(beam);
        marks.Remove(humming.gameObject);
        Destroy(humming.gameObject);
    }

    // Server in coop, local in solo
    private IEnumerator Rain()
    {
        List<Vector2> places = new List<Vector2>();
        foreach (Health player in Health.Players)
            if (!player.IsDead) places.Add(Inside(player.transform.position));
        for (int i = 0; i < RAIN; i++) places.Add(new Vector2(Random.Range(arena.xMin, arena.xMax), Random.Range(arena.yMin, arena.yMax)));
        if (IsCoop) RainRpc(places.ToArray());
        else StartCoroutine(ShowRain(places.ToArray()));

        yield return new WaitForSeconds(SECONDS_BEFORE_RAIN);
        foreach (Vector2 place in places) NetworkGameManager.Instance.Explode(place, LevelStats.NOBODY, RAIN_DAMAGE, health);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void RainRpc(Vector2[] places)
    {
        if (!hasFallen) StartCoroutine(ShowRain(places));
    }

    // Runs on every peer
    private IEnumerator ShowRain(Vector2[] places)
    {
        // Everywhere at once. Rises until they explode.
        Sounds.PlayHere("boss-rain", 0.8f);
        SpriteRenderer[] circles = new SpriteRenderer[places.Length];
        for (int i = 0; i < places.Length; i++)
        {
            circles[i] = Mark(target, -1);
            circles[i].transform.position = places[i];
        }
        for (float time = 0f; time < SECONDS_BEFORE_RAIN; time += Time.deltaTime)
        {
            foreach (SpriteRenderer circle in circles) circle.color = new Color(1f, 0.15f, 0.1f, Mathf.Lerp(0.15f, 0.6f, time / SECONDS_BEFORE_RAIN));
            yield return null;
        }
        foreach (SpriteRenderer circle in circles) Erase(circle);
    }

    private SpriteRenderer Mark(Sprite picture, int order)
    {
        SpriteRenderer mark = new GameObject("Boss Attack").AddComponent<SpriteRenderer>();
        mark.sprite = picture;
        mark.sharedMaterial = shot.material;
        mark.sortingOrder = order;
        mark.color = Color.clear;
        marks.Add(mark.gameObject);
        return mark;
    }

    private void Erase(SpriteRenderer mark)
    {
        marks.Remove(mark.gameObject);
        Destroy(mark.gameObject);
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

    private BossCover CoverAt(Vector2 position)
    {
        foreach (BossCover cover in BossCover.All)
            if (Touches(cover, position)) return cover;
        return null;
    }

    private bool Touches(BossCover cover, Vector2 position)
    {
        Vector2 apart = (Vector2)cover.Area.center - position;
        return Mathf.Abs(apart.x) < Half + cover.Area.size.x / 2f && Mathf.Abs(apart.y) < Half + cover.Area.size.y / 2f;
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
