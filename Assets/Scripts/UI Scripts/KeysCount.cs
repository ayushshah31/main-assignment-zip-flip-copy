using System;
using UnityEngine;
using TMPro;

public class KeysCount : MonoBehaviour
{
    public float maxKeys = 3;

    public float currentKeys = 0;

    [SerializeField] TextMeshProUGUI keysText;

    // Update is called once per frame
    void Update()
    {
        keysText.text = string.Format("{0} / {1}", currentKeys, maxKeys);
    }
}
