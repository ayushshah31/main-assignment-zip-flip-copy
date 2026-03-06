using UnityEngine;

public class ShopMenuToggle : MonoBehaviour
{
    public GameObject shopMenu;
    public bool pauseGameWhenOpen = true;

    private bool isOpen = false;

    void Start()
    {
        if (shopMenu != null) shopMenu.SetActive(false);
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

    public void CloseShop()
    {
        if (shopMenu == null) return;

        isOpen = false;
        shopMenu.SetActive(false);

        if (pauseGameWhenOpen)
        {
            Time.timeScale = 1f;
        }
    }
}