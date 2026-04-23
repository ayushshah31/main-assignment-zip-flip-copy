using UnityEngine;
using System;

public class GravityManager : MonoBehaviour
{
    public static GravityManager Instance { get; private set; }

    [Header ("Message Settings")]
    public MessagePopUp messagePopUp;
    private int lastTimeShown = -1;

    [Header("Timer")]
    public float flipInterval = 30f;

    [Header("Physics")]
    public float gravityMagnitude = 9.81f;

    public static event Action<float> OnGravityFlip;

    public float CurrentAngle { get; private set; } = 0f;
    public float RemainingTime { get; private set; }

    // Pre-rolled next flip delta (+90 or -90)
    private float _nextDelta;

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

    public string NextDirectionLabel
    {
        get
        {
            float next = ((CurrentAngle + _nextDelta) % 360f + 360f) % 360f;
            if (next < 1f) return "Down";
            if (next < 91f) return "Right";
            if (next < 181f) return "Up";
            return "Left";
        }
    }

    public string NextTurnArrow
    {
        get
        {
            return _nextDelta > 0f ? "→" : "←";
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
        RollNextDelta();
        ApplyGravity();
    }

    void Update()
    {
        if (TimeFreezeManager.isFrozen) return;

        RemainingTime -= Time.deltaTime;
        int timeLeft = Mathf.FloorToInt(RemainingTime);

        if (timeLeft <= 10 && timeLeft >= 0 && timeLeft != lastTimeShown)
        {

            messagePopUp.messageTxt =
                string.Format("Gravity flips in {0}s\nNext turn: <size=130%>{1}</size>", timeLeft, NextTurnArrow);

            messagePopUp.messageDuration = 1f;
            messagePopUp.messageColor = Color.red;
            messagePopUp.MsgPopUp();

            lastTimeShown = timeLeft;
        }


        if (RemainingTime <= 0f)
        {
            DoFlip();
            RemainingTime = flipInterval;
            lastTimeShown = -1; 
        }
    }

    void DoFlip()
    {
        CurrentAngle += _nextDelta;
        CurrentAngle = ((CurrentAngle % 360f) + 360f) % 360f;

        ApplyGravity();
        OnGravityFlip?.Invoke(CurrentAngle);
        RollNextDelta();
    }

    void RollNextDelta()
    {
        _nextDelta = (UnityEngine.Random.Range(0, 2) == 0) ? 90f : -90f;
    }

    void ApplyGravity()
    {
        Physics2D.gravity = Down * gravityMagnitude;
    }

    public void SetAngle(float angle)
    {
        CurrentAngle = angle;
        ApplyGravity();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
