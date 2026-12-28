using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Comes over everything without a roof, again and again. It hurts players and hides what is far away, zombies do not mind it.
// The lights of the shelters get brighter before it does.
// The server decides when, every peer then has its own copy, see NetworkGameManager.SendStorm.
public class AshStorm : MonoBehaviour
{
    // Enough to get to the next shelter from everywhere, see LevelDefinition.StormWay
    public const float SECONDS_OF_WARNING = 4.5f;
    private const float SECONDS = 9f;
    private const float SECONDS_TO_CLEAR = 1.5f;
    private const float SECONDS_BETWEEN_HITS = 0.6f;
    // Who stays outside the whole time loses less than half of what they start with
    private const int DAMAGE = 3;

    private const float WARNING_HAZE = 0.12f, HAZE = 0.42f;
    private static readonly Color HAZE_COLOR = new Color(0.47f, 0.4f, 0.33f);
    private static readonly Color ASH_COLOR = new Color(0.78f, 0.71f, 0.62f);
    private const float CALM_LIGHT = 0.6f, BRIGHT_LIGHT = 1.8f;

    // What the ash is made of, it goes on and on around the camera. In tiles.
    private const int CLOUDS = 44;
    private const float ASH = 0.6f;
    private static readonly Vector2 AROUND = new Vector2(44f, 28f);
    private static readonly Vector2 SPEED = new Vector2(15f, -3f), CALM_SPEED = new Vector2(4f, -0.8f);
    // Half as long as its picture, so nothing blows into a shelter
    private const float HALF_LENGTH = 1.6f;

    // A level has one. In Endless each room without a roof has its own, and all of them come at once: the first one keeps the time
    // and makes the sound.
    private static readonly List<AshStorm> all = new List<AshStorm>();

    [Tooltip("In the world: everything without a roof")]
    public Rect[] open = new Rect[0];
    [Tooltip("White, over each of them")]
    public SpriteRenderer[] haze = new SpriteRenderer[0];
    [Tooltip("In every shelter")]
    public Light2D[] lights = new Light2D[0];
    [Tooltip("Seconds from one storm to the next")]
    public float interval = 34f;
    [Tooltip("Seconds until the first one, once somebody is outside")]
    public float firstAfter = 10f;
    [Tooltip("Does not come while everybody is under a roof. Once somebody goes out, it takes as long as the first one.")]
    public bool waitsForSomebody;

    [Header("How it looks")]
    public Sprite ash;
    public Material material;
    public int ashOrder;

    private SpriteRenderer[] clouds;
    private Vector2[] places;
    private float wait;
    private bool hasBegun;
    private bool isComing;
    private bool isHere;
    // From 0 to 1
    private float strength;
    private SoundLoop siren, wind;

    private void OnEnable()
    {
        all.Add(this);
    }

    private void OnDisable()
    {
        all.Remove(this);
    }

    private void Start()
    {
        wait = firstAfter;
        clouds = new SpriteRenderer[CLOUDS];
        places = new Vector2[CLOUDS];
        for (int i = 0; i < CLOUDS; i++)
        {
            SpriteRenderer look = new GameObject("Ash").AddComponent<SpriteRenderer>();
            look.transform.SetParent(transform, false);
            look.transform.localScale = Vector3.one * Random.Range(0.6f, 1.1f);
            look.sprite = ash;
            look.sharedMaterial = material;
            look.sortingOrder = ashOrder;
            look.flipY = i % 2 == 1;
            clouds[i] = look;
            places[i] = new Vector2(Random.value * AROUND.x, Random.value * AROUND.y);
        }
        Show(0f);
        ShowLights(0f);
        // Everywhere in the level
        siren = SoundLoop.On(this, "storm-siren", 0.45f, 1f, ear => ear);
        wind = SoundLoop.On(this, "storm", 1f, 1f, ear => ear);
        siren.IsOn = wind.IsOn = false;
    }

    // While it blows
    public static bool IsIn(Vector2 position)
    {
        foreach (AshStorm storm in all)
            if (storm.isHere && storm.IsOutside(position)) return true;
        return false;
    }

    private bool IsFirst => all[0] == this;

    private bool IsOutside(Vector2 position)
    {
        foreach (Rect area in open)
            if (area.Contains(position)) return true;
        return false;
    }

