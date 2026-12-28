using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

// Movement runs on the server only, clients follow through NetworkTransform
public class EnemyAI : MonoBehaviour
{
    private const float RETARGET_INTERVAL = 0.5f;
    // How long a noise in the dark keeps it interested
    private const float ALERT_SECONDS = 4f;
    // The size of its trigger
    private const float SEES = 10f;
    private const float SHORTEST_QUIET = 4f, LONGEST_QUIET = 14f;

    public Transform player;
    public NavMeshAgent agent;
    public int indexSpawnedAt = -1;
    [Tooltip("Health, speed, damage and XP")]
    public EnemyData data;

    [Tooltip("Optional: the sign under it for players who turned enemy markings on")]
    public Sprite marking;
    [Tooltip("Lit by the lights of the level")]
    public Material markingMaterial;

    [Tooltip("For big ones: a flash that size would be hard on the eyes")]
    public bool flashesSoftly;

    // The prefab whose pool this belongs to
    [System.NonSerialized] public EnemyAI sourcePrefab;

    // Off for those that never stop coming, see Nest. Back on in its next life.
    public bool GivesXP { get; set; } = true;

    // Goes up each time it is killed or removed. Enemies are reused, so "is it still active" cannot tell that.
    public int Lives { get; private set; }

    protected EnemySpawner spawner;
    protected bool canFollow;

    protected SpriteRenderer spriteRenderer;
    protected Color originalColor;
    private float nextRetarget;
    private float alertUntil;
    private float nextGrowl;
    private bool hasLostPlayer;
    private int lifeInTheDark = -1;
    private Coroutine flash;
    private Collider2D body;
    private SpriteRenderer markingRenderer;

    // Knows where a player is and goes there
    public bool IsFollowing => canFollow && player != null;

    private static bool HasControl => MainManager.players == MainManager.Players.Solo
        || (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer);

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        if (!HasControl) agent.enabled = false;

