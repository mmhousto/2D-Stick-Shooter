using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GetPlayerInput : MonoBehaviour
{
    public Vector2 move;
    public Vector2 look;
    public bool isJumping;
    public bool isStopping;
    public bool isFiring;
    public bool isLeftFiring;
    public bool isAutoMoving;
    public bool isInteracting;
    // Held down, see PlayerWeapons
    public bool isLeftWeapon;
    public bool isRightWeapon;
    public bool isPausing;
    public bool isShowingLeaderboard;
    public bool isNext;
    public bool isPrev;

    private void OnEnable()
    {
        GameSettings.Changed += ClearInput;
        Controls.Changed += ClearInput;
    }

    private void OnDisable()
    {
        GameSettings.Changed -= ClearInput;
        Controls.Changed -= ClearInput;
    }

    // These actions tell when they are pressed and when they are let go. Tapping turns it on until the next tap,
    // for players who cannot hold a button down. Clicks in a menu do not count.
    private static bool HoldOrTap(bool isPressed, bool isOn, GameSettings.Setting byTapping)
    {
        if (!byTapping.IsOn) return isPressed;
        if (!isPressed || PauseManager.isPaused || Leaderboard.IsOpen || GameTime.IsFrozen) return isOn;
        return !isOn;
    }

    private static Vector2 OutsideDeadZone(Vector2 stick, GameSettings.Setting zone)
    {
        return Controls.UsingGamepad ? stick * StickRules.DeadZoneScale(stick.magnitude, zone.Value) : stick;
    }

    public void OnMove(InputValue value)
    {
        MoveInput(OutsideDeadZone(value.Get<Vector2>(), GameSettings.LeftDeadZone));
    }

    public void OnLook(InputValue value)
    {
        LookInput(OutsideDeadZone(value.Get<Vector2>(), GameSettings.RightDeadZone));
    }

    public void OnJump(InputValue value)
    {
        JumpInput(value.isPressed);
    }

    public void OnStop(InputValue value)
    {
        StopInput(HoldOrTap(value.isPressed, isStopping, GameSettings.StopByTapping));
    }

    public void OnAutoMove(InputValue value)
    {
        AutoMoveInput();
    }

    public void OnFire(InputValue value)
    {
        FireInput(HoldOrTap(value.isPressed, isFiring, GameSettings.FireByTapping));
    }

    public void OnLeftFire(InputValue value)
    {
        LeftFireInput(HoldOrTap(value.isPressed, isLeftFiring, GameSettings.FireByTapping));
    }

    public void OnInteract(InputValue value)
    {
        InteractInput(value.isPressed);
    }

    public void OnLeftWeapon(InputValue value)
    {
        isLeftWeapon = value.isPressed;
    }

    public void OnRightWeapon(InputValue value)
    {
        isRightWeapon = value.isPressed;
    }

    public void OnPause(InputValue value)
    {
        PauseInput(value.isPressed);
    }

    public void OnLeaderboard(InputValue value)
    {
        if (value.isPressed) isShowingLeaderboard = true;
    }

    // Next and Prev also fire on release
    public void OnNext(InputValue value)
    {
        if (value.isPressed) isNext = true;
    }

    public void OnPrev(InputValue value)
    {
        if (value.isPressed) isPrev = true;
    }

    // Held buttons must not carry over between action maps
    public void ClearInput()
    {
        move = Vector2.zero;
        look = Vector2.zero;
        isJumping = isStopping = isFiring = isLeftFiring = isAutoMoving = isInteracting = false;
        isLeftWeapon = isRightWeapon = false;
        isPausing = isNext = isPrev = isShowingLeaderboard = false;
    }

    public void MoveInput(Vector2 newMove)
    {
        move = newMove;
    }

    public void LookInput(Vector2 newLook)
    {
        look = newLook;
    }

    public void JumpInput(bool isPressed)
    {
        isJumping = isPressed;
    }

    public void StopInput(bool newState)
    {
        isStopping = newState;
    }

    public void AutoMoveInput()
    {
        isAutoMoving = !isAutoMoving;
    }

    public void FireInput(bool newState)
    {
        isFiring = newState;
    }

    public void LeftFireInput(bool newState)
    {
        isLeftFiring = newState;
    }

    public void InteractInput(bool newState)
    {
        isInteracting = newState;
    }

    public void PauseInput(bool newState)
    {
        isPausing = newState;
    }
}
