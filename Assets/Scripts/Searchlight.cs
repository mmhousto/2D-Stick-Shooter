using UnityEngine;
using UnityEngine.Rendering.Universal;

// Wanders over its field, always the same way around. The guns of the field shoot at whatever it shows them, players and zombies,
// and are blind everywhere else. Whoever takes over the guns has the light, too.
// It is slower than a player and does not follow anybody. Every peer moves its own along the same clock.
public class Searchlight : MonoBehaviour
{
    // In tiles
    public const float RADIUS = 3f;
    // Tiles per second. Players walk 5.
    public const float SPEED = 2.4f;
    private const float SECONDS_BETWEEN_LOOKS = 0.1f;
    // How fast it changes its color
    private const float COLORS_PER_SECOND = 5f;
    // How strong the circle and the beam are
    private const float SPOT = 0.3f, BEAM = 0.1f;

    private static readonly Color CALM = new Color(1f, 0.95f, 0.75f);
    private static readonly Color ALARMED = new Color(1f, 0.25f, 0.15f);

    [Tooltip("In the world. It goes from one to the next, and from the last one back to the first.")]
    public Vector2[] way = new Vector2[0];
    [Tooltip("A white circle, as big as what it sees")]
    public SpriteRenderer spot;
    public Light2D glow;
    [Tooltip("White, drawn from its left edge to the right. Stretched from the lamp to the spot.")]
    public SpriteRenderer beam;
    public Color ownColor = Color.green;

    private bool isOurs;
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
        Move();
    }

    public bool Shows(Vector2 position) => (position - Spot).sqrMagnitude <= RADIUS * RADIUS;

    // Runs on every peer
    public void ChangeSides()
    {
        isOurs = true;
    }

    private void Update()
    {
        walked = (walked + SPEED * Time.deltaTime) % length;
        Move();

        if (Time.time >= nextLook)
        {
            nextLook = Time.time + SECONDS_BETWEEN_LOOKS;
            isAlarmed = !isOurs && ShowsAnybody();
            // Only a warning for whom it is about
            bool hasPlayer = !isOurs && Health.Local != null && !Health.Local.IsDead && Shows(Health.Local.transform.position);
            if (hasPlayer && !hadPlayer) Sounds.PlayHere("spotted", 0.6f);
            hadPlayer = hasPlayer;
        }
        color = Color.Lerp(color, isOurs ? ownColor : isAlarmed ? ALARMED : CALM, COLORS_PER_SECOND * Time.deltaTime);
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
        float left = walked;
        for (int i = 0; i < way.Length; i++)
        {
            Vector2 from = way[i], to = way[(i + 1) % way.Length];
            float part = Vector2.Distance(from, to);
            if (left <= part)
            {
                Spot = part > 0f ? Vector2.Lerp(from, to, left / part) : from;
                break;
            }
            left -= part;
        }

        spot.transform.position = new Vector3(Spot.x, Spot.y, spot.transform.position.z);
        Vector2 lamp = transform.position, reach = Spot - lamp;
        Transform cone = beam.transform;
        cone.position = new Vector3(lamp.x, lamp.y, cone.position.z);
        cone.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(reach.y, reach.x) * Mathf.Rad2Deg);
        // The picture is one tile long, and at its end as wide as the spot
        cone.localScale = new Vector3(Mathf.Max(0.1f, reach.magnitude), 1f, 1f);
    }

    private void Paint()
    {
        glow.color = color;
        spot.color = new Color(color.r, color.g, color.b, SPOT);
        beam.color = new Color(color.r, color.g, color.b, BEAM);
    }
}
