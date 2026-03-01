using UnityEngine;
using TMPro;

public class KeysCount : MonoBehaviour
{
    [SerializeField] private KeyInventory keyInventory;
    [SerializeField] private TextMeshProUGUI keysText;

    void Update()
    {
        if (keyInventory == null)
            keyInventory = KeyInventory.Instance;
        if (keyInventory == null || keysText == null) return;
        keysText.text = string.Format("{0} / {1}", keyInventory.currentKeys, keyInventory.totalKeysInLevel);
    }
}