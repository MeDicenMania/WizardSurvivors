using UnityEngine;

public class BossAttackLine : MonoBehaviour
{
    [SerializeField] SpriteRenderer sr;
    [SerializeField] float damageDelay = 1f;     // segundos antes de dañar
    [SerializeField] float activeTime = 0.3f;    // cuánto dura el golpe real

    float damage;
    float timer;
    bool damaged;
    Vector2 size;
    Vector2 center;
    float angle;

    public void Init(Vector2 origin, Vector2 dir, float length, float width, float damage, float windUp)
    {
        this.damage = damage;
        size = new Vector2(length, width);

        angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        center = origin + dir * (length / 2f);

        transform.position = center;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        transform.localScale = new Vector3(length, width, 1f);

        SetAlpha(0.3f);                                  // aviso
        Destroy(gameObject, damageDelay + activeTime);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!damaged && timer >= damageDelay)
        {
            damaged = true;
            SetAlpha(0.8f);                              
            HitPlayer();
        }
    }

    void HitPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, angle);

        foreach (Collider2D col in hits)
        {
            PlayerStats ps = col.GetComponentInParent<PlayerStats>();
            if (ps != null)
            {
                ps.TakeDamage(damage);
                return;
            }
        }
    }

    void SetAlpha(float a)
    {
        if (sr == null) return;
        Color c = sr.color;
        c.a = a;
        sr.color = c;
    }
}