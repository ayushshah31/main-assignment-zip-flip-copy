using UnityEngine;

public class MonsterController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Patrol - Simple Mode")]
    public float patrolRange = 3f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private int dir = 1;

    // Patrol state (world-space)
    private Vector2 patrolCenter;
    private Vector2 patrolDir;   // direction of patrol axis, rotates on visible flip

    private GravityAffected _gravAffected;
    private float _lastRespondedAngle = 0f;

    void Awake()
    {
        _gravAffected = GetComponent<GravityAffected>();
        if (_gravAffected == null)
            _gravAffected = gameObject.AddComponent<GravityAffected>();

        _gravAffected.OnAffectedByFlip += OnFlipAffected;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.freezeRotation = true;
        patrolCenter = transform.position;
        patrolDir = Vector2.right;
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

        // Rotate patrol direction and center around current position
        patrolDir = RotateVector(patrolDir, flipDelta);
        patrolCenter = RotatePointAround(patrolCenter, (Vector2)transform.position, flipDelta);
    }

    Vector2 RotateVector(Vector2 v, float angleDeg)
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }

    Vector2 RotatePointAround(Vector2 point, Vector2 pivot, float angleDeg)
    {
        return pivot + RotateVector(point - pivot, angleDeg);
    }

    void Update()
    {
        // Project position onto patrol axis
        float pos = Vector2.Dot((Vector2)transform.position - patrolCenter, patrolDir);

        if (pos >= patrolRange) dir = -1;
        if (pos <= -patrolRange) dir = 1;

        // Movement along patrol direction + preserve gravity component
        Vector2 down = GravityManager.Instance.Down;
        float gravityComponent = Vector2.Dot(rb.linearVelocity, down);
        rb.linearVelocity = patrolDir * (dir * moveSpeed) + down * gravityComponent;

        if (sr != null)
            sr.flipX = (dir == -1);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Turn around if hitting a wall (check normal against patrol direction)
        if (Mathf.Abs(Vector2.Dot(col.contacts[0].normal, patrolDir)) > 0.5f)
            dir *= -1;

        if (col.collider.CompareTag("Player"))
        {
            PlayerHealth ph = col.collider.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(1);
        }
    }
}
