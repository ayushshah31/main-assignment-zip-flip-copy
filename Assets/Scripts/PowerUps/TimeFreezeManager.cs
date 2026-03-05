using UnityEngine;
using System.Collections;

public class TimeFreezeManager : MonoBehaviour
{
    public static bool isFrozen = false;

    public MessagePopUp messagePopUp;

    public static void Freeze(float duration)
    {
        Instance.StartCoroutine(Instance.FreezeCoroutine(duration));
    }

    static TimeFreezeManager Instance;

    void Awake()
    {
        Instance = this;
    }

    IEnumerator FreezeCoroutine(float duration)
    {
        isFrozen = true;

        yield return new WaitForSeconds(duration);

        isFrozen = false;

        messagePopUp.messageTxt = "Time Freeze expired";
        messagePopUp.messageColor = Color.white;
        messagePopUp.messageDuration = 3f;
        messagePopUp.MsgPopUp();
    }
}
