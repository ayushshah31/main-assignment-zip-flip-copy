using UnityEngine;
using System.Collections;

public class WebHealth : MonoBehaviour
{
    public static int webHitsRequired = 1;
    private int hitsRemaining;
    private float lastHitTime = -999f;
    private float hitCooldown = 0.5f;

    void OnEnable()
    {
        hitsRemaining = webHitsRequired;
        Debug.Log("Web spawned with " + hitsRemaining + " hits");
    }

    public bool TryHit()
    {
        if (Time.time - lastHitTime < hitCooldown) return false;
        lastHitTime = Time.time;
        hitsRemaining--;
        Debug.Log("Web hit! Remaining: " + hitsRemaining);
        if (hitsRemaining <= 0) return true;
        StartCoroutine(FlashRed());
        return false;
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
