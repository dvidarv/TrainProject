using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class StationPlayerInputController : MonoBehaviour
{
    private GameInputActions _gameInputActions;

    public event Action<Vector2> OnMove;

    public event Action OnInteract;

    private void Awake()
    {
        _gameInputActions = new GameInputActions();
    }

    private void OnEnable()
    {
        _gameInputActions.StationPlayer.Move.performed += OnMovePerformed;
        _gameInputActions.StationPlayer.Move.canceled += OnMoveCanceled;

        _gameInputActions.StationPlayer.Interact.performed += OnInteractPerformed;

        _gameInputActions.StationPlayer.Enable();
    }


    private void OnDisable()
    {
        _gameInputActions.StationPlayer.Move.performed -= OnMovePerformed;
        _gameInputActions.StationPlayer.Move.canceled -= OnMoveCanceled;

        _gameInputActions.StationPlayer.Interact.performed -= OnInteractPerformed;

        _gameInputActions.Player.Disable();
    }

    //MOVEMENT INPUTS
    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(ctx.ReadValue<Vector2>());
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(Vector2.zero);
    }


    //ACTION INPUTS

    private void OnInteractPerformed(InputAction.CallbackContext ctx)
    {
        OnInteract?.Invoke();
    }
}
