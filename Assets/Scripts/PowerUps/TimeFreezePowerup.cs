using UnityEngine;

public class TimeFreezePowerup : MonoBehaviour
{
    [Header("Powerup Settings")]
    public int timeFreezeDuration = 10;
    public Color powerupColor = Color.black;

    public MessagePopUp messagePopUp;

    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = powerupColor;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        activePowerup();
        Destroy(gameObject);
    }

    public void activePowerup()
    {
        TimeFreezeManager.Freeze(timeFreezeDuration);
        messagePopUp.messageTxt = "Time Freeze Activated for " + timeFreezeDuration + " s";
        messagePopUp.messageColor = Color.white;
        messagePopUp.messageDuration = 3f;
        messagePopUp.MsgPopUp();
    }
}
