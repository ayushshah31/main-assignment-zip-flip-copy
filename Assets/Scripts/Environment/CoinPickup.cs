using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public CoinInventory coinInventory;
    public int coinValue = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        Transform root = other.transform.root;
        if (root == null || !root.CompareTag("Player")) return;
        if (coinInventory == null) return;
        coinInventory.AddCoins(coinValue);
        AnalyticsManager.coinsCollected++;
        Destroy(gameObject);
    }
}