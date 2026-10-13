using UnityEngine;
using UnityEngine.Events;

public class Base_Health : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    [Header("Bool Settings")]
    private bool canTakeDamage;
    private bool isDestroyed;
    public bool CanTakeDamage { get => canTakeDamage; set => canTakeDamage = value; }
    public bool IsDestroyed { get => isDestroyed; set => isDestroyed = value; }

    [Header("Unity Events")]
    public UnityEvent OnDamageTaken;
    public UnityEvent OnDestroyed;
    public UnityEvent OnHealed;

    protected virtual void Awake()
    {
        
    }
    protected virtual void Start()
    {
        currentHealth = maxHealth;
        CanTakeDamage = true;
        IsDestroyed = false;
    }
    public virtual void TryTakeDamage(int damage)
    {
        if(CanTakeDamage && !IsDestroyed)
        {
            TakeDamage(damage);
        }
    }
    protected virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        OnDamageTaken?.Invoke();
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            TryGetDestroyed();
        }
    }
    public virtual void TryGetDestroyed()
    {
        if (!IsDestroyed)
        {
            GetDestroyed();
        }
    }
    protected virtual void GetDestroyed()
    {
        IsDestroyed = true;
        OnDestroyed?.Invoke();
    }

    public virtual void TryHeal(int healAmount)
    {
        if (CanTakeDamage && !IsDestroyed)
        {
            Heal(healAmount);
        }
    }
    protected virtual void Heal(int healAmount)
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += healAmount;
            OnHealed?.Invoke();
            if (currentHealth > maxHealth)
            {
                currentHealth = maxHealth;
            }
        }
    }

    //Debugging

    [ContextMenu("Debug Take 1 Damage")]
    private void DebugTake1Damage()
    {
        TryTakeDamage(1);
    }
    [ContextMenu("Debug Heal 1")]
    private void DebugHeal1()
    {
        TryHeal(1);
    }
    [ContextMenu("Debug Get Destroyed")]
    private void DebugGetDestroyed()
    {
        TryGetDestroyed();
    }
}
