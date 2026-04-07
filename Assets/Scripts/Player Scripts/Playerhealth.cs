using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 5;
    public int currentHealth;

    [Header("UI - drag from Hierarchy")]
    public GameObject gameOverPanel;

    [Header("Respawn")]
    public Transform respawnPoint;

    private static int persistedHealth = -1;

    [HideInInspector] public int lastCheckpointIndex = -1;

    private bool isInvincible = false;
    private float invincibleDuration = 1.5f;
    private Vector3 startPosition;
    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = (persistedHealth > 0) ? persistedHealth : maxHealth;
        persistedHealth = -1;
        rb = GetComponent<Rigidbody2D>();
        
        if (SceneManager.GetActiveScene().name == "Level 2")
            startPosition = transform.position;
        else if (SceneManager.GetActiveScene().name == "Tutorial")
            startPosition = respawnPoint != null ? respawnPoint.position : transform.position;
        else
            startPosition = respawnPoint != null ? respawnPoint.position : transform.position;
            
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;
        isInvincible = true;

        currentHealth -= damage;
        AnalyticsManager.deaths++;
        AnalyticsManager.deathPositions.Add(AnalyticsManager.PosToString(transform.position));
        Debug.Log("Player Health: " + currentHealth + "/" + maxHealth);

        if (SceneManager.GetActiveScene().name == "Tutorial")
        {
            StartCoroutine(RespawnSequence());
            return;
        }

        if (currentHealth <= 0)
            GameOver();
        else
            StartCoroutine(RespawnSequence());
    }

    IEnumerator RespawnSequence()
    {
        isInvincible = true;

        transform.position = startPosition;

        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (rb != null) rb.constraints = RigidbodyConstraints2D.FreezeAll;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float elapsed = 0f;
        while (elapsed < invincibleDuration)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.15f);
            elapsed += 0.15f;
        }
        if (sr != null) sr.enabled = true;

        if (rb != null) rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        isInvincible = false;
    }

    public static void PersistHealth(int health)
    {
        persistedHealth = health;
    }

    public void SetCheckpoint(Vector3 position, int index)
    {
        startPosition = position;
        lastCheckpointIndex = index;
    }

    void GameOver()
    {
        AnalyticsManager.Instance.Send();
        AnalyticsManager.ResetMetrics();
        Debug.Log("Player died! Game Over.");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}