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

    [Header("Move")]
    public float moveSpeed = 4f;
    public float jumpForce = 8f;

    [Header("Web")]
    public float webMoveSpeed = 3f;

    [Header("Ground Check")]
    public float groundCheckRadius = 0.15f;

    [Header("Tuning")]
    public float detachMoveLockSeconds = 0.08f;

    [Header("Direction (web)")]
    public bool forwardIsRight = true;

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

    public bool IsGrounded => isGrounded;

    bool IsOnWeb =>
        webShooter != null &&
        webShooter.currentWebGetter != null &&
        Time.time >= _detachMoveLockUntil;

    void Awake()
    {
        webShooter = GetComponent<WebShooter>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }
        else isGrounded = false;
    }

    void FixedUpdate()
    {
        if (!IsOnWeb)
        {
            rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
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

        // Junction switching (up/down). Left/right stays on current.
        if (isJunction)
        {
            if (vertical > 0.5f) { SwitchToMaxAngle(overlapping); return; }
            if (vertical < -0.5f){ SwitchToMinAngle(overlapping); return; }
        }
        else
        {
            // Not junction: Down drops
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

        _webS += horizontal * webMoveSpeed * Time.fixedDeltaTime;
        _webS = Mathf.Clamp(_webS, -_cachedHalfLen, _cachedHalfLen);

        Vector2 newPos = _cachedCenter + _cachedAxis * _webS;
        rb.MovePosition(newPos);
        rb.linearVelocity = Vector2.zero;
    }

    void DoDetachDrop()
    {
        webShooter.DetachByDropDown();
        _detachMoveLockUntil = Time.time + detachMoveLockSeconds;
        _lastWeb = null;
    }

    void DoDetachJump(float ignoreSeconds)
    {
        webShooter.DetachFromJump(ignoreSeconds, 0.18f);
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

        if (webShooter != null && webShooter.currentWebGetter != null)
        {
            DoDetachJump(0.06f); // a bit longer to avoid edge cases
            Vector2 dir = new Vector2(horizontal, 1f).normalized;
            rb.linearVelocity = dir * jumpForce;
            return;
        }

        if (isGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
#endif
}