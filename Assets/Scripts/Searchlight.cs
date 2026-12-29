using UnityEngine;
using UnityEngine.Rendering.Universal;

// Wanders over its field, always the same way around. The guns of the field shoot at whatever it shows them, players and zombies,
// and are blind everywhere else. When it finds a player it stays on them until they get out of it, or off its field. It is slower than
// a player. Every peer moves its own along the same clock, and is back on it soon after it has lost somebody.
public class Searchlight : MonoBehaviour
{
    // In tiles
    public const float RADIUS = 3f;
    // Tiles per second. Players walk 5.
    public const float SPEED = 2.4f;
    // After a player, and back to its way
    private const float CHASE_SPEED = 3.6f, RETURN_SPEED = 4f;
    // How far it leaves the area that its way goes around, in tiles
    private const float LEASH = 1.5f;
    // Looks around where it lost somebody
    private const float SECONDS_OF_SEARCH = 1f;
    private const float SECONDS_BETWEEN_LOOKS = 0.1f;
    // How fast it changes its color
    private const float COLORS_PER_SECOND = 5f;
    // How strong the circle and the beam are
    private const float SPOT = 0.55f, BEAM = 0.5f;
    private const float ALARM_GLOW = 1.6f;

    private static readonly Color CALM = new Color(1f, 0.95f, 0.75f);
    private static readonly Color ALARMED = new Color(1f, 0.25f, 0.15f);

    [Tooltip("In the world. It goes from one to the next, and from the last one back to the first.")]
    public Vector2[] way = new Vector2[0];
    [Tooltip("A white circle, as big as what it sees")]
    public SpriteRenderer spot;
    public Light2D glow;
    [Tooltip("White, drawn from its left edge to the right. Stretched from the lamp to the spot.")]
    public SpriteRenderer beam;
    [Tooltip("Optional: the part of the lamp that turns. Drawn pointing to the right.")]
    public Transform head;

    private Rect field;
    private Health prey;
    private float searchUntil;
    private bool isOnItsWay = true;
    private float usualGlow;
    private bool isAlarmed;
    private bool hadPlayer;
    private float walked;
    private float length;
    private float nextLook;
    private Color color = CALM;

    // Where it looks right now
    public Vector2 Spot { get; private set; }

    private void Awake()
    {
        for (int i = 0; i < way.Length; i++) length += Vector2.Distance(way[i], way[(i + 1) % way.Length]);
        // From then on it follows the time of the game, which stops and slows down for everybody at once
        if (MainManager.players == MainManager.Players.Coop) walked = (float)(Unity.Netcode.NetworkManager.Singleton.ServerTime.Time * SPEED % length);
        Vector2 least = way[0], most = way[0];
        foreach (Vector2 place in way)
        {
            least = Vector2.Min(least, place);
            most = Vector2.Max(most, place);
        }
        field = Rect.MinMaxRect(least.x - LEASH, least.y - LEASH, most.x + LEASH, most.y + LEASH);
        usualGlow = glow.intensity;
        Spot = OnItsWay();
        Point();
    }

    public bool Shows(Vector2 position) => (position - Spot).sqrMagnitude <= RADIUS * RADIUS;

    private void Update()
    {
        walked = (walked + SPEED * Time.deltaTime) % length;
        Move();
        Point();

        if (Time.time >= nextLook)
        {
            nextLook = Time.time + SECONDS_BETWEEN_LOOKS;
            isAlarmed = ShowsAnybody();
            // Only a warning for whom it is about
            bool hasPlayer = Health.Local != null && !Health.Local.IsDead && Shows(Health.Local.transform.position);
            if (hasPlayer && !hadPlayer) Sounds.PlayHere("spotted", 0.6f);
            hadPlayer = hasPlayer;
        }
        color = Color.Lerp(color, isAlarmed ? ALARMED : CALM, COLORS_PER_SECOND * Time.deltaTime);
        Paint();
    }

    private bool ShowsAnybody()
    {
        foreach (Health player in Health.Players)
            if (!player.IsDead && Shows(player.transform.position)) return true;
        foreach (Collider2D found in Physics2D.OverlapCircleAll(Spot, RADIUS, LayerMask.GetMask("Enemy")))
            if (!found.isTrigger && found.TryGetComponent(out EnemyAI _) && Shows(found.transform.position)) return true;
        return false;
    }

    private void Move()
    {
        if (prey == null || prey.IsDead || !Shows(prey.transform.position)) prey = NearestPlayer();
        if (prey != null)
        {
            isOnItsWay = false;
            searchUntil = Time.time + SECONDS_OF_SEARCH;
            Vector2 wanted = prey.transform.position;
            wanted = new Vector2(Mathf.Clamp(wanted.x, field.xMin, field.xMax), Mathf.Clamp(wanted.y, field.yMin, field.yMax));
            Spot = Vector2.MoveTowards(Spot, wanted, CHASE_SPEED * Time.deltaTime);
            return;
        }

        Vector2 usual = OnItsWay();
        if (!isOnItsWay && Time.time < searchUntil) return;
        if (!isOnItsWay) Spot = Vector2.MoveTowards(Spot, usual, RETURN_SPEED * Time.deltaTime);
        if (isOnItsWay || Spot == usual)
        {
            isOnItsWay = true;
            Spot = usual;
        }
    }

    private Health NearestPlayer()
    {
        Health nearest = null;
        float closest = RADIUS;
        foreach (Health player in Health.Players)
        {
            float distance = Vector2.Distance(player.transform.position, Spot);
            if (player.IsDead || distance > closest) continue;
            closest = distance;
            nearest = player;
        }
        return nearest;
    }

    // Where it is when there is nobody to follow
    private Vector2 OnItsWay()
    {
        float left = walked;
        for (int i = 0; i < way.Length; i++)
        {
            Vector2 from = way[i], to = way[(i + 1) % way.Length];
            float part = Vector2.Distance(from, to);
            if (left <= part) return part > 0f ? Vector2.Lerp(from, to, left / part) : from;
            left -= part;
        }
        return way[0];
    }

    private void Point()
    {
        spot.transform.position = new Vector3(Spot.x, Spot.y, spot.transform.position.z);
        Vector2 lamp = transform.position, reach = Spot - lamp;
        Transform cone = beam.transform;
        cone.position = new Vector3(lamp.x, lamp.y, cone.position.z);
        if (reach.sqrMagnitude < 0.01f) reach = Vector2.right * 0.1f;
        cone.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(reach.y, reach.x) * Mathf.Rad2Deg);
        // The picture is one tile long, and at its end as wide as the spot
        cone.localScale = new Vector3(Mathf.Max(0.1f, reach.magnitude), 1f, 1f);
        if (head != null) head.rotation = cone.rotation;
    }

    private void Paint()
    {
        glow.color = color;
        glow.intensity = usualGlow * (isAlarmed ? ALARM_GLOW : 1f);
        spot.color = new Color(color.r, color.g, color.b, SPOT);
        beam.color = new Color(color.r, color.g, color.b, BEAM);
    }
}
