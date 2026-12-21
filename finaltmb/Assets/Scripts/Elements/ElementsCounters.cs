using UnityEngine;

[CreateAssetMenu(fileName = "ElementChart", menuName = "Elements/Elementos sinergias")]
public class ElementsCounters : ScriptableObject
{
    [SerializeField] private ElementRule[] rules;

    public float GetMultiplier(Element attacker, Element defender)
    {
        foreach (ElementRule rule in rules)
        {
            if (rule.attacker == attacker && rule.defender == defender)
            {
                return rule.multiplier;
            }
        }

        return 1f;
    }
}