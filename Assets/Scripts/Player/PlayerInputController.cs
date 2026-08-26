using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerInputController : MonoBehaviour
{
    private GameInputActions _gameInputActions;

    public event Action<float> OnMove;
    public event Action<Vector2> OnAim;

    public event Action OnJump;
    public event Action OnDash;

    public event Action OnAttackPress;
    public event Action OnAttackHold;

    public event Action OnMoveHold;
    public event Action OnMoveRelease;

    private void Awake()
    {
        _gameInputActions = new GameInputActions();
    }

    private void OnEnable()
    {
        _gameInputActions.Player.Move.performed += OnMovePerformed;
        _gameInputActions.Player.Move.canceled += OnMoveCanceled;

        _gameInputActions.Player.Jump.performed += OnJumpPerformed;
        _gameInputActions.Player.Dash.performed += OnDashPerformed;

        _gameInputActions.Player.Attack.performed += OnAttackPerformed;

        _gameInputActions.Player.HoldMovement.performed += OnMoveHoldPerformed;
        _gameInputActions.Player.ContinueMovement.performed += OnMoveReleasePerformed;

        _gameInputActions.Player.Aim.performed += OnAimPerformed;
        _gameInputActions.Player.Aim.canceled += OnAimCanceled;

        _gameInputActions.Player.Enable();
    }

    private void OnDisable()
    {
        _gameInputActions.Player.Move.performed -= OnMovePerformed;
        _gameInputActions.Player.Move.canceled -= OnMoveCanceled;

        _gameInputActions.Player.Jump.performed -= OnJumpPerformed;
        _gameInputActions.Player.Dash.performed -= OnDashPerformed;

        _gameInputActions.Player.Attack.performed -= OnAttackPerformed;

        _gameInputActions.Player.HoldMovement.performed -= OnMoveHoldPerformed;
        _gameInputActions.Player.ContinueMovement.performed -= OnMoveReleasePerformed;

        _gameInputActions.Player.Aim.performed -= OnAimPerformed;
        _gameInputActions.Player.Aim.canceled -= OnAimCanceled;


        _gameInputActions.Player.Disable();
    }

    //MOVEMENT INPUTS
    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(ctx.ReadValue<float>());
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(0f);
    }
    private void OnMoveHoldPerformed(InputAction.CallbackContext ctx)
    {
        OnMoveHold?.Invoke();
    }

    private void OnMoveReleasePerformed(InputAction.CallbackContext ctx)
    {
        OnMoveRelease?.Invoke();
    }


    //ACTION INPUTS
    private void OnAimPerformed(InputAction.CallbackContext ctx)
    {
        OnAim?.Invoke(ctx.ReadValue<Vector2>());
    }
    private void OnAimCanceled(InputAction.CallbackContext ctx)
    {
        OnAim?.Invoke(Vector2.zero);
    }
    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        OnJump?.Invoke();
    }

    private void OnDashPerformed(InputAction.CallbackContext ctx)
    {
        OnDash?.Invoke();
    }

    private void OnAttackPerformed(InputAction.CallbackContext ctx)
    {
        if(ctx.interaction is PressInteraction)
        {
            OnAttackPress?.Invoke();
        }
        else if(ctx.interaction is HoldInteraction)
        {
            OnAttackHold?.Invoke();
        }
    }

}