using UnityEngine;
using TMPro;

public class GravityTimer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;

    void Update()
    {
        if (GravityManager.Instance == null) return;

        float remaining = GravityManager.Instance.RemainingTime;
        string direction = GravityManager.Instance.DirectionLabel;

        int minutes = Mathf.FloorToInt(remaining / 60);
        int seconds = Mathf.FloorToInt(remaining % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds) + " " + direction;
    }
}
