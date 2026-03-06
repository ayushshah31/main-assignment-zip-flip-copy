using UnityEngine;

public class CoinInventory : MonoBehaviour
{
    public int currentCoins = 0;

    void Awake()
    {
        currentCoins = 0;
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
}