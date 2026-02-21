using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DoorController : MonoBehaviour
{
    [Header("Key Requirement")]
    public int keysRequired = 1;

    [Header("UI - drag from Hierarchy")]
    public Text messageText;
    public GameObject messagePanel;
    public float messageDuration = 3f;

    [Header("Next Level")]
    public bool loadNextLevel = true;
    public float loadDelay = 2f;

    public static int keysCollected = 0;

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
            ShowMessage("Level Complete! You passed!");
            if (loadNextLevel) Invoke(nameof(LoadNext), loadDelay);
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
        if (messageText  != null) messageText.text = msg;
    }

    void HideMessage()
    {
        if (messagePanel != null) messagePanel.SetActive(false);
    }

    void LoadNext()
    {
        Time.timeScale = 1f;
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            SceneManager.LoadScene(0);
    }
}
