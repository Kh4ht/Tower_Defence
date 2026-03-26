using System;
using System.Collections;
using System.Collections.Generic;
using KH;
using UnityEngine;

public class InfantryAnimationController : IController
{
    public InfantryAnimationController(Infantry newOwner)
    {
        _owner = newOwner;
    }

    #region Inspector Fields


    #endregion

    #region Private fields
    private readonly Infantry _owner;

    private GameEnums.AnimationState _state = GameEnums.AnimationState.Idle;
    private Coroutine _attackCoroutine;

    private int _cachedAnimatorFrameRate;
    private bool _isAttackPlaying => _attackCoroutine != null;

    #endregion

    #region Unity

    public void OnDisable()
    {
        if (_attackCoroutine != null)
            _owner.StopCoroutine(_attackCoroutine);
        _attackCoroutine = null;
        _state = GameEnums.AnimationState.Idle;
    }
    #endregion

    #region Public API
    public void TickUpdate()
    {
        if (_isAttackPlaying || _state == GameEnums.AnimationState.Death)
            return;

        if (_owner.HealthCtrl.IsDead)
            return;

        if (_owner == null || _owner.InfD.InfAnimD == null)
            return;

        if (_owner.MoveCtrl.IsTargetPosReached)
        {
            PlayIdleAnimation();
            _state = GameEnums.AnimationState.Idle;
        }
        else
        {
            PlayWalkAnimation();
            _state = GameEnums.AnimationState.Moving;
        }
    }

    public bool RequestAttackAnimation(GameStructs.AttackAnimDescriptor descriptor, Action onHit = null, Action onComplete = null)
    {
        if (_owner.SAnimator == null)
            return false;

        if (_isAttackPlaying)
            return false;

        _attackCoroutine = _owner.StartCoroutine(PlayAttackCoroutine(descriptor, onHit, onComplete));
        return true;
    }

    public void StopCurrentAnimation()
    {
        if (_attackCoroutine != null)
        {
            _owner.StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }

        _owner.SAnimator?.StopAnimation();

        _state = GameEnums.AnimationState.Idle;
    }

    /// <summary>
    /// Play death animation and invoke callback when done
    /// </summary>
    /// <param name="onAnimationComplete"></param>
    public void PlayDeathAnimation(Action onAnimationComplete = null)
    {
        _state = GameEnums.AnimationState.Death;
        StopCurrentAnimation();

        if (_owner.InfD.InfAnimD == null || _owner.InfD.InfAnimD.death == null)
        {
            KHDebug.LogError($"[InfAnimC] {_owner.name} → InfantryAnimationData or its Death animation group is null.");
            onAnimationComplete?.Invoke();
            return;
        }

        AnimationFrames anim = _owner.InfD.InfAnimD.death.KHPickRandom();

        if (anim == null || anim.frames.KHIsNullOrEmpty())
        {
            onAnimationComplete?.Invoke();
            return;
        }

        _owner.SAnimator.PlaySpriteAnimation(anim.frames, 1, null, () => onAnimationComplete?.Invoke());
    }

    #endregion

    #region Core Animation Logic
    private void PlayIdleAnimation()
    {
        if (_owner.InfD.InfAnimD == null || _owner.InfD.InfAnimD.idle == null)
        {
            KHDebug.LogError($"[InfAnimC] {_owner.name} → {nameof(InfantryAnimationData)} or its Idle animation group is null.");
            return;
        }

        AnimationFrames chosen = Pick4Dir(_owner.InfD.InfAnimD.idle);

        if (chosen == null || chosen.frames.KHIsNullOrEmpty())
            return;

        _owner.SAnimator.PlaySpriteAnimation(chosen.frames, -1);
    }

