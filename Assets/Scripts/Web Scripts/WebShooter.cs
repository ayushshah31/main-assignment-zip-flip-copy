// WebShooter.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;


public class WebShooter : MonoBehaviour
{
    public Rigidbody2D rb;
    [Header ("Message Settings")]

    public MessagePopUp messagePopUp;

    [Header("Web Settings")]
    public LineRenderer webLinePrefab;
    public LayerMask webLayer;
    public float maxDistance = 12f;
    public float webLifetime = 10f;
    public int maxActiveWebs = 10;
    public float minDistance = 0.2f;

    [Header("Ground Detection (shoot start point when on ground)")]
    public float groundCheckDistance = 1f;
    public LayerMask groundLayer;

    [Header("Cursor Settings")]
    public Texture2D validCursor;   // Green circle (in range)
    public Texture2D invalidCursor; // Red X (out of range)
    public Vector2 cursorHotspot = new Vector2(16, 16);

    private Camera mainCamera;

    private BoxCollider2D currentWeb;
    public BoxCollider2D currentWebGetter => currentWeb;

    private readonly List<BoxCollider2D> overlappingWebs = new List<BoxCollider2D>();
    public List<BoxCollider2D> GetOverlappingWebs() => overlappingWebs;

    private PlayerMovement pm;

    public bool IgnoreWebDetection { get; private set; }
    private float ignoreUntil;

    // Block logic
    private BoxCollider2D blockedWeb;
    private float blockUntil;                 // used for jump (time-based)
    private bool blockUntilExit;              // used for drop (exit-based)

    // Jump: only re-pick when falling
    private bool repickOnlyWhenFalling;

    [System.Serializable]
    public class WebLine
    {
        public GameObject webObject;
        public LineRenderer lineRenderer;
        public BoxCollider2D boxCollider;
        public Vector2 startPoint;
        public Vector2 endPoint;
        public float spawnTime;
        public float lifetime;
        public Coroutine flashCoroutine;
        public bool IsExpired => Time.time > spawnTime + lifetime;
        public bool aboutToExpire => spawnTime + lifetime - Time.time <= 2f && !IsExpired;
    }

    private readonly List<WebLine> activeWebs = new List<WebLine>();

    [SerializeField] private Animator playerAnimator;

    IEnumerator FlashRed(LineRenderer lr)
    {
        if (lr == null || lr.gameObject == null) yield break;
        
        Color original = lr.startColor;
        Color endColor = lr.endColor;
        
        // Loop continuously until the coroutine is stopped
        while (true)
        {
            // Flash red
            lr.startColor = Color.red;
            lr.endColor = Color.red;
            yield return new WaitForSeconds(0.15f);
            
            // Check if object still exists before restoring
            if (lr == null || lr.gameObject == null) yield break;
            
            // Back to original
            lr.startColor = original;
            lr.endColor = endColor;
            yield return new WaitForSeconds(0.15f);
        }
    }

    void Awake()
    {
        pm = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();

        if (pm == null) pm = GetComponentInParent<PlayerMovement>();
        if (rb == null) rb = GetComponentInParent<Rigidbody2D>();

        mainCamera = Camera.main; 

        if (playerAnimator == null)
            playerAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        if (IgnoreWebDetection && Time.time >= ignoreUntil)
            IgnoreWebDetection = false;

        // When not ignoring: if we have overlaps but no current web, try to repick (respect blocks)
        if (!IgnoreWebDetection && currentWeb == null)
        {
            // Drop case: don't repick the blocked web until we truly exited it
            if (!blockUntilExit)
            {
                bool falling = rb != null && Vector2.Dot(rb.linearVelocity, GravityManager.Instance.Down) >= 0f;
                if (!repickOnlyWhenFalling || falling)
                {
                    RepickCurrentWebFromOverlaps();
                    repickOnlyWhenFalling = false;
                }
            }
        }

        // Expire webs
        for (int i = activeWebs.Count - 1; i >= 0; i--)
        {

            if (activeWebs[i].IsExpired)
            {
                if (activeWebs[i].flashCoroutine != null)
                {
                    StopCoroutine(activeWebs[i].flashCoroutine);
                    activeWebs[i].flashCoroutine = null;
                }

                DestroyWeb(activeWebs[i]);
                activeWebs.RemoveAt(i);
                CleanupDisconnectedWebs();
                continue;
            }

            if (activeWebs[i].aboutToExpire && activeWebs[i].flashCoroutine == null)
            {
                activeWebs[i].flashCoroutine = StartCoroutine(FlashRed(activeWebs[i].lineRenderer));
            }


        }
        /*
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            // Revert to default cursor when over UI
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            return;
        }
        */
        UpdateCursor();

    }

