using System.Collections;
using UnityEngine;

// Turns toward the nearest player it can see, warns, and fires a burst. Cannot be destroyed, but its terminal makes it fight for the team.
// The guns of a field with searchlights only see what the lights show, zombies too, but nobody walks around in there for free:
// they are quick, keep aiming while they fire, and go for players first. The Blockade and the Government Lab have no terminals.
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
    private const float AIMED_FAR = 1.5f;
    private const float SECONDS_OF_WARNING = 0.6f;
    private const float SECONDS_BETWEEN_SHOTS = 0.16f;
    private const float SECONDS_BETWEEN_BURSTS = 1.4f;
    private const float SECONDS_BETWEEN_LOOKS = 0.25f;
    private const int BURST = 3;
    // The same for the guns of a field
    private const float DEGREES_PER_SECOND_IN_THE_LIGHT = 260f;
    private const float SECONDS_OF_WARNING_IN_THE_LIGHT = 0.35f;
    private const float SECONDS_BETWEEN_SHOTS_IN_THE_LIGHT = 0.11f;
    private const float SECONDS_BETWEEN_BURSTS_IN_THE_LIGHT = 0.5f;
    private const float SECONDS_BETWEEN_LOOKS_IN_THE_LIGHT = 0.1f;
    private const int BURST_IN_THE_LIGHT = 6;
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
    private float nextBurst;
    private float eyeIntensity;

    private bool HasLights => lights.Length > 0;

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
            nextLook = Time.time + (HasLights ? SECONDS_BETWEEN_LOOKS_IN_THE_LIGHT : SECONDS_BETWEEN_LOOKS);
            target = HasLights ? NearestInTheLight() : isOurs ? NearestEnemy() : NearestPlayer();
        }
        // Holds still while it fires, so stepping aside after the warning works. Not on a field, there it takes getting out of the light.
        if (target == null || (isFiring && !HasLights)) return;
        float left = TurnToTarget();
        if (!isFiring && Time.time >= nextBurst && left <= (HasLights ? AIMED_FAR : AIMED)) StartCoroutine(FireBurst());
    }

    // Returns how many degrees are left
    private float TurnToTarget()
    {
        Vector2 position = target.position, aim = position - (Vector2)transform.position;
        if (HasLights)
        {
            // Its shots are on their way for a while, so it aims at where the target will be. Changing direction helps a little.
            if (followed == target && Time.deltaTime > 0f) velocity = Vector2.Lerp(velocity, (position - lastPosition) / Time.deltaTime, 10f * Time.deltaTime);
            else if (followed != target) velocity = Vector2.zero;
            followed = target;
            lastPosition = position;
            aim += velocity * (aim.magnitude / shot.speed);
        }
        Quaternion wanted = Quaternion.Euler(0f, 0f, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg);
        barrel.transform.rotation = Quaternion.RotateTowards(barrel.transform.rotation, wanted, (HasLights ? DEGREES_PER_SECOND_IN_THE_LIGHT : DEGREES_PER_SECOND) * Time.deltaTime);
        return Quaternion.Angle(barrel.transform.rotation, wanted);
    }

    private IEnumerator FireBurst()
    {
        isFiring = true;
        if (!isOurs)
        {
            // Lights up before it fires
            float warning = HasLights ? SECONDS_OF_WARNING_IN_THE_LIGHT : SECONDS_OF_WARNING;
            for (float time = 0f; time < warning; time += Time.deltaTime)
            {
                eye.intensity = eyeIntensity * Mathf.Lerp(1f, 3f, time / warning);
                yield return null;
            }
        }
        for (int i = 0; i < (HasLights ? BURST_IN_THE_LIGHT : BURST); i++)
        {
            Vector2 direction = barrel.transform.right;
            Sounds.Play("turret-shot", transform.position, 0.45f);
            Shot.Fire(isOurs ? ownShot : shot, (Vector2)transform.position + direction * MUZZLE, direction, isOurs, ownCollider);
            yield return new WaitForSeconds(HasLights ? SECONDS_BETWEEN_SHOTS_IN_THE_LIGHT : SECONDS_BETWEEN_SHOTS);
        }
        eye.intensity = eyeIntensity;
        isFiring = false;
        nextBurst = Time.time + (HasLights ? SECONDS_BETWEEN_BURSTS_IN_THE_LIGHT : SECONDS_BETWEEN_BURSTS);
        // It has to see its target anew
        if (HasLights) yield break;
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

    // Players first, or a zombie next to them would draw the fire
    private Transform NearestInTheLight()
    {
        Transform nearest = null;
        float closest = RANGE_IN_THE_LIGHT;
        foreach (Searchlight light in lights)
            foreach (Health player in Health.Players)
                if (!player.IsDead && light.Shows(player.transform.position)) Consider(player.transform, ref nearest, ref closest);
        if (nearest != null) return nearest;

        foreach (Searchlight light in lights)
            foreach (Collider2D found in Physics2D.OverlapCircleAll(light.Spot, Searchlight.RADIUS, LayerMask.GetMask("Enemy")))
                if (!found.isTrigger && found.TryGetComponent(out EnemyAI _) && light.Shows(found.transform.position)) Consider(found.transform, ref nearest, ref closest);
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
