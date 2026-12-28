using UnityEngine;
using UnityEngine.SceneManagement;

// The music: goes on from scene to scene, and blends into something else when the situation changes. What plays is in MusicList.
public class AudioManager : MonoBehaviour
{
    public enum Moment { Usual, Fight, Boss, FinalBoss, Ending }

    private const string LIST = "Music";
    private const float FADE_SECONDS = 1.5f;

    private static AudioManager instance;
    private static Moment moment;

    private MusicList list;
    // They take turns, one fades out while the other one fades in
    private readonly AudioSource[] sources = new AudioSource[2];
    private readonly float[] levels = new float[2];
    private int current;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        instance = null;
        moment = Moment.Usual;
    }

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

        for (int i = 0; i < sources.Length; i++)
        {
            // Real time, menus stop the other one
            levels[i] = Mathf.MoveTowards(levels[i], i == current ? wanted.volume : 0f, Time.unscaledDeltaTime / FADE_SECONDS);
            sources[i].volume = levels[i] * GameSettings.Loudness(GameSettings.Music);
            if (i != current && levels[i] <= 0f && sources[i].isPlaying) sources[i].Stop();
        }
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
