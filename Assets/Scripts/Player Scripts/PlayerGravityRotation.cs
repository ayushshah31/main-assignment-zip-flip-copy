using UnityEngine;

public class PlayerGravityRotation : MonoBehaviour
{
    public float downAngle = 180f;
    public float leftAngle = -90f;
    public float upAngle = 0f;
    public float rightAngle = 90f;

    void Start()
    {
        UpdateRotation();
    }

    void Update()
    {
        UpdateRotation();
    }

    void UpdateRotation()
    {
        Vector2 gravityDir = Physics2D.gravity.normalized;
        float angle = 0f;

        if (Vector2.Dot(gravityDir, Vector2.down) > 0.9f)
        {
            angle = downAngle;
        }
        else if (Vector2.Dot(gravityDir, Vector2.left) > 0.9f)
        {
            angle = leftAngle;
        }
        else if (Vector2.Dot(gravityDir, Vector2.up) > 0.9f)
        {
            angle = upAngle;
        }
        else if (Vector2.Dot(gravityDir, Vector2.right) > 0.9f)
        {
            angle = rightAngle;
        }

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}