using UnityEngine;

public class EnemyRedDog : Enemy
{
    public Transform groundCheck;
    public Transform wallCheck;
    public LayerMask layerMask;

    private bool isGrounded;
    private bool isWalled;

    public float speed = 1f;
    private int Direction = -1;
 public float  radius = 0.1f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Flip();
        rb.linearVelocity = new Vector2(Direction * speed, rb.linearVelocity.y);
    }


private void Flip()
{
    isGrounded = Physics2D.OverlapCircle(groundCheck.position, radius, layerMask);         
        isWalled = Physics2D.OverlapCircle(wallCheck.position, radius, layerMask);

        if (!isGrounded || isWalled)
        {
            Direction *= -1;
            transform.localScale = new Vector3(-transform.localScale.x, 1, 1);
        }
}


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, radius);
        Gizmos.DrawWireSphere(wallCheck.position, radius);
    }
}
