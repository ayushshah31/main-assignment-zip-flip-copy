using UnityEngine;

public class LavaHazard : MonoBehaviour
{
    [Header("Damage Settings")]
    private int damageAmount = 100;
    
    [Header("Visual Effects")]
    public float bubbleSpawnInterval = 0.3f;
    public Color lavaGlowColor = new Color(1f, 0.3f, 0f, 1f);

    private float bubbleTimer;
    private SpriteRenderer spriteRenderer;

    public GameObject player;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Add glow effect if you have a material with emission
        if (spriteRenderer != null)
        {
            spriteRenderer.material.SetColor("_EmissionColor", lavaGlowColor);
        }
    }
    
    void Update()
    {
        // Animate lava color
        if (spriteRenderer != null)
        {
            float pulse = Mathf.Sin(Time.time * 2f) * 0.2f + 0.8f;
            Color baseColor = new Color(1f, 0.3f + pulse * 0.2f, 0f, 1f);
            spriteRenderer.color = baseColor;
        }
        
        // Spawn bubble particles
        bubbleTimer -= Time.deltaTime;
        if (bubbleTimer <= 0f)
        {
            SpawnBubble();
            bubbleTimer = bubbleSpawnInterval;
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DamagePlayer();
        }
    }

    
    void DamagePlayer()
    {
        var playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
        }
        else
        {
            Debug.Log("Player took " + damageAmount + " damage from lava!");
        }
    }
    
    void SpawnBubble()
    {
        Vector3 spawnPos = transform.position;
        spawnPos.x += Random.Range(-GetComponent<Collider2D>().bounds.extents.x, 
                                     GetComponent<Collider2D>().bounds.extents.x);
        spawnPos.y = GetComponent<Collider2D>().bounds.min.y + 0.2f;
        
        GameObject bubble = new GameObject("LavaBubble");
        bubble.transform.position = spawnPos;
        
        SpriteRenderer bubbleSprite = bubble.AddComponent<SpriteRenderer>();
        bubbleSprite.sprite = CreateCircleSprite();
        bubbleSprite.color = new Color(1f, 0.8f, 0f, 0.6f);
        bubbleSprite.sortingOrder = spriteRenderer.sortingOrder + 1;
        
        LavaBubble bubbleScript = bubble.AddComponent<LavaBubble>();
        bubbleScript.Initialize();
    }
    
    Sprite CreateCircleSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(16, 16));
                pixels[y * 32 + x] = dist < 12 ? Color.white : Color.clear;
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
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