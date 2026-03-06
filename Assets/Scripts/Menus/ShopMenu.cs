using UnityEngine;
using UnityEngine.InputSystem;

public class ShopMenu : MonoBehaviour
{
    public GameObject shopMenu;
    public CoinInventory coinInventory;
    public bool pauseGameWhenOpen = true;

    private bool isOpen = false;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame)
        {
            ToggleShop();
        }
    }

    public void ToggleShop()
    {
        if (shopMenu == null) return;

        isOpen = !isOpen;
        shopMenu.SetActive(isOpen);

        if (pauseGameWhenOpen)
        {
            Time.timeScale = isOpen ? 0f : 1f;
        }
    }

    public bool TrySpendCoins(int amount)
    {
        if (coinInventory == null) return false;
        return coinInventory.SpendCoins(amount);
    }
}