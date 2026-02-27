using UnityEngine;

public class KeyInventory : MonoBehaviour
{
    public int totalKeysInLevel = 5;
    public int currentKeys = 0;

    public void AddKey(int amount = 1)
    {
        currentKeys += amount;
        if (currentKeys > totalKeysInLevel)
        {
            currentKeys = totalKeysInLevel;
        }
    }

    public bool CanSpend(int amount)
    {
        return currentKeys >= amount;
    }

    public bool SpendKeys(int amount)
    {
        if (currentKeys < amount) return false;
        currentKeys -= amount;
        return true;
    }
}