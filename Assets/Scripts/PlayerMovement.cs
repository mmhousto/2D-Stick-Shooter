using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    public float jumpForce = 10f; // Adjust this value to control the jump force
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
        if (!isJumping) return;
        isJumping = false;
        transform.position = new Vector3(transform.position.x, transform.position.y, initialZPosition);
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
        Move();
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
        if(_playerInput.isJumping && !isJumping && !PauseManager.isPaused)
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
        _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void UpdateJump()
    {
        float elapsedTime = Time.time - jumpStartTime;
        if (elapsedTime < jumpDuration)
        {
            // Calculate the z position based on the elapsed time for the jump ascent
            float jumpProgress = elapsedTime / jumpDuration;
            float zPosition = Mathf.Lerp(initialZPosition, -jumpForce, jumpProgress);
            Vector3 start = new Vector3(transform.position.x + Walking.x / 750, transform.position.y + Walking.y / 750, zPosition);
            Vector3 end = new Vector3(transform.position.x + Walking.x/750, transform.position.y + Walking.y/750, zPosition);
            transform.position = Vector3.Lerp(start, end, jumpProgress);
        }
        else if (elapsedTime < jumpDuration * 2)
        {
            
            // Calculate the z position based on the elapsed time for the jump descent
            float fallProgress = (elapsedTime - jumpDuration) / jumpDuration;
            float zPosition = Mathf.Lerp(-jumpForce, initialZPosition, fallProgress);
            Vector3 start = new Vector3(transform.position.x + Walking.x / 750, transform.position.y + Walking.y / 750, zPosition);
            Vector3 end = new Vector3(transform.position.x + Walking.x / 750, transform.position.y + Walking.y / 750, zPosition);
            transform.position = Vector3.Lerp(start, end, fallProgress);
        }
        else
        {
            // End the jump
            transform.position = new Vector3(transform.position.x, transform.position.y, initialZPosition);
            isJumping = false;
        }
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
