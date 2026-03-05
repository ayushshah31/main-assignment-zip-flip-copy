using System.Collections;
using UnityEngine;

public class WebStrengthPowerup : MonoBehaviour
{
    [Header("Powerup Settings")]
    public int hitsRequired = 3;
    public float powerupDuration = 30f;
    public Color powerupColor = Color.cyan;

    private static Coroutine activeTimer;
    private static MonoBehaviour runner;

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
        if (activeTimer != null && runner != null)
            runner.StopCoroutine(activeTimer);
        WebHealth.webHitsRequired = hitsRequired;
        Debug.Log("Powerup collected! Webs now take " + hitsRequired + " hits");
        messagePopUp.messageTxt = "Armour Web Power Up for 30s";
        messagePopUp.messageColor = Color.white;
        messagePopUp.messageDuration = 3f;
        messagePopUp.MsgPopUp();
        runner = other.GetComponent<MonoBehaviour>();
        if (runner != null)
            activeTimer = runner.StartCoroutine(ExpireAfter(powerupDuration));
        Destroy(gameObject);
    }

    IEnumerator ExpireAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        WebHealth.webHitsRequired = 1;
        Debug.Log("Powerup expired");
        messagePopUp.messageTxt = "Armour Web Power Up expired";
        messagePopUp.messageColor = Color.white;
        messagePopUp.messageDuration = 3f;
        messagePopUp.MsgPopUp();
    }
}
