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

        _playerInputController.OnMove += _playerMovementController.HandleMovement;
        _playerInputController.OnJump += _playerMovementController.HandleJump;
        _playerInputController.OnDash += _playerMovementController.HandleDash;

        _playerInputController.OnAttackPress += _playerActionController.HandleShoot;
        _playerInputController.OnAttackHold += _playerActionController.HandleShoot;
    }

    private void OnDestroy()
    {
        _playerInputController.OnMove -= _playerMovementController.HandleMovement;
        _playerInputController.OnJump -= _playerMovementController.HandleJump;
        _playerInputController.OnDash -= _playerMovementController.HandleDash;
        _playerInputController.OnAttackPress -= _playerActionController.HandleShoot;
        _playerInputController.OnAttackHold -= _playerActionController.HandleShoot;
    }
}