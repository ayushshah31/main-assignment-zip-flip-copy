using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public Transform player;
    public MessagePopUp messagePopUp;

    public GameObject extraLifePickupPrefab;
    public GameObject timeFreezePickupPrefab;
    public GameObject webStrengthPickupPrefab;

    public Vector3 spawnOffset = new Vector3(0.7f, 0f, 0f);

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