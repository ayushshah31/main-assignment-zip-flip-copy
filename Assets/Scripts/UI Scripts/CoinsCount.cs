using UnityEngine;
using TMPro;

public class CoinsCount : MonoBehaviour
{
    [SerializeField] private CoinInventory coinInventory;
    [SerializeField] private TextMeshProUGUI coinsText;

    void Update()
    {
        if (coinInventory == null || coinsText == null) return;
        coinsText.text = coinInventory.currentCoins.ToString();
    }
}