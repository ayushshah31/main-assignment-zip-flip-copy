using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public Transform player;
    public ShopMenu shopMenu;
    public PlayerHealth playerHealth;
    public MessagePopUp messagePopUp;

    public GameObject extraLifePickupPrefab;
    public GameObject timeFreezePickupPrefab;
    public GameObject webStrengthPickupPrefab;

    public Vector3 spawnOffset = new Vector3(0f, 0f, 0f);

    public int extraLifePrice = 50;
    public int timeFreezePrice = 25;
    public int webStrengthPrice = 15;

    public void BuyExtraLife()
    {
        if (playerHealth == null || shopMenu == null) return;
        if (playerHealth.currentHealth >= playerHealth.maxHealth) return;
        if (!shopMenu.TrySpendCoins(extraLifePrice)) return;
        SpawnExtraLife();
    }

    public void BuyTimeFreeze()
    {
        if (shopMenu == null) return;
        if (!shopMenu.TrySpendCoins(timeFreezePrice)) return;
        SpawnTimeFreeze();
    }

    public void BuyWebStrength()
    {
        if (shopMenu == null) return;
        if (!shopMenu.TrySpendCoins(webStrengthPrice)) return;
        SpawnWebStrength();
    }

    public void SpawnExtraLife()
    {
        GameObject obj = Spawn(extraLifePickupPrefab);
        if (obj == null) return;

        ExtraLifePowerup p = obj.GetComponent<ExtraLifePowerup>();
        if (p != null) p.messagePopUp = messagePopUp;
    }

    public void SpawnTimeFreeze()
    {
        GameObject obj = Spawn(timeFreezePickupPrefab);
        if (obj == null) return;

        TimeFreezePowerup p = obj.GetComponent<TimeFreezePowerup>();
        if (p != null) p.messagePopUp = messagePopUp;
    }

    public void SpawnWebStrength()
    {
        GameObject obj = Spawn(webStrengthPickupPrefab);
        if (obj == null) return;

        WebStrengthPowerup p = obj.GetComponent<WebStrengthPowerup>();
        if (p != null) p.messagePopUp = messagePopUp;
    }

    GameObject Spawn(GameObject prefab)
    {
        if (prefab == null || player == null) return null;
        Vector3 pos = player.position + spawnOffset;
        return Instantiate(prefab, pos, Quaternion.identity);
    }
}