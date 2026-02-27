using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System;

public class GravityTimer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float defaultTime;
    public string direction;

    private float remainingTime;


    void Start()
    {
        remainingTime = defaultTime;
    }

    void Update()
    {
        if(remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime < 0)
        {
            remainingTime = defaultTime;
            // Can call gravity change.
        }

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes,seconds) + " " + direction;
    }
}
