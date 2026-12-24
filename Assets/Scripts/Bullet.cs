using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public Rigidbody2D rb;
    public AudioClip hitSound, zombieHitSound;

    // Only the shooter's own bullet deals damage, copies on other peers are visual
    [System.NonSerialized] public bool dealsDamage;
    [System.NonSerialized] public int damage;

    private AudioSource hitSource;
    private ParticleSystem bulletHitEffect;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bulletHitEffect = GameObject.FindWithTag("BulletHitEffect").GetComponent<ParticleSystem>();
        hitSource = bulletHitEffect.GetComponent<AudioSource>();
        SoundVolume.Follow(hitSource, GameSettings.Sfx);
    }

    private void OnEnable()
    {
        Invoke(nameof(DisableObject), 2.5f);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(DisableObject));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Already released by another contact in the same physics step
        if (!gameObject.activeSelf) return;

        PlayHitEffect(collision.GetContact(0).point);

        if (dealsDamage && collision.gameObject.TryGetComponent(out Health health))
        {
            health.TakeDamage(damage);
        }
        else if (dealsDamage)
        {
            // The small one on top has no health of its own
            Shield shield = collision.collider.GetComponentInParent<Shield>();
            if (shield != null) shield.TakeDamage(damage);
        }
        if (dealsDamage)
        {
            GlassWindow window = collision.gameObject.GetComponentInParent<GlassWindow>();
            if (window != null) window.Shatter();
        }

        if (collision.transform.CompareTag("Enemy"))
        {
            hitSource.PlayOneShot(zombieHitSound);
        }
        else
        {
            hitSource.PlayOneShot(hitSound);
        }

        DisableObject();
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
