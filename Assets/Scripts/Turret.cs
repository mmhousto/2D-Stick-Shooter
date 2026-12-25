using System.Collections;
using UnityEngine;

// Turns toward the nearest player it can see, warns, and fires a burst. Cannot be destroyed, but its terminal makes it fight for the team.
// Every peer aims and fires on its own: players and enemies stand at the same place everywhere.
public class Turret : MonoBehaviour
{
    private const float RANGE = 13f;
    private const float DEGREES_PER_SECOND = 100f;
    // How well it has to aim before it starts
    private const float AIMED = 5f;
    private const float SECONDS_OF_WARNING = 0.6f;
    private const float SECONDS_BETWEEN_SHOTS = 0.16f;
    private const float SECONDS_BETWEEN_BURSTS = 1.4f;
    private const float SECONDS_BETWEEN_LOOKS = 0.25f;
    private const int BURST = 3;
    // From the middle to the end of the barrel
    private const float MUZZLE = 1.4f;

    [Tooltip("The part that turns. Drawn pointing to the right.")]
    public SpriteRenderer barrel;
    public Sprite ownBarrel;
    public Shot.Look shot;
    public Shot.Look ownShot;
    public UnityEngine.Rendering.Universal.Light2D eye;
    public Color ownColor = Color.green;

    private bool isOurs;
    private Collider2D ownCollider;
    private Transform target;
    private float nextLook;
    private bool isFiring;
    private float eyeIntensity;

    private void Awake()
    {
        ownCollider = GetComponent<Collider2D>();
        eyeIntensity = eye.intensity;
    }

    // Runs on every peer
    public void ChangeSides()
    {
        isOurs = true;
        target = null;
        barrel.sprite = ownBarrel;
        eye.color = ownColor;
        eye.intensity = eyeIntensity;
    }

    private void Update()
    {
        if (Time.time >= nextLook)
        {
            nextLook = Time.time + SECONDS_BETWEEN_LOOKS;
            target = isOurs ? NearestEnemy() : NearestPlayer();
        }
        // Holds still while it fires, so stepping aside after the warning works
        if (isFiring || target == null) return;

        Vector2 aim = target.position - transform.position;
        Quaternion wanted = Quaternion.Euler(0f, 0f, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg);
        barrel.transform.rotation = Quaternion.RotateTowards(barrel.transform.rotation, wanted, DEGREES_PER_SECOND * Time.deltaTime);
        if (Quaternion.Angle(barrel.transform.rotation, wanted) <= AIMED) StartCoroutine(FireBurst());
    }

    private IEnumerator FireBurst()
    {
        isFiring = true;
        if (!isOurs)
        {
            // Lights up before it fires
            for (float time = 0f; time < SECONDS_OF_WARNING; time += Time.deltaTime)
            {
                eye.intensity = eyeIntensity * Mathf.Lerp(1f, 3f, time / SECONDS_OF_WARNING);
                yield return null;
            }
        }
        for (int i = 0; i < BURST; i++)
        {
            Vector2 direction = barrel.transform.right;
            Shot.Fire(isOurs ? ownShot : shot, (Vector2)transform.position + direction * MUZZLE, direction, isOurs, ownCollider);
            yield return new WaitForSeconds(SECONDS_BETWEEN_SHOTS);
        }
        eye.intensity = eyeIntensity;
        isFiring = false;
        // Turns with its target again, but waits with the next burst
        nextLook = Time.time + SECONDS_BETWEEN_BURSTS;
        target = null;
    }

    private Transform NearestPlayer()
    {
        Transform nearest = null;
        float closest = RANGE;
        foreach (Health player in Health.Players)
            if (!player.IsDead) Consider(player.transform, ref nearest, ref closest);
        return nearest;
    }

    // Clients have no list of them, so all find them the same way
    private Transform NearestEnemy()
    {
        Transform nearest = null;
        float closest = RANGE;
        foreach (Collider2D found in Physics2D.OverlapCircleAll(transform.position, RANGE, LayerMask.GetMask("Enemy")))
            if (!found.isTrigger && found.TryGetComponent(out EnemyAI _)) Consider(found.transform, ref nearest, ref closest);
        return nearest;
    }

    private void Consider(Transform candidate, ref Transform nearest, ref float closest)
    {
        float distance = Vector2.Distance(candidate.position, transform.position);
        if (distance >= closest || !Shot.IsFree(transform.position, candidate.position, ownCollider)) return;
        nearest = candidate;
        closest = distance;
    }
}
