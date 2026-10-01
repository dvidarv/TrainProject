using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerInputController : MonoBehaviour
{
    private GameInputActions _gameInputActions;

    public event Action<float> OnMove;
    public event Action<float> OnAim;

    public event Action OnJumpOn;
    public event Action OnJumpOff;

    public event Action OnDash;

    public event Action OnAttackPress;
    public event Action OnAttackHold;

    private void Awake()
    {
        _gameInputActions = new GameInputActions();
    }

    private void OnEnable()
    {
        _gameInputActions.Player.Move.performed += OnMovePerformed;
        _gameInputActions.Player.Move.canceled += OnMoveCanceled;

        _gameInputActions.Player.Aim.performed += OnAimPerformed;
        _gameInputActions.Player.Aim.canceled += OnAimCanceled;

        _gameInputActions.Player.Jump.performed += OnJumpPerformed;
        _gameInputActions.Player.Jump.canceled += OnJumpReleased;

        _gameInputActions.Player.Dash.performed += OnDashPerformed;

        _gameInputActions.Player.Attack.performed += OnAttackPerformed;

        _gameInputActions.Player.Enable();
    }


    private void OnDisable()
    {
        _gameInputActions.Player.Move.performed -= OnMovePerformed;
        _gameInputActions.Player.Move.canceled -= OnMoveCanceled;

        _gameInputActions.Player.Jump.performed -= OnJumpPerformed;
        _gameInputActions.Player.Jump.canceled -= OnJumpReleased;

        _gameInputActions.Player.Dash.performed -= OnDashPerformed;

        _gameInputActions.Player.Attack.performed -= OnAttackPerformed;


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


    //ACTION INPUTS
    private void OnAimPerformed(InputAction.CallbackContext context)
    {
        OnAim?.Invoke(context.ReadValue<float>());
    }

    private void OnAimCanceled(InputAction.CallbackContext context)
    {
        OnAim?.Invoke(0f);
    }


    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        OnJumpOn?.Invoke();
    }
    private void OnJumpReleased(InputAction.CallbackContext ctx)
    {
        OnJumpOff?.Invoke();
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