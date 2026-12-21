using UnityEngine;
using UnityEngine.Pool;

public class EnemyStats : MonoBehaviour, IEnemy
{
    [Header("Factory ID")]
    [SerializeField] protected string id;
    public string Id => string.IsNullOrEmpty(id) ? gameObject.name : id;
    public GameObject GameObject => gameObject;

    // Referencia al ObjectPool de UnityEngine.Pool (Patrón Pool del PDF)
    private IObjectPool<EnemyStats> objectPool;
    private bool isReleasedToPool = false;

    [Header("Stats (Flyweight)")]
    public EnemyScriptableOjbects enemyData;
    EnemyPool pool;
    public float currentMoveSpeed;
    public float currentHealth;
    public float currentDamage;

    EnemyHitFeedback feedback;

    public Element currentElement;
    public float despawnDistance = 40f;
    protected Transform player;
    public bool dealsContactDamage = true;
    protected virtual void Awake()
    {
        pool = FindAnyObjectByType<EnemyPool>();
        ResetStats();
        feedback = GetComponent<EnemyHitFeedback>();
    }

    protected virtual void Start()
    {
        PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();
        if (playerStats != null)
        {
            player = playerStats.transform;
        }
    }

    public void SetPool(IObjectPool<EnemyStats> poolRef)
    {
        objectPool = poolRef;
    }

  
    public virtual void Initialize(Vector3 spawnPosition)
    {
        isReleasedToPool = false;
        transform.position = spawnPosition;
        ResetStats();
    }

    protected void ResetStats()
    {
        if (enemyData != null)
        {
            currentDamage = enemyData.Damage;
            currentHealth = enemyData.MaxHealth;
            currentMoveSpeed = enemyData.MoveSpeed;
            currentElement = enemyData.Element;
        }
    }

    protected virtual void Update()
    {
        if (player != null && Vector2.Distance(transform.position, player.position) >= despawnDistance)
        {
            ReturnEnemy();
        }
    }

    public void TakeDamage(float dmg, Element element = Element.None)
    {
        if (feedback != null) feedback.Play(element);
      
        currentHealth -= dmg;

        if (currentHealth <= 0f)
        {
            Kill();
        }
    }

    public virtual void Attack(PlayerStats targetPlayer)
    {
        if (targetPlayer != null)
        {
            targetPlayer.TakeDamage(currentDamage);
        }
    }

    protected virtual void Kill()
    {
        if (isReleasedToPool) return;

        Spawner sp = FindAnyObjectByType<Spawner>();
        if (sp != null)
        {
            sp.OnEnemyKill();
        }

       
        ExperienceDrop expDrop = GetComponent<ExperienceDrop>();
        if (expDrop != null)
        {
            expDrop.SpawnDrop();
        }

        Deactivate();
    }

   
    public virtual void Deactivate()
    {
        if (objectPool != null)
        {
            if (!isReleasedToPool)
            {
                isReleasedToPool = true;
                objectPool.Release(this);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnCollisionStay2D(Collision2D col)
    {
        if (!dealsContactDamage) return;
        
            if (col.gameObject.CompareTag("Player"))
            {
                PlayerStats targetPlayer = col.gameObject.GetComponent<PlayerStats>();
                Attack(targetPlayer);
            }
        

    }

    protected void ReturnEnemy()
    {
        Spawner sp = FindAnyObjectByType<Spawner>();
        if (sp != null && sp.relativeSpawnPoints.Count > 0)
        {
            transform.position = player.position + sp.relativeSpawnPoints[Random.Range(0, sp.relativeSpawnPoints.Count)].position;
        }
    }
}
