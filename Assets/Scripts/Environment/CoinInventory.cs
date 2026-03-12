using UnityEngine;

public class CoinInventory : MonoBehaviour
{
    public int currentCoins = 0;

    private static int persistedCoins = -1;

    void Awake()
    {
        currentCoins = (persistedCoins > 0) ? persistedCoins : currentCoins;
        persistedCoins = -1;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        currentCoins += amount;
    }

    public bool CanSpend(int amount)
    {
        return currentCoins >= amount;
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0) return true;
        if (currentCoins < amount) return false;
        currentCoins -= amount;
        return true;
    }

    public static void PersistCoins(int coins)
    {
        persistedCoins = coins;
    }
}