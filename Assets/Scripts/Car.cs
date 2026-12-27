using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Shoot it until it burns: the alarm draws the zombies around it, then it explodes. The wreck stays as cover.
// Health decides when it catches fire.
[RequireComponent(typeof(Health))]
public class Car : InteractableObject
{
    private const float SECONDS_TO_EXPLODE = 3f;
    // How far the alarm is heard, in tiles
    private const float ALARM = 14f;
    private const float BLINKS_PER_SECOND = 1.5f;

    public Sprite wreck;
    public Sprite flame;

    private ulong setOffBy = LevelStats.NOBODY;

    // Shot at, not used with Interact
    protected override bool CanInteract() => false;

    // Server in coop, local in solo
    public void CatchFire(ulong by)
    {
        setOffBy = by;
        ActivateForEveryone();
    }

    protected override void OnActivated()
    {
        if (HasControl) Encounter.DrawOut(transform.position, ALARM);
        StartCoroutine(Burn());
    }

    private IEnumerator Burn()
    {
        SpriteRenderer fire = new GameObject("Fire").AddComponent<SpriteRenderer>();
        fire.transform.SetParent(transform, false);
        // Upright, also on a car that is turned
        fire.transform.rotation = Quaternion.identity;
        fire.sprite = flame;
        fire.sortingOrder = GetComponent<SpriteRenderer>().sortingOrder + 6;

        // The hazard lights
        Light2D alarm = fire.gameObject.AddComponent<Light2D>();
        alarm.lightType = Light2D.LightType.Point;
        alarm.color = new Color(1f, 0.55f, 0.1f);
        alarm.pointLightOuterRadius = 5f;
        SoundLoop.On(fire, "car-alarm", 0.6f, 24f);
        SoundLoop.On(fire, "fire", 0.5f, 18f);

        for (float time = 0f; time < SECONDS_TO_EXPLODE; time += Time.deltaTime)
        {
            // Grows, so everybody sees how little time is left
            fire.transform.localScale = Vector3.one * (Mathf.Lerp(0.7f, 2f, time / SECONDS_TO_EXPLODE) + 0.08f * Mathf.Sin(time * 14f));
            alarm.intensity = GameSettings.ReduceFlashes.IsOn ? 0.7f : 0.7f + 0.5f * Mathf.Sin(time * BLINKS_PER_SECOND * 2f * Mathf.PI);
            yield return null;
        }

        Destroy(fire.gameObject);
        GetComponent<SpriteRenderer>().sprite = wreck;
        if (HasControl) NetworkGameManager.Instance.Explode(transform.position, setOffBy);
    }
}
