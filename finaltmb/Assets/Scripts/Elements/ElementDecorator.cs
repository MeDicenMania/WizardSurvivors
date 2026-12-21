using UnityEngine;

public class ElementalDamageDecorator : DamageDecorator
{
    private Element element;
    private ElementsCounters chart;

    public ElementalDamageDecorator(IDamageSource damage, Element element, ElementsCounters chart)
        : base(damage)
    {
        this.element = element;
        this.chart = chart;
    }

    public override float CalculateDamage(EnemyStats target)
    {
        float inner = base.CalculateDamage(target);

        if (target == null) return inner;

        float multiplier = chart.GetMultiplier(element, target.currentElement);

        return inner * multiplier;
    }
}