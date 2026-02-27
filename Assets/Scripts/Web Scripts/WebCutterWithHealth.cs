using UnityEngine;

/// <summary>
/// Drop-in replacement for WebCutter that respects WebHealth.
/// Use this INSTEAD of WebCutter on your cutter enemies.
/// Original WebCutter.cs is untouched.
/// </summary>
public class WebCutterWithHealth : MonoBehaviour
{
    [Header("Patrol (world positions)")]
    public Transform leftPoint;
    public Transform rightPoint;

    [Tooltip("Seconds for a full round trip")]
    public float period = 3.0f;

    [Header("Wall Detection")]
    public LayerMask wallLayer;

    [Header("Refs")]
    public WebShooter webShooter;

    Rigidbody2D rb;
    Collider2D col;
    Vector2 a, b;
    float t0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Kinematic;

        col = GetComponent<Collider2D>();

        if (webShooter == null)
            webShooter = FindFirstObjectByType<WebShooter>();

        t0 = Time.time;
    }

    void Start()
    {
        if (leftPoint == null || rightPoint == null)
        {
            Debug.LogError("WebCutterWithHealth: leftPoint/rightPoint not set.");
            enabled = false;
            return;
        }

        a = leftPoint.position;
        b = rightPoint.position;
    }

    void FixedUpdate()
    {
        if (period <= 0.01f) period = 0.01f;

        float u = Mathf.PingPong((Time.time - t0) * (2f / period), 1f);
        Vector2 target = Vector2.Lerp(a, b, u);
        Vector2 current = rb.position;
        Vector2 move = target - current;
        float dist = move.magnitude;

        if (dist > 0.001f && col != null)
        {
            RaycastHit2D hit = Physics2D.Raycast(current, move.normalized, dist, wallLayer);
            if (hit.collider != null)
                target = hit.point - move.normalized * 0.05f;
        }

        rb.MovePosition(target);
    }

    void TryCut(Collider2D other)
    {
        if (other == null) return;
        if (!other.CompareTag("Web")) return;

        BoxCollider2D box = other as BoxCollider2D;
        if (box == null) box = other.GetComponent<BoxCollider2D>();
        if (box == null) return;

        // CHECK WEB HEALTH FIRST
        WebHealth wh = box.GetComponent<WebHealth>();
        if (wh != null && !wh.TryHit())
            return; // web survived this hit, don't destroy

        // Web is dead — destroy it
        if (webShooter != null)
            webShooter.DestroyWebByCollider(box);
        else
            Destroy(box.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other) => TryCut(other);
    void OnTriggerStay2D(Collider2D other)  => TryCut(other);
    void OnCollisionEnter2D(Collision2D c)  => TryCut(c.collider);

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (leftPoint != null && rightPoint != null)
        {
            Gizmos.DrawLine(leftPoint.position, rightPoint.position);
            Gizmos.DrawWireSphere(leftPoint.position, 0.1f);
            Gizmos.DrawWireSphere(rightPoint.position, 0.1f);
        }
    }
#endif
}
