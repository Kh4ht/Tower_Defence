using System;
using KH;
using UnityEngine;

public class MoveController : IController
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████
    private const float STEP_DETECT_RADIUS = 0.05f;

    private readonly Transform _transform;
    private readonly bool rotateTowardsMoveDir;

    private Vector2 _velocityVelocity = Vector2.zero; // Required by SmoothDamp.
    private Vector2 _oldPos;

    public bool IsTargetPosReached { get; private set; } = true; // Used For Optimization To Stop Calculating The Disntance When The TargetPos Is Reached.
    public Vector2 Velocity { get; private set; } = Vector2.zero;
    public float Angle { get; private set; }
    public Vector2 TargetPos { get; private set; }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public MoveController(Transform newTransform, bool rotateTowardsMoveDir = false)
    {
        _transform = newTransform;

        this.rotateTowardsMoveDir = rotateTowardsMoveDir;

        _oldPos = newTransform.position;
    }

    public void TickUpdate()
    {
        Vector2 currentPos = _transform.position;

        if (currentPos != _oldPos)
        {
            Angle = (currentPos - _oldPos).KHGetAngle();

            if (rotateTowardsMoveDir)
                _transform.rotation = Quaternion.Euler(0, 0, Angle - 90);

            _oldPos = currentPos;
        }
    }

    /// <summary>
    /// <para>Use In FixedUpdate().</para>
    /// Changes the position by adding <paramref name="newVelocity"/> in the specified target position with SetTagetPos(), and normalize it.
    /// <para>Creates an acceleration effect over <paramref name="smoothTime"/>, before reaching full <paramref name="newVelocity"/>.</para>
    /// </summary>
    /// <returns>True: when target position is reached</returns>
    /// <param name="newVelocity">default is 0.5f</param>
    public bool MoveSmooth(float newVelocity, float smoothTime, Action OnTargetPosReached = null)
    {
        if (IsTargetPosReached)
            return true;

        // Smoothly interpolate current velocity towards the target direction
        Velocity = Vector2.SmoothDamp(current: Velocity,
                                      target: _transform.position.KHDirTo(TargetPos) * newVelocity,
                                      currentVelocity: ref _velocityVelocity,
                                      smoothTime: smoothTime);

        // Move the object manually using transform.position
        _transform.position += (Vector3)(Velocity * Time.fixedDeltaTime);

        if (TargetPosReached())
        {
            Velocity = Vector2.zero;
            _velocityVelocity = Vector2.zero;  // reset smooth damp state

            OnTargetPosReached?.Invoke();

            return true;
        }

        return false;
    }

    /// <summary>
    /// Moves toward the target position at a constant velocity.
    /// Should be called from FixedUpdate().
    /// </summary>
    /// <param name="newVelocity">Movement speed.</param>
    /// <param name="onTargetPosReached">Invoked when the target position is reached.</param>
    /// <returns>True if the target position was reached.</returns>
    public bool MoveLinear(float newVelocity, Action onTargetPosReached = null)
    {
        if (IsTargetPosReached)
            return true;

        Velocity = _transform.position.KHDirTo(TargetPos) * newVelocity;

        _transform.position += (Vector3)(Velocity * Time.fixedDeltaTime);

        if (TargetPosReached())
        {
            Velocity = Vector2.zero;
            onTargetPosReached?.Invoke();
            return true;
        }

        return false;
    }

    public void MoveInstant()
    {
        
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="newTargetPos"></param>
    /// <param name="forceRefresh">Even If The <paramref name="newTargetPos"/> Is The Same As Old Target Position, It Will </param>
    public void SetTargetPos(Vector2 newTargetPos, bool forceRefresh = false)
    {
        TargetPos = newTargetPos;

        TargetPosReached(forceRefresh);
    }

    private bool TargetPosReached(bool forceRefresh = false)
    {
        return forceRefresh ? IsTargetPosReached = false 
                            : IsTargetPosReached = Kh.SqrDistanceIsLessThan(_transform.position, TargetPos, STEP_DETECT_RADIUS);
    }

    #endregion
}