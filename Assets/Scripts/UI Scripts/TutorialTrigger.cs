using UnityEngine;
using TMPro;
using System.Collections;

public class TutorialTrigger : MonoBehaviour
{
    public GameObject instructionPanel;
    public TMP_Text instructionText;
    public string message;
    public float displayDuration = 4f;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true;
            instructionText.text = message;
            instructionPanel.SetActive(true);
            StartCoroutine(HideAfterDelay());
        }
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        instructionPanel.SetActive(false);
    }
}