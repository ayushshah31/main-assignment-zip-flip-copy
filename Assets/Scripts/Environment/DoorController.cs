using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class DoorController : MonoBehaviour
{
    [Header("Key Requirement")]
    public int keysRequired = 1;

    [Header("UI - drag from Hierarchy")]

    public GameObject messagePanel;
    public float messageDuration = 3f;

    public GameObject completedPanel;

    public int keysCollected = 0;

    void Start()
    {
        keysCollected = 0;
        GetComponent<Collider2D>().isTrigger = true;
        if (messagePanel != null) messagePanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (keysCollected >= keysRequired)
        {
            GameCompleted();
        }
        else
        {
            int remaining = keysRequired - keysCollected;
            ShowMessage("You need " + remaining + " more key(s) to open this door!");
            Invoke(nameof(HideMessage), messageDuration);
        }
    }

    void ShowMessage(string msg)
    {
        if (messagePanel != null) messagePanel.SetActive(true);
        TextMeshProUGUI messagePanelText = messagePanel.GetComponentInChildren<TextMeshProUGUI>();
        messagePanelText.text = msg;
    }

    void HideMessage()
    {
        if (messagePanel != null) messagePanel.SetActive(false);
    }

      void GameCompleted()
    {
        Debug.Log("Level Completed");
        if (completedPanel != null) completedPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}
