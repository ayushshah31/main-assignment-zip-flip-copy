using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameCountDown : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    float remainingTime = 30;

    public string returnSceneName = "Level 1";

    void Update()
    {

        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else
        {
            PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
            if (player != null) PlayerHealth.PersistHealth(player.currentHealth);

            CoinInventory coinInventory = FindAnyObjectByType<CoinInventory>();
            if (coinInventory !=null) CoinInventory.PersistCoins(coinInventory.currentCoins);

            KeyInventory keyInventory = FindAnyObjectByType<KeyInventory>();
            if (keyInventory != null) KeyInventory.PersistKeys(keyInventory.currentKeys);

            Time.timeScale = 1f;
            SceneManager.LoadScene(returnSceneName);
        }
        
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