    void UpdateCursor()
{
    if (mainCamera == null) return;
    
    float shootYOffset = 0.05f;
    Vector2 upDir = GravityManager.Instance.Up;
    
    Vector2 startPoint =
        (currentWeb != null)
            ? rb.position + upDir * shootYOffset
            : GetGroundPosition() + upDir * shootYOffset;

    Vector2 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    Vector2 toMouse = mousePos - startPoint;

    float distToMouse = toMouse.magnitude;
    
    // Same check as ShootWeb: skip if mouse is too close
    if (distToMouse < 0.01f)
    {
        Cursor.SetCursor(invalidCursor, cursorHotspot, CursorMode.Auto);
        Cursor.visible = true;
        return;
    }

    Vector2 direction = toMouse / distToMouse;
    float distance = Mathf.Min(distToMouse, maxDistance);

    // Cast against all solid layers (web-anchorable + ground)
    LayerMask allSolid = webLayer | groundLayer;
    RaycastHit2D[] hits = Physics2D.RaycastAll(startPoint, direction, distance, allSolid);

    RaycastHit2D validHit = default;
    bool found = false;

    foreach (var hit in hits)
    {
        // Skip current web
        if (currentWeb != null && hit.collider == currentWeb)
            continue;

        // Skip other webs
        if (hit.collider != null && hit.collider.CompareTag("Web"))
            continue;

        // Skip if too close
        if (hit.distance < minDistance)
            continue;

        // Non-anchorable surface: blocks ray, no valid shot
        if (((1 << hit.collider.gameObject.layer) & webLayer) == 0)
        {
            // Invalid cursor (can't shoot here)
            found = false;
            break;
        }

        validHit = hit;
        found = true;
        break;
    }

    // Set cursor based on whether we found a valid hit
    if (found && validHit.collider != null)
    {
        // Apply the same startPoint adjustment as ShootWeb for consistency
        if (currentWeb != null)
        {
            Vector2 center = currentWeb.transform.position;
            float angleRad = currentWeb.transform.eulerAngles.z * Mathf.Deg2Rad;
            Vector2 axis = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)).normalized;

            Vector2 toCenter = rb.position - center;
            float t = Vector2.Dot(toCenter, axis);
            Vector2 closest = center + axis * t;

            startPoint = closest;
        }
        
