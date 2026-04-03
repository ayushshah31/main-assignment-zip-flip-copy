using UnityEngine;

public class MonsterVisualRotation : MonoBehaviour
{
    public Transform visual;

    private void Start()
    {
        UpdateVisualRotation();
    }

    private void Update()
    {
        UpdateVisualRotation();
    }

    private void UpdateVisualRotation()
    {
        Vector2 gravityDir = Physics2D.gravity.normalized;
        float angle = 0f;

        if (Vector2.Dot(gravityDir, Vector2.down) > 0.9f)
        {
            angle = 0f;
        }
        else if (Vector2.Dot(gravityDir, Vector2.left) > 0.9f)
        {
            angle = -90f;
        }
        else if (Vector2.Dot(gravityDir, Vector2.up) > 0.9f)
        {
            angle = 180f;
        }
        else if (Vector2.Dot(gravityDir, Vector2.right) > 0.9f)
        {
            angle = 90f;
        }

        visual.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}