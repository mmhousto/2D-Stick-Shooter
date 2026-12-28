using UnityEngine;
using UnityEngine.Rendering.Universal;

// Something is behind this wall: a light that flickers, and a draft that can be heard close by. The scratches on the floor are its picture.
// It stops once somebody was in there.
public class SecretClue : MonoBehaviour
{
    private const float BRIGHTEST = 0.8f;
    private const float VOLUME = 0.35f, REACH = 7f;

    public SecretRoom room;
    public Light2D glow;

    private SoundLoop draft;
    private float nextChange;

    private void Start()
    {
        draft = SoundLoop.On(this, "wind", VOLUME, REACH);
    }

    private void Update()
    {
        if (room == null || room.IsRevealed)
        {
            glow.enabled = false;
            draft.IsOn = false;
            enabled = false;
            return;
        }

        // Slowly up and down for people who react to flashing lights
        if (GameSettings.ReduceFlashes.IsOn)
        {
            glow.intensity = BRIGHTEST * (0.5f + 0.4f * Mathf.Sin(Time.time * 1.5f));
            return;
        }
        if (Time.time < nextChange) return;
        // Mostly on, with short breaks
        bool goesOut = glow.intensity > 0.3f && Random.value < 0.4f;
        glow.intensity = goesOut ? 0.1f : Random.Range(0.45f, BRIGHTEST);
        nextChange = Time.time + (goesOut ? Random.Range(0.05f, 0.15f) : Random.Range(0.1f, 0.9f));
    }
}
