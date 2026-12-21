using UnityEngine;

public class BossAnim : MonoBehaviour
{
    Animator animator;
    SpriteRenderer sr;
    Vector2 lastPos;

    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        lastPos = transform.position;
    }

    void Update()
    {
        Vector2 delta = (Vector2)transform.position - lastPos;
        lastPos = transform.position;

        bool moving = delta.sqrMagnitude > 0.00001f;
        animator.SetBool("moving", moving);

        if (moving)
        {
            Vector2 dir = delta.normalized;
            animator.SetFloat("moveX", dir.x);
            animator.SetFloat("moveY", dir.y);
        }
     
    }
}