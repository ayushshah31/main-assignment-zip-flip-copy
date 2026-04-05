using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameCountDown : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    float remainingTime = 30;

    public string returnSceneName = "Level 1";

    private MessagePopUp messagePopUp;

    public void SetMessagePopUp(MessagePopUp popup)
    {
        messagePopUp = popup;
        Debug.Log("[GameCountDown] SetMessagePopUp called, popup=" + (popup != null));
        if (messagePopUp != null)
        {
            Debug.Log("[GameCountDown] messagePanel=" + (messagePopUp.messagePanel != null));
            messagePopUp.messageDuration = 35f;
            messagePopUp.messageColor = Color.yellow;
            messagePopUp.messageTxt = "Bonus Room: 00:30";
            messagePopUp.MsgPopUp();
            Debug.Log("[GameCountDown] MsgPopUp called");
        }
    }

    void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else
        {
            // Hide the popup
            if (messagePopUp != null)
            {
                messagePopUp.messageTxt = "";
                messagePopUp.messageDuration = 0.1f;
                messagePopUp.MsgPopUp();
            }

            BonusRoomManager bonusManager = FindAnyObjectByType<BonusRoomManager>();
            if (bonusManager != null)
            {
                bonusManager.ExitBonusRoom();
                Destroy(gameObject);
            }
            else
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(returnSceneName);
            }
        }

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        string timeStr = string.Format("{0:00}:{1:00}", minutes, seconds);

        // Update MessagePopUp text every frame
        if (messagePopUp != null && messagePopUp.messagePanel != null)
        {
            TextMeshProUGUI popupText = messagePopUp.messagePanel.GetComponentInChildren<TextMeshProUGUI>();
            if (popupText != null)
                popupText.text = "Bonus Room: " + timeStr;
        }

        // Also update original timerText if available
        if (timerText != null)
            timerText.text = timeStr;
    }
}
