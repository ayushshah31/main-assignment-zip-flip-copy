using UnityEngine;
using System.Collections;

public class WebHealth : MonoBehaviour
{
    public static int webHitsRequired = 1;
    private int hitsRemaining;
    private float lastHitTime = -999f;
    private float hitCooldown = 3f;

    private BoxCollider2D box;

    public WebShooter webShooter;

    public int HitsRemainingGetter => hitsRemaining;

    void Awake()
    {
        box = GetComponent<BoxCollider2D>();

        if (box == null)
            Debug.LogError("No BoxCollider found!");

        if (webShooter == null)
            webShooter = FindFirstObjectByType<WebShooter>();
    }

    void OnEnable()
    {
        hitsRemaining = webHitsRequired;
        Debug.Log("Web spawned with " + hitsRemaining + " hits");

    }

    public void Damage()
    {
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;
        hitsRemaining--;
        Debug.Log("Web hit! Remaining: " + hitsRemaining);
        if (hitsRemaining > 0) StartCoroutine(FlashRed());
        if (hitsRemaining <= 0) webShooter.DestroyWebByCollider(box);
        
    }

     IEnumerator FlashRed()
    {
        LineRenderer lr = GetComponent<LineRenderer>();
        if (lr == null) yield break;
        Color original = lr.startColor;
        lr.startColor = Color.red;
        lr.endColor = Color.red;
        yield return new WaitForSeconds(0.15f);
        lr.startColor = original;
        lr.endColor = original;
    }
}
