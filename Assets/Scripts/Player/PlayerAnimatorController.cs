using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    private Animator _animator;
    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    public void SetAnimatorBool(string parameterName, bool value)
    {
        _animator.SetBool(parameterName, value);
    }
    public void SetAnimatorTrigger(string parameterName)
    {
        _animator.SetTrigger(parameterName);
    }
}
