// WebCutter.cs
using UnityEngine;

public class WebCutter : MonoBehaviour
{
    [Header("Patrol (world positions)")]
    public Transform leftPoint;
    public Transform rightPoint;

    [Tooltip("Seconds for a full round trip: left->right->left")]
    public float period = 3.0f;

    [Header("Refs")]
    public WebShooter webShooter;   // assign in inspector (recommended)

    Rigidbody2D rb;
    Vector2 a, b;
    float t0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Kinematic;

        if (webShooter == null)
            webShooter = FindObjectOfType<WebShooter>();

        t0 = Time.time;
    }

    void Start()
    {
        if (leftPoint == null || rightPoint == null)
        {
            Debug.LogError("WebCutter: leftPoint/rightPoint not set.");
            enabled = false;
            return;
        }

        a = leftPoint.position;
        b = rightPoint.position;

        // Force horizontal line if you want strictly horizontal patrol:
        float y = a.y;
        b.y = y;
        a.y = y;
    }

    void FixedUpdate()
    {
        if (period <= 0.01f) period = 0.01f;

        // PingPong from 0..1..0 over a round-trip period
        float u = Mathf.PingPong((Time.time - t0) * (2f / period), 1f);
        Vector2 p = Vector2.Lerp(a, b, u);

        rb.MovePosition(p);
    }

    void TryCut(Collider2D col)
    {
        if (col == null) return;
        if (!col.CompareTag("Web")) return;

        var box = col as BoxCollider2D;
        if (box == null) box = col.GetComponent<BoxCollider2D>();
        if (box == null) return;

        // Use your existing WebShooter API to remove the web properly
        if (webShooter != null)
            webShooter.DestroyWebByCollider(box);
        else
            Destroy(box.gameObject); // fallback
    }

    void OnTriggerEnter2D(Collider2D other) => TryCut(other);
    void OnTriggerStay2D(Collider2D other)  => TryCut(other);

    // If you decide to make cutter collider trigger=false and rely on collisions, keep this too:
    void OnCollisionEnter2D(Collision2D c) => TryCut(c.collider);

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (leftPoint != null && rightPoint != null)
        {
            Vector3 p0 = leftPoint.position;
            Vector3 p1 = rightPoint.position;
            p1.y = p0.y;
            Gizmos.DrawLine(p0, p1);
            Gizmos.DrawWireSphere(p0, 0.1f);
            Gizmos.DrawWireSphere(p1, 0.1f);
        }
    }
#endif
}
