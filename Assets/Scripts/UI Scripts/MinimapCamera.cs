using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class MinimapCamera : MonoBehaviour
{
    [Header("References")]
    public Camera minimapCam;

    [Header("Bounds Padding")]
    public float zoomPadding = 1.15f;

    [Header("HUD Size")]
    public float defaultContainerWidth = 400f;
    public float rawImageBorder = 5f;

    private Vector3 levelCenter;
    private float targetAngle = 0f;
    public float rotationSpeed = 5f;

    void Start()
    {
        if (minimapCam == null)
            minimapCam = GetComponent<Camera>();

        GravityManager.OnGravityFlip += HandleFlip;

        CalculateLevelBounds();
        EnsureToggleOnContainer();
    }

    void EnsureToggleOnContainer()
    {
        if (minimapCam == null || minimapCam.targetTexture == null) return;

        RawImage[] rawImages = FindObjectsByType<RawImage>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (RawImage ri in rawImages)
        {
            if (ri.texture != minimapCam.targetTexture) continue;

            Transform containerTf = ri.transform.parent != null ? ri.transform.parent : ri.transform;

            // Size the container to match the RenderTexture aspect so the rendered
            // minimap fills it without letterbox bars or distortion. Runs before
            // MinimapToggle.Start() captures its collapsed-state layout.
            RectTransform containerRt = containerTf as RectTransform;
            if (containerRt != null)
            {
                float rtW = minimapCam.targetTexture.width;
                float rtH = minimapCam.targetTexture.height;
                float rtAspect = rtH > 0f ? rtW / rtH : 1f;
                float w = defaultContainerWidth;
                float h = w / rtAspect;
                containerRt.sizeDelta = new Vector2(w, h);
            }

            // Force the RawImage child to anchor-stretch with a thin border so the
            // rendered minimap scales proportionally with the container, instead of
            // being locked at some fixed inset baked into the scene.
            RectTransform rawRt = ri.rectTransform;
            rawRt.anchorMin = Vector2.zero;
            rawRt.anchorMax = Vector2.one;
            rawRt.pivot = new Vector2(0.5f, 0.5f);
            rawRt.offsetMin = new Vector2(rawImageBorder, rawImageBorder);
            rawRt.offsetMax = new Vector2(-rawImageBorder, -rawImageBorder);

            if (containerTf.GetComponent<MinimapToggle>() == null)
                containerTf.gameObject.AddComponent<MinimapToggle>();
            return;
        }
    }

    void OnDestroy()
    {
        GravityManager.OnGravityFlip -= HandleFlip;
    }

    void CalculateLevelBounds()
    {
        // Prefer Tilemap bounds so oversized background sprites don't inflate the
        // framing box. Fall back to all-renderers for scenes without a Tilemap.
        Bounds bounds;
        if (!TryGetTilemapBounds(out bounds))
        {
            Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            if (renderers.Length == 0) return;
            bounds = renderers[0].bounds;
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);
        }

        levelCenter = new Vector3(bounds.center.x, bounds.center.y, -10f);
        transform.position = levelCenter;

        float aspect = minimapCam.aspect;
        float zoomHeight = bounds.size.y * 0.5f * zoomPadding;
        float zoomWidth = bounds.size.x * 0.5f * zoomPadding / aspect;
        minimapCam.orthographicSize = Mathf.Max(zoomHeight, zoomWidth);
    }

    bool TryGetTilemapBounds(out Bounds bounds)
    {
        bounds = default;
        Tilemap[] tilemaps = FindObjectsByType<Tilemap>(FindObjectsSortMode.None);
        bool any = false;
        foreach (Tilemap tm in tilemaps)
        {
            tm.CompressBounds();
            Bounds local = tm.localBounds;
            if (local.size.sqrMagnitude <= 0f) continue;

            Vector3 worldCenter = tm.transform.TransformPoint(local.center);
            Bounds world = new Bounds(worldCenter, local.size);
            if (!any) { bounds = world; any = true; }
            else bounds.Encapsulate(world);
        }
        return any;
    }

    void HandleFlip(float newAngle)
    {
        targetAngle = newAngle;
    }

    void LateUpdate()
    {
        float currentZ = transform.eulerAngles.z;
        float newZ = Mathf.LerpAngle(currentZ, targetAngle, Time.deltaTime * rotationSpeed);
        transform.rotation = Quaternion.Euler(0, 0, newZ);
    }
}
