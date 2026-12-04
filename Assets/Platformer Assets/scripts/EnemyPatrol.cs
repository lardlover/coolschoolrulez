using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator animator; 

    public Transform pointLeft;
    public Transform pointRight;
    public float speed = 4;

    public bool takingDamage = false;
    public bool isDead = false;

    private Transform currentpoint;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        currentpoint = pointRight.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 point = currentpoint.position - transform.position;
        if (takingDamage)
        {
            if (currentpoint == pointRight) rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            else rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        if (isDead) Destroy(gameObject);
        if (Mathf.Abs(transform.position.x - currentpoint.position.x) < 0.5f)
        {
            if (currentpoint == pointRight)
            {
                currentpoint = pointLeft;
                sprite.flipX = true;
            }
            else
            {
                currentpoint = pointRight;
                sprite.flipX = false;
                
                
            }
        }
    }
    public void GotHit()
    {
        animator.Play("enemy_death");
    }
}