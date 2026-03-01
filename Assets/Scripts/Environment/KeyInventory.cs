using UnityEngine;

public class KeyInventory : MonoBehaviour
{
    public static KeyInventory Instance { get; private set; }

    public int totalKeysInLevel = 5;
    public int currentKeys = 0;

    void Awake()
    {
        Instance = this;
    }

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