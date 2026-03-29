using UnityEngine;

public class MinimapCamera : MonoBehaviour
{
    [Header("References")]
    public Camera minimapCam;

    [Header("Bounds Padding")]
    public float zoomPadding = 1.15f;

    private Vector3 levelCenter;
    private float targetAngle = 0f;
    public float rotationSpeed = 5f;

    void Start()
    {
        if (minimapCam == null)
            minimapCam = GetComponent<Camera>();

        GravityManager.OnGravityFlip += HandleFlip;

        CalculateLevelBounds();
    }

    void OnDestroy()
    {
        GravityManager.OnGravityFlip -= HandleFlip;
    }

    void CalculateLevelBounds()
    {
        Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        if (renderers.Length == 0) return;

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        levelCenter = new Vector3(bounds.center.x, bounds.center.y, -10f);
        transform.position = levelCenter;

        float aspect = minimapCam.aspect;
        float zoomHeight = bounds.size.y * 0.5f * zoomPadding;
        float zoomWidth = bounds.size.x * 0.5f * zoomPadding / aspect;
        minimapCam.orthographicSize = Mathf.Max(zoomHeight, zoomWidth);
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
