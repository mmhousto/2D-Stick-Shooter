using System;
using UnityEngine;
using UnityEngine.Rendering;

// Draws a player on every machine: the ball with its face, clothes and hands. Added by PlayerManager.
// Only pictures. What can be hit stays the same circle, whatever somebody wears.
public class PlayerAvatar : MonoBehaviour
{
    private const int WEAPON_ORDER = 2;
    private const float LOW = 0.25f;
    private const float SECONDS_HIT = 0.35f, SECONDS_LEVEL_UP = 1.6f, SECONDS_CHEER = 3f;
    // From the middle of the ball to the grip of a weapon, and how far below the barrel that is. In tiles.
    private const float REACH = 0.52f, BELOW = 0.05f;
    // Somebody who is down lies there until they get up again
    private static readonly Color DARK = new Color(0.5f, 0.5f, 0.55f);

    private static event Action Cheered;

    private readonly SpriteRenderer[] layers = new SpriteRenderer[AvatarLayers.COUNT];
    private readonly SpriteRenderer[] hands = new SpriteRenderer[2];
    private readonly Transform[] aims = new Transform[2];
    private AvatarLook look = new AvatarLook();
    private AvatarMood mood, shortMood;
    private float shortMoodUntil;
    private bool isDown;
    private Health health;
    private int lastHealth, lastLevel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState() => Cheered = null;

    // Everybody, when a boss falls
    public static void CheerAll() => Cheered?.Invoke();

    private void Awake()
    {
        health = GetComponent<Health>();
        // The plain circle of the prefab says where in the picture a player belongs
        SpriteRenderer circle = GetComponent<SpriteRenderer>();
        circle.enabled = false;

        // Everything of one player stays together, two of them never mix
        SortingGroup group = gameObject.AddComponent<SortingGroup>();
        group.sortingLayerID = circle.sortingLayerID;
        group.sortingOrder = circle.sortingOrder;

        for (int i = 0; i < layers.Length; i++)
            // Gear is behind the weapons, the body in front of them
            layers[i] = AddPicture(((AvatarLayers.Place)i).ToString(), circle, i == (int)AvatarLayers.Place.Gear ? 0 : WEAPON_ORDER + 1 + i);
        PlayerShoot shoot = GetComponent<PlayerShoot>();
        aims[0] = shoot.leftFacingDirection.transform;
        aims[1] = shoot.rightFacingDirection.transform;
        for (int i = 0; i < hands.Length; i++)
        {
            hands[i] = AddPicture("Hand", circle, WEAPON_ORDER + 1 + layers.Length);
            hands[i].sprite = AvatarArt.Find("Hand");
        }
        Draw();
    }

    private SpriteRenderer AddPicture(string part, SpriteRenderer like, int order)
    {
        SpriteRenderer picture = new GameObject(part).AddComponent<SpriteRenderer>();
        picture.transform.SetParent(transform, false);
        picture.gameObject.layer = gameObject.layer;
        picture.sharedMaterial = like.sharedMaterial;
        picture.sortingLayerID = like.sortingLayerID;
        picture.sortingOrder = order;
        return picture;
    }

    private void OnEnable() => Cheered += Cheer;
    private void OnDisable() => Cheered -= Cheer;

    private void Start()
    {
        lastHealth = health.CurrentHealth;
        lastLevel = RunProgress.Level;
    }

    // Its own pictures, not the weapons
    public bool Has(Renderer picture) => Array.IndexOf(layers, picture) >= 0 || Array.IndexOf(hands, picture) >= 0;

    public void Show(AvatarLook wanted)
    {
        look = wanted;
        Draw();
    }

    // Without weapons, but still there to be seen
    public void SetDown(bool down)
    {
        isDown = down;
        shortMood = AvatarMood.None;
        foreach (SpriteRenderer hand in hands) hand.enabled = !down;
        ChooseMood();
        Draw();
    }

    private void Cheer() => Feel(AvatarMood.Cheer, SECONDS_CHEER);

    private void Feel(AvatarMood what, float seconds)
    {
        if (isDown) return;
        shortMood = what;
        shortMoodUntil = Time.unscaledTime + seconds;
    }

    // Every machine sees by itself what happens to a player, nothing is sent for it
    private void Update()
    {
        int now = health.CurrentHealth;
        if (now < lastHealth) Feel(AvatarMood.Hit, SECONDS_HIT);
        lastHealth = now;
        if (RunProgress.Level > lastLevel) Feel(AvatarMood.LevelUp, SECONDS_LEVEL_UP);
        lastLevel = RunProgress.Level;

        AvatarMood before = mood;
        ChooseMood();
        if (mood != before) Draw();
    }

    private void ChooseMood()
    {
        if (isDown) mood = AvatarMood.Down;
        else if (shortMood != AvatarMood.None && Time.unscaledTime < shortMoodUntil) mood = shortMood;
        else mood = health.PartLeft > 0f && health.PartLeft < LOW ? AvatarMood.Low : AvatarMood.None;
    }

    // After the weapons were turned
    private void LateUpdate()
    {
        for (int i = 0; i < hands.Length; i++)
        {
            Vector3 along = aims[i].right;
            // The grip is always on the lower side of the weapon
            Vector3 down = new Vector3(along.y, -along.x) * (along.x < 0f ? -1f : 1f);
            hands[i].transform.position = transform.position + along * REACH + down * BELOW;
        }
    }

    private void Draw()
    {
        Color shade = isDown ? DARK : Color.white;
        AvatarLayers.Layer[] drawn = AvatarLayers.Of(look, mood);
        for (int i = 0; i < layers.Length; i++)
        {
            layers[i].sprite = AvatarArt.Find(drawn[i].File);
            layers[i].color = AvatarArt.ColorOf(drawn[i].Color) * shade;
            layers[i].transform.localPosition = drawn[i].IsFace ? new Vector3(0f, AvatarLayers.FACE_LIFT) : Vector3.zero;
        }
        foreach (SpriteRenderer hand in hands) hand.color = AvatarArt.ColorOf(AvatarParts.Colors[look[AvatarSlot.Color]].Value) * shade;
    }
}
