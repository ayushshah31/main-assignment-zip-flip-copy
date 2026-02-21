using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("UI - drag from Hierarchy")]
    public Text livesText;
    public GameObject gameOverPanel;

    [Header("Respawn")]
    public Transform respawnPoint;

    private bool isInvincible = false;
    private float invincibleDuration = 1.5f;
    private Vector3 startPosition;
    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        startPosition = respawnPoint != null ? respawnPoint.position : transform.position;
        UpdateUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHealth -= damage;
        Debug.Log("Player Health: " + currentHealth + "/" + maxHealth);
        UpdateUI();

        if (currentHealth <= 0)
            GameOver();
        else
            StartCoroutine(RespawnSequence());
    }

    IEnumerator RespawnSequence()
    {
        isInvincible = true;

        // Teleport to start
        transform.position = startPosition;

        // Stop all velocity
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // FREEZE player during blink so they can't move into lava
        if (rb != null) rb.constraints = RigidbodyConstraints2D.FreezeAll;

        // Flash sprite
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float elapsed = 0f;
        while (elapsed < invincibleDuration)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.15f);
            elapsed += 0.15f;
        }
        if (sr != null) sr.enabled = true;

        // UNFREEZE - restore normal movement
        if (rb != null) rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        isInvincible = false;
    }

    void GameOver()
    {
        Debug.Log("Player died! Game Over.");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void UpdateUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + currentHealth;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
