using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerShoot : NetworkBehaviour
{
    private GetPlayerInput _playerInput;
    private PlayerInput playerInputComponent;
    private Camera mainCamera;
    private Rigidbody2D body;
    public GameObject bulletPrefab;
    public GameObject rightFacingDirection;
    public GameObject leftFacingDirection;
    public GameObject bulletRightSpawn;
    public GameObject bulletLeftSpawn;
    public SpriteRenderer leftWeapon;
    public SpriteRenderer rightWeapon;

    // Bullets leave at this height above the middle of every weapon
    private const float MUZZLE_HEIGHT = 0.16f;
    private const float SHOT_STRENGTH = 25f;
    private const float SWITCH_SECONDS = 0.2f;
    // About as far as the screen shows
    private const float ASSIST_RANGE = 14f;
    // For legendary weapons that do something with one of ten shots
    private const int SHOTS_UNTIL_SPECIAL = 10;
    // Through two, and it stops in the third
    private const int SPECIAL_PIERCES = 2;
    private static readonly Color HOT = new Color(1f, 0.4f, 0.25f);

    private class Gun
    {
        public Hand hand;
        public Transform direction;
        public Transform muzzle;
        public SpriteRenderer sprite;
        public Weapon weapon;
        public float wait;
        public int shots;
        public Coroutine shot;
        // Where its picture is without recoil, and how much of that is left
        public Vector3 rest;
        public float recoil;
    }

    // How far a weapon jumps back, in tiles, and how fast it is in place again. Only on the machine of its player.
    private const float RECOIL = 0.09f, RECOIL_SECONDS = 0.1f;
    // Fast weapons would shake all the time
    private const float SHAKES_FROM_INTERVAL = 0.5f;
    private const float FLASH_SECONDS = 0.07f, FLASH_LIGHT = 1.3f;
    private Light2D flash;

    // In the order of Hand
    private Gun[] guns;
    private PlayerWeapons weapons;
    private AudioSource playerSoundEffects;
    private BulletPool bulletPool;
    private ContactFilter2D bulletObstacles;
    private readonly RaycastHit2D[] obstacle = new RaycastHit2D[1];
    private ContactFilter2D enemies;
    private readonly Collider2D[] nearby = new Collider2D[64];

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || IsLocalPlayer;

    private void Awake()
    {
        weapons = GetComponent<PlayerWeapons>();
        guns = new[]
        {
            new Gun { hand = Hand.Left, direction = leftFacingDirection.transform, muzzle = bulletLeftSpawn.transform, sprite = leftWeapon },
            new Gun { hand = Hand.Right, direction = rightFacingDirection.transform, muzzle = bulletRightSpawn.transform, sprite = rightWeapon }
        };
        foreach (Gun gun in guns) gun.rest = gun.sprite.transform.localPosition;
        bulletObstacles = new ContactFilter2D { useTriggers = false };
        bulletObstacles.SetLayerMask(Physics2D.GetLayerCollisionMask(bulletPrefab.layer));
        // Enemies also carry a large trigger for noticing players
        enemies = new ContactFilter2D { useTriggers = false };
        enemies.SetLayerMask(LayerMask.GetMask("Enemy"));
    }

    // Start is called before the first frame update
    void Start()
    {
        playerSoundEffects = GetComponent<AudioSource>();
        SoundVolume.Follow(playerSoundEffects, GameSettings.Weapons);
        bulletPool = BulletPool.instance;

        if (!IsLocal) return;

        _playerInput = GetComponent<GetPlayerInput>();
        playerInputComponent = GetComponent<PlayerInput>();
        body = GetComponent<Rigidbody2D>();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (flash != null) flash.intensity = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        // Weapon rotation is synced, so every peer works out the sprite flip from it
        foreach (Gun gun in guns)
        {
            PlaceMuzzle(gun);
            Settle(gun);
        }
        if (flash != null) flash.intensity = Mathf.Max(0f, flash.intensity - FLASH_LIGHT / FLASH_SECONDS * Time.deltaTime);

        if (!IsLocal || PauseManager.isPaused || GameTime.IsFrozen) return;
        RotateWeapons();
        CheckFiring(guns[(int)Hand.Left], _playerInput.isLeftFiring && !Leaderboard.IsOpen);
        CheckFiring(guns[(int)Hand.Right], _playerInput.isFiring && !Leaderboard.IsOpen);
    }

    // Runs on every peer
    public void Hold(Hand hand, Weapon weapon)
    {
        Gun gun = guns[(int)hand];
        if (gun.weapon == weapon) return;
        // Not for what everybody starts with
        if (gun.weapon != null) Sounds.Play("switch-weapon", transform.position, 0.4f);

        // A shot that was about to leave belongs to the other weapon. Its waiting time stays, or switching back and
        // forth would be a way to fire a slow weapon faster.
        if (gun.shot != null) StopCoroutine(gun.shot);
        gun.wait = Mathf.Max(gun.wait, SWITCH_SECONDS);
        gun.weapon = weapon;
        gun.shots = 0;
        gun.sprite.GetComponent<Animator>().runtimeAnimatorController = weapon.animations;
        PlaceMuzzle(gun);
    }

    // From 0 to 1, hardly visible until it is almost too hot
    public void Glow(Hand hand, float heat)
    {
        guns[(int)hand].sprite.color = Color.Lerp(Color.white, HOT, heat * heat);
    }

    void RotateWeapons()
    {
        // The aim points at a weapon while the wheel is open, the right gun keeps its direction
        if (!weapons.IsWheelOpen) AimRight();

        // Movement input aims the left gun, also while holding Stop to aim without walking
        if (_playerInput.move != Vector2.zero)
            leftFacingDirection.transform.rotation = Quaternion.Euler(new Vector3(0, 0, AssistedAngle(_playerInput.move)));
        // On PC an idle player aims both guns with the mouse. Holding Stop keeps the direction set with it.
        else if (UsingMouse && !_playerInput.isStopping && body.linearVelocity.sqrMagnitude < 0.0001f)
            leftFacingDirection.transform.rotation = rightFacingDirection.transform.rotation;
    }

    void AimRight()
    {
        Vector2 aim = GetAim();
        if (aim == Vector2.zero)
            rightFacingDirection.transform.rotation = leftFacingDirection.transform.rotation;
        else
            rightFacingDirection.transform.rotation = Quaternion.Euler(new Vector3(0, 0, AssistedAngle(aim)));
    }

    // A stick is less exact than a mouse, so it gets a little help towards the enemy closest to the aim.
    // Never through walls, that would tell where they are.
    float AssistedAngle(Vector2 aim)
    {
        float angle = GetAngleFromVector(aim);
        int assist = GameSettings.AimAssist.Value;
        if (assist == 0 || !Controls.UsingGamepad) return angle;

        Vector2 center = transform.position;
        float closest = StickRules.Cone(assist);
        float turn = 0f;
        int count = Physics2D.OverlapCircle(center, ASSIST_RANGE, enemies, nearby);
        for (int i = 0; i < count; i++)
        {
            Vector2 enemy = nearby[i].bounds.center;
            float off = Mathf.DeltaAngle(angle, GetAngleFromVector(enemy - center));
            if (Mathf.Abs(off) >= Mathf.Abs(closest) || !CanBeHurt(nearby[i])) continue;
            if (Physics2D.Linecast(center, enemy, bulletObstacles, obstacle) > 0 && obstacle[0].collider != nearby[i]) continue;

            closest = off;
            turn = StickRules.AssistTurn(off, assist);
        }
        return angle + turn;
    }

    // Shooting the big one is no use while it still has the small one on top
    static bool CanBeHurt(Collider2D target)
    {
        Shield shield = target.GetComponentInParent<Shield>();
        if (shield != null && shield.IsUp) return target == shield.small;
        return target.TryGetComponent(out EnemyAI _);
    }

    // False on remote players
    public bool UsingMouse => playerInputComponent != null && playerInputComponent.currentControlScheme == "Keyboard&Mouse" && Mouse.current != null;

    // A stick gives a direction, but the mouse only gives how far it moved this frame (zero while still),
    // so with a mouse the right gun points at the cursor instead
    Vector2 GetAim()
    {
        if (!UsingMouse)
            return _playerInput.look;

        if (mainCamera == null || !mainCamera.isActiveAndEnabled) mainCamera = Camera.main;
        if (mainCamera == null) return _playerInput.look;

        Vector3 cursor = Mouse.current.position.ReadValue();
        cursor.z = rightFacingDirection.transform.position.z - mainCamera.transform.position.z;
        Vector2 aim = mainCamera.ScreenToWorldPoint(cursor) - rightFacingDirection.transform.position;

        // Cursor right on top of the player: keep the current aim rather than snapping
        return aim.sqrMagnitude < 0.0001f ? (Vector2)rightFacingDirection.transform.right : aim;
    }

    void PlaceMuzzle(Gun gun)
    {
        if (gun.weapon == null) return;

        // Compare on the sprite's facing rather than the quaternion's z, whose sign can differ after syncing
        bool flip = Mathf.Abs(gun.direction.localRotation.z) >= .75f;
        gun.sprite.flipY = flip;
        gun.muzzle.localPosition = new Vector3(gun.weapon.muzzle, flip ? -MUZZLE_HEIGHT : MUZZLE_HEIGHT, 0f);
    }

    void CheckFiring(Gun gun, bool isFiring)
    {
        gun.wait = Mathf.Max(0, gun.wait - Time.deltaTime);
        if (!isFiring || gun.wait > 0 || gun.weapon == null) return;
        if (!weapons.HasAmmo(gun.hand))
        {
            Sounds.PlayHere("empty", 0.5f);
            weapons.PutAwayEmpty(gun.hand);
            return;
        }
        if (weapons.IsOverheated(gun.hand)) return;

        PlayFireAnimation(gun.sprite);
        gun.shot = StartCoroutine(FireAfterDelay(gun));
        gun.wait = gun.weapon.fireInterval * RunProgress.FireInterval;
    }

    private static void Settle(Gun gun)
    {
        if (gun.recoil <= 0f) return;
        gun.recoil = Mathf.Max(0f, gun.recoil - Time.deltaTime / RECOIL_SECONDS);
        gun.sprite.transform.localPosition = gun.rest + Vector3.left * (RECOIL * gun.recoil);
    }

    // Lights up what is around, for everybody
    private void Flash(Vector3 position)
    {
        if (GameSettings.ReduceFlashes.IsOn) return;
        if (flash == null)
        {
            flash = new GameObject("Muzzle Light").AddComponent<Light2D>();
            flash.transform.SetParent(transform, false);
            flash.lightType = Light2D.LightType.Point;
            flash.color = new Color(1f, 0.8f, 0.45f);
            flash.pointLightOuterRadius = 3.5f;
        }
        flash.transform.position = position;
        flash.intensity = FLASH_LIGHT;
    }

    // The shot leaves together with the flash in the animation
    IEnumerator FireAfterDelay(Gun gun)
    {
        if (gun.weapon.shotDelay > 0f) yield return new WaitForSeconds(gun.weapon.shotDelay);
        Fire(gun);
    }

    void PlayFireAnimation(SpriteRenderer weapon)
    {
        if (IsSpawned)
            weapon.GetComponent<NetworkAnimator>().SetTrigger("Fire");
        else
            weapon.GetComponent<Animator>().SetTrigger("Fire");
    }

    // The shooter's bullets deal the damage, everyone else gets visual copies fired from the same spot
    void Fire(Gun gun)
    {
        // Two of a kind share their ammo, the other hand may have taken the last shot
        if (!weapons.SpendAmmo(gun.hand)) return;
        weapons.HeatUp(gun.hand);
        gun.shots++;
        WeaponSpecial special = SpecialOf(gun);
        weapons.CountShot(special);

        Vector3 position = ClearStart(gun.muzzle.position);
        float angle = gun.muzzle.eulerAngles.z;
        if (gun.weapon.pellets == 1) angle += Random.Range(-0.5f, 0.5f) * gun.weapon.spread;

        Shoot(gun.weapon, special, WeaponTiers.DamageOf(gun.weapon.damage, weapons.TierOf(gun.hand)), position, angle, true);
        gun.recoil = 1f;
        if (gun.weapon.fireInterval >= SHAKES_FROM_INTERVAL) Juice.Shake(0.32f);
        if (IsSpawned) ShootRpc((byte)weapons.Held(gun.hand), (byte)special, position, angle);
    }

    // Of the shot that leaves right now
    WeaponSpecial SpecialOf(Gun gun)
    {
        if (weapons.TierOf(gun.hand) != WeaponTier.Legendary) return WeaponSpecial.None;
        WeaponSpecial special = gun.weapon.special;
        bool isOneOfTen = special == WeaponSpecial.Pierces || special == WeaponSpecial.Explodes;
        return isOneOfTen && gun.shots % SHOTS_UNTIL_SPECIAL != 0 ? WeaponSpecial.None : special;
    }

    // Long barrels reach into a wall or an enemy right in front of the player. The shot then starts just before it.
    Vector3 ClearStart(Vector3 muzzle)
    {
        Vector2 center = transform.position;
        if (Physics2D.Linecast(center, muzzle, bulletObstacles, obstacle) == 0) return muzzle;

        Vector2 start = obstacle[0].point - ((Vector2)muzzle - center).normalized * 0.05f;
        return new Vector3(start.x, start.y, muzzle.z);
    }

    [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Owner)]
    void ShootRpc(byte weaponIndex, byte special, Vector3 position, float angle)
    {
        Weapon weapon = weapons.Find(weaponIndex);
        if (weapon != null) Shoot(weapon, (WeaponSpecial)special, 0, position, angle, false);
    }

    void Shoot(Weapon weapon, WeaponSpecial special, int damage, Vector3 position, float angle, bool dealsDamage)
    {
        SleepingZombie.Hear(position, SleepingZombie.GUNFIRE);
        Achievements.ShotFired();
        if (bulletPool == null) return;

        Flash(position);
        if (weapon.shotSound != null)
            Sounds.Play(weapon.shotSound, position, weapon.shotVolume);
        else if (playerSoundEffects != null)
            playerSoundEffects.Play();

        for (int i = 0; i < weapon.pellets; i++)
        {
            // Evenly spread, so every machine shows the same pellets
            float offset = weapon.pellets > 1 ? ((float)i / (weapon.pellets - 1) - 0.5f) * weapon.spread : 0f;
            Bullet clone = bulletPool.bulletPool.Get();
            clone.dealsDamage = dealsDamage;
            clone.damage = damage;
            clone.pierces = special == WeaponSpecial.Pierces ? Mathf.Max(weapon.pierces, SPECIAL_PIERCES) : weapon.pierces;
            clone.special = special;
            clone.ShowSpecial();
            clone.transform.position = position;
            clone.transform.rotation = Quaternion.Euler(0, 0, angle + offset);
            clone.rb.AddForce(clone.transform.right * SHOT_STRENGTH, ForceMode2D.Impulse);
            clone.velocity = clone.transform.right * (SHOT_STRENGTH / clone.rb.mass);
        }
    }

    public float GetAngleFromVector(Vector2 vector)
    {
        vector = vector.normalized;
        float angle = Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg;
        return (angle < 0) ? angle + 360 : angle;
    }

    public static void IncreaseFireRate()
    {
        RunProgress.ImproveFireRate();
        UpgradeManager.UpgradeChosen();
    }
}
