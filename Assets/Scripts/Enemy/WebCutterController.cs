using UnityEngine;

public class WebCutterController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float patrolRange = 3f;

    [Header("Web Cutting")]
    public string webTag = "Web";

    Rigidbody2D rb;
    SpriteRenderer visualSr;   // will point to the "Visual" child's renderer

    float startX;
    int dir = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        // Get SpriteRenderer on child named "Visual"
        Transform visual = transform.Find("Visual");
        visualSr = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
    }

    void Start()
    {
        startX = rb.position.x;
        if (patrolRange < 0f) patrolRange = 0f;
        if (speed < 0f) speed = 0f;
    }

    void FixedUpdate()
    {
        if (TimeFreezeManager.isFrozen) return;

        Vector2 p = rb.position;
        p.x += dir * speed * Time.fixedDeltaTime;

        float minX = startX - patrolRange;
        float maxX = startX + patrolRange;

        if (p.x >= maxX)
        {
            p.x = maxX;
            dir = -1;
            // Flip the Visual sprite when changing to left
            if (visualSr != null) visualSr.flipX = true;
        }
        else if (p.x <= minX)
        {
            p.x = minX;
            dir = 1;
            // Flip the Visual sprite when changing to right
            if (visualSr != null) visualSr.flipX = false;
        }

        rb.MovePosition(p);
    }

    void TryCut(Collider2D col)
    {
        if (col == null || !col.CompareTag(webTag)) return;

        WebHealth wh = col.GetComponent<WebHealth>();
        if (wh != null)
        {
            AnalyticsManager.websBroken++;
            AnalyticsManager.webBrokenPositions.Add(
                AnalyticsManager.PosToString(col.transform.position));
            wh.Damage();
        }
    }

    void OnTriggerEnter2D(Collider2D other) => TryCut(other);
    void OnTriggerStay2D(Collider2D other) => TryCut(other);
}