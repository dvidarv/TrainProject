using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    private GameInputActions _gameInputActions;

    public event Action<float> OnMove;
    public event Action OnJump;
    public event Action OnDash;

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

        _gameInputActions.Player.Enable();
    }

    private void OnDisable()
    {
        _gameInputActions.Player.Move.performed -= OnMovePerformed;
        _gameInputActions.Player.Move.canceled -= OnMoveCanceled;

        _gameInputActions.Player.Jump.performed -= OnJumpPerformed;
        _gameInputActions.Player.Dash.performed -= OnDashPerformed;

        _gameInputActions.Player.Disable();
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(ctx.ReadValue<float>());
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(0f);
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        OnJump?.Invoke();
    }

    private void OnDashPerformed(InputAction.CallbackContext ctx)
    {
        OnDash?.Invoke();
    }
}