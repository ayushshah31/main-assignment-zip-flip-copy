using UnityEngine;

/// <summary>
/// Drop-in replacement for WebCutterController that respects WebHealth.
/// Use this INSTEAD of WebCutterController on your cutter enemies.
/// Original WebCutterController.cs is untouched.
/// </summary>
public class WebCutterControllerWithHealth : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float patrolRange = 3f;

    [Header("Web Cutting")]
    public string webTag = "Web";
    public WebShooter webShooter;

    Rigidbody2D rb;
    float startX;
    int dir = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (webShooter == null)
            webShooter = FindFirstObjectByType<WebShooter>();
    }

    void Start()
    {
        startX = rb.position.x;
        if (patrolRange < 0f) patrolRange = 0f;
        if (speed < 0f) speed = 0f;
    }

    void FixedUpdate()
    {
        Vector2 p = rb.position;
        p.x += dir * speed * Time.fixedDeltaTime;

        float minX = startX - patrolRange;
        float maxX = startX + patrolRange;

        if (p.x >= maxX) { p.x = maxX; dir = -1; }
        else if (p.x <= minX) { p.x = minX; dir = 1; }

        rb.MovePosition(p);
    }

    void TryCut(Collider2D other)
    {
        if (other == null) return;
        if (!other.CompareTag(webTag)) return;

        BoxCollider2D box = other as BoxCollider2D;
        if (box == null) box = other.GetComponent<BoxCollider2D>();
        if (box == null) return;

        // CHECK WEB HEALTH FIRST
        WebHealth wh = box.GetComponent<WebHealth>();
        if (wh != null && !wh.TryHit())
            return; // web survived, don't destroy

        // Web is dead — destroy it
        if (webShooter != null)
        {
            AnalyticsManager.websBroken++;
            webShooter.DestroyWebByCollider(box);
        }
        else
            Destroy(box.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other) => TryCut(other);
    void OnTriggerStay2D(Collider2D other)  => TryCut(other);
}
