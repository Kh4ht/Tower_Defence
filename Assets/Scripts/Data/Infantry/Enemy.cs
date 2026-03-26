using System.Collections.Generic;
using KH;
using UnityEngine;

public class Enemy : EnemyInfantry
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    [HideInInspector] public List<Vector2> path = new();
    [HideInInspector] public int targetPathPoint;

    public EnemyData EnemyD => _data;

    public override float BaseDamage => EnemyD.BaseDamage;
    public override EnemyInfData EnemyInfD => _data;
    public override InfantryData InfD => _data;

    #region SERIALIZABLE FIELDS █ █ █

    [SerializeField] private EnemyData _data;

    #endregion 
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    private void FixedUpdate()
    {
        MoveToNextPP();
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    /// <summary>Move to next path point.</summary>
    private void MoveToNextPP()
    {
        if (HealthCtrl.IsDead || !CanWalk())
            return;

        if (path.KHIsNullOrEmpty())
        {
            Debug.LogWarning($"The field [{nameof(path)}] is Null or Empty");
            return;
        }

        if (targetPathPoint < path.Count) // stop if end of path is reached
        {
            Move(OnTargetPosReached: () =>
            {
                IncrementTargetPathPoint();
                MoveCtrl.SetTargetPos(path[targetPathPoint]);
            });
        }
    }

    protected override void OnDeath()
    {
        base.OnDeath();

        _ = ObjectPoolingSys.Ins.allAliveEnemies.Remove(this);

        LevelScrapManager.Ins.AddScrap(_data.KillCoinPrize);

        InfAnimationCtrl.PlayDeathAnimation(onAnimationComplete: () =>
        {
            SAnimator.FadeColor(endValue: 0f,
                                  duration: 1f,
                                  onComplete: () =>
            {
                ObjectPoolingSys.Ins.despawnedEnemies[_data].Add(this);
                gameObject.SetActive(false);
            });
        });
    }

    protected override void OnHealthDecrease()
    {
        base.OnHealthDecrease();

        // _spriteAnim.FadeMaterialProperty(propertyID: INFANTRY_COLOR,
        //                       startValue: new Color(0.7f, 0.7f, 0.7f),
        //                       startDuration: 0,
        //                       endValue: Color.black,
        //                       endDuration: 0.05f);
    }

    protected override void OnRevive()
    {
        base.OnRevive();
    }

    private void ResetEnemyPathAndPosition(List<Vector2> newPath)
    {
        path = newPath;
        targetPathPoint = 0;
        transform.position = path[targetPathPoint];
        MoveCtrl.SetTargetPos(path[targetPathPoint], true);
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public Enemy Init(List<Vector2> newPath)
    {
        BaseInit();

        ResetEnemyPathAndPosition(newPath);

        // set health
        HealthCtrl.SetMaxHealth(_data.MaxHealth);
        HealthCtrl.RestoreFullHealth();

        return this;
    }

    public void Revive(List<Vector2> newPath)
    {
        gameObject.SetActive(true);

        ResetEnemyPathAndPosition(newPath);

        HealthCtrl.Revive();
    }

    /// <summary>increase targetPathPoint by 1, and makes sure to not exceed the last path index</summary>
    private void IncrementTargetPathPoint()
    {
        if (targetPathPoint + 1 >= path.Count)
            return;

        targetPathPoint++;
    }

    #endregion
}