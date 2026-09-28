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
        _playerInputController.OnJump += _playerMovementController.HandleJump;
        _playerInputController.OnDash += _playerMovementController.HandleDash;

        _playerInputController.OnAttackPress += _playerActionController.HandleAttack;
        _playerInputController.OnAttackHold += _playerActionController.HandleAttack;

        _playerInputController.OnMoveHold += _playerMovementController.HandleHoldMovement;
        _playerInputController.OnMoveRelease += _playerMovementController.HandleReleaseMovement;

        _playerInputController.OnAim += _playerActionController.HandleAim;
    }

    private void OnDestroy()
    {
        _playerInputController.OnMove -= _playerMovementController.HandleMovementInput;
        _playerInputController.OnJump -= _playerMovementController.HandleJump;
        _playerInputController.OnDash -= _playerMovementController.HandleDash;

        _playerInputController.OnAttackPress -= _playerActionController.HandleAttack;
        _playerInputController.OnAttackHold -= _playerActionController.HandleAttack;

        _playerInputController.OnMoveHold -= _playerMovementController.HandleHoldMovement;
        _playerInputController.OnMoveRelease -= _playerMovementController.HandleReleaseMovement;

        _playerInputController.OnAim -= _playerActionController.HandleAim;
    }
}