using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class MonsterController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Detection")]
    public LayerMask groundMask;
    public float groundCheckDist = 0.08f;
    public float wallCheckDist = 0.18f;
    public float edgeCheckDist = 0.35f;

    [Header("Turn Control")]
    public float turnCooldown = 0.15f;

    [Header("Tags")]
    public string playerTag = "Player";
    public string spikeTag = "Spike";
    public string lavaTag = "LavaHazard";

    [Header("Web Cutting")]
    public string webTag = "Web";

    Rigidbody2D rb;
    Collider2D col;
    SpriteRenderer visualSr;   // use the child's renderer

    int dir = 1;
    float turnCdTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        rb.freezeRotation = true;

        // Get SpriteRenderer on child named "Visual"
        Transform visual = transform.Find("Visual");
        visualSr = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
    }

    void FixedUpdate()
    {
        if (TimeFreezeManager.isFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 down = GravityManager.Instance.Down.normalized;
        Vector2 right = new Vector2(-down.y, down.x);

        // Grounded gate: only patrol when touching ground.
        if (!IsGrounded(down)) return;

        if (turnCdTimer > 0f) turnCdTimer -= Time.fixedDeltaTime;

        // Decide turning first: avoid "set velocity then immediately flip" problem.
        Vector2 fwd = right * dir;

        bool hitWall = HitWallUpperBody(fwd, down);
        bool hasGround = HasGroundAhead(fwd, down);

        if (turnCdTimer <= 0f && (hitWall || !hasGround))
        {
            dir *= -1;
            turnCdTimer = turnCooldown;
            fwd = right * dir;

            // Flip the Visual child's sprite when direction changes
            if (visualSr != null)
                visualSr.flipX = (dir == -1);
        }

        // Apply tangent patrol speed; keep gravity-axis velocity.
        Vector2 v = rb.linearVelocity;
        float gComp = Vector2.Dot(v, down);
        rb.linearVelocity = fwd * moveSpeed + down * gComp;

        // Optional: also set flip in every frame (safer if you modify dir elsewhere)
        if (visualSr != null)
            visualSr.flipX = (dir == -1); // or dir < 0
    }

    bool IsGrounded(Vector2 down)
    {
        Bounds b = col.bounds;
        Vector2 origin = (Vector2)b.center + down * (ExtentAlong(b, down) + 0.02f);

        Debug.DrawRay(origin, down * groundCheckDist, Color.green);
        return Physics2D.Raycast(origin, down, groundCheckDist, groundMask).collider != null;
    }

    bool HitWallUpperBody(Vector2 fwd, Vector2 down)
    {
        Bounds b = col.bounds;

        // Cast from upper-front area so we don't hit the floor.
        float extFwd = ExtentAlong(b, fwd);
        float extDown = ExtentAlong(b, down);

        Vector2 origin = (Vector2)b.center
                         + fwd.normalized * (extFwd + 0.01f)
                         - down.normalized * (extDown * 0.35f);

        Debug.DrawRay(origin, fwd.normalized * wallCheckDist, Color.red);

        return Physics2D.Raycast(origin, fwd, wallCheckDist, groundMask).collider != null;
    }

    bool HasGroundAhead(Vector2 fwd, Vector2 down)
    {
        Bounds b = col.bounds;

        float extFwd = ExtentAlong(b, fwd);
        float extDown = ExtentAlong(b, down);

        Vector2 center = (Vector2)b.center
                         + fwd.normalized * (extFwd + 0.02f)
                         + down.normalized * (extDown + 0.01f);

        Vector2 side = new Vector2(-down.y, down.x).normalized;
        float sideOffset = 0.08f;

        Vector2 origin1 = center;
        Vector2 origin2 = center + side * sideOffset;
        Vector2 origin3 = center - side * sideOffset;

        Debug.DrawRay(origin1, down.normalized * edgeCheckDist, Color.blue);
        Debug.DrawRay(origin2, down.normalized * edgeCheckDist, Color.cyan);
        Debug.DrawRay(origin3, down.normalized * edgeCheckDist, Color.cyan);

        bool hit1 = Physics2D.Raycast(origin1, down, edgeCheckDist, groundMask).collider != null;
        bool hit2 = Physics2D.Raycast(origin2, down, edgeCheckDist, groundMask).collider != null;
        bool hit3 = Physics2D.Raycast(origin3, down, edgeCheckDist, groundMask).collider != null;

        return hit1 || hit2 || hit3;
    }

    float ExtentAlong(Bounds b, Vector2 dir)
    {
        Vector2 a = new Vector2(Mathf.Abs(dir.x), Mathf.Abs(dir.y));
        return b.extents.x * a.x + b.extents.y * a.y;
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        Collider2D other = c.collider;
        if (other == null) return;

        if (other.CompareTag(playerTag))
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                AnalyticsManager.deathsByMonster++;
                AnalyticsManager.monsterDeathPositions.Add(
                    AnalyticsManager.PosToString(other.transform.position));
                ph.TakeDamage(1);
            }
        }

        if (other.CompareTag(spikeTag) || other.CompareTag(lavaTag))
        {
            Destroy(gameObject);
        }
    }

    void TryCut(Collider2D col)
    {
        if (col == null || !col.CompareTag(webTag)) return;

        col.GetComponent<WebHealth>()?.Damage();
    }

    void OnTriggerEnter2D(Collider2D other) => TryCut(other);
    void OnTriggerStay2D(Collider2D other) => TryCut(other);
}