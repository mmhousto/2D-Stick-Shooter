using UnityEngine;
using UnityEngine.SceneManagement;

// The music: goes on from scene to scene, and blends into something else when the situation changes. What plays is in MusicList.
public class AudioManager : MonoBehaviour
{
    public enum Moment { Usual, Fight, Boss, FinalBoss, Ending }

    private const string LIST = "Music";
    private const float FADE_SECONDS = 1.5f;
    // From a fight back to the calm: that one first gets quieter, then the calm comes in below it
    private const float SECONDS_TO_CALM_DOWN = 8f, CALM_AFTER = 4f, CALM_FADE_SECONDS = 6f;

    private static AudioManager instance;
    private static Moment moment;

    private MusicList list;
    // Lets a short piece of music be heard alone, in real time
    private static float quietUntil;
    private float quiet = 1f;
    // They take turns, one fades out while the other one fades in
    private readonly AudioSource[] sources = new AudioSource[2];
    private readonly float[] levels = new float[2];
    private int current;
    // What started last, and how it takes turns with the one before
    private MusicList.Piece playing;
    private float fadeOutPerSecond = 1f / FADE_SECONDS, fadeInPerSecond = 1f / FADE_SECONDS, untilFadeIn;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        instance = null;
        moment = Moment.Usual;
        quietUntil = 0f;
    }

    public static void BeQuiet(float seconds) => quietUntil = Time.unscaledTime + seconds;

    // The menu has one. This is for starting a level right from the editor.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Begin()
    {
        if (instance == null) new GameObject("AudioManager").AddComponent<AudioManager>();
    }

    // Until the next scene, or until it is set back to Usual
    public static void Play(Moment what)
    {
        moment = what;
    }

    private void Awake()
    {
        AudioSource own = GetComponent<AudioSource>();
        if (instance != null && instance != this)
        {
            if (own != null) own.Stop();
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        list = Resources.Load<MusicList>(LIST);
        sources[0] = own != null ? own : gameObject.AddComponent<AudioSource>();
        sources[1] = gameObject.AddComponent<AudioSource>();
        foreach (AudioSource source in sources)
        {
            source.Stop();
            source.clip = null;
            source.playOnAwake = false;
            source.loop = true;
            source.priority = Sounds.PRIORITY_OF_MUSIC;
            source.volume = 0f;
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single) moment = Moment.Usual;
    }

    private void Update()
    {
        if (list == null) return;
        MusicList.Piece wanted = Wanted();
        if (wanted != playing) PrepareFade(wanted);
        if (sources[current].clip != wanted.clip)
        {
            current = 1 - current;
            // Unless it has only just been faded out
            if (sources[current].clip != wanted.clip)
            {
                sources[current].Stop();
                sources[current].clip = wanted.clip;
                levels[current] = 0f;
            }
            if (wanted.clip != null && !sources[current].isPlaying) sources[current].Play();
        }

        // Real time, menus stop the other one
        untilFadeIn -= Time.unscaledDeltaTime;
        quiet = Mathf.MoveTowards(quiet, Time.unscaledTime < quietUntil ? 0f : 1f, 2.5f * Time.unscaledDeltaTime);
        for (int i = 0; i < sources.Length; i++)
        {
            if (i != current) levels[i] = Mathf.MoveTowards(levels[i], 0f, fadeOutPerSecond * Time.unscaledDeltaTime);
            else if (untilFadeIn <= 0f) levels[i] = Mathf.MoveTowards(levels[i], wanted.volume, fadeInPerSecond * Time.unscaledDeltaTime);
            sources[i].volume = levels[i] * quiet * GameSettings.Loudness(GameSettings.Music);
            if (i != current && levels[i] <= 0f && sources[i].isPlaying) sources[i].Stop();
        }
    }

    private void PrepareFade(MusicList.Piece wanted)
    {
        bool isOver = wanted == list.calm && (playing == list.fight || playing == list.boss || playing == list.finalBoss);
        playing = wanted;
        // By how loud each of them is, so it really takes that long
        fadeOutPerSecond = isOver ? levels[current] / SECONDS_TO_CALM_DOWN : 1f / FADE_SECONDS;
        fadeInPerSecond = isOver ? wanted.volume / CALM_FADE_SECONDS : 1f / FADE_SECONDS;
        untilFadeIn = isOver ? CALM_AFTER : 0f;
    }

    private MusicList.Piece Wanted()
    {
        switch (moment)
        {
            case Moment.Fight: return list.fight;
            case Moment.Boss: return list.boss;
            case Moment.FinalBoss: return list.finalBoss;
            case Moment.Ending: return list.ending;
        }
        if (SceneManager.GetActiveScene().buildIndex == 0) return list.menu;
        // Also in Endless, a lockdown brings its own (see LockdownAlarm)
        return list.calm;
    }
}
