using System.Collections;
using UnityEngine;

// Turns toward the nearest player it can see, warns, and fires a burst. Cannot be destroyed, but its terminal makes it fight for the team.
// With searchlights it only sees what they show, but shoots at zombies, too.
// Every peer aims and fires on its own: players and enemies stand at the same place everywhere.
public class Turret : MonoBehaviour
{
    private const float RANGE = 13f;
    // As far as its lights go
    public const float RANGE_IN_THE_LIGHT = 32f;
    private const float DEGREES_PER_SECOND = 100f;
    // How well it has to aim before it starts
    private const float AIMED = 5f;
    // Five degrees are two tiles at the other end of a field
    private const float AIMED_FAR = 1f;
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
    [Tooltip("Optional: it is blind without them")]
    public Searchlight[] lights = new Searchlight[0];

    private bool isOurs;
    private Collider2D ownCollider;
    private Transform target;
    // Where the target was, and how fast it goes
    private Transform followed;
    private Vector2 lastPosition;
    private Vector2 velocity;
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
            target = lights.Length > 0 ? NearestInTheLight() : isOurs ? NearestEnemy() : NearestPlayer();
            // On our side it also sees what is close to it
            if (target == null && isOurs) target = NearestEnemy();
        }
        // Holds still while it fires, so stepping aside after the warning works
        if (isFiring || target == null) return;
        if (TurnToTarget() <= (lights.Length > 0 ? AIMED_FAR : AIMED)) StartCoroutine(FireBurst());
    }

    // Returns how many degrees are left
    private float TurnToTarget()
    {
        Vector2 position = target.position, aim = position - (Vector2)transform.position;
        if (lights.Length > 0)
        {
            // Its shots are on their way for a while, so it aims at where the target will be. Changing direction works.
            if (followed == target && Time.deltaTime > 0f) velocity = Vector2.Lerp(velocity, (position - lastPosition) / Time.deltaTime, 10f * Time.deltaTime);
            else if (followed != target) velocity = Vector2.zero;
            followed = target;
            lastPosition = position;
            aim += velocity * (aim.magnitude / (isOurs ? ownShot : shot).speed);
        }
        Quaternion wanted = Quaternion.Euler(0f, 0f, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg);
        barrel.transform.rotation = Quaternion.RotateTowards(barrel.transform.rotation, wanted, DEGREES_PER_SECOND * Time.deltaTime);
        return Quaternion.Angle(barrel.transform.rotation, wanted);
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
                // Out of the light is out of sight
                if (target != null && target.gameObject.activeInHierarchy && IsShown(target.position)) TurnToTarget();
                yield return null;
            }
        }
        for (int i = 0; i < BURST; i++)
        {
            Vector2 direction = barrel.transform.right;
            Sounds.Play("turret-shot", transform.position, 0.45f);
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

    private bool IsShown(Vector2 position)
    {
        foreach (Searchlight light in lights)
            if (light.Shows(position)) return true;
        return false;
    }

    private Transform NearestInTheLight()
    {
        Transform nearest = null;
        float closest = RANGE_IN_THE_LIGHT;
        foreach (Searchlight light in lights)
        {
            if (!isOurs)
                foreach (Health player in Health.Players)
                    if (!player.IsDead && light.Shows(player.transform.position)) Consider(player.transform, ref nearest, ref closest);
            foreach (Collider2D found in Physics2D.OverlapCircleAll(light.Spot, Searchlight.RADIUS, LayerMask.GetMask("Enemy")))
                if (!found.isTrigger && found.TryGetComponent(out EnemyAI _) && light.Shows(found.transform.position)) Consider(found.transform, ref nearest, ref closest);
        }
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
