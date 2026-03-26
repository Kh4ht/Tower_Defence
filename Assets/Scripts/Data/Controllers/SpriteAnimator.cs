using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using KH;

public sealed class SpriteAnimator : IController
{
    public SpriteAnimator(MonoBehaviour newMonoBehaviour, 
                          Transform newTransform, 
                          SpriteRenderer newRenderer, 
                          bool _changeSortingOrderBasedOnYPosition_OnStart = true,
                          bool _changeSortingOrderBasedOnYPosition_OnUpdate = true)
    {
        _renderer = newRenderer;
        _transform = newTransform;
        _monoBehaviour = newMonoBehaviour;
        this._changeSortingOrderBasedOnYPosition_OnStart = _changeSortingOrderBasedOnYPosition_OnStart;
        this._changeSortingOrderBasedOnYPosition_OnUpdate = _changeSortingOrderBasedOnYPosition_OnUpdate;
    }

    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private readonly Transform _transform;
    private readonly SpriteRenderer _renderer;
    private readonly MonoBehaviour _monoBehaviour;
    private readonly bool _changeSortingOrderBasedOnYPosition_OnStart;
    private readonly bool _changeSortingOrderBasedOnYPosition_OnUpdate;
    
    private Coroutine _animCoro;
    private List<Sprite> _currentAnimation;
    private int _lastPosY = int.MaxValue;

    public int SortingOrder
    {
        get => _renderer.sortingOrder;
        private set
        {
            if (_renderer.sortingOrder == value)
                return;

            _renderer.sortingOrder = value;
        }
    }

    public int frameRate = 12;

    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    public void TickUpdate()
    {
        if (_changeSortingOrderBasedOnYPosition_OnUpdate)
            ChangeSortingOrderBasedOnYPosition();
    }

    public void OnEnable()
    {
        if (_changeSortingOrderBasedOnYPosition_OnStart)
            ChangeSortingOrderBasedOnYPosition();
    }

