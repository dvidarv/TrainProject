using UnityEngine;

public enum EnemyState
{
    PreCombat,
    Combat,
    Dead
}
public class Base_EnemyBehavior : MonoBehaviour
{
    [Header("Enemy State")]
    [SerializeField] private EnemyState initialState = EnemyState.PreCombat;
    private EnemyState currentState;

    [Header("Weapon Settings")]
    [SerializeField] private Transform weaponPoint;
    [SerializeField] protected Weapon weapon;

    protected virtual void Awake()
    {
        if (weaponPoint != null && weapon != null)
        {
            weapon = Instantiate(weapon, weaponPoint.position, weaponPoint.rotation, weaponPoint);
        }
    }
    protected virtual void Start()
    {
        ChangeState(initialState);
    }

    protected void FireWeapon()
    {
        if (weapon != null)
        {
            weapon.Shoot();
        }
    }

    private void ChangeState(EnemyState state)
    {
        if (currentState != state)
        {
            OnStateExit();
            currentState = state;
            OnStateEnter();
        }
    }


    private void Update()
    {
        switch (currentState)
        {
            case EnemyState.PreCombat:
                HandlePreCombat();
                break;
            case EnemyState.Combat:
                HandleCombat();
                break;
            case EnemyState.Dead:
                HandleDead();
                break;
        }
    }

    // Handle state transitions (ENTER and EXIT)
    private void OnStateEnter()
    {
        switch (currentState)
        {
            case EnemyState.PreCombat:
                OnPreCombatStateEnter();
                break;
            case EnemyState.Combat:
                OnCombatStateEnter();
                break;
            case EnemyState.Dead:
                OnDeadStateEnter();
                break;
        }
    }
    private void OnStateExit()
    {
        switch (currentState)
        {
            case EnemyState.PreCombat:
                OnPreCombatStateExit();
                break;
            case EnemyState.Combat:
                OnCombatStateExit();
                break;
            case EnemyState.Dead:
                OnDeadStateExit();
                break;
        }
    }


    // Handle state-specific behavior (UPDATE)
    protected virtual void HandlePreCombat()
    {
        // Handle pre-combat behavior
    }

    protected virtual void HandleCombat()
    {
        // Handle combat behavior
    }

    protected virtual void HandleDead()
    {
        // Handle dead behavior
    }



    // State transition methods (ENTER and EXIT)
    protected virtual void OnPreCombatStateEnter()
    {
        // Handle entering pre-combat state
    }
    protected virtual void OnPreCombatStateExit()
    {
        // Handle exiting pre-combat state
    }
    protected virtual void OnCombatStateEnter()
    {
        // Handle entering combat state
    }
    protected virtual void OnCombatStateExit()
    {
        // Handle exiting combat state
    }
    protected virtual void OnDeadStateEnter()
    {
        // Handle entering dead state
    }
    protected virtual void OnDeadStateExit()
    {
        // Handle exiting dead state
    }

    public void StartCombat()
    {
        ChangeState(EnemyState.Combat);
    }

    protected void AimWeaponAt(Vector2 targetPosition)
    {
        if (weapon != null && weaponPoint != null)
        {
            Vector2 direction = (targetPosition - (Vector2)weaponPoint.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            weaponPoint.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}