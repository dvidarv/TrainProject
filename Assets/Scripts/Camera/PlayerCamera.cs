using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Vector2 cameraOffset;
    [SerializeField] private bool followPlayer = true;
    private void FixedUpdate()
    {
        if (followPlayer && playerTransform != null)
        {
            Vector3 newPosition = new Vector3(playerTransform.position.x + cameraOffset.x, playerTransform.position.y + cameraOffset.y, -10f);
            transform.position = newPosition;
        }
    }
}
