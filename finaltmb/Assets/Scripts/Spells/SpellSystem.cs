using UnityEngine;


public class SpellSystem : MonoBehaviour
{
    [Header("Spell Stats")]

    public SpellsScriptableObjects spellData;
    
    public float currentCooldown;
   

    protected PlayerController pc;

    protected PlayerStats playerStats;
    [SerializeField] protected ElementsCounters chart;


    protected virtual void Start()
    {
        pc = FindAnyObjectByType<PlayerController>();
        playerStats = FindAnyObjectByType<PlayerStats>();

        currentCooldown = spellData.Cooldown;
    }

    protected IDamageSource BuildDamageSource()
    {
        IDamageSource damage = new BaseDamage(spellData.Damage, playerStats.CurrentDamage);

        if (spellData.Element != Element.None)
        {
            damage = new ElementalDamageDecorator(damage, spellData.Element, chart);
        }

        return damage;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        currentCooldown -= Time.deltaTime;


        if(currentCooldown <= 0f)
        {
            Cast();
        }
    }



    protected virtual void Cast()
    {
        currentCooldown = spellData.Cooldown;
    }
}
