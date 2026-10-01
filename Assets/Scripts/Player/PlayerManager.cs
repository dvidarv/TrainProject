using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    private PlayerInputController _playerInputController;
    private PlayerMovementController _playerMovementController;
    private PlayerActionController _playerActionController;

    private void Awake()
    {
        _playerInputController = GetComponent<PlayerInputController>();
        _playerMovementController = GetComponent<PlayerMovementController>();
        _playerActionController = GetComponent<PlayerActionController>();

        _playerInputController.OnMove += _playerMovementController.HandleMovementInput;
        _playerInputController.OnAim += _playerActionController.HandleAim;
        _playerInputController.OnJumpOn += _playerMovementController.HandleJump;
        _playerInputController.OnJumpOff += _playerMovementController.HandleJumpRelease;
        _playerInputController.OnDash += _playerMovementController.HandleDash;

        _playerInputController.OnAttackPress += _playerActionController.HandleAttack;
    }

    private void OnDestroy()
    {
        _playerInputController.OnMove -= _playerMovementController.HandleMovementInput;
        _playerInputController.OnAim -= _playerActionController.HandleAim;
        _playerInputController.OnJumpOn -= _playerMovementController.HandleJump;
        _playerInputController.OnJumpOff -= _playerMovementController.HandleJumpRelease;
        _playerInputController.OnDash -= _playerMovementController.HandleDash;

        _playerInputController.OnAttackPress -= _playerActionController.HandleAttack;
    }
}