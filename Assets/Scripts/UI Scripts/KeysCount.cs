using System;
using UnityEngine;
using TMPro;

public class KeysCount : MonoBehaviour
{
    public DoorController doorController;

    [SerializeField] TextMeshProUGUI keysText;

    // Update is called once per frame
    void Update()
    {
        keysText.text = string.Format("{0} / {1}", doorController.keysCollected, doorController.keysRequired);
    }
}
