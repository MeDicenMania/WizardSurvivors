using UnityEngine;

public class BaseDamage : IDamageSource
{
    private float baseDamage;
    private float playerMultiplier;

    public BaseDamage(float baseDamage, float playerMultiplier)
    {
        this.baseDamage = baseDamage;
        this.playerMultiplier = playerMultiplier;
    }

    public float CalculateDamage(EnemyStats target)
    {
        return baseDamage * playerMultiplier;
    }
}