using UnityEngine;

public class FireballArea : MonoBehaviour
{
   
    [SerializeField] float destroyDelay = 0.5f;

    IDamageSource damageSource;

    public void Explode(IDamageSource source,float radius)
    {
        damageSource = source;
        radius = GetComponent<SpellSystem>().spellData.Pierce;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position,radius);
        transform.localScale = Vector3.one * radius * 2f;
        foreach (Collider2D col in hits)
        {
            if (col.CompareTag("Enemy"))
            {
                EnemyStats enemy = col.GetComponentInParent<EnemyStats>();
                if (enemy != null)
                    enemy.TakeDamage(damageSource.CalculateDamage(enemy),Element.Fire);
            }
            else if (col.CompareTag("Prop"))
            {
                if (col.TryGetComponent(out BreakableProps breakable))
                    breakable.TakeDamage(damageSource.CalculateDamage(null));
            }
        }


        Destroy(gameObject, destroyDelay);
    }

   
}