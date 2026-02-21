using UnityEngine;

public class MonsterController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Patrol - Simple Mode")]
    public float patrolRange = 3f; // distance left and right from start point

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private int dir = 1;
    private float startX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.freezeRotation = true;
        startX = transform.position.x;
    }

    void Update()
    {
        float x = transform.position.x;

        // Turn around at patrol boundaries
        if (x >= startX + patrolRange) dir = -1;
        if (x <= startX - patrolRange) dir = 1;

        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);

        if (sr != null)
            sr.flipX = (dir == -1);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Turn around if hitting a wall
        if (Mathf.Abs(col.contacts[0].normal.x) > 0.5f)
            dir *= -1;

        if (col.collider.CompareTag("Player"))
        {
            PlayerHealth ph = col.collider.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(1);
        }
    }
}
