using System;
using UnityEngine;

public class ExtraLifePowerup : MonoBehaviour
{
    [Header("Powerup Settings")]
    public int LifeAdded = 1;
    public Color powerupColor = Color.white;

    public MessagePopUp messagePopUp;

    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = powerupColor;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        activePowerup(playerHealth);

        Destroy(gameObject);
    }

    public void activePowerup(PlayerHealth playerHealth)
    {

        if (playerHealth.currentHealth == playerHealth.maxHealth)
        {
            messagePopUp.messageTxt = "Already at max Health";
            messagePopUp.messageColor = Color.white;
            messagePopUp.messageDuration = 3f;
            messagePopUp.MsgPopUp();
            return;
        }
        playerHealth.currentHealth = Math.Min(5, playerHealth.currentHealth + LifeAdded);
        messagePopUp.messageTxt = "Extra " + LifeAdded + " Life Added";
        messagePopUp.messageColor = Color.white;
        messagePopUp.messageDuration = 3f;
        messagePopUp.MsgPopUp();
    }
}
