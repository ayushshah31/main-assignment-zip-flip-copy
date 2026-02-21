using UnityEngine;
using System;

public class GravityManager : MonoBehaviour
{
    public static GravityManager Instance { get; private set; }

    [Header("Timer")]
    public float flipInterval = 30f;

    [Header("Physics")]
    public float gravityMagnitude = 9.81f;

    public static event Action<float> OnGravityFlip;

    public float CurrentAngle { get; private set; } = 0f;
    public float RemainingTime { get; private set; }

    public Vector2 Down
    {
        get
        {
            float rad = CurrentAngle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(rad), -Mathf.Cos(rad));
        }
    }

    public Vector2 Up => -Down;

    public Vector2 GetRight()
    {
        return new Vector2(-Down.y, Down.x);
    }

    public Vector2 GetLeft() => -GetRight();

    public string DirectionLabel
    {
        get
        {
            float a = ((CurrentAngle % 360f) + 360f) % 360f;
            if (a < 1f) return "Down";
            if (a < 91f) return "Right";
            if (a < 181f) return "Up";
            return "Left";
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        RemainingTime = flipInterval;
        ApplyGravity();
    }

    void Update()
    {
        RemainingTime -= Time.deltaTime;
        if (RemainingTime <= 0f)
        {
            DoFlip();
            RemainingTime = flipInterval;
        }
    }

    void DoFlip()
    {
        float delta = (UnityEngine.Random.value < 0.5f) ? 90f : -90f;
        CurrentAngle += delta;
        CurrentAngle = ((CurrentAngle % 360f) + 360f) % 360f;

        ApplyGravity();
        OnGravityFlip?.Invoke(CurrentAngle);
    }

    void ApplyGravity()
    {
        Physics2D.gravity = Down * gravityMagnitude;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
