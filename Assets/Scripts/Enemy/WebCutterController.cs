using UnityEngine;

public class WebCutterController : MonoBehaviour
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

    void TryCut(Collider2D col)
    {
        if (col == null) return;
        if (!col.CompareTag(webTag)) return;

        BoxCollider2D box = col as BoxCollider2D;
        if (box == null) box = col.GetComponent<BoxCollider2D>();
        if (box == null) return;

       webShooter.DestroyWebByCollider(box);
    }

    void OnTriggerEnter2D(Collider2D other) => TryCut(other);
    void OnTriggerStay2D(Collider2D other) => TryCut(other);
}