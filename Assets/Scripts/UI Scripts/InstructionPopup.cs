using UnityEngine;

public class InstructionPopup : MonoBehaviour
{
    public GameObject popupPanel;
    private bool isOpen = false;

    public void TogglePopup()
    {
        isOpen = !isOpen;
        popupPanel.SetActive(isOpen);
    }
}
