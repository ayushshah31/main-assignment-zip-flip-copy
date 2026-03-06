using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class ShopItem : MonoBehaviour
{
    public ShopMenu shopMenu;

    public string itemName = "Powerup";
    public int price = 5;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public Button buyButton;

    public UnityEvent onPurchased;

    void Start()
    {
        if (nameText != null) nameText.text = itemName;
        if (priceText != null) priceText.text = "Cost: " + price;

        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(Buy);
        }
    }

    void Buy()
    {
        if (shopMenu == null) return;

        bool ok = shopMenu.TrySpendCoins(price);
        if (!ok) return;

        onPurchased.Invoke();
    }
}