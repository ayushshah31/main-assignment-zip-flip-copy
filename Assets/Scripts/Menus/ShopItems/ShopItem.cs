using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class ShopItem : MonoBehaviour
{
    public string itemName = "Powerup";
    public int price = 5;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public Button buyButton;

    public UnityEvent onPurchased;

    void Start()
    {
        if (nameText != null) nameText.text = itemName;
        if (priceText != null) priceText.text = "Price: " + price;

        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(Buy);
        }
    }

    void Buy()
    {
        onPurchased.Invoke();
    }
}