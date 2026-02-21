// WebCutter.cs
using UnityEngine;

public class WebCutter : MonoBehaviour
{
    [Header("Patrol (world positions)")]
    public Transform leftPoint;
    public Transform rightPoint;

    [Tooltip("Seconds for a full round trip: left->right->left")]
    public float period = 3.0f;

    [Header("Wall Detection")]
    public LayerMask wallLayer;

    [Header("Refs")]
    public WebShooter webShooter;   // assign in inspector (recommended)

    Rigidbody2D rb;
    Collider2D col;
    Vector2 a, b;
    float t0;

    GravityAffected _gravAffected;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Kinematic;

        col = GetComponent<Collider2D>();

        if (webShooter == null)
            webShooter = FindObjectOfType<WebShooter>();

        _gravAffected = GetComponent<GravityAffected>();
        if (_gravAffected == null)
            _gravAffected = gameObject.AddComponent<GravityAffected>();

        _gravAffected.OnAffectedByFlip += OnFlipAffected;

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
    }

    void OnDestroy()
    {
        if (_gravAffected != null)
            _gravAffected.OnAffectedByFlip -= OnFlipAffected;
    }

    void OnFlipAffected(float newAngle)
    {
        float flipDelta = Mathf.DeltaAngle(_lastRespondedAngle, newAngle);
        _lastRespondedAngle = newAngle;

        Vector2 pivot = (a + b) * 0.5f;
        a = RotatePointAround(a, pivot, flipDelta);
        b = RotatePointAround(b, pivot, flipDelta);
    }

    float _lastRespondedAngle = 0f;

    Vector2 RotatePointAround(Vector2 point, Vector2 pivot, float angleDeg)
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        Vector2 offset = point - pivot;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        Vector2 rotated = new Vector2(
            offset.x * cos - offset.y * sin,
            offset.x * sin + offset.y * cos
        );
        return pivot + rotated;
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

    void TryCut(Collider2D col)
    {
        if (col == null) return;
        if (!col.CompareTag("Web")) return;

        var box = col as BoxCollider2D;
        if (box == null) box = col.GetComponent<BoxCollider2D>();
        if (box == null) return;

        if (webShooter != null)
            webShooter.DestroyWebByCollider(box);
        else
            Destroy(box.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other) => TryCut(other);
    void OnTriggerStay2D(Collider2D other)  => TryCut(other);

    void OnCollisionEnter2D(Collision2D c) => TryCut(c.collider);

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
