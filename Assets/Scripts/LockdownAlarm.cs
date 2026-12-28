using UnityEngine;
using UnityEngine.Rendering.Universal;

// The red light, the siren and the music of a lockdown. It is over as soon as this is destroyed.
public class LockdownAlarm : MonoBehaviour
{
    private const float SPEED = 2.5f;
    // The light goes on until the end, nobody wants to hear a siren for that long
    private const float SECONDS_OF_SIREN = 9f;

    private Light2D glow;
    private SoundLoop siren;
    private float quietFrom;

    // Runs on every peer
    public static LockdownAlarm Sound(Transform parent, Rect room, AudioManager.Moment music = AudioManager.Moment.Fight)
    {
        LockdownAlarm alarm = new GameObject("Alarm").AddComponent<LockdownAlarm>();
        alarm.transform.SetParent(parent, false);
        alarm.transform.position = new Vector3(room.center.x, room.center.y, parent.position.z);
        alarm.glow = alarm.gameObject.AddComponent<Light2D>();
        alarm.glow.lightType = Light2D.LightType.Point;
        alarm.glow.color = new Color(1f, 0.1f, 0.05f);
        alarm.glow.pointLightOuterRadius = room.size.magnitude * 0.6f;
        alarm.siren = SoundLoop.On(alarm.glow, "alarm", 0.4f, 20f, ear => Sounds.Closest(room, ear));
        alarm.quietFrom = Time.time + SECONDS_OF_SIREN;
        AudioManager.Play(music);
        return alarm;
    }

    private void Update()
    {
        // Swells slowly, far from what is a risk for people who react to flashing lights
        float swell = GameSettings.ReduceFlashes.IsOn ? 0.5f : (1f - Mathf.Cos(Time.time * SPEED)) / 2f;
        glow.intensity = Mathf.Lerp(0.1f, 0.7f, swell);
        siren.IsOn = Time.time < quietFrom;
    }

    public void Stop()
    {
        Destroy(gameObject);
        AudioManager.Play(AudioManager.Moment.Usual);
    }
}
