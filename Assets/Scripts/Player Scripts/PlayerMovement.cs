// PlayerMovement.cs

using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    [Header("Refs")]
    public Rigidbody2D rb;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public SpriteRenderer visualSr;   // let the user drag the Visual's SpriteRenderer here

    [Header("Move")]
    public float moveSpeed = 4f;
    public float jumpForce = 8f;

    [Header("Web")]
    public float webMoveSpeed = 3f;

    [Header("Ground Check")]
    public float groundCheckRadius = 0.15f;
    public float groundCheckOffset = 0.8f;

    [Header("Tuning")]
    public float detachMoveLockSeconds = 0.08f;

    [Header("Direction (web)")]
    public bool forwardIsRight = true;

    [SerializeField] private Animator playerAnimator;

    



    float horizontal;
    float vertical;
    bool isGrounded;

    WebShooter webShooter;

    BoxCollider2D _lastWeb;
    float _webS;
    float _detachMoveLockUntil;

    Vector2 _cachedCenter;
    Vector2 _cachedAxis;
    float _cachedHalfLen;

    float lastHorizontal = 0f;   // track previous input direction

    public bool IsGrounded => isGrounded;

    bool IsOnWeb =>
        webShooter != null &&
        webShooter.currentWebGetter != null &&
        Time.time >= _detachMoveLockUntil;

    void Awake()
    {
        webShooter = GetComponent<WebShooter>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        // Optional: find Visual child automatically instead of dragging
        if (visualSr == null)
        {
            Transform visual = transform.Find("Visual");
            visualSr = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
        }

        if (playerAnimator == null)
            playerAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        Vector2 checkPos = (Vector2)transform.position + GravityManager.Instance.Down * groundCheckOffset;
        isGrounded = Physics2D.OverlapCircle(
            checkPos,
            groundCheckRadius,
            groundLayer
        );

        // Update isRunning based on horizontal movement
        bool isRunningNow = !Mathf.Approximately(horizontal, 0f);
        if (playerAnimator != null)
            playerAnimator.SetBool("isRunning", isRunningNow);

        // Detect direction change and flip Visual sprite
        if (!Mathf.Approximately(horizontal, 0f))
        {
            if (Mathf.Sign(horizontal) != Mathf.Sign(lastHorizontal))
            {
                if (visualSr != null)
                    visualSr.flipX = (Mathf.Sign(horizontal) == -1.0f);
            }
            lastHorizontal = horizontal;
        }
    }

    void FixedUpdate()
    {
        if (!IsOnWeb)
        {
            var gm = GravityManager.Instance;
            Vector2 right = gm.GetRight();
            Vector2 down = gm.Down;
            float gravityComponent = Vector2.Dot(rb.linearVelocity, down);
            rb.linearVelocity = right * (horizontal * moveSpeed) + down * gravityComponent;
            return;
        }

        HandleWebMovement();
    }

    float FoldAngleToMinus90To90(float zDeg)
    {
        if (zDeg > 180f) zDeg -= 360f;
        if (zDeg > 90f) zDeg -= 180f;
        if (zDeg < -90f) zDeg += 180f;
        return zDeg;
    }

    Vector2 AxisFromFoldedAngle(float zDeg)
    {
        float a = FoldAngleToMinus90To90(zDeg) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a)).normalized;
    }

    float GetWebAngleDeg(BoxCollider2D w)
    {
        float z = w.transform.eulerAngles.z;
        if (z > 180f) z -= 360f;
        return z;
    }

    bool IsAngleInForwardHalf(float angleDeg)
    {
        if (forwardIsRight)
            return angleDeg >= -90f && angleDeg <= 90f;
        return (angleDeg >= 90f && angleDeg <= 180f) ||
               (angleDeg >= -180f && angleDeg <= -90f);
    }

    void HandleWebMovement()
    {
        var web = webShooter.currentWebGetter;
        if (web == null)
        {
            _lastWeb = null;
            return;
        }

        List<BoxCollider2D> overlapping = webShooter.GetOverlappingWebs();
        bool isJunction = overlapping != null && overlapping.Count >= 2;

        if (isJunction)
        {
            if (vertical > 0.5f) { SwitchToMaxAngle(overlapping); return; }
            if (vertical < -0.5f){ SwitchToMinAngle(overlapping); return; }
        }
        else
        {
            if (vertical < -0.5f)
            {
                DoDetachDrop();
                return;
            }
        }

        if (web != _lastWeb)
        {
            _cachedCenter = web.bounds.center;
            _cachedAxis = AxisFromFoldedAngle(web.transform.eulerAngles.z);
            _cachedHalfLen = 0.5f * web.size.x * Mathf.Abs(web.transform.lossyScale.x);

            _webS = Vector2.Dot(rb.position - _cachedCenter, _cachedAxis);
            _lastWeb = web;
        }

        float dot = Vector2.Dot(_cachedAxis, GravityManager.Instance.GetRight());
        float axisSign = (Mathf.Abs(dot) < 0.01f) ? 1f : Mathf.Sign(dot);
        _webS += horizontal * axisSign * webMoveSpeed * Time.fixedDeltaTime;
        _webS = Mathf.Clamp(_webS, -_cachedHalfLen, _cachedHalfLen);

        Vector2 newPos = _cachedCenter + _cachedAxis * _webS;
        rb.MovePosition(newPos);
        rb.linearVelocity = Vector2.zero;

        // Also flip Visual while on webs when direction changes
        if (!Mathf.Approximately(horizontal, 0f))
        {
            if (Mathf.Sign(horizontal) != Mathf.Sign(lastHorizontal))
            {
                if (visualSr != null)
                    visualSr.flipX = Mathf.Sign(horizontal) == -1.0f;
            }
            lastHorizontal = horizontal;
        }
        

    }

    void DoDetachDrop()
    {
        webShooter.DetachByDropDown();
        _detachMoveLockUntil = Time.time + detachMoveLockSeconds;
        _lastWeb = null;
    }

    void DoDetachJump(float ignoreSeconds)
    {
        webShooter.DetachFromJump(ignoreSeconds, 0.5f);
        _detachMoveLockUntil = Time.time + detachMoveLockSeconds;
        _lastWeb = null;
    }

    bool IsAngleInOtherHalf(float angleDeg) => !IsAngleInForwardHalf(angleDeg);

    void SwitchToMaxAngle(List<BoxCollider2D> webs)
    {
        var current = webShooter.currentWebGetter;
        BoxCollider2D best = null;
        float bestA = float.NegativeInfinity;

        for (int i = 0; i < webs.Count; i++)
        {
            var w = webs[i];
            if (w == null || w == current) continue;
            float a = GetWebAngleDeg(w);
            if (!IsAngleInForwardHalf(a)) continue;
            if (a > bestA) { bestA = a; best = w; }
        }

        if (best == null)
        {
            bestA = float.NegativeInfinity;
            for (int i = 0; i < webs.Count; i++)
            {
                var w = webs[i];
                if (w == null) continue;
                float a = GetWebAngleDeg(w);
                if (!IsAngleInOtherHalf(a)) continue;
                if (a > bestA) { bestA = a; best = w; }
            }
        }

        if (best != null && best != webShooter.currentWebGetter)
        {
            webShooter.AttachToWeb(best);
            _lastWeb = null;
        }
    }

    void SwitchToMinAngle(List<BoxCollider2D> webs)
    {
        var current = webShooter.currentWebGetter;
        BoxCollider2D best = null;
        float bestA = float.PositiveInfinity;

        for (int i = 0; i < webs.Count; i++)
        {
            var w = webs[i];
            if (w == null || w == current) continue;
            float a = GetWebAngleDeg(w);
            if (!IsAngleInForwardHalf(a)) continue;
            if (a < bestA) { bestA = a; best = w; }
        }

        if (best == null)
        {
            bestA = float.PositiveInfinity;
            for (int i = 0; i < webs.Count; i++)
            {
                var w = webs[i];
                if (w == null) continue;
                float a = GetWebAngleDeg(w);
                if (!IsAngleInOtherHalf(a)) continue;
                if (a < bestA) { bestA = a; best = w; }
            }
        }

        if (best != null && best != webShooter.currentWebGetter)
        {
            webShooter.AttachToWeb(best);
            _lastWeb = null;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        horizontal = input.x;
        vertical = input.y;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        var gm = GravityManager.Instance;

        if (webShooter != null && webShooter.currentWebGetter != null)
        {
            DoDetachJump(0.06f);
            Vector2 dir = (gm.GetRight() * horizontal + gm.Up).normalized;
            rb.linearVelocity = dir * jumpForce;
            return;
        }

        if (isGrounded)
        {
            Vector2 right = gm.GetRight();
            float horizontalSpeed = Vector2.Dot(rb.linearVelocity, right);
            rb.linearVelocity = right * horizontalSpeed + gm.Up * jumpForce;
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Vector2 checkPos = (Vector2)transform.position + Vector2.down * groundCheckOffset;
        Gizmos.DrawWireSphere(checkPos, groundCheckRadius);
    }
#endif
}