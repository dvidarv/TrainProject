using UnityEngine;
using UnityEngine.Events;

public class StationPlayerActionController : MonoBehaviour
{
    [Header("Interact Settings")]
    private PlayerAnimatorController _playerAnimatorController;

    private void Awake()
    {
        _playerAnimatorController = GetComponent<PlayerAnimatorController>();
    }
    public void HandleInteract()
    {
        //_playerAnimatorController.PlayInteractAnimation();
    }
}
