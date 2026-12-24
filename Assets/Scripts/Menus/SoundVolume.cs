using UnityEngine;

// Keeps a sound as loud as the options say. What the source is set to in the Inspector is its loudest.
[RequireComponent(typeof(AudioSource))]
public class SoundVolume : MonoBehaviour
{
    private AudioSource source;
    private GameSettings.Setting setting;
    private float loudest;

    public static void Follow(AudioSource source, GameSettings.Setting setting)
    {
        // Every bullet shares one source
        if (source == null || source.TryGetComponent(out SoundVolume _)) return;

        SoundVolume volume = source.gameObject.AddComponent<SoundVolume>();
        volume.source = source;
        volume.setting = setting;
        volume.loudest = source.volume;
        volume.Apply();
        GameSettings.Changed += volume.Apply;
    }

    private void OnDestroy()
    {
        GameSettings.Changed -= Apply;
    }

    private void Apply()
    {
        source.volume = loudest * GameSettings.Loudness(setting);
    }
}