    public void OnDisable()
    {
        _currentAnimation = null;
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    /// <summary>
    /// Updates the sprite's sorting order based on its Y position in the world.
    /// This creates a pseudo-depth effect where objects lower on the screen
    /// appear in front of those higher up.
    /// 
    /// The Y position is multiplied by 20 and cast to an integer to reduce
    /// the frequency of sorting order changes (helps performance by avoiding
    /// unnecessary updates for tiny movements).
    /// 
    /// If the calculated order differs from the last stored Y position,
    /// the sorting order is updated and the last position is saved.
    /// </summary>
    public void ChangeSortingOrderBasedOnYPosition()
    {
        int scaledY = (int)(_transform.position.y * 20);

        if (scaledY != _lastPosY)
        {
            SortingOrder = -scaledY;
            _lastPosY = scaledY;
        }
    }

    /// <summary>
    /// Plays a frame-by-frame sprite animation on a <see cref="SpriteRenderer"/> using DOTween.
    /// </summary>
    /// <param name="frames">A list of <see cref="Sprite"/>s representing the animation frames in order.</param>
    /// <param name="frameRate">The number of frames to play per second (must be > 0).</param>
    /// <param name="loopCount">The number of times to loop the animation, use -1 for infinite loop.</param>
    /// <param name="onComplete">Action to call when all loops of the animation are done.</param>
    public void PlaySpriteAnimation(List<Sprite> frames,
                                    int loopCount, //-1 for infinite
                                    Action<int> onFrame = null,
                                    Action onComplete = null)
    {
        // Null or empty check for the frames list
        if (frames == null || frames.Count == 0)
        {
            KHDebug.Log("[AnimationController] Frames list is null or empty.");
            onComplete?.Invoke();
            return;
        }

        if (_renderer == null)
        {
            KHDebug.LogWarning("[AnimationController] SpriteRenderer is missing.");
            onComplete?.Invoke();
            return;
        }

        // Don't restart if already playing the same animation
        if (_currentAnimation == frames && loopCount < 0)
            return;

        // Warn if OnComplete won't be called
        if (loopCount < 0 && onComplete != null)
        {
            KHDebug.LogWarning("[AnimationController] OnComplete will never be called for infinite loops.");
        }

        _currentAnimation = frames;

        if (_animCoro != null)
            _monoBehaviour.StopCoroutine(_animCoro);

        _animCoro = _monoBehaviour.StartCoroutine(PlayAnimationCoroutine(_renderer, frames, frameRate, loopCount, onFrame, onComplete));
    }

    IEnumerator PlayAnimationCoroutine(SpriteRenderer renderer, List<Sprite> frames, float frameRate, int loopCount, Action<int> onFrame, Action onComplete)
    {
        if (renderer == null)
        {
            KHDebug.LogWarning("[AnimationController] SpriteRenderer is null in coroutine.");
            yield break;
        }

        if (frames == null || frames.Count == 0)
        {
            KHDebug.Log("[AnimationController] Frames list is null or empty in coroutine.");
            yield break;
        }

        float frameDuration = 1f / Mathf.Max(frameRate, 0.0001f); // avoid divide by zero
        int loops = 0;

        while (loopCount < 0 || loops < loopCount)
        {
            for (int i = 0; i < frames.Count; i++)
            {
                if (frames[i] != null)
                {
                    renderer.sprite = frames[i];
                    onFrame?.Invoke(i);
                }

                yield return new WaitForSeconds(frameDuration);
            }
            loops++;
        }

        _currentAnimation = null;

        if (loopCount >= 0)
            onComplete?.Invoke();
    }

    public void StopAnimation()
    {
        if (_animCoro != null)
            _monoBehaviour.StopCoroutine(_animCoro);

        _currentAnimation = null;
    }

    /// <summary>
    /// Fades the sprite's color alpha to the specified <paramref name="endValue"/> over the given <paramref name="duration"/>.
    /// <para>Uses DOTween for smooth tweening with the specified <paramref name="ease"/>.</para>
    /// </summary>
    /// <param name="endValue"></param>
    /// <param name="duration"></param>
    /// <param name="ease"></param>
    /// <param name="onComplete"></param>
    public void FadeColor(float endValue, float duration, Ease ease = Ease.InCubic, Action onComplete = null)
    {
        // make sure the alpha color fade syncs with the death animation
        _renderer.DOFade(endValue, duration)
            .SetEase(Ease.InCubic)
            .OnComplete(() => onComplete?.Invoke());
    }

    /// <summary>
    /// Immediately kills all active tweens on the sprite renderer.
    /// </summary>
    public void KillAllTweens()
    {
        _renderer.DOKill(); // stop any tweens
    }

    public void SetSortingLayerName(string sortingLayerName)
    {
        _renderer.sortingLayerName = sortingLayerName;
    }

    /// <summary>
    /// Fades a material property on the <see cref="SpriteRenderer"/> to the specified <paramref name="value"/> over the given <paramref name="duration"/>.
    /// <para>Supports float, int, and Color types.</para>
    /// </summary>
    public void FadeMaterialProperty<T>(int propertyID, T value, float duration = 0)
        => FadeMaterialProperty(propertyID, value, duration, value, 0);

    /// <summary>
    /// Fades a material property on the <see cref="SpriteRenderer"/> by tweening it from a <paramref name="startValue"/> over <paramref name="startDuration"/>,
    /// to an <paramref name="endValue"/> over <paramref name="endDuration"/>.
    /// <para>Supports float, int, and Color types.</para>
    /// </summary>
    public void FadeMaterialProperty<T>(int propertyID, T startValue, float startDuration, T endValue, float endDuration)
    {
        Material mat = _renderer.material;

        if (_renderer == null || mat == null || !mat.HasProperty(propertyID))
        {
            KHDebug.LogWarning($"[FadeMaterialProperty] Invalid SpriteRenderer or material or property ID.");
            return;
        }

        if (startValue?.GetType() != endValue?.GetType())
        {
            KHDebug.LogWarning($"endValue type must be the same as startValue of type {typeof(T)}.");
            return;
        }

        // 🟩 EARLY EXIT IF start == end == current
        if (startValue is float sF && endValue is float eF)
        {
            float current = mat.GetFloat(propertyID);
            if (Mathf.Approximately(current, sF) && Mathf.Approximately(sF, eF))
                return;
        }
        else if (startValue is int sI && endValue is int eI)
        {
            int current = mat.GetInteger(propertyID);
            if (current == sI && sI == eI)
                return;
        }
        else if (startValue is Color sC && endValue is Color eC)
        {
            UnityEngine.Color current = mat.GetColor(propertyID);
            if (current == sC && sC == eC)
                return;
        }

        mat.DOKill();

        if (startValue is float startF)
        {
            mat.DOFloat(startF, propertyID, startDuration)
                .OnComplete(() =>
                {
                    if (endValue is float endF && !Mathf.Approximately(mat.GetFloat(propertyID), endF))
                        mat.DOFloat(endF, propertyID, endDuration);
                });
        }

        else if (startValue is int startI)
        {
            mat.DOFloat(startI, propertyID, startDuration)
                .OnComplete(() =>
                {
                    if (endValue is int endI && mat.GetInteger(propertyID) != endI)
                        mat.DOFloat(endI, propertyID, endDuration);
                });
        }

        else if (startValue is Color startC)
        {
            mat.DOColor(startC, propertyID, startDuration)
                .OnComplete(() =>
                {
                    if (endValue is Color endC && mat.GetColor(propertyID) != endC)
                        mat.DOColor(endC, propertyID, endDuration);
                });
        }

        else KHDebug.LogWarning($"[FadeMaterialProperty] Unsupported type {typeof(T)}.");
    }

    #endregion
}
