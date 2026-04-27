using System.Collections;
using UnityEngine;

public class LevelIntroManager : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float poiZoom = 5f;
    public float zoomPadding = 1.2f;

    [Header("Timing")]
    public float panDuration = 1.5f;
    public float holdDuration = 2f;
    public float zoomDuration = 1f;

    private Camera cam;
    private CameraGravity camGravity;
    private float originalZoom;
    private bool skipped;
    private bool introRunning;

    private Rigidbody2D playerRb;
    private PlayerMovement playerMovement;
    private WebShooter webShooter;
    private Collider2D playerCollider;
    private MessagePopUp messagePopUp;

    void Start()
    {
        cam = Camera.main;
        if (cam == null) return;

        camGravity = cam.GetComponent<CameraGravity>();
        originalZoom = cam.orthographicSize;

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        playerRb = player.GetComponent<Rigidbody2D>();
        playerMovement = player.GetComponent<PlayerMovement>();
        webShooter = player.GetComponent<WebShooter>();
        playerCollider = player.GetComponent<Collider2D>();

        messagePopUp = FindAnyObjectByType<MessagePopUp>();

        DoorController[] doors = FindObjectsByType<DoorController>(FindObjectsSortMode.None);

        // Freeze the world
        TimeFreezeManager.isFrozen = true;
        if (playerMovement != null) playerMovement.enabled = false;
        if (webShooter != null) webShooter.enabled = false;
        if (playerCollider != null) playerCollider.enabled = false;
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
        if (camGravity != null) camGravity.introActive = true;

        introRunning = true;
        StartCoroutine(IntroSequence(player.transform, doors));
    }

    void Update()
    {
        if (introRunning && !skipped && Input.anyKeyDown)
            skipped = true;
    }

    float CalculateFullLevelZoom()
    {
        Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        if (renderers.Length == 0) return originalZoom * 2f;

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        float aspect = cam.aspect;
        float zoomHeight = bounds.size.y * 0.5f * zoomPadding;
        float zoomWidth = bounds.size.x * 0.5f * zoomPadding / aspect;
        return Mathf.Max(zoomHeight, zoomWidth);
    }

    Vector3 CalculateLevelCenter()
    {
        Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        if (renderers.Length == 0) return cam.transform.position;

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        return new Vector3(bounds.center.x, bounds.center.y, -10f);
    }

    IEnumerator IntroSequence(Transform player, DoorController[] doors)
    {
        float fullLevelZoom = CalculateFullLevelZoom();
        Vector3 levelCenter = CalculateLevelCenter();

        // Phase 1: Pan to center and zoom out to show full level
        ShowLabel("Level Overview");
        yield return SmoothPanAndZoom(cam.transform.position, levelCenter, originalZoom, fullLevelZoom, zoomDuration);
        yield return HoldOrSkip(holdDuration);
        if (skipped) { FinishIntro(player); yield break; }

        // Phase 2: Pan to exit doors (NextLevel for Levels 0/1, Final for Level 2)
        foreach (DoorController door in doors)
        {
            if (door.doorType != DoorController.DoorType.NextLevel
                && door.doorType != DoorController.DoorType.Final) continue;

            ShowLabel("Exit Door");
            Vector3 doorPos = new Vector3(door.transform.position.x, door.transform.position.y, -10f);
            yield return SmoothPanAndZoom(cam.transform.position, doorPos, cam.orthographicSize, poiZoom, panDuration);
            yield return HoldOrSkip(holdDuration);
            if (skipped) { FinishIntro(player); yield break; }
        }

        // Phase 3: Pan to Bonus doors
        foreach (DoorController door in doors)
        {
            if (door.doorType != DoorController.DoorType.Bonus) continue;

            ShowLabel("Bonus Room");
            Vector3 doorPos = new Vector3(door.transform.position.x, door.transform.position.y, -10f);
            yield return SmoothPanAndZoom(cam.transform.position, doorPos, cam.orthographicSize, poiZoom, panDuration);
            yield return HoldOrSkip(holdDuration);
            if (skipped) { FinishIntro(player); yield break; }
        }

        // Phase 4: Pan back to player
        ShowLabel("Good Luck!");
        Vector3 playerPos = new Vector3(player.position.x, player.position.y, -10f);
        yield return SmoothPanAndZoom(cam.transform.position, playerPos, cam.orthographicSize, originalZoom, panDuration);
        yield return HoldOrSkip(1f);

        FinishIntro(player);
    }

    IEnumerator SmoothPanAndZoom(Vector3 fromPos, Vector3 toPos, float fromZoom, float toZoom, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (skipped) yield break;
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            cam.transform.position = Vector3.Lerp(fromPos, toPos, t);
            cam.orthographicSize = Mathf.Lerp(fromZoom, toZoom, t);
            yield return null;
        }
        cam.transform.position = toPos;
        cam.orthographicSize = toZoom;
    }

    IEnumerator HoldOrSkip(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (skipped) yield break;
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    void ShowLabel(string text)
    {
        if (messagePopUp == null) return;
        messagePopUp.messageTxt = text;
        messagePopUp.messageColor = Color.white;
        messagePopUp.messageDuration = holdDuration + panDuration;
        messagePopUp.MsgPopUp();
    }

    void FinishIntro(Transform player)
    {
        introRunning = false;

        // Snap camera to player
        cam.transform.position = new Vector3(player.position.x, player.position.y, -10f);
        cam.orthographicSize = originalZoom;

        // Resume camera follow
        if (camGravity != null)
        {
            camGravity.introActive = false;
            camGravity.ResetFollow();
        }

        // Re-enable player
        if (playerMovement != null) playerMovement.enabled = true;
        if (webShooter != null) webShooter.enabled = true;
        if (playerCollider != null) playerCollider.enabled = true;
        if (playerRb != null) playerRb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // Unfreeze world
        TimeFreezeManager.isFrozen = false;

        // Hide any active label
        if (messagePopUp != null)
        {
            messagePopUp.messageTxt = "";
            messagePopUp.messageDuration = 0.1f;
            messagePopUp.MsgPopUp();
        }

        Destroy(gameObject);
    }
}
