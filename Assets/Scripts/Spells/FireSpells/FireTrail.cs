using UnityEngine;

public class FireTrail : MonoBehaviour
{
    [SerializeField] float tickInterval = 0.5f;

    IDamageSource source;
    float radius;
    float nextTick;

    public void Init(IDamageSource source, float radius, float lifetime)
    {
        this.source = source;
        this.radius = radius;
        transform.localScale = Vector3.one * radius * 2f;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (source == null || Time.time < nextTick) return;
        nextTick = Time.time + tickInterval;

        foreach (Collider2D col in Physics2D.OverlapCircleAll(transform.position, radius))
        {
            if (col.CompareTag("Enemy"))
            {
                EnemyStats enemy = col.GetComponentInParent<EnemyStats>();
                if (enemy != null)
                    enemy.TakeDamage(source.CalculateDamage(enemy),Element.Fire);
            }
            else if (col.CompareTag("Prop"))
            {
                if (col.TryGetComponent(out BreakableProps breakable))
                    breakable.TakeDamage(source.CalculateDamage(null));
            }
        }
    }
}
