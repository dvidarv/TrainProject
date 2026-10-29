using System.Collections;
using UnityEngine;

public class Charger : Base_EnemyBehavior
{
    [Header("Charger Settings")]
    [SerializeField] private float chargeMoveSpeed = 5f;
    [SerializeField] private float chargeDuration = 5f;
    protected override void Start()
    {
        base.Start();
        attackTimer = 0f;
    }
    protected override void HandleCombat()
    {
        base.HandleCombat();

        CheckGround();

        attackTimer += Time.deltaTime;

        if (target == null)
            CheckForTarget();
        if (target != null)
            CheckIfTargetIsInAttackRange();
    }

    protected override void PerformAttack()
    {
        base.PerformAttack();
    }
    public void Attack()
    {
        Vector2 direction = (target.transform.position - transform.position).normalized;
        _rigidbody2D.linearVelocity = new Vector2(direction.x * chargeMoveSpeed, _rigidbody2D.linearVelocity.y);
    }

    protected override void OnCombatStateEnter()
    {
        base.OnCombatStateEnter();
        if (onCombatStateEnterJumpToCombatDoOnce && !jumpedToCombat)
        {
            StartCoroutine(JumpToCombatCoroutine());
            jumpedToCombat = true;
        }
        else if (!onCombatStateEnterJumpToCombatDoOnce)
        {
            StartCoroutine(JumpToCombatCoroutine());
        }
    }
    protected override void OnAttackingStateEnter()
    {
        base.OnAttackingStateEnter();
        _enemyAnimationController.SetAnimatorTrigger("Attack");
    }
    public void StartCharging()
    {
        StartCoroutine(ChargingCoroutine());
    }
    private IEnumerator ChargingCoroutine()
    {
        float elapsedTime = 0f;
        while (elapsedTime < chargeDuration)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        _enemyAnimationController.SetAnimatorTrigger("FinishAttack");
    }
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
    }
}