        body = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
        if (marking != null && spriteRenderer != null) AddMarking();
    }

    // Lit like the enemy, so it gives nobody away in the dark
    private void AddMarking()
    {
        markingRenderer = new GameObject("Marking").AddComponent<SpriteRenderer>();
        markingRenderer.transform.SetParent(transform, false);
        markingRenderer.transform.localPosition = new Vector3(0f, -0.72f, 0f);
        markingRenderer.sprite = marking;
        // The enemy itself may glow
        markingRenderer.sharedMaterial = markingMaterial;
        markingRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
        markingRenderer.sortingOrder = spriteRenderer.sortingOrder + 2;
        GameSettings.Changed += ShowMarking;
        ShowMarking();
    }

    private void ShowMarking() => markingRenderer.enabled = GameSettings.EnemyMarkings.IsOn;

    private void OnDestroy()
    {
        GameSettings.Changed -= ShowMarking;
    }

    private void OnDisable()
    {
        Lives++;
        GivesXP = true;
        hasLostPlayer = false;
        // The next room of an area does not know about anybody yet
        if (EndlessDirector.Instance != null) canFollow = false;
        flash = null;
        nextGrowl = 0f;
        // On every peer. Not when the whole level goes.
        if (gameObject.scene.isLoaded) PlayDeath();
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        if (spawner != null)
            spawner.ResetSpawn(indexSpawnedAt);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // In a dark room it takes more than that, see LookInTheDark
        if (other.CompareTag("Player") && !FuseBox.IsDark(transform.position) && !FuseBox.IsDark(other.transform.position))
        {
            canFollow = true;
        }
    }

    // What blows up does not need one, and a boss was down long before it goes
    private void PlayDeath()
    {
        if (TryGetComponent(out BlastSquare _) || TryGetComponent(out BossSquare _)) return;
        Sounds.Play("zombie-dies", transform.position, 0.45f);
        if (TryGetComponent(out SplitOnDeath _)) Sounds.Play("split", transform.position, 0.6f);
    }

    private void Growl()
    {
        if (Time.time < nextGrowl) return;
        // Quiet at first, a group does not start all at once
        if (nextGrowl > 0f && !TryGetComponent(out BossSquare _)) Sounds.Play("growl", transform.position, 0.45f);
        nextGrowl = Time.time + Random.Range(SHORTEST_QUIET, LONGEST_QUIET);
    }

    private void Update()
    {
        Growl();
        if (!HasControl) return;

        if (player == null || Time.time >= nextRetarget)
        {
            nextRetarget = Time.time + RETARGET_INTERVAL;
            player = FindNearestPlayer();
            if (player != null) LookInTheDark();
        }

        if (player != null && canFollow && agent.isOnNavMesh)
            // Not to where somebody is in a jump, that goes towards the camera
            agent.SetDestination((Vector2)player.position);

        // Not by its speed, that one belongs to whoever set it
        float wading = Water.SpeedAt(transform.position);
        if (wading < 1f && agent.isOnNavMesh) agent.velocity = Vector3.ClampMagnitude(agent.velocity, agent.speed * wading);

        // On top of where it wants to go
        Vector2 draft = Draft.At(transform.position, body, true);
        if (draft != Vector2.zero && agent.isOnNavMesh) agent.Move(draft * Time.deltaTime);
    }

    // After the navigation moved it. That one also knows heights, and could leave it on another one than everybody else:
    // out of sight, or too high for its shadow. Runs on every peer.
    private void LateUpdate()
    {
        Vector3 position = transform.position;
        if (position.z != 0f) transform.position = new Vector3(position.x, position.y, 0f);
    }

    // Somebody in a dark room is only noticed from close by or when shooting, and can get away again
    private void LookInTheDark()
    {
        bool isInTheDark = FuseBox.IsDark(transform.position);
        if (isInTheDark && lifeInTheDark != Lives)
        {
            // Enemies are reused, this one may still remember its last life
            lifeInTheDark = Lives;
            canFollow = false;
            alertUntil = 0f;
        }

        float distance = Vector2.Distance(player.position, transform.position);
        if (FuseBox.IsDark(player.position))
        {
            bool notices = Time.time < alertUntil || distance < (canFollow ? FuseBox.LOST_BEYOND : FuseBox.NOTICED_WITHIN);
            if (canFollow && !notices)
            {
                hasLostPlayer = true;
                if (agent.isOnNavMesh) agent.ResetPath();
            }
            canFollow = notices;
        }
        // Back in the light, its trigger only counts who comes into it anew
        else if (!canFollow && hasLostPlayer && !isInTheDark && distance < SEES) canFollow = true;
    }

    // Heard or felt something
    public void Alert()
    {
        alertUntil = Time.time + ALERT_SECONDS;
    }

    private Transform FindNearestPlayer()
    {
        Transform nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (Health candidate in Health.Players)
        {
            if (candidate.IsDead) continue;
            float distance = (candidate.transform.position - transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = candidate.transform;
            }
        }
        return nearest;
    }

    // Follow from now on, without a player having to come close first
    public void Chase()
    {
        canFollow = true;
    }

    public void SetSpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }

    // Server in coop, local in solo
    public void Knockback()
    {
        Alert();
        if (gameObject.activeInHierarchy && agent.isOnNavMesh)
            StartCoroutine(KnockbackCoroutine());
    }

    private IEnumerator KnockbackCoroutine()
    {
        Vector3 velocity = agent.velocity;
        agent.isStopped = true;
        transform.Translate(-((Vector2)velocity).normalized * .1f);

        yield return new WaitForSeconds(0.15f);

        if (agent.isOnNavMesh) agent.isStopped = false;
    }

    // Runs on every peer when the synced health drops
    public void Flash()
    {
        if (spriteRenderer == null || !gameObject.activeInHierarchy) return;
        if (flash != null) StopCoroutine(flash);
        flash = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        // Over white, which makes it light up. The dark lines of the picture stay visible.
        if (flashesSoftly) spriteRenderer.color = Color.Lerp(originalColor, Color.red, 0.3f);
        else spriteRenderer.color = GameSettings.ReduceFlashes.IsOn ? new Color(1.6f, 1.6f, 1.6f) : new Color(7f, 4f, 4f);
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = originalColor;
        flash = null;
    }
}
