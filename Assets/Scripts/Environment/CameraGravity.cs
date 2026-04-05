using UnityEngine;

public class CameraGravity : MonoBehaviour
{
    [Header("Follow")]
    public Transform target;

    [Header("Rotation")]
    public float rotationSpeed = 5f;

    [Header("Follow Smoothing")]
    public float followSmoothTime = 0.15f;
    public Vector3 offset = new Vector3(0, 0, -10);

    [HideInInspector] public bool introActive = false;

    private float _targetAngle = 0f;
    private Vector3 _velocity;

    void OnEnable()
    {
        GravityManager.OnGravityFlip += HandleFlip;
    }

    void OnDisable()
    {
        GravityManager.OnGravityFlip -= HandleFlip;
    }

    void HandleFlip(float newAngle)
    {
        _targetAngle = newAngle;
    }

    public void ResetFollow()
    {
        _velocity = Vector3.zero;
    }

    public void SetTargetAngle(float angle)
    {
        _targetAngle = angle;
    }

    void LateUpdate()
    {
        if (introActive) return;

        float currentZ = transform.eulerAngles.z;
        float newZ = Mathf.LerpAngle(currentZ, _targetAngle, Time.deltaTime * rotationSpeed);
        transform.rotation = Quaternion.Euler(0, 0, newZ);

        if (target != null)
        {
            Vector3 desiredPos = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position, desiredPos, ref _velocity, followSmoothTime
            );
        }
    }
}
