using UnityEngine;

public class StationPlayerActionController : MonoBehaviour
{
    [Header("Interact Settings")]
    private PlayerAnimatorController _playerAnimatorController;

    [SerializeField] private float interactDetectionRadius = 2f;
    [SerializeField] private LayerMask interactableLayer;

    private readonly Collider2D[] hitColliders = new Collider2D[10];
    private ContactFilter2D contactFilter;

    private IInteractable currentFocusedInteractable = null;

    private void Awake()
    {
        _playerAnimatorController = GetComponent<PlayerAnimatorController>();

        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(interactableLayer);
        contactFilter.useTriggers = true;
    }

    private void Update()
    {
        IInteractable interactable = FindNearestInteractable();

        UpdateInteractableFocus(interactable);
    }

    private IInteractable FindNearestInteractable()
    {
        int numColliders = Physics2D.OverlapCircle(
            transform.position,
            interactDetectionRadius,
            contactFilter,
            hitColliders
        );

        IInteractable closestInteractable = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < numColliders; i++)
        {
            IInteractable interactable = hitColliders[i].GetComponent<IInteractable>();

            if (interactable == null || !interactable.CanInteract())
                continue;

            float distance = ((Vector2)transform.position -
                              (Vector2)hitColliders[i].transform.position).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestInteractable = interactable;
            }
        }

        return closestInteractable;
    }

    private void UpdateInteractableFocus(IInteractable interactable)
    {
        if (ReferenceEquals(interactable, currentFocusedInteractable))
            return;

        currentFocusedInteractable?.FocusOff();

        currentFocusedInteractable = interactable;

        currentFocusedInteractable?.FocusOn();
    }

    public void HandleInteract()
    {
        currentFocusedInteractable?.Interact();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactDetectionRadius);
    }
}
