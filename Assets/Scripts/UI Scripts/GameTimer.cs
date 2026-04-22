using UnityEngine;
using TMPro;

public class GamerTimer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    float elapsedTime;

    void Update()
    {
        elapsedTime += Time.deltaTime;
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void SetOverrideText(string text)
    {
        if (timerText != null) timerText.text = text;
    }

    public void SetOverrideColor(Color c)
    {
        if (timerText != null) timerText.color = c;
    }

    public Color GetTextColor()
    {
        return timerText != null ? timerText.color : Color.white;
    }
}
