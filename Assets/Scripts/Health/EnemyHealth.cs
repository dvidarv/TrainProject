using UnityEngine;

public class EnemyHealth : Base_Health
{
    protected override void Start()
    {
        base.Start();
        CanTakeDamage = false; // Enemies cannot take damage at the start of the game
    }
}
