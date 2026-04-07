using UnityEngine;

public class LavaHazard : MonoBehaviour
{
    public bool killsMonsters = true;

    void Start()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth ph = collision.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                AnalyticsManager.deathsByLava++;
                AnalyticsManager.lavaDeathPositions.Add(
                    AnalyticsManager.PosToString(collision.transform.position));
                ph.TakeDamage(1);
            }
        }

        if (killsMonsters && collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
        }
    }
}

public class LavaBubble : MonoBehaviour
{
    private float lifetime = 1f;
    private float speed = 0.5f;
    private SpriteRenderer sprite;

    public void Initialize()
    {
        sprite = GetComponent<SpriteRenderer>();
        speed = Random.Range(0.3f, 0.8f);
    }

    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;

        lifetime -= Time.deltaTime;
        if (lifetime <= 0f)
        {
            Destroy(gameObject);
        }

        Color col = sprite.color;
        col.a = lifetime;
        sprite.color = col;

        float scale = 0.3f + (1f - lifetime) * 0.2f;
        transform.localScale = Vector3.one * scale;
    }
}