    private void Update()
    {
        if (!InteractableObject.HasControl || !IsFirst) return;
        // Not before anybody could know about it
        if (!hasBegun) hasBegun = IsSomebodyOutside();
        if (!hasBegun) return;

        wait -= Time.deltaTime;
        if (wait > 0f || isComing) return;
        if (waitsForSomebody && !IsSomebodyOutside())
        {
            hasBegun = false;
            wait = firstAfter;
            return;
        }
        wait = interval;
        NetworkGameManager.Instance.SendStorm();
    }

    private static bool IsSomebodyOutside()
    {
        foreach (Health player in Health.Players)
            if (!player.IsDead && all.Any(storm => storm.IsOutside(player.transform.position))) return true;
        return false;
    }

    // Runs on every peer
    public static void Come()
    {
        foreach (AshStorm storm in all)
            if (!storm.isComing) storm.StartCoroutine(storm.Pass());
    }

    private IEnumerator Pass()
    {
        isComing = true;
        if (IsLocalPlayerOutside()) ObjectiveDisplay.ShowMessage("Ash storm! Get under a roof, follow the white lights.", SECONDS_OF_WARNING);
        for (float time = 0f; time < SECONDS_OF_WARNING; time += Time.deltaTime)
        {
            // Another one goes on with the sound when the room of the first one is gone
            siren.IsOn = IsFirst;
            float progress = time / SECONDS_OF_WARNING;
            Show(progress * WARNING_HAZE / HAZE);
            ShowLights(progress);
            yield return null;
        }

        isHere = true;
        siren.IsOn = false;
        float nextHit = SECONDS_BETWEEN_HITS;
        for (float time = 0f; time < SECONDS; time += Time.deltaTime)
        {
            Show(Mathf.Lerp(WARNING_HAZE / HAZE, 1f, time * 2f));
            wind.IsOn = IsFirst;
            // Quieter under a roof
            wind.Volume = all.Any(storm => storm.IsLocalPlayerOutside()) ? 1f : 0.5f;
            if (time >= nextHit)
            {
                nextHit += SECONDS_BETWEEN_HITS;
                // Each machine decides about its own player, like for the trains
                if (IsLocalPlayerOutside()) Health.Local.TakeDamage(DAMAGE);
            }
            yield return null;
        }
        isHere = false;

        wind.IsOn = false;
        for (float time = 0f; time < SECONDS_TO_CLEAR; time += Time.deltaTime)
        {
            float left = 1f - time / SECONDS_TO_CLEAR;
            Show(left);
            ShowLights(left);
            yield return null;
        }
        Show(0f);
        ShowLights(0f);
        isComing = false;
    }

    private bool IsLocalPlayerOutside()
    {
        Health player = Health.Local;
        return player != null && !player.IsDead && IsOutside(player.transform.position);
    }

    private void Show(float howMuch)
    {
        strength = howMuch;
        foreach (SpriteRenderer area in haze)
        {
            area.enabled = strength > 0f;
            area.color = new Color(HAZE_COLOR.r, HAZE_COLOR.g, HAZE_COLOR.b, HAZE * strength);
        }
        foreach (SpriteRenderer cloud in clouds) cloud.enabled = strength > 0f;
    }

    private void ShowLights(float howMuch)
    {
        foreach (Light2D light in lights) light.intensity = Mathf.Lerp(CALM_LIGHT, BRIGHT_LIGHT, howMuch);
    }

    private void LateUpdate()
    {
        Camera view = Camera.main;
        if (strength <= 0f || view == null) return;

        Vector2 corner = (Vector2)view.transform.position - AROUND / 2f;
        Vector2 step = (GameSettings.ReduceFlashes.IsOn ? CALM_SPEED : SPEED) * Time.deltaTime;
        for (int i = 0; i < clouds.Length; i++)
        {
            // Stays where it is in the world while the camera moves, and comes back in on the other side
            places[i] += step;
            places[i] = corner + new Vector2(Mathf.Repeat(places[i].x - corner.x, AROUND.x), Mathf.Repeat(places[i].y - corner.y, AROUND.y));
            clouds[i].transform.position = new Vector3(places[i].x, places[i].y, transform.position.z);
            bool isSeen = IsOutside(places[i] + Vector2.right * HALF_LENGTH) && IsOutside(places[i] - Vector2.right * HALF_LENGTH);
            clouds[i].color = new Color(ASH_COLOR.r, ASH_COLOR.g, ASH_COLOR.b, isSeen ? ASH * strength : 0f);
        }
    }
}
