using UnityEngine;

// Keeps a sound as loud as the options say. What the source is set to in the Inspector is its loudest.
[RequireComponent(typeof(AudioSource))]
public class SoundVolume : MonoBehaviour
{
    private const float LOUD_WITHIN = 8f;
    private const float SILENT_FROM = 28f;

    private AudioSource source;
    private GameSettings.Setting part;
    private float loudest;

    // For an effect. Part is the volume it has besides the one of all effects, if any.
    public static void Follow(AudioSource source, GameSettings.Setting part = null)
    {
        // Every bullet shares one source
        if (source == null || source.TryGetComponent(out SoundVolume _)) return;

        SoundVolume volume = source.gameObject.AddComponent<SoundVolume>();
        volume.source = source;
        volume.part = part;
        volume.loudest = source.volume;
        volume.Apply();
        GameSettings.Changed += volume.Apply;
    }

    // How loud something out there is, by its distance to the middle of the screen. All of it on the screen is heard well.
    public static float At(Vector2 position)
    {
        Camera view = Camera.main;
        if (view == null) return 1f;
        return Mathf.InverseLerp(SILENT_FROM, LOUD_WITHIN, Vector2.Distance(position, view.transform.position));
    }

    private void OnDestroy()
    {
        GameSettings.Changed -= Apply;
    }

    private void Apply()
    {
        source.volume = loudest * GameSettings.EffectLoudness(part);
    }
}
