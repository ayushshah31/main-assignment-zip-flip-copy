using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public DoorController doorController;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            doorController.keysCollected++;
            Debug.Log("Key collected! Total: " + doorController.keysCollected);
            Destroy(gameObject);
        }
    }
}
