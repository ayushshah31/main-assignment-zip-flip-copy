using UnityEngine;

public class GravityAffected : MonoBehaviour
{
    [Tooltip("If true, only affected by flip when visible in camera viewport")]
    public bool requireVisibility = true;

    public System.Action<float> OnAffectedByFlip;

    private Camera _cam;

    void Start()
    {
        _cam = Camera.main;
    }

    void OnEnable()
    {
        GravityManager.OnGravityFlip += HandleGlobalFlip;
    }

    void OnDisable()
    {
        GravityManager.OnGravityFlip -= HandleGlobalFlip;
    }

    void HandleGlobalFlip(float newAngle)
    {
        if (requireVisibility && !IsInViewport())
            return;

        OnAffectedByFlip?.Invoke(newAngle);
    }

    bool IsInViewport()
    {
        if (_cam == null) return false;

        Vector3 viewportPos = _cam.WorldToViewportPoint(transform.position);
        return viewportPos.x >= -0.05f && viewportPos.x <= 1.05f &&
               viewportPos.y >= -0.05f && viewportPos.y <= 1.05f &&
               viewportPos.z > 0f;
    }
}
