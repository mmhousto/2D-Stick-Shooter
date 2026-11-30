using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class PlayerShoot : NetworkBehaviour
{
    private GetPlayerInput _playerInput;
    public GameObject bulletPrefab;
    public GameObject rightFacingDirection;
    public GameObject leftFacingDirection;
    public GameObject bulletRightSpawn;
    public GameObject bulletLeftSpawn;
    public SpriteRenderer leftWeapon;
    public SpriteRenderer rightWeapon;

    private AudioSource playerSoundEffects;
    private BulletPool bulletPool;

    private Vector3 posSpawnLocation = new Vector3(0.48f, 0.16f, 0);
    private Vector3 negSpawnLocation = new Vector3(0.48f, -0.16f, 0);
    private float shotStrength = 25f;
    private static float fireTime = 0.35f;
    private float leftTime;
    private float rightTime;

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || IsLocalPlayer;

    // Start is called before the first frame update
    void Start()
    {
        playerSoundEffects = GetComponent<AudioSource>();
        bulletPool = BulletPool.instance;

        if (!IsLocal) return;

        _playerInput = GetComponent<GetPlayerInput>();
        fireTime = 0.35f;
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    // Update is called once per frame
    void Update()
    {
        // Weapon rotation is synced, so every peer works out the sprite flip from it
        CheckWeaponDirection();

        if (!IsLocal || PauseManager.isPaused || GameTime.IsFrozen) return;
        RotateWeapons();
        CheckIfLeftFiring();
        CheckIfFiring();
    }

    void RotateWeapons()
    {
        if (_playerInput.look == Vector2.zero)
            rightFacingDirection.transform.rotation = leftFacingDirection.transform.rotation;
        else
            rightFacingDirection.transform.rotation = Quaternion.Euler(new Vector3(0, 0, GetAngleFromVector(_playerInput.look)));

        if (_playerInput.move != Vector2.zero)
            leftFacingDirection.transform.rotation = Quaternion.Euler(new Vector3(0, 0, GetAngleFromVector(_playerInput.move)));
    }

    void CheckWeaponDirection()
    {
        // Compare on the sprite's facing rather than the quaternion's z, whose sign can differ after syncing
        FlipWeapon(leftWeapon, bulletLeftSpawn, leftFacingDirection.transform);
        FlipWeapon(rightWeapon, bulletRightSpawn, rightFacingDirection.transform);
    }

    void FlipWeapon(SpriteRenderer weapon, GameObject bulletSpawn, Transform direction)
    {
        bool flip = Mathf.Abs(direction.localRotation.z) >= .75f;
        if (weapon.flipY == flip) return;

        weapon.flipY = flip;
        bulletSpawn.transform.localPosition = flip ? negSpawnLocation : posSpawnLocation;
    }

    void CheckIfLeftFiring()
    {
        leftTime = Mathf.Max(0, leftTime - Time.deltaTime);
        if (_playerInput.isLeftFiring == false || leftTime > 0) return;

        PlayFireAnimation(leftWeapon);
        Invoke(nameof(FireLeftProjectile), 0.1f);
        leftTime = fireTime;
    }

    void CheckIfFiring()
    {
        rightTime = Mathf.Max(0, rightTime - Time.deltaTime);
        if (_playerInput.isFiring == false || rightTime > 0) return;

        PlayFireAnimation(rightWeapon);
        Invoke(nameof(FireProjectile), 0.1f);
        rightTime = fireTime;
    }

    void PlayFireAnimation(SpriteRenderer weapon)
    {
        if (IsSpawned)
            weapon.GetComponent<NetworkAnimator>().SetTrigger("Fire");
        else
            weapon.GetComponent<Animator>().SetTrigger("Fire");
    }

    void FireProjectile()
    {
        Fire(bulletRightSpawn.transform);
    }

    void FireLeftProjectile()
    {
        Fire(bulletLeftSpawn.transform);
    }

    // The shooter's bullet deals the damage, everyone else gets a visual copy fired from the same spot
    void Fire(Transform spawn)
    {
        float angle = spawn.eulerAngles.z;
        ShootBullet(spawn.position, angle, true);
        if (IsSpawned) ShootBulletRpc(spawn.position, angle);
    }

    [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Owner)]
    void ShootBulletRpc(Vector3 position, float angle)
    {
        ShootBullet(position, angle, false);
    }

    void ShootBullet(Vector3 position, float angle, bool dealsDamage)
    {
        if (bulletPool == null) return;

        if (playerSoundEffects != null)
            playerSoundEffects.Play();

        Bullet clone = bulletPool.bulletPool.Get();
        clone.dealsDamage = dealsDamage;
        clone.transform.position = position;
        clone.transform.rotation = Quaternion.Euler(0, 0, angle);
        clone.rb.AddForce(clone.transform.right * shotStrength, ForceMode2D.Impulse);
    }

    public float GetAngleFromVector(Vector2 vector)
    {
        vector = vector.normalized;
        float angle = Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg;
        return (angle < 0) ? angle + 360 : angle;
    }

    public static void IncreaseFireRate()
    {
        fireTime = fireTime - fireTime * 0.1f;
        UpgradeManager.UpgradeChosen();
    }
}
