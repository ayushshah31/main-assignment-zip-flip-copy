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
        else Debug.LogWarning("Checkpoint: No SpriteRenderer found on " + gameObject.name);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
        else Debug.LogWarning("Checkpoint: No Collider2D found on " + gameObject.name);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Checkpoint trigger hit by: " + other.gameObject.name + " tag: " + other.tag + " root tag: " + other.transform.root.tag);

        if (isActivated) return;

        Transform root = other.transform.root;
        if (root == null || !root.CompareTag("Player")) return;

        PlayerHealth playerHealth = root.GetComponent<PlayerHealth>();
        if (playerHealth == null) return;

        if (checkpointIndex <= playerHealth.lastCheckpointIndex) return;

        playerHealth.SetCheckpoint(transform.position, checkpointIndex);

        isActivated = true;
        if (sr != null) sr.color = activeColor;

        if (messagePopUp != null)
        {
            messagePopUp.messageTxt = "Checkpoint Reached!";
            messagePopUp.messageColor = Color.green;
            messagePopUp.messageDuration = 2f;
            messagePopUp.MsgPopUp();
        }

        Debug.Log("Checkpoint " + checkpointIndex + " activated at " + transform.position);
    }
}
