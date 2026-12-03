using UnityEngine;

public interface IInteractable
{
    public bool CanInteract();
    public void Interact();
    public void FocusOn();
    public void FocusOff();
}
