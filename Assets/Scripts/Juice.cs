using System.Collections;
using UnityEngine;

// What makes hits feel hard: the screen shakes, and alone the game stops for a blink. Both can be turned off in the options.
// Late, so the camera is where it belongs before it is shaken.
[DefaultExecutionOrder(1000)]
public class Juice : MonoBehaviour
{
    // In tiles, at the hardest
    private const float FARTHEST = 0.45f;
    // How much of the shaking is over after a second
    private const float CALMS = 1.7f;
    private const float SHAKES_PER_SECOND = 22f;
    // Farther away than this nobody feels it, up to half of that it is as strong as right here
    private const float FELT_WITHIN = 16f;
    // From one pause to the next, or a chain of barrels would be a slide show
    private const float SECONDS_BETWEEN_PAUSES = 0.35f;

    private static Juice instance;

    // From 0 to 1. It shakes by the square of that, so small hits are felt and big ones are big.
    private float force;
    private float nextPause;
    private Transform shaken;
    private Vector3 before, after;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Begin()
    {
        instance = new GameObject("Juice").AddComponent<Juice>();
        DontDestroyOnLoad(instance.gameObject);
    }

    // Something that happens on the machine of this player only
    public static void Shake(float strength)
    {
        if (instance == null || GameSettings.ScreenShake.Value == 0) return;
        // The strongest counts and the others add a little, so a crowd of small ones stays small
        float strong = Mathf.Max(instance.force, strength), weak = Mathf.Min(instance.force, strength);
        instance.force = Mathf.Min(1f, strong + weak * 0.2f);
    }

    public static void ShakeAt(Vector2 position, float strength)
    {
        if (Health.Local == null) return;
        float distance = Vector2.Distance(position, Health.Local.transform.position);
        float part = Mathf.Clamp01(2f - 2f * distance / FELT_WITHIN);
        if (part > 0f) Shake(strength * part);
    }

    // Seconds of real time
    public static void Pause(float seconds)
    {
        if (instance == null || !GameSettings.HitPauses.IsOn || Time.unscaledTime < instance.nextPause) return;
        instance.nextPause = Time.unscaledTime + seconds + SECONDS_BETWEEN_PAUSES;
        GameTime.StopFor(seconds);
    }

    private void OnEnable() => StartCoroutine(PutBackAfterDrawing());

    private void Update() => GameTime.GoOnAfterHit();

    private void LateUpdate()
    {
        PutBack();
        force = Mathf.Max(0f, force - CALMS * force * Time.unscaledDeltaTime - 0.15f * Time.unscaledDeltaTime);
        if (force <= 0f || GameTime.IsFrozen) return;

        Camera view = Camera.main;
        if (view == null) return;
        float reach = FARTHEST * force * force * GameSettings.ScreenShake.Value / 2f;
        float time = Time.unscaledTime * SHAKES_PER_SECOND;
        shaken = view.transform;
        before = shaken.position;
        after = before + new Vector3(Mathf.PerlinNoise(time, 0.5f) - 0.5f, Mathf.PerlinNoise(0.5f, time) - 0.5f) * (2f * reach);
        shaken.position = after;
    }

    // Before anybody asks the camera where the mouse points to, so shaking never moves the aim
    private IEnumerator PutBackAfterDrawing()
    {
        WaitForEndOfFrame drawn = new WaitForEndOfFrame();
        while (true)
        {
            yield return drawn;
            PutBack();
        }
    }

    private void PutBack()
    {
        // Not when somebody else moved it meanwhile
        if (shaken != null && shaken.position == after) shaken.position = before;
        shaken = null;
    }
}
