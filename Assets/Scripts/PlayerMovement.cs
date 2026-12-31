using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    public float jumpForce = 10f; // How high it goes
    public float jumpDuration = 1f; // Adjust this value to control how long the jump lasts
    private bool isJumping = false;
    // Only on the machine that controls the player
    public bool IsInTheAir => isJumping;
    private float jumpStartTime;
    private float initialZPosition;
    private GetPlayerInput _playerInput;
    private Rigidbody2D _rb;
    private Collider2D _body;
    [SerializeField]
    private float moveSpeed = 5f;
    private float MAX_VELOCITY = 15f;
    private float startSpeed;
    // The height of a jump is the z of the transform. Writing it takes the body along to where the transform is, and that is
    // a little behind: Unity draws the body between its last two places. So while the player is in the air it is drawn here,
    // and the body gets its own place back before every step.
    private bool isDrawnHere;
    private Vector2 drawnAt;
    private Vector2 placeBefore;
    // Nothing holds on to the ground in a jump: wind from behind carries farther
    private const float WIND_IN_THE_AIR = 1.6f;
    private float playerMovementSpeed => startSpeed * RunProgress.MoveSpeed;

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || IsLocalPlayer;

    // The pause menu does not stop a coop game, but whoever has it open stands still
    private Vector2 Walking => PauseManager.isPaused ? Vector2.zero : _playerInput.move;

    public override void OnNetworkSpawn()
    {
        // Remote players are moved by NetworkTransform, local physics must not fight it
        if (!IsLocalPlayer) GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
    }

    // Start is called before the first frame update
    void Start()
    {
        if (!IsLocal) return;
        _playerInput = GetComponent<GetPlayerInput>();
        _rb = GetComponent<Rigidbody2D>();
        _body = GetComponent<Collider2D>();
        _rb.sleepMode = RigidbodySleepMode2D.NeverSleep; // keeps contact damage ticking while standing still
        initialZPosition = transform.position.z;
        startSpeed = moveSpeed;
    }

    // Dying mid jump must not leave the player at jump height
    private void OnDisable()
    {
        if (!isDrawnHere) return;
        isJumping = false;
        LetUnityDraw();
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsLocal || GameTime.IsFrozen) return;
        UpdateMovementSpeed();
        Stop();

        Jump();
    }

    private void FixedUpdate()
    {
        if (!IsLocal) return;
        if (isDrawnHere)
        {
            NoticeOthers();
            if (isJumping) transform.position = new Vector3(_rb.position.x, _rb.position.y, transform.position.z);
            else LetUnityDraw();
        }
        placeBefore = _rb.position;
        Move();
    }

    private void DrawHere()
    {
        if (isDrawnHere) return;
        isDrawnHere = true;
        drawnAt = transform.position;
        _rb.interpolation = RigidbodyInterpolation2D.None;
    }

    // Between two steps nothing may be left of what was drawn, so the body starts from its own place
    private void LetUnityDraw()
    {
        isDrawnHere = false;
        transform.position = new Vector3(_rb.position.x, _rb.position.y, initialZPosition);
        _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    // Between the last two places of the body, the way Unity does it
    private void Draw(float height)
    {
        NoticeOthers();
        float part = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
        drawnAt = Vector2.Lerp(placeBefore, _rb.position, part);
        transform.position = new Vector3(drawnAt.x, drawnAt.y, height);
    }

    // A lockdown or a train car that is left behind puts the player somewhere else, also in the middle of a jump
    private void NoticeOthers()
    {
        Vector2 now = transform.position;
        if (now == drawnAt || now == _rb.position) return;
        _rb.position = placeBefore = drawnAt = now;
    }

    private void Move()
    {
        if (_playerInput.isAutoMoving == false)
        {
            // Nobody runs through water
            _rb.linearVelocity = Walking * moveSpeed * Water.SpeedAt(transform.position);

            if (_rb.linearVelocity.x > MAX_VELOCITY) _rb.linearVelocity = new Vector2(MAX_VELOCITY, _rb.linearVelocity.y);
            if (_rb.linearVelocity.x < -MAX_VELOCITY) _rb.linearVelocity = new Vector2(-MAX_VELOCITY, _rb.linearVelocity.y);
            if (_rb.linearVelocity.y > MAX_VELOCITY) _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, MAX_VELOCITY);
            if (_rb.linearVelocity.y < -MAX_VELOCITY) _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -MAX_VELOCITY);

            if (Walking == Vector2.zero) _rb.linearVelocity = Vector2.zero;
            if (Walking.x == 0) _rb.linearVelocity = new Vector2(0, _rb.linearVelocity.y);
            if (Walking.y == 0) _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0);
            // Also who stands still is carried along
            _rb.linearVelocity += Draft.At(transform.position, _body);
            if (!isJumping) return;
            Vector2 wind = Draft.WindAt(transform.position, _body);
            if (Vector2.Dot(wind, Walking) > 0f) _rb.linearVelocity += wind * (WIND_IN_THE_AIR - 1f);
        }
    }

    private void Stop()
    {
        if (_playerInput.isStopping && moveSpeed != 0)
        {
            moveSpeed = 0;
            _rb.linearVelocity = Vector2.zero;
        }
        else if (_playerInput.isStopping == false && moveSpeed != playerMovementSpeed)
        {
            moveSpeed = playerMovementSpeed;
        }
    }

    private void Jump()
    {
        if(_playerInput.isJumping && !isJumping && !PauseManager.isPaused && !Leaderboard.IsOpen)
        {
            StartJump();
        }

        if (isJumping)
        {
            UpdateJump();
        }
    }

    void StartJump()
    {
        isJumping = true;
        jumpStartTime = Time.time;
        Sounds.PlayHere("jump", 0.6f);
        Achievements.Add("bunny-hop");
        DrawHere();
    }

    void UpdateJump()
    {
        float elapsedTime = Time.time - jumpStartTime;
        // Up and down again take the same time
        float height = 1f - Mathf.Abs(elapsedTime / jumpDuration - 1f);
        if (height <= 0f && elapsedTime > jumpDuration)
        {
            height = 0f;
            isJumping = false;
        }
        Draw(Mathf.Lerp(initialZPosition, -jumpForce, height));
    }

    private void UpdateMovementSpeed()
    {
        if(moveSpeed != 0 && moveSpeed != playerMovementSpeed)
            moveSpeed = playerMovementSpeed;
    }

    public static void IncreaseMovementSpeed()
    {
        RunProgress.ImproveMoveSpeed();
        UpgradeManager.UpgradeChosen();
    }

}
