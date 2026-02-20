using UnityEngine;
using TMPro;

public class PlayerLives : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI livesText;

    public PlayerHealth player;

    // Update is called once per frame
    void Update()
    {
        livesText.text = string.Format("{0} / {1}", player.currentHealth, player.maxHealth);
    }
}
