using UnityEngine;

public class KeyInventory : MonoBehaviour
{
    public static KeyInventory Instance { get; private set; }

    public int totalKeysInLevel = 5;
    public int currentKeys = 0;

    private static int persistedKeys = -1;

    void Awake()
    {
        Instance = this;
        currentKeys = (persistedKeys > 0) ? persistedKeys : currentKeys;
        persistedKeys = -1;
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

    public static void PersistKeys(int keys)
    {
        persistedKeys = keys;
    }
}