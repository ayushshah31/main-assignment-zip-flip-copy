using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    [SerializeField]
    private int currentHealth;
    
    void Start()
    {
        currentHealth = maxHealth;
    }
    
    void Update()
    {
        
    }
    
    public void TakeDamage(int damage)
    {
        
        currentHealth -= damage;
        Debug.Log("Player Health: " + currentHealth + "/" + maxHealth);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        Debug.Log("Player died!");
        // Reload scene or show game over
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}