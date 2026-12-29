using System;
using UnityEngine;

// A sound that goes on and on somewhere in the level. Fades in and out, and is gone together with what makes it.
public class SoundLoop : MonoBehaviour
{
    private const float FADE_SECONDS = 0.4f;
    // This part of its reach away it is still at its loudest
    private const float LOUD_WITHIN = 0.3f;

    public bool IsOn = true;
    public float Volume;
    // From the beginning every time, instead of going on where it was
    public bool StartsOver;

    private AudioSource source;
    // In tiles
    private float reach;
    private Func<Vector2, Vector2> closest;
    private float level;
    private GameSettings.Setting part;

    // Closest: the place it comes from for somebody who listens there, for things that are larger than a spot
    public static SoundLoop On(Component owner, string name, float volume, float reach, Func<Vector2, Vector2> closest = null)
    {
        GameObject place = new GameObject($"Sound {name}");
        place.transform.SetParent(owner.transform, false);
        SoundLoop loop = place.AddComponent<SoundLoop>();
        loop.Volume = volume;
        loop.reach = reach;
        loop.closest = closest;
        loop.part = Sounds.PartOf(name);
        loop.source = place.AddComponent<AudioSource>();
        loop.source.playOnAwake = false;
        loop.source.loop = true;
        loop.source.priority = Sounds.PRIORITY_OF_LOOPS;
        loop.source.volume = 0f;
        loop.source.clip = Sounds.Find(name);
        // Two of the same next to each other
        if (loop.source.clip != null) loop.source.time = UnityEngine.Random.value * loop.source.clip.length * 0.9f;
        return loop;
    }

    private void OnDisable()
    {
        level = 0f;
    }

    private void Update()
    {
        if (source.clip == null) return;

        // Real time, it also fades out while the game stands still
        level = Mathf.MoveTowards(level, Wanted(), Mathf.Max(Volume, 0.2f) / FADE_SECONDS * Time.unscaledDeltaTime);
        source.volume = level * GameSettings.EffectLoudness(part);
        if (level > 0f && !source.isPlaying)
        {
            if (StartsOver) source.time = 0f;
            source.Play();
        }
        else if (level <= 0f && source.isPlaying) source.Pause();
    }

    private float Wanted()
    {
        if (!IsOn || GameTime.IsFrozen) return 0f;
        Camera view = Camera.main;
        if (view == null) return Volume;
        Vector2 ear = view.transform.position;
        Vector2 place = closest != null ? closest(ear) : (Vector2)transform.position;
        return Volume * Mathf.InverseLerp(reach, reach * LOUD_WITHIN, Vector2.Distance(ear, place));
    }
}
