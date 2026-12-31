using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public Rigidbody2D rb;
    public AudioClip hitSound, zombieHitSound, glassHitSound;

    // Only the shooter's own bullet deals damage, copies on other peers are visual
    [System.NonSerialized] public bool dealsDamage;
    [System.NonSerialized] public int damage;
    // How many enemies it still goes through, and how fast it flies on after one
    [System.NonSerialized] public int pierces;
    [System.NonSerialized] public Vector2 velocity;
    // Set again for every shot, like all of these
    [System.NonSerialized] public WeaponSpecial special;

    private readonly List<Collider2D> passed = new List<Collider2D>();
    private Collider2D ownCollider;

    private SpriteRenderer look;
    private Color usualColor;
    // Only for how loud it is. Sounds plays them, the pellets of a shotgun would take the place of all others here.
    private AudioSource hitSource;
    private ParticleSystem bulletHitEffect;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ownCollider = GetComponent<Collider2D>();
        look = GetComponentInChildren<SpriteRenderer>(true);
        if (look != null) usualColor = look.color;
        bulletHitEffect = GameObject.FindWithTag("BulletHitEffect").GetComponent<ParticleSystem>();
        hitSource = bulletHitEffect.GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        Invoke(nameof(DisableObject), 2.5f);
    }

    // So everybody sees which shot is a special one
    public void ShowSpecial()
    {
        if (look != null) look.color = ColorOf(special) ?? usualColor;
    }

    private static Color? ColorOf(WeaponSpecial special)
    {
        switch (special)
        {
            case WeaponSpecial.Burns: return new Color(1f, 0.6f, 0.1f);
            case WeaponSpecial.Pierces: return new Color(1f, 0.95f, 0.6f);
            case WeaponSpecial.Explodes: return new Color(1f, 0.75f, 0f);
            default: return null;
        }
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(DisableObject));
        // Bullets are reused, the next shot has to hit them again
        foreach (Collider2D other in passed)
            if (other != null) Physics2D.IgnoreCollision(ownCollider, other, false);
        passed.Clear();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Already released by another contact in the same physics step
        if (!gameObject.activeSelf) return;
        // Two parts of the same enemy count as one
        if (passed.Contains(collision.collider)) return;

        Vector2 hitSpot = collision.GetContact(0).point;
        PlayHitEffect(hitSpot);
        // Before the damage: a dead enemy is gone at once
        bool fliesOn = PassThrough(collision.collider);

        GlassWindow window = collision.gameObject.GetComponentInParent<GlassWindow>();
        if (dealsDamage && collision.gameObject.TryGetComponent(out Health health))
        {
            health.TakeShot(damage, special);
        }
        else if (dealsDamage)
        {
            // The small one on top has no health of its own
            Shield shield = collision.collider.GetComponentInParent<Shield>();
            if (shield != null) shield.TakeDamage(damage);
        }
        if (dealsDamage)
        {
            if (collision.gameObject.TryGetComponent(out RoomProp prop)) prop.Strike(damage);
            if (window != null) window.Shatter();
            if (collision.gameObject.TryGetComponent(out SteamPipe pipe)) pipe.Burst();
            if (collision.gameObject.TryGetComponent(out TornCable cable)) cable.Strike();
            if (collision.gameObject.TryGetComponent(out Coupling coupling)) coupling.Strike();
            if (special == WeaponSpecial.Explodes && EndlessDirector.Instance != null) EndlessDirector.Instance.ExplodeShot(hitSpot);
        }

        ThrowBits(collision, hitSpot);

        AudioClip sound = collision.transform.CompareTag("Enemy") ? zombieHitSound : window != null ? glassHitSound : hitSound;
        if (sound != null) Sounds.Play(sound, hitSpot, hitSource.volume);

        if (!fliesOn) DisableObject();
    }

    // Of the enemy, or of the wall
    private static void ThrowBits(Collision2D collision, Vector2 hitSpot)
    {
        EnemyAI enemy = collision.collider.GetComponentInParent<EnemyAI>();
        if (enemy != null) Bits.Burst(hitSpot, Bits.ColorOf(enemy), 2, 4f, 0.16f, enemy.markingMaterial);
        else if (!collision.collider.CompareTag("Player")) Bits.Burst(hitSpot, Bits.DUST, 2, 3f, 0.1f);
    }

    // Mines are flat, nobody bumps into them
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf || !other.TryGetComponent(out Mine mine) || mine.WasUsed) return;
        PlayHitEffect(other.transform.position);
        if (dealsDamage) mine.Strike();
        DisableObject();
    }

    // Through an enemy, with everything on it, and on in a straight line
    private bool PassThrough(Collider2D hit)
    {
        EnemyAI enemy = hit.GetComponentInParent<EnemyAI>();
        if (enemy == null || pierces <= 0) return false;

        pierces--;
        foreach (Collider2D part in enemy.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(ownCollider, part);
            passed.Add(part);
        }
        rb.linearVelocity = velocity;
        rb.angularVelocity = 0f;
        return true;
    }

    private void DisableObject()
    {
        if (gameObject.activeSelf)
            BulletPool.instance.bulletPool.Release(this);
    }

    private void PlayHitEffect(Vector2 hitSpot)
    {
        bulletHitEffect.Stop();
        bulletHitEffect.transform.position = hitSpot;
        bulletHitEffect.Play();
    }
}
