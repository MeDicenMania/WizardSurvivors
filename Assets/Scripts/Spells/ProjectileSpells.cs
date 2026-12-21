using Unity.VisualScripting;
using UnityEngine;

public class ProjectileSpells : MonoBehaviour
{

    protected Vector3 direction;
    public float destroyDelay;
    public SpellsScriptableObjects spellData;
    protected IDamageSource damageSource;


    protected float currentDamage;
    protected float currentSpeed;
    protected float currentCooldown;
    protected float currentPierce;


     void Awake()
    {
        currentCooldown = spellData.Cooldown;
        currentSpeed = spellData.Speed;
        currentPierce = spellData.Pierce;
    }

    protected virtual void Start()
    {
        Destroy(gameObject, destroyDelay);
    }

    public void SetDamageSource(IDamageSource source)
    {
        damageSource = source;
    }

   
    // Apunta el proyectil en 360 grados
    public void DirectionCheck(Vector3 dir)
    {
        direction = dir.sqrMagnitude > 0f ? dir.normalized : Vector3.right;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    protected virtual void OnTriggerEnter2D(Collider2D col)                        //CALCULO DE DAÑOS LOS PROPS TIENEN VIDA Y SE ROMPEN Y BUENO LOS ENEMIGOS TBM
    {
        if(col.CompareTag("Enemy"))
        {
            EnemyStats enemy = col.GetComponent<EnemyStats>();
            float dmg = damageSource.CalculateDamage(enemy);
            //Debug.Log($"{enemy.name} (elemento {enemy.currentElement}) -> daño {dmg}");   //LOGS SACAR DSP!!!!!
           

            enemy.TakeDamage(damageSource.CalculateDamage(enemy),spellData.Element);
            Pierce();
        } 
        else if (col.CompareTag("Prop"))
        {

            if(col.gameObject.TryGetComponent(out BreakableProps breakable))
            {
                breakable.TakeDamage(damageSource.CalculateDamage(null));
                Pierce();
            }

        }
    }
    void Pierce()
    {
        currentPierce--;
        if( currentPierce < 0)
        {
            Destroy(gameObject);
        }
    }


}
