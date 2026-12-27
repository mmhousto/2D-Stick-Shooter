using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Does not care who steps on it: clicks, and explodes a moment later. A shot or another explosion sets it off as well.
// Players can jump over it. Its trigger is only there to be hit, see Bullet and Explosion.
public class Mine : InteractableObject
{
    // From its middle to the middle of whoever steps on it, in tiles
    public const float STEP = 0.8f;
    private const float FUSE_SECONDS = 0.7f;
    // Less than a BlastSquare, this one does not come to you
    private const int PLAYER_DAMAGE = 30;
    private const float SECONDS_BETWEEN_LOOKS = 0.05f;
    private const float BLINKS_PER_SECOND = 0.6f;
    private const float DIM = 0.35f, BRIGHT = 1f, LIT = 2f;
    private const float BEEP_VOLUME = 0.5f;

    public AudioClip beep;
    [Tooltip("What is left of it")]
    public Sprite hole;

    private Light2D glow;
    private float nextLook;

    // Nothing to use here
    protected override bool CanInteract() => false;

    private void Awake()
    {
        glow = GetComponent<Light2D>();
    }

    // Call on the machine that detected it
    public void Strike()
    {
        if (!WasUsed) ActivateForEveryone();
    }

    private void Update()
    {
        if (WasUsed) return;
        // Not all at the same time
        float swell = Mathf.Sin((Time.time * BLINKS_PER_SECOND + transform.position.x * 0.13f) * 2f * Mathf.PI);
        glow.intensity = GameSettings.ReduceFlashes.IsOn || swell > 0f ? BRIGHT : DIM;

        if (Time.time < nextLook) return;
        nextLook = Time.time + SECONDS_BETWEEN_LOOKS;
        if (IsSteppedOn()) Strike();
    }

    // Each machine decides about its own player, only that one knows for sure who jumps
    private bool IsSteppedOn()
    {
        Health player = Health.Local;
        if (player != null && !player.IsDead && IsOnIt(player.transform) && !player.GetComponent<PlayerMovement>().IsInTheAir) return true;
        if (!HasControl) return false;
        foreach (EnemyAI enemy in EnemyPool.instance.Active)
            if (IsOnIt(enemy.transform)) return true;
        return false;
    }

    private bool IsOnIt(Transform somebody)
    {
        return ((Vector2)(somebody.position - transform.position)).sqrMagnitude < STEP * STEP;
    }

    protected override void OnActivated()
    {
        StartCoroutine(BlowUp());
    }

    private IEnumerator BlowUp()
    {
        glow.intensity = LIT;
        AudioSource sound = gameObject.AddComponent<AudioSource>();
        sound.playOnAwake = false;
        sound.volume = BEEP_VOLUME;
        SoundVolume.Follow(sound, GameSettings.Sfx);
        sound.PlayOneShot(beep, SoundVolume.At(transform.position));
        yield return new WaitForSeconds(FUSE_SECONDS);

        glow.enabled = false;
        GetComponent<SpriteRenderer>().sprite = hole;
        if (HasControl) NetworkGameManager.Instance.Explode(transform.position, LevelStats.NOBODY, PLAYER_DAMAGE);
    }
}
