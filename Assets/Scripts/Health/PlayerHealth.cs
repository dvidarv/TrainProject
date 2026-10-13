using UnityEngine;

public class PlayerHealth : Base_Health
{
    private PlayerAnimatorController _playerAnimatorController;

    protected override void Awake()
    {
        base.Awake();
        _playerAnimatorController = GetComponent<PlayerAnimatorController>();
    }
    protected override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        _playerAnimatorController.SetAnimatorTrigger("TakeDamage");
        HitStop.Instance?.Stop();
    }
    protected override void GetDestroyed()
    {
        base.GetDestroyed();
        _playerAnimatorController.SetAnimatorTrigger("Die");
    }
}
