using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    public int checkpointIndex = 0;

    [Header("Visuals")]
    public Color inactiveColor = Color.white;
    public Color activeColor = Color.green;

    [Header("UI")]
    public MessagePopUp messagePopUp;

    private bool isActivated = false;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.color = inactiveColor;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;

        if (messagePopUp == null)
            messagePopUp = FindAnyObjectByType<MessagePopUp>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isActivated) return;

        Transform root = other.transform.root;
        if (root == null || !root.CompareTag("Player")) return;

        PlayerHealth playerHealth = root.GetComponent<PlayerHealth>();
        if (playerHealth == null) return;

        if (checkpointIndex <= playerHealth.lastCheckpointIndex) return;

        playerHealth.SetCheckpoint(transform.position, checkpointIndex);

        isActivated = true;
        string currentLevel = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        AnalyticsManager.checkpointsReached.Add(currentLevel);
        if (sr != null) sr.color = activeColor;

        if (messagePopUp != null)
        {
            messagePopUp.messageTxt = "Checkpoint Reached!";
            messagePopUp.messageColor = Color.white;
            messagePopUp.messageDuration = 2f;
            messagePopUp.MsgPopUp();
        }
    }
}
