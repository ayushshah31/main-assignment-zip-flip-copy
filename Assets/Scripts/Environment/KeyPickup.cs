using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            DoorController.keysCollected++;
            Debug.Log("Key collected! Total: " + DoorController.keysCollected);
            Destroy(gameObject);
        }
    }
}
