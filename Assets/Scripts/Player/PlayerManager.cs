using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    private PlayerInputController _playerInputController;
    private PlayerMovementController _playerMovementController;

    private void Awake()
    {
        _playerInputController = GetComponent<PlayerInputController>();
        _playerMovementController = GetComponent<PlayerMovementController>();

        _playerInputController.OnMove += _playerMovementController.HandleMovement;
        _playerInputController.OnJump += _playerMovementController.HandleJump;
        _playerInputController.OnDash += _playerMovementController.HandleDash;
    }

    private void OnDestroy()
    {
        _playerInputController.OnMove -= _playerMovementController.HandleMovement;
        _playerInputController.OnJump -= _playerMovementController.HandleJump;
        _playerInputController.OnDash -= _playerMovementController.HandleDash;
    }
}