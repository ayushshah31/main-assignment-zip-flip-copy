using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public KeyInventory keyInventory;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (keyInventory == null) return;
        keyInventory.AddKey(1);
        AnalyticsManager.keysCollected++;
        Debug.Log("Key collected! Total: " + keyInventory.currentKeys);
        Destroy(gameObject);
    }
}