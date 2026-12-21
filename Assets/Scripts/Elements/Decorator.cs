using UnityEngine;

public abstract class DamageDecorator : IDamageSource
{
    protected IDamageSource decoratedDamage;

    public DamageDecorator(IDamageSource damage)
    {
        decoratedDamage = damage;
    }

    public virtual float CalculateDamage(EnemyStats target)
    {
        return decoratedDamage.CalculateDamage(target);
    }
}