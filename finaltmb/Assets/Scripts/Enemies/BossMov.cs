using UnityEngine;

public class BossMovement : MonoBehaviour
{
    [Header("Ataque (propios del boss)")]
    [SerializeField] float attackStopTime = 3f;
    [SerializeField] float attackCooldown = 5f;
    [SerializeField] GameObject attackLinePrefab;
    [SerializeField] float attackLength = 6f;
    [SerializeField] float attackWidth = 1f;

    EnemyStats enemy;
    Transform player;
    Animator animator;
    float nextAttackTime;
    float moveResumeTime;

    void Start()
    {
        enemy = GetComponent<EnemyStats>();
        animator = GetComponent<Animator>();
        FindPlayer();
    }

    void FindPlayer()
    {
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null) player = pc.transform;
    }

    void Update()
    {
        if (player == null) { FindPlayer(); return; }
        if (enemy == null) { enemy = GetComponent<EnemyStats>(); if (enemy == null) return; }

        if (Time.time < moveResumeTime)
        {
            animator.SetBool("moving", false);
            return;
        }

        Move();
    }

    void Move()
    {
        Vector2 oldPos = transform.position;

        transform.position = Vector2.MoveTowards(
            transform.position, player.position,
            enemy.currentMoveSpeed * Time.deltaTime);

        Vector2 delta = (Vector2)transform.position - oldPos;
        bool moving = delta.sqrMagnitude > 0.00001f;

        animator.SetBool("moving", moving);

        if (moving)
        {
            Vector2 dir = delta.normalized;
            animator.SetFloat("moveX", dir.x);
            animator.SetFloat("moveY", dir.y);
        }
    }

    void OnCollisionEnter2D(Collision2D col) { TryAttack(col); }
    void OnCollisionStay2D(Collision2D col) { TryAttack(col); }

    void TryAttack(Collision2D col)
    {
        if (Time.time < nextAttackTime) return;
        if (col.collider.GetComponentInParent<PlayerStats>() == null) return;

        Attack();
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;
        moveResumeTime = Time.time + attackStopTime;

        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;

        animator.SetBool("moving", false);
        animator.SetFloat("moveX", dir.x);
        animator.SetFloat("moveY", dir.y);
        animator.SetTrigger("attack");

        GameObject go = Instantiate(attackLinePrefab);
        go.GetComponent<BossAttackLine>().Init(
            transform.position, dir, attackLength, attackWidth, enemy.currentDamage, 0f);
    }
}