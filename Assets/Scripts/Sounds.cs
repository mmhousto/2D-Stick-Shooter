using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Plays the effects in Assets/Resources/Sounds by their name. Several that end in a number take turns: growl-1, growl-2...
// They are cut and made equally loud by Tools/Audio/make_sounds.py, how loud each one is in the game stands where it is played.
public class Sounds : MonoBehaviour
{
    private const string FOLDER = "Sounds";
    private const int VOICES = 24;
    // Shots and what they hit have their own, or fast weapons take all of them. The oldest one makes room for the next.
    private const int VOICES_FOR_SHOTS = 8;
    // What the machine drops last when there are too many at once: music, then what goes on and on, then effects, then shots
    public const int PRIORITY_OF_MUSIC = 0, PRIORITY_OF_LOOPS = 32;
    private const int PRIORITY = 100, PRIORITY_OF_SHOTS = 200;
    // Below that nobody hears it
    private const float SILENT = 0.01f;
    // Never sounds quite the same twice
    private const float PITCH_SPREAD = 0.05f;
    private const float SHORTEST_GAP = 0.05f;

    // Seconds from one to the next of the same kind, for those that come in crowds
    private static readonly Dictionary<string, float> GAPS = new Dictionary<string, float>
    {
        { "growl", 0.7f }, { "hurt", 0.3f }, { "boss-shot", 0.1f }, { "secret", 1.5f }, { "wade", 0.25f }, { "spotted", 2f }, { "train-horn", 1f }
    };

    // Which volume in the options they follow, besides the one for all effects
    private static readonly HashSet<string> STEPS = new HashSet<string> { "step", "step-metal", "land", "wade" };
    private static readonly HashSet<string> OF_WEAPONS = new HashSet<string> { "empty", "overheat", "cooled", "switch-weapon", "new-weapon" };
    private static readonly HashSet<string> OF_ZOMBIES = new HashSet<string> { "growl", "zombie-dies", "split", "snore", "sleeper-wakes", "nest", "nest-dies" };
    private const string BOSS = "boss-";

    private static Sounds instance;
    private static readonly Dictionary<string, List<AudioClip>> clips = new Dictionary<string, List<AudioClip>>();
    private static readonly Dictionary<string, float> nextAllowed = new Dictionary<string, float>();

    private AudioSource[] voices, voicesForShots;
    private int nextShot;
    private GameObject selected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Begin()
    {
        clips.Clear();
        nextAllowed.Clear();
        foreach (AudioClip clip in Resources.LoadAll<AudioClip>(FOLDER))
        {
            string kind = KindOf(clip.name);
            if (!clips.TryGetValue(kind, out List<AudioClip> same)) clips.Add(kind, same = new List<AudioClip>());
            same.Add(clip);
        }

        instance = new GameObject("Sounds").AddComponent<Sounds>();
        DontDestroyOnLoad(instance.gameObject);
    }

    private static string KindOf(string name)
    {
        int end = name.LastIndexOf('-');
        return end > 0 && int.TryParse(name.Substring(end + 1), out _) ? name.Substring(0, end) : name;
    }

    private void Awake()
    {
        voices = CreateVoices(VOICES, PRIORITY);
        voicesForShots = CreateVoices(VOICES_FOR_SHOTS, PRIORITY_OF_SHOTS);
    }

    private AudioSource[] CreateVoices(int count, int priority)
    {
        AudioSource[] created = new AudioSource[count];
        for (int i = 0; i < count; i++)
        {
            created[i] = gameObject.AddComponent<AudioSource>();
            created[i].playOnAwake = false;
            created[i].priority = priority;
        }
        return created;
    }

    // Null when there is none with this name
    public static AudioClip Find(string name)
    {
        if (clips.TryGetValue(name, out List<AudioClip> same)) return same[Random.Range(0, same.Count)];
        Debug.LogWarning($"There is no sound called {name} in Resources/{FOLDER}");
        return null;
    }

    // Somewhere in the level: quieter the farther away it is
    public static void Play(string name, Vector2 position, float volume = 1f, float pitch = 1f)
    {
        volume *= SoundVolume.At(position);
        if (volume >= SILENT) Play(name, Find(name), volume, pitch * Random.Range(1f - PITCH_SPREAD, 1f + PITCH_SPREAD), PartOf(name));
    }

    // A shot, or what it hits
    public static void Play(AudioClip clip, Vector2 position, float volume)
    {
        volume *= SoundVolume.At(position);
        if (volume >= SILENT) Play(clip.name, clip, volume, Random.Range(1f - PITCH_SPREAD, 1f + PITCH_SPREAD), GameSettings.Weapons, true);
    }

    // Only for the player on this machine, wherever the camera is
    public static void PlayHere(string name, float volume = 1f, float pitch = 1f) => Play(name, Find(name), volume, pitch, PartOf(name));

    // Null for those that have no volume of their own
    public static GameSettings.Setting PartOf(string kind)
    {
        if (STEPS.Contains(kind)) return GameSettings.Footsteps;
        if (OF_WEAPONS.Contains(kind)) return GameSettings.Weapons;
        return OF_ZOMBIES.Contains(kind) || kind.StartsWith(BOSS) ? GameSettings.Zombies : null;
    }

    private static void Play(string kind, AudioClip clip, float volume, float pitch, GameSettings.Setting part, bool isShot = false)
    {
        // Real time, menus stop the other one
        if (instance == null || clip == null || (nextAllowed.TryGetValue(kind, out float next) && Time.unscaledTime < next)) return;

        AudioSource voice = isShot ? instance.voicesForShots[instance.nextShot++ % VOICES_FOR_SHOTS] : System.Array.Find(instance.voices, v => !v.isPlaying);
        if (voice == null) return;
        nextAllowed[kind] = Time.unscaledTime + (GAPS.TryGetValue(kind, out float gap) ? gap : SHORTEST_GAP);
        voice.clip = clip;
        voice.volume = volume * GameSettings.EffectLoudness(part);
        voice.pitch = pitch;
        voice.Play();
    }

    // Where somebody sees it. Doors and walls are made of pieces, and lie at the origin themselves.
    public static Vector2 MiddleOf(GameObject target)
    {
        Renderer picture = target.GetComponentInChildren<Renderer>();
        return picture != null ? picture.bounds.center : target.transform.position;
    }

    // The place in there that is closest to who listens
    public static Vector2 Closest(Rect area, Vector2 position)
    {
        return new Vector2(Mathf.Clamp(position.x, area.xMin, area.xMax), Mathf.Clamp(position.y, area.yMin, area.yMax));
    }

    // Every menu at once. Late, so the click has already selected what it hit.
    private void LateUpdate()
    {
        EventSystem events = EventSystem.current;
        GameObject now = events != null ? events.currentSelectedGameObject : null;
        bool isUsable = now != null && now.activeInHierarchy && now.TryGetComponent(out Selectable target) && target.IsInteractable();

        bool isClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && isUsable && events.IsPointerOverGameObject();
        bool isSubmitted = isUsable && now == selected
            && ((Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
                || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame));

        if (isClicked || isSubmitted) PlayHere("menu-choose", 0.5f);
        else if (isUsable && now != selected) PlayHere("menu-move", 0.35f);
        selected = now;
    }
}
