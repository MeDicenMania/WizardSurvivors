using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor;
public class IceAura : MeleSpells
{
    List <GameObject> markedEnemies;
   protected override void Start()
    {
        base.Start();
       transform.localScale = Vector3.one * SpellData.Speed;
        markedEnemies = new List <GameObject>();
    }
    protected override void OnTriggerEnter2D(Collider2D col)               //nerfeo esta cagada
    {
        if(col.CompareTag("Enemy") && !markedEnemies.Contains(col.gameObject))
        { 
            EnemyStats enemy = col.GetComponent<EnemyStats>();
            enemy.TakeDamage(getCurrentDamage(),Element.Ice);
            markedEnemies.Add(col.gameObject);
        }
        else if (col.CompareTag("Prop"))
        {

            if (col.gameObject.TryGetComponent(out BreakableProps breakable))
            {
                breakable.TakeDamage(getCurrentDamage());

                markedEnemies.Add(col.gameObject);
            }

        }
    }
}
