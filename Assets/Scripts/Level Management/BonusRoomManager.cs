using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BonusRoomManager : MonoBehaviour
{
    public static BonusRoomManager Instance { get; private set; }

    [Header("Bonus Room Settings")]
    public string bonusSceneName = "Bonus Room";

    private Vector3 playerReturnPosition;
    private bool inBonusRoom = false;
    private CoinInventory mainCoinInventory;
    private GamerTimer mainTimer;
    private Canvas mainCanvasRef;
    private float savedGravityAngle;
    private CameraGravity cameraGravity;

    private List<GameObject> disabledObjects = new List<GameObject>();

    private static readonly HashSet<string> keepActive = new HashSet<string>
    {
        "Main Camera",
        "Player",
        "Canvas",
        "BonusRoomManager",
        "AnalyticsManager",
        "EventSystem",
        "CoinManager",
        "KeyManager",
        "TimeFreezeManager",
        "GravityManager"
    };

    private static readonly HashSet<string> bonusRoomDuplicates = new HashSet<string>
    {
        "Main Camera",
        "Player",
        "Canvas",
        "GravityManager",
        "AnalyticsManager",
        "KeyManager",
        "CoinManager",
        "SpawnPoint"
    };

    void Awake()
    {
        Instance = this;
    }

    public void EnterBonusRoom()
    {
        if (inBonusRoom) return;
        StartCoroutine(LoadBonusRoom());
    }

    public void ExitBonusRoom()
    {
        if (!inBonusRoom) return;
        StartCoroutine(UnloadBonusRoom());
    }

    IEnumerator LoadBonusRoom()
    {
        Debug.Log("[BonusRM] === ENTERING BONUS ROOM ===");
        inBonusRoom = true;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Debug.Log("[BonusRM] Player found: " + (player != null) + (player != null ? " at " + player.transform.position : ""));
        if (player != null)
            playerReturnPosition = player.transform.position;

        // Grab references BEFORE disabling/loading
        mainCoinInventory = FindAnyObjectByType<CoinInventory>();
        Debug.Log("[BonusRM] Main CoinInventory found: " + (mainCoinInventory != null) + (mainCoinInventory != null ? " coins=" + mainCoinInventory.currentCoins : ""));

        mainTimer = FindAnyObjectByType<GamerTimer>();
        Debug.Log("[BonusRM] Main Timer found: " + (mainTimer != null));
        if (mainTimer != null)
            mainTimer.enabled = false;

        mainCanvasRef = FindAnyObjectByType<Canvas>();
        Debug.Log("[BonusRM] Main Canvas found: " + (mainCanvasRef != null));

        // Save and reset camera rotation + gravity for bonus room
        cameraGravity = FindAnyObjectByType<CameraGravity>();
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.rotation = Quaternion.identity;
            Debug.Log("[BonusRM] Camera rotation reset to 0");
        }
        // Point camera upright for bonus room, keep following player
        if (cameraGravity != null)
        {
            cameraGravity.SetTargetAngle(0f);
            cameraGravity.ResetFollow();
            Debug.Log("[BonusRM] Camera target angle set to 0");
        }

        // Save and reset GravityManager angle to 0 (normal downward)
        if (GravityManager.Instance != null)
        {
            savedGravityAngle = GravityManager.Instance.CurrentAngle;
            GravityManager.Instance.SetAngle(0f);
            Debug.Log("[BonusRM] Gravity angle saved: " + savedGravityAngle + ", reset to 0");
        }
        TimeFreezeManager.isFrozen = true; // pause gravity countdown

        // Disable main level root objects except essentials
        Scene mainScene = SceneManager.GetActiveScene();
        disabledObjects.Clear();
        foreach (GameObject root in mainScene.GetRootGameObjects())
        {
            if (!root.activeSelf) continue;
            if (keepActive.Contains(root.name)) continue;
            if (root.CompareTag("Player")) continue;

            Debug.Log("[BonusRM] Disabling: " + root.name);
            root.SetActive(false);
            disabledObjects.Add(root);
        }

        // Load bonus room additively
        Debug.Log("[BonusRM] Loading bonus room scene additively...");
        AsyncOperation loadOp = SceneManager.LoadSceneAsync(bonusSceneName, LoadSceneMode.Additive);
        yield return loadOp;
        Debug.Log("[BonusRM] Bonus room loaded!");

        Debug.Log("[BonusRM] GravityManager kept active, countdown frozen");

        // Process bonus room scene
        Scene bonusScene = SceneManager.GetSceneByName(bonusSceneName);
        Debug.Log("[BonusRM] Bonus scene valid: " + bonusScene.IsValid() + " rootCount: " + bonusScene.rootCount);

        Vector3 spawnPos = Vector3.zero;
        bool foundSpawn = false;

        // List all bonus room root objects
        foreach (GameObject root in bonusScene.GetRootGameObjects())
        {
            Debug.Log("[BonusRM] Bonus root object: '" + root.name + "'");
        }

        // First pass: find spawn point
        foreach (GameObject root in bonusScene.GetRootGameObjects())
        {
            if (root.name == "SpawnPoint")
            {
                spawnPos = root.transform.position;
                foundSpawn = true;
                Debug.Log("[BonusRM] Found SpawnPoint (root): " + spawnPos);
            }
            Transform child = root.transform.Find("SpawnPoint");
            if (child != null)
            {
                spawnPos = child.position;
                foundSpawn = true;
                Debug.Log("[BonusRM] Found SpawnPoint (child of " + root.name + "): " + spawnPos);
            }
        }

        // Second pass: destroy duplicates, kill extra canvases, wire coins
        int coinsWired = 0;
        foreach (GameObject root in bonusScene.GetRootGameObjects())
        {
            if (bonusRoomDuplicates.Contains(root.name))
            {
                Debug.Log("[BonusRM] Destroying duplicate: '" + root.name + "'");
                Destroy(root);
                continue;
            }

            // Destroy bonus room Canvas entirely (we handle countdown ourselves)
            foreach (Canvas c in root.GetComponentsInChildren<Canvas>(true))
            {
                Debug.Log("[BonusRM] Destroying bonus Canvas: '" + c.gameObject.name + "'");
                Destroy(c.gameObject);
            }

            if (mainCoinInventory != null)
            {
                foreach (CoinPickup coin in root.GetComponentsInChildren<CoinPickup>(true))
                {
                    coin.coinInventory = mainCoinInventory;
                    coinsWired++;
                }
            }
        }
        Debug.Log("[BonusRM] Coins wired to main inventory: " + coinsWired);

        // Teleport player
        if (player != null && foundSpawn)
        {
            player.transform.position = spawnPos;
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
            Debug.Log("[BonusRM] Player teleported to: " + spawnPos);
        }
        else
        {
            Debug.LogWarning("[BonusRM] FAILED to teleport! player=" + (player != null) + " foundSpawn=" + foundSpawn);
        }

        // Start our own countdown using MessagePopUp
        StartCoroutine(BonusCountdown(30f));

        Debug.Log("[BonusRM] === BONUS ROOM READY ===");
    }

    IEnumerator BonusCountdown(float duration)
    {
        // Wait one frame so all Destroy() calls from setup are processed
        yield return null;

        GameObject timerPanel = null;
        TextMeshProUGUI timerText = null;

        if (mainCanvasRef != null)
        {
            // Get font from an existing text in the canvas
            TextMeshProUGUI existingText = mainCanvasRef.GetComponentInChildren<TextMeshProUGUI>(true);

            // Create dark background panel
            timerPanel = new GameObject("BonusTimerPanel");
            timerPanel.transform.SetParent(mainCanvasRef.transform, false);

            UnityEngine.UI.Image bg = timerPanel.AddComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.85f);
            bg.raycastTarget = false;

            RectTransform panelRt = timerPanel.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0f, 0f);
            panelRt.anchorMax = new Vector2(0f, 0f);
            panelRt.pivot = new Vector2(0f, 0f);
            panelRt.anchoredPosition = new Vector2(15f, 15f);
            panelRt.sizeDelta = new Vector2(380f, 90f);

            timerPanel.transform.SetAsLastSibling();

            // Create text as child
            GameObject textObj = new GameObject("BonusTimerText");
            textObj.transform.SetParent(timerPanel.transform, false);

            timerText = textObj.AddComponent<TextMeshProUGUI>();
            if (existingText != null && existingText.font != null)
                timerText.font = existingText.font;
            timerText.fontSize = 42;
            timerText.color = Color.white;
            timerText.alignment = TextAlignmentOptions.Center;
            timerText.raycastTarget = false;

            RectTransform textRt = textObj.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;

            Debug.Log("[BonusRM] Bonus timer created, font=" + (timerText.font != null));
        }
        else
        {
            Debug.LogWarning("[BonusRM] No main canvas for timer!");
        }

        float remaining = duration;
        while (remaining > 0f)
        {
            remaining -= Time.deltaTime;
            int secs = Mathf.CeilToInt(Mathf.Max(remaining, 0f));
            int mins = secs / 60;
            int s = secs % 60;

            if (timerText != null)
            {
                timerText.text = string.Format("Bonus Room  {0:00}:{1:00}", mins, s);

                if (remaining <= 10f)
                {
                    // Flash red/white every 0.5s
                    bool flash = (Mathf.FloorToInt(Time.time * 2f) % 2 == 0);
                    timerText.color = flash ? Color.red : Color.white;
                }
            }
            yield return null;
        }

        if (timerPanel != null)
            Destroy(timerPanel);

        Debug.Log("[BonusRM] Bonus countdown finished, exiting");
        ExitBonusRoom();
    }

    IEnumerator UnloadBonusRoom()
    {
        Debug.Log("[BonusRM] === EXITING BONUS ROOM ===");

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = playerReturnPosition;
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
            Debug.Log("[BonusRM] Player returned to: " + playerReturnPosition);
        }

        AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(bonusSceneName);
        yield return unloadOp;
        Debug.Log("[BonusRM] Bonus room unloaded");

        int reenabledCount = 0;
        foreach (GameObject obj in disabledObjects)
        {
            if (obj != null)
            {
                obj.SetActive(true);
                reenabledCount++;
                Debug.Log("[BonusRM] Re-enabled: " + obj.name);
            }
        }
        disabledObjects.Clear();
        Debug.Log("[BonusRM] Re-enabled " + reenabledCount + " objects");

        // Restore camera rotation and gravity — use savedGravityAngle as the source of truth
        // so the camera target always matches the authoritative gravity angle (avoids getting
        // stuck on a mid-lerp value when the bonus room was entered during a flip animation).
        if (cameraGravity != null)
        {
            cameraGravity.SetTargetAngle(savedGravityAngle);
            cameraGravity.ResetFollow();
            Debug.Log("[BonusRM] Camera target angle restored to: " + savedGravityAngle);
        }

        // Restore gravity angle and unfreeze countdown
        if (GravityManager.Instance != null)
        {
            GravityManager.Instance.SetAngle(savedGravityAngle);
            Debug.Log("[BonusRM] Gravity angle restored to: " + savedGravityAngle);
        }
        TimeFreezeManager.isFrozen = false;

        if (mainTimer != null)
            mainTimer.enabled = true;

        if (mainCoinInventory != null)
            Debug.Log("[BonusRM] Coins after bonus room: " + mainCoinInventory.currentCoins);

        DoorController.DisableCurrentBonusDoor();

        inBonusRoom = false;
        Debug.Log("[BonusRM] === BACK IN MAIN LEVEL ===");
    }
}
