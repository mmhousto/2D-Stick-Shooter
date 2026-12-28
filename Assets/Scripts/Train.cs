using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Comes along its track again and again, and kills everybody who stands on it. The edges of the track light up before it does.
// The server decides when, every peer then moves its own copy, see NetworkGameManager.SendTrain.
public class Train : MonoBehaviour
{
    private const float SECONDS_OF_WARNING = 3f;
    // Tiles per second
    private const float SPEED = 34f;
    private const float BLINKS_PER_SECOND = 1.5f;
    private const int DEADLY = 100000;

    private static readonly Color SAFE = new Color(0.75f, 0.55f, 0.15f, 0.45f);
    private static readonly Color DANGER = new Color(1f, 0.2f, 0.12f);

    [Tooltip("Everybody whose middle is in here is hit")]
    public Rect track;
    public bool toLeft;
    [Tooltip("Seconds from one train to the next")]
    public float interval = 15f;
    public float firstAfter = 8f;
    [Tooltip("The cars and lights, with the front of the train at the origin. Hidden until it comes.")]
    public Transform body;
    [Tooltip("How long the cars are together, in tiles")]
    public float length = 24f;
    [Tooltip("Along both edges of the track")]
    public SpriteRenderer[] edges = new SpriteRenderer[0];

    private float wait;
    private bool isComing;
    private Light2D[] lights;

    private void Start()
    {
        wait = firstAfter;
        lights = body.GetComponentsInChildren<Light2D>(true);
        body.gameObject.SetActive(false);
        ShowEdges(SAFE);
    }

    private void Update()
    {
        if (!InteractableObject.HasControl) return;
        wait -= Time.deltaTime;
        if (wait > 0f) return;
        wait = interval;
        NetworkGameManager.Instance.SendTrain(transform.position);
    }

    // Runs on every peer
    public void Come()
    {
        if (!isComing) StartCoroutine(Pass());
    }

    private IEnumerator Pass()
    {
        isComing = true;
        // Its headlight shines out of the tunnel first
        MoveTo(0f);
        body.gameObject.SetActive(true);
        if (Camera.main != null)
        {
            Vector2 closest = Sounds.Closest(track, Camera.main.transform.position);
            Sounds.Play("train-horn", closest, 0.7f);
            // Comes closer during the warning, and is loudest when the train is there
            Sounds.Play("train-passing", closest);
        }
        for (float time = 0f; time < SECONDS_OF_WARNING; time += Time.deltaTime)
        {
            float swell = GameSettings.ReduceFlashes.IsOn ? 1f : 0.5f - 0.5f * Mathf.Cos(time * BLINKS_PER_SECOND * 2f * Mathf.PI);
            ShowEdges(Color.Lerp(SAFE, DANGER, Mathf.Max(0.35f, swell)));
            yield return null;
        }
        ShowEdges(DANGER);

        for (float front = 0f; front < track.width + length; front += SPEED * Time.fixedDeltaTime)
        {
            MoveTo(front);
            Hit(front);
            yield return new WaitForFixedUpdate();
        }

        body.gameObject.SetActive(false);
        ShowEdges(SAFE);
        isComing = false;
    }

    // How far the front has come from where the track starts
    private void MoveTo(float front)
    {
        body.position = new Vector3(toLeft ? track.xMax - front : track.xMin + front, track.center.y, body.position.z);
        // The tunnel is dark. What is behind it can be another room.
        foreach (Light2D light in lights) light.enabled = light.transform.position.x > track.xMin - 1f && light.transform.position.x < track.xMax + 1f;
    }

    private void Hit(float front)
    {
        float from = Mathf.Max(0f, front - length), to = Mathf.Min(track.width, front);
        if (to <= from) return;
        Rect train = new Rect(toLeft ? track.xMax - to : track.xMin + from, track.yMin, to - from, track.height);

        // Each machine decides about its own player, so nobody dies to a train that already passed on their screen
        Health player = Health.Local;
        if (player != null && !player.IsDead && train.Contains((Vector2)player.transform.position)) player.TakeDamage(DEADLY);

        if (!InteractableObject.HasControl) return;
        // Killing one takes it off the list
        foreach (EnemyAI enemy in new List<EnemyAI>(EnemyPool.instance.Active))
            // Again and again while it is under the train: plates and small ones on top take a hit each
            if (enemy != null && train.Contains((Vector2)enemy.transform.position) && enemy.TryGetComponent(out Health health))
                health.TakeDamage(DEADLY, LevelStats.NOBODY);
    }

    private void ShowEdges(Color color)
    {
        foreach (SpriteRenderer edge in edges) edge.color = color;
    }
}
