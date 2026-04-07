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

    [Header("Victory UI (Level 2 exit)")]
    public GameObject victoryPanel;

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

        if (victoryPanel == null && doorType == DoorType.NextLevel
            && SceneManager.GetActiveScene().name == "Level 2")
        {
            GameObject found = GameObject.Find("GameCompleted Menu");
            if (found == null)
            {
                // Try finding inactive objects via Canvas children
                Canvas canvas = FindAnyObjectByType<Canvas>();
                if (canvas != null)
                {
                    foreach (Transform child in canvas.transform)
                    {
                        if (child.name == "GameCompleted Menu")
                        {
                            found = child.gameObject;
                            break;
                        }
                    }
                }
            }
            if (found != null) victoryPanel = found;
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
            WireVictoryButtons();
        }

        if (messagePanel != null)
        {
            messagePanel.SetActive(false);
        }
    }

    void WireVictoryButtons()
    {
        bool hasMainMenuBtn = false;
        Button[] buttons = victoryPanel.GetComponentsInChildren<Button>(true);
        foreach (Button btn in buttons)
        {
            string btnName = btn.gameObject.name.ToLower();
            btn.onClick.RemoveAllListeners();
            if (btnName.Contains("menu") || btnName.Contains("home") || btnName.Contains("main"))
            {
                btn.onClick.AddListener(VictoryMainMenu);
                hasMainMenuBtn = true;
            }
            else
            {
                btn.onClick.AddListener(VictoryRestart);
            }
        }

        if (!hasMainMenuBtn && buttons.Length > 0)
        {
            // Clone the Restart button to create a Main Menu button
            Button templateBtn = buttons[0];
            GameObject mainMenuObj = Instantiate(templateBtn.gameObject, templateBtn.transform.parent);
            mainMenuObj.name = "MainMenu";

            TextMeshProUGUI txt = mainMenuObj.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = "Main Menu";

            Button newBtn = mainMenuObj.GetComponent<Button>();
            newBtn.onClick.RemoveAllListeners();
            newBtn.onClick.AddListener(VictoryMainMenu);

            // Center both buttons within the panel using middle-center anchoring
            RectTransform panelRt = templateBtn.transform.parent.GetComponent<RectTransform>();
            float panelWidth = panelRt != null ? panelRt.sizeDelta.x : 800f;
            float btnWidth = 170f;
            float spacing = 40f;
            float totalWidth = btnWidth * 2 + spacing;
            float startX = -totalWidth / 2f + btnWidth / 2f;

            RectTransform restartRt = templateBtn.GetComponent<RectTransform>();
            restartRt.anchorMin = new Vector2(0.5f, 0.5f);
            restartRt.anchorMax = new Vector2(0.5f, 0.5f);
            restartRt.anchoredPosition = new Vector2(startX, -40f);

            RectTransform mainMenuRt = mainMenuObj.GetComponent<RectTransform>();
            mainMenuRt.anchorMin = new Vector2(0.5f, 0.5f);
            mainMenuRt.anchorMax = new Vector2(0.5f, 0.5f);
            mainMenuRt.anchoredPosition = new Vector2(startX + btnWidth + spacing, -40f);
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

            BonusRoomManager bonusManager = FindAnyObjectByType<BonusRoomManager>();
            if (bonusManager != null)
            {
                bonusManager.EnterBonusRoom();
            }
        }
        else if (doorType == DoorType.NextLevel)
        {
            AnalyticsManager.exitReached = true;

            PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
            if (player != null) PlayerHealth.PersistHealth(player.currentHealth);

            CoinInventory coinInventory = FindAnyObjectByType<CoinInventory>();
            if (coinInventory != null) CoinInventory.PersistCoins(coinInventory.currentCoins);

            KeyInventory keyInventory = FindAnyObjectByType<KeyInventory>();
            if (keyInventory != null) KeyInventory.PersistKeys(keyInventory.currentKeys);

            if (SceneManager.GetActiveScene().name == "Level 2")
            {
                AnalyticsManager.Instance.Send();
                AnalyticsManager.ResetMetrics();

                if (victoryPanel != null)
                {
                    victoryPanel.SetActive(true);
                    Time.timeScale = 0f;
                    return;
                }
            }
            // Level 1 — don't send yet, data keeps accumulating into Level 2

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

    public void VictoryMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }

    public void VictoryRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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