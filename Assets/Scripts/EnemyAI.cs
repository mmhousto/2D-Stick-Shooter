using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

// Movement runs on the server only, clients follow through NetworkTransform
public class EnemyAI : MonoBehaviour
{
    private const float RETARGET_INTERVAL = 0.5f;

    public Transform player;
    public NavMeshAgent agent;
    public int indexSpawnedAt = -1;
    public int contactDamage = 5;
    public int xp = 10;
    [Tooltip("Times the speed of the mode's standard enemy")]
    public float speedMultiplier = 1f;

    [Tooltip("Optional: the sign under it for players who turned enemy markings on")]
    public Sprite marking;
    [Tooltip("Lit by the lights of the level")]
    public Material markingMaterial;

    // The prefab whose pool this belongs to
    [System.NonSerialized] public EnemyAI sourcePrefab;

    // Goes up each time it is killed or removed. Enemies are reused, so "is it still active" cannot tell that.
    public int Lives { get; private set; }

    protected EnemySpawner spawner;
    protected bool canFollow;

    protected SpriteRenderer spriteRenderer;
    protected Color originalColor;
    private float nextRetarget;
    private Coroutine flash;
    private SpriteRenderer markingRenderer;

    private static bool HasControl => MainManager.players == MainManager.Players.Solo
        || (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer);

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        if (!HasControl) agent.enabled = false;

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
        flash = null;
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        if (spawner != null)
            spawner.ResetSpawn(indexSpawnedAt);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canFollow = true;
        }
    }

    private void Update()
    {
        if (!HasControl) return;

        if (player == null || Time.time >= nextRetarget)
        {
            nextRetarget = Time.time + RETARGET_INTERVAL;
            player = FindNearestPlayer();
        }

        if (player != null && canFollow && agent.isOnNavMesh)
            agent.SetDestination(player.position);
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
        if (gameObject.activeInHierarchy && agent.isOnNavMesh)
            StartCoroutine(KnockbackCoroutine());
    }

    private IEnumerator KnockbackCoroutine()
    {
        Vector3 velocity = agent.velocity;
        agent.isStopped = true;
        transform.Translate(-velocity.normalized * .1f);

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
        // Far over white, which makes it light up
        spriteRenderer.color = GameSettings.ReduceFlashes.IsOn ? Color.Lerp(originalColor, Color.white, 0.5f) : new Color(255, 50, 50);
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = originalColor;
        flash = null;
    }
}
