using UnityEngine;

public class StationPlayerManager : MonoBehaviour
{
    private StationPlayerInputController _playerInputController;
    private StationPlayerMovementController _playerMovementController;
    private StationPlayerActionController _playerActionController;

    private void Awake()
    {
        _playerInputController = GetComponent<StationPlayerInputController>();
        _playerMovementController = GetComponent<StationPlayerMovementController>();
        _playerActionController = GetComponent<StationPlayerActionController>();

        _playerInputController.OnMove += _playerMovementController.HandleMovementInput;
        _playerInputController.OnInteract += _playerActionController.HandleInteract;
    }

    private void OnDestroy()
    {
        _playerInputController.OnMove -= _playerMovementController.HandleMovementInput;
        _playerInputController.OnInteract -= _playerActionController.HandleInteract;
    }
}
