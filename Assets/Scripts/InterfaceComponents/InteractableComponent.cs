using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InteractableComponent : MonoBehaviour, IInteractable
{
    //[SerializeField] private Color outlineColor = Color.white;
    //[SerializeField] private float outlineWidth = 5f;
    [SerializeField] private UnityEvent OnInteract;
    [SerializeField] private bool canInteract = true;
    //private Outline outliner;

    private void Awake()
    {
        Init();
    }
    private void Init()
    {
        /*outliner = gameObject.AddComponent<Outline>();
        outliner.OutlineMode = Outline.Mode.OutlineAll;
        outliner.OutlineColor = outlineColor;
        outliner.OutlineWidth = outlineWidth;
        outliner.enabled = false;*/
    }
    public bool CanInteract()
    {
        return canInteract;
    }
    public void FocusOn()
    {
        //outliner.enabled = true;
    }
    public void FocusOff()
    {
        //outliner.enabled = false;
    }
    public void Interact()
    {
        Debug.Log("Interacted with " + gameObject.name);
        OnInteract.Invoke();
    }
}
