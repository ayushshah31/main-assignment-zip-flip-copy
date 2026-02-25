using UnityEngine;
using TMPro;
using System.Collections;

public class MessagePopUp : MonoBehaviour
{

    public GameObject messagePanel;
    public float messageDuration = 10f;

    public Color messageColor = Color.white;

    public string messageTxt = "";

    private Coroutine hideRoutine;


    void Start()
    {
        if (messagePanel != null) messagePanel.SetActive(false);
        MsgPopUp();

    }

    public void MsgPopUp()
    {
        if (hideRoutine != null)
        StopCoroutine(hideRoutine);

        ShowMessage(messageTxt);
        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(messageDuration);
        HideMessage();
    }

    void ShowMessage(string msg)
    {
        if (messagePanel != null) messagePanel.SetActive(true);
        TextMeshProUGUI messagePanelText = messagePanel.GetComponentInChildren<TextMeshProUGUI>();
        messagePanelText.color = messageColor;
        messagePanelText.text = msg;
    }

    void HideMessage()
    {
        if (messagePanel != null) messagePanel.SetActive(false);
    }


}