    private void PlayWalkAnimation()
    {
        if (_owner.InfD.InfAnimD == null || _owner.InfD.InfAnimD.walk == null)
        {
            KHDebug.LogError($"[InfAnimC] {_owner.name} → InfantryAnimationData or its Walk animation group is null.");
            return;
        }

        List<Sprite> chosen = Pick8Dir(_owner.InfD.InfAnimD.walk);

        if (chosen.KHIsNullOrEmpty())
            return;

        _owner.SAnimator.PlaySpriteAnimation(chosen, -1);
    }
    #endregion

    #region Direction Pickers

    private AnimationFrames Pick4Dir(Group4Dir<List<AnimationFrames>> g)
    {
        if (GetAngle() >= 45f && GetAngle() < 135f)
            return g.up.KHPickRandom();
        else if (GetAngle() >= 135f && GetAngle() < 225f)
            return g.left.KHPickRandom();
        else if (GetAngle() >= 225f && GetAngle() < 315f)
            return g.down.KHPickRandom();
        else
            return g.right.KHPickRandom();
    }
    private AttackAnimationFrames Pick4Dir(Group4Dir<List<AttackAnimationFrames>> g)
    {
        if (GetAngle() >= 45f && GetAngle() < 135f)
            return g.up.KHPickRandom();
        else if (GetAngle() >= 135f && GetAngle() < 225f)
            return g.left.KHPickRandom();
        else if (GetAngle() >= 225f && GetAngle() < 315f)
            return g.down.KHPickRandom();
        else
            return g.right.KHPickRandom();
    }

    private List<Sprite> Pick8Dir(Group8Dir<AnimationFrames> g)
    {
        if (GetAngle() >= 337.5f || GetAngle() < 22.5f) return g.right.frames;
        else if (GetAngle() >= 22.5f && GetAngle() < 67.5f) return g.upRight.frames;
        else if (GetAngle() >= 67.5f && GetAngle() < 112.5f) return g.up.frames;
        else if (GetAngle() >= 112.5f && GetAngle() < 157.5f) return g.upLeft.frames;
        else if (GetAngle() >= 157.5f && GetAngle() < 202.5f) return g.left.frames;
        else if (GetAngle() >= 202.5f && GetAngle() < 247.5f) return g.downLeft.frames;
        else if (GetAngle() >= 247.5f && GetAngle() < 292.5f) return g.down.frames;
        else return g.downRight.frames;
    }
    
    #endregion

    #region Attack Coroutine

    private IEnumerator PlayAttackCoroutine(GameStructs.AttackAnimDescriptor descriptor, Action onHit, Action onComplete)
    {
        _state = GameEnums.AnimationState.Attacking;

        _cachedAnimatorFrameRate = _owner.SAnimator.frameRate;

        if (descriptor.frameRate.HasValue)
            _owner.SAnimator.frameRate = descriptor.frameRate.Value;

        bool hitTriggered = false;

        AttackAnimationFrames ChoosenAttackAnimation = Pick4Dir(descriptor.attackAnimationGroup);

        if (ChoosenAttackAnimation == null || ChoosenAttackAnimation.frames.KHIsNullOrEmpty())
        {
            onHit?.Invoke();
            onComplete?.Invoke();
            yield break;
        }

        _owner.SAnimator.PlaySpriteAnimation(frames: ChoosenAttackAnimation.frames, loopCount: descriptor.loopCount, onFrame: (i) =>
        {
            Debug.Log($"Frame callback fired. i = {i}");

            if (!hitTriggered && i == ChoosenAttackAnimation.attackHitFrameIndex)
            {
                hitTriggered = true;
                onHit?.Invoke();
            }
        },
        onComplete: () =>
        {
            _owner.SAnimator.frameRate = _cachedAnimatorFrameRate;
            _attackCoroutine = null;
            _state = GameEnums.AnimationState.Idle;
            onComplete?.Invoke();
        });

        while (_attackCoroutine != null)
            yield return null;
    }

    #endregion

    #region Helper Methods

    private float GetAngle()
    {
        return (_owner.MoveCtrl.Angle + 360) % 360;
    }

    #endregion
}