        // Valid range: green circle
        if (validCursor != null)
        {
            Cursor.SetCursor(validCursor, cursorHotspot, CursorMode.Auto);
            Cursor.visible = true;
        }
    }
    else
    {
        // Invalid range: red X
        if (invalidCursor != null)
        {
            Cursor.SetCursor(invalidCursor, cursorHotspot, CursorMode.Auto);
            Cursor.visible = true;
        }
    }
}


    // ===== Detach APIs =====

    // Drop: must EXIT the same web before it can be re-attached
    public void DetachByDropDown()
    {
        blockedWeb = currentWeb;
        blockUntilExit = true;   // <- key
        blockUntil = 0f;

        currentWeb = null;

        // Do NOT ignore web detection for drop.
        // We want to allow attaching to OTHER webs while falling.
        IgnoreWebDetection = false;
        ignoreUntil = 0f;

        repickOnlyWhenFalling = false;
    }

    // Jump: short ignore + time-based block for same web + only repick when falling
    public void DetachFromJump(float ignoreSeconds = 0.06f, float blockSameWebSeconds = 0.18f)
    {
        blockedWeb = currentWeb;
        blockUntil = Time.time + blockSameWebSeconds;
        blockUntilExit = false;

        currentWeb = null;

        IgnoreWebDetection = true;
        ignoreUntil = Time.time + ignoreSeconds;

        repickOnlyWhenFalling = true;
    }

    public void AttachToWeb(BoxCollider2D web)
    {
        if (web == null) return;

        currentWeb = web;
        if (!overlappingWebs.Contains(web))
            overlappingWebs.Add(web);

        IgnoreWebDetection = false;
        repickOnlyWhenFalling = false;
    }

    // ===== Trigger handling =====

    void OnTriggerEnter2D(Collider2D collision)
    {
        HandleWebTrigger(collision);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        // Important: keeps overlaps valid even when we detach while still inside trigger
        HandleWebTrigger(collision);
    }

    void HandleWebTrigger(Collider2D collision)
    {
        if (!collision.CompareTag("Web")) return;

        var web = collision.GetComponent<BoxCollider2D>();
        if (web == null) return;

        if (!overlappingWebs.Contains(web))
            overlappingWebs.Add(web);

        if (IgnoreWebDetection && Time.time < ignoreUntil) return;

        if (IsWebBlocked(web)) return;

        // If we currently have none, or we touched a different web, allow attach
        if (currentWeb == null || currentWeb != web)
            currentWeb = web;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Web")) return;

        var web = collision.GetComponent<BoxCollider2D>();
        if (web == null) return;

        overlappingWebs.Remove(web);

        // Drop unlock: once we truly exit the blocked web, allow it again
        if (blockUntilExit && blockedWeb == web)
        {
            blockUntilExit = false;
            blockedWeb = null;
        }

        if (currentWeb == web)
        {
            currentWeb = null;
            RepickCurrentWebFromOverlaps();
        }

        if (overlappingWebs.Count == 0)
            currentWeb = null;
    }

    bool IsWebBlocked(BoxCollider2D web)
    {
        if (blockedWeb == null) return false;

        // Drop: blocked until exit
        if (blockUntilExit && web == blockedWeb) return true;

        // Jump: blocked for time window
        if (!blockUntilExit && Time.time < blockUntil && web == blockedWeb) return true;

        return false;
    }

    void RepickCurrentWebFromOverlaps()
    {
        if (overlappingWebs == null || overlappingWebs.Count == 0) return;

        BoxCollider2D best = null;
        float bestD2 = float.PositiveInfinity;
        Vector2 p = rb != null ? rb.position : (Vector2)transform.position;

        for (int i = 0; i < overlappingWebs.Count; i++)
        {
            var w = overlappingWebs[i];
            if (w == null) continue;
            if (IsWebBlocked(w)) continue;

            float d2 = ((Vector2)w.bounds.center - p).sqrMagnitude;
            if (d2 < bestD2)
            {
                bestD2 = d2;
                best = w;
            }
        }

        if (best != null)
            currentWeb = best;
    }

    // ===== Shooting =====

    Vector2 GetGroundPosition()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, GravityManager.Instance.Down, groundCheckDistance, groundLayer);
        return hit.collider != null ? hit.point : (Vector2)transform.position;
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        bool shootFlag = true;

        if (!context.performed) shootFlag = false;

        // BLOCK: Don't shoot if pointer is over UI
        
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            shootFlag = false;


        bool onWeb = currentWebGetter != null;
        bool grounded = pm != null && pm.IsGrounded;
        if (!grounded && !onWeb) shootFlag = false;

        if (!shootFlag)
        {
            if (context.performed)
                AnalyticsManager.failedWebAttempts++;
            return;
        }

        ShootWeb();
    }

    private IEnumerator DelayCreateWebLine(float delay, Vector2 start, Vector2 hit)
    {
        yield return new WaitForSeconds(delay);
        CreateWebLine(start, hit);
    }

    void ShootWeb()
    {
        if (Camera.main == null) return;
        float shootYOffset = 0.05f; 

        Vector2 upDir = GravityManager.Instance.Up;
        Vector2 startPoint =
            (currentWeb != null)
                ? rb.position + upDir * shootYOffset
                : GetGroundPosition() + upDir * shootYOffset;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 toMouse = mousePos - startPoint;

        float distToMouse = toMouse.magnitude;
        if (distToMouse < 0.01f) return;

        Vector2 direction = toMouse / distToMouse;
        float distance = Mathf.Min(distToMouse, maxDistance);

        // Cast against all solid layers (web-anchorable + ground) so the ray
        // is blocked by non-sticky walls instead of passing through them.
        LayerMask allSolid = webLayer | groundLayer;
        RaycastHit2D[] hits = Physics2D.RaycastAll(startPoint, direction, distance, allSolid);

        RaycastHit2D validHit = default;
        bool found = false;

        foreach (var hit in hits)
        {
            if (currentWeb != null && hit.collider == currentWeb)
                continue;

            if (hit.collider != null && hit.collider.CompareTag("Web"))
                continue;

            if (hit.distance < minDistance)
                continue;

            // Non-anchorable surface (e.g. non-sticky wall): blocks the ray, no web
            if (((1 << hit.collider.gameObject.layer) & webLayer) == 0)
            {
                messagePopUp.messageTxt = "Non Stick Wall";
                messagePopUp.messageColor = Color.white;
                messagePopUp.messageDuration = 3f;
                messagePopUp.MsgPopUp();
                break;
            }
                

            validHit = hit;
            found = true;
            break;
        }

        if (!found)
        {
            AnalyticsManager.failedWebAttempts++; // counted valid attempt but no surface found
            return;
        }

        float offset = 0.02f;
        Vector2 hitPoint = validHit.point + direction * offset;

        if (currentWeb != null)
        {
            Vector2 center = currentWeb.transform.position;
            float angleRad = currentWeb.transform.eulerAngles.z * Mathf.Deg2Rad;
            Vector2 axis = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)).normalized;

            Vector2 toCenter = rb.position - center;
            float t = Vector2.Dot(toCenter, axis);
            Vector2 closest = center + axis * t;

            startPoint = closest;
        }
        Debug.Log($"start={startPoint} hit={hitPoint} len={(hitPoint-startPoint).magnitude} hit={validHit.collider?.name}");

        if (playerAnimator != null)
            playerAnimator.SetTrigger("isShooting");

        StartCoroutine(DelayCreateWebLine(0.3f, startPoint, hitPoint));
    }

    // ===== Web creation / cleanup =====

    void CreateWebLine(Vector2 startPoint, Vector2 endPoint)
    {
        GameObject webObj = Instantiate(webLinePrefab.gameObject);
        webObj.name = "WebLine";
        webObj.tag = "Web";

        LineRenderer lr = webObj.GetComponent<LineRenderer>();
        lr.enabled = true;
        lr.positionCount = 2;
        lr.SetPosition(0, startPoint);
        lr.SetPosition(1, endPoint);
        Vector2 dir = endPoint - startPoint;
        float length = dir.magnitude;

        if (length < 0.05f)
        {
            Destroy(webObj);
            return;
        }

        Vector2 center = startPoint + dir / 2f;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        webObj.transform.SetPositionAndRotation(center, Quaternion.Euler(0, 0, angle));
        webObj.transform.localScale = Vector3.one;

        if (!webObj.TryGetComponent<BoxCollider2D>(out var box))
            box = webObj.AddComponent<BoxCollider2D>();
        Debug.DrawLine(startPoint, endPoint, Color.red, 2f);
        box.size = new Vector2(length, 0.12f);
        box.offset = Vector2.zero;
        box.isTrigger = true;

        WebLine web = new WebLine
        {
            webObject = webObj,
            lineRenderer = lr,
            boxCollider = box,
            startPoint = startPoint,
            endPoint = endPoint,
            spawnTime = Time.time,
            lifetime = webLifetime
        };
        activeWebs.Add(web);

        if (activeWebs.Count > maxActiveWebs)
        {
            DestroyWeb(activeWebs[0]);
            activeWebs.RemoveAt(0);
            CleanupDisconnectedWebs();
        }
    }

    void DestroyWeb(WebLine web)
    {
        if (web != null && web.webObject != null)
        {
            Destroy(web.webObject);
        }
    } 

    bool IsPointAnchored(Vector2 point, WebLine self)
    {
        float radius = 0.1f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(point, radius, groundLayer);
        foreach (var hit in hits)
        {
            if (hit.gameObject == self.webObject) continue;
            return true;
        }
        return false;
    }

    bool IsWebAnchored(WebLine web)
    {
        bool startAnchored = IsPointAnchored(web.startPoint, web);
        bool endAnchored = IsPointAnchored(web.endPoint, web);
        return startAnchored && endAnchored;
    }


    void CleanupDisconnectedWebs()
    {
        bool removed;
        do
        {
            removed = false;
            for (int i = activeWebs.Count - 1; i >= 0; i--)
            {
                if (!IsWebAnchored(activeWebs[i]))
                {
                    Debug.Log("Destroying web: " + i);
                    DestroyWeb(activeWebs[i]);
                    activeWebs.RemoveAt(i);
                    removed = true;
                }
            }
        } while (removed);
    }

    public void DestroyWebByCollider(BoxCollider2D box)
    {
        for (int i = activeWebs.Count - 1; i >= 0; i--)
        {
            if (activeWebs[i].boxCollider == box)
            {
                DestroyWeb(activeWebs[i]);
                activeWebs.RemoveAt(i);
                Debug.Log("CleanUp call: " + i);
                CleanupDisconnectedWebs();

                return;
            }
        }

        if (box != null)
            Destroy(box.gameObject);
    }

    void OnDrawGizmos()
{
    if (activeWebs == null) return;

    foreach (var web in activeWebs)
    {
        bool startAnchored = IsPointAnchored(web.startPoint, web);
        Gizmos.color = startAnchored ? Color.green : Color.red;
        Gizmos.DrawSphere(web.startPoint, 0.05f);

        bool endAnchored = IsPointAnchored(web.endPoint, web);
        Gizmos.color = endAnchored ? Color.green : Color.red;
        Gizmos.DrawSphere(web.endPoint, 0.05f);
    }
}
}