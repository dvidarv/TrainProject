using UnityEngine;

public interface IDamageable
{
    bool CanTakeDamage { get; set; }
    bool IsDestroyed { get; set; }
    void TryTakeDamage(int damage);
    void TryHeal(int healAmount);
    void TryGetDestroyed();
}
