using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private static bool bonusRoomEntered = false;

    public GameObject BonusStartPosition;

    void Start()
    {
        if (bonusRoomEntered)
        {
             transform.position = BonusStartPosition.transform.position;
             bonusRoomEntered = false;
        }
    }

    public static void setBonusEntered()
    {
        bonusRoomEntered = true;
    }
}
