using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{
    public enum DoorType
    {
        Bonus,
        NextLevel,
        Tutorial 
    }

    [Header("Door Settings")]
    public DoorType doorType = DoorType.NextLevel;
    public int keyCost = 3;
    public string nextSceneName = "Level 2";

    [Header("Key Inventory")]
    public KeyInventory keyInventory;

    [Header("Confirm UI")]
    public GameObject confirmPanel;
    public TextMeshProUGUI confirmText;
    public Button yesButton;
    public Button noButton;

    [Header("Message UI")]
    public GameObject messagePanel;
    public float messageDuration = 3f;

    private bool playerInside = false;
    private bool promptShowing = false;

    public MessagePopUp messagePopUp;

    void Start()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        if (confirmPanel != null)
        {
            confirmPanel.SetActive(false);
        }

        if (messagePanel != null)
        {
            messagePanel.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;

        if (doorType == DoorType.Tutorial)
        {
            LoadNextScene();
            return;
        }

        if (promptShowing) return;
        
        if (keyInventory == null) return;

        if (keyInventory.currentKeys < keyCost)
        {
            messagePopUp.messageTxt = "Need More Keys";
            messagePopUp.messageColor = Color.white;
            messagePopUp.messageDuration = 3f;
            messagePopUp.MsgPopUp();
        }

        if (!keyInventory.CanSpend(keyCost))
        {
            return;
        }

        ShowConfirm();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;

        if (promptShowing)
        {
            HideConfirm();
        }
    }

    void ShowConfirm()
    {
        if (confirmPanel != null)
        {
            confirmPanel.SetActive(true);
        }

        if (confirmText != null)
        {
            confirmText.text = "Spend " + keyCost + " keys to open this door?";
        }

        if (yesButton != null)
        {
            yesButton.onClick.RemoveAllListeners();
            yesButton.onClick.AddListener(OnYesClicked);
        }

        if (noButton != null)
        {
            noButton.onClick.RemoveAllListeners();
            noButton.onClick.AddListener(OnNoClicked);
        }

        promptShowing = true;
    }

    void HideConfirm()
    {
        if (confirmPanel != null)
        {
            confirmPanel.SetActive(false);
        }

        promptShowing = false;
    }

    void OnYesClicked()
    {
        if (!playerInside)
        {
            HideConfirm();
            return;
        }

        if (keyInventory == null)
        {
            HideConfirm();
            return;
        }

        if (!keyInventory.SpendKeys(keyCost))
        {
            HideConfirm();
            return;
        }

        HideConfirm();
        LoadNextScene();
    }

    void OnNoClicked()
    {
        HideConfirm();
    }

    void LoadNextScene()
    {
        if (doorType == DoorType.Bonus)
        {
            AnalyticsManager.bonusRoomEntered = true;

            PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
            if (player != null) PlayerHealth.PersistHealth(player.currentHealth);

            CoinInventory coinInventory = FindAnyObjectByType<CoinInventory>();
            if (coinInventory != null) CoinInventory.PersistCoins(coinInventory.currentCoins);

            KeyInventory keyInventory = FindAnyObjectByType<KeyInventory>();
            if (keyInventory != null) KeyInventory.PersistKeys(keyInventory.currentKeys);

            SpawnManager spawnManager = FindAnyObjectByType<SpawnManager>();
            if (spawnManager != null) SpawnManager.setBonusEntered();

            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
        }
        else if (doorType == DoorType.NextLevel)
        {
            AnalyticsManager.exitReached = true;
            AnalyticsManager.Instance.Send();
            AnalyticsManager.ResetMetrics();

            PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
            if (player != null) PlayerHealth.PersistHealth(player.currentHealth);

            CoinInventory coinInventory = FindAnyObjectByType<CoinInventory>();
            if (coinInventory != null) CoinInventory.PersistCoins(coinInventory.currentCoins);

            KeyInventory keyInventory = FindAnyObjectByType<KeyInventory>();
            if (keyInventory != null) KeyInventory.PersistKeys(keyInventory.currentKeys);

            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
        }
        else if (doorType == DoorType.Tutorial)
        {
            AnalyticsManager.ResetMetrics();
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
        }
    }

    IEnumerator ShowBonusMessage()
    {
        if (messagePanel != null)
        {
            messagePanel.SetActive(true);

            TextMeshProUGUI textComp = messagePanel.GetComponentInChildren<TextMeshProUGUI>();
            if (textComp != null)
            {
                textComp.text = "Empty Bonus Room XD";
            }
        }

        yield return new WaitForSeconds(messageDuration);

        if (messagePanel != null)
        {
            messagePanel.SetActive(false);
        }
    }
}