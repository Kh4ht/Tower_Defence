using KH;
using UnityEngine;

public abstract class FriendlyInfantry : Infantry
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public abstract FriendlyInfData FriendlyInfD { get;}
    public override InfantryData InfD => FriendlyInfD;
    public override bool ShouldSearchForTargets => true;

    #region SERIALIZABLE FIELDS █ █ █



    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    protected override void Reset()
    {
        base.Reset();

        gameObject.layer = GameLayers.FriendlyInfantry;
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public override void SetTarget(Infantry newTargetEnemyInf)
    {
        if (newTargetEnemyInf == null)
        {
            KHDebug.LogWarning("Trying To Set A Null Target Infantry To This Infantry's Melee Attack Behaviour, Ignoring.");
            return;
        }

        // add the enemy infantry to the targeted infantry of this friendly infantry's melee attack behaviour.
        if (MeleeAttackBehaviour.Target != newTargetEnemyInf)
        {
            RemoveTarget(MeleeAttackBehaviour.Target);   
            MeleeAttackBehaviour.Target = newTargetEnemyInf;
        }

        if (newTargetEnemyInf.MeleeAttackBehaviour != null)
        {
            // add this friendly infantry to the target list of the targeted enemy infantry's melee attack behaviour.
            newTargetEnemyInf.MeleeAttackBehaviour.SetTarget(this);
        }
    }

    public override void UpdateFightPosition()
    {
        SetFriendlyInfMeleeFightPos((EnemyInfantry)MeleeAttackBehaviour.Target);
    }

    public override bool IsReadyToAttack()
    {
        return MoveCtrl.IsTargetPosReached
            && Kh.SqrDistanceIsLessThan(MeleeAttackBehaviour.Target, this, MeleeAttackBehaviour.AttackRange);
    }

    public override void RemoveAllTargets()
    {
        MeleeAttackBehaviour.RemoveTarget(MeleeAttackBehaviour.Target);        
    }

    public override void RemoveTarget(Infantry enemyInfTarget)
    {
        if (enemyInfTarget == null)  
            return;

        if (enemyInfTarget.MeleeAttackBehaviour != null)
        {
            enemyInfTarget.MeleeAttackBehaviour.RemoveTarget(this); // inform the currently targeted infantry that it is no longer being targeted by this infantry.
        }

        MeleeAttackBehaviour.Target = null;
    }

    public void SetFriendlyInfMeleeFightPos(EnemyInfantry enemyInf)
    {
        float closestDisToEnemy = float.PositiveInfinity;

        float multiplier = 0.8f; // Make The Distance Smaller, To Make Sure It's In Attack Range.

        float dis = MeleeAttackBehaviour.AttackRange;
        if (enemyInf.MeleeAttackBehaviour != null)
            dis = Mathf.Min(MeleeAttackBehaviour.AttackRange, enemyInf.MeleeAttackBehaviour.AttackRange) * multiplier;

        Vector2 horizontalPos = new(dis, 0);

        Vector2 verticalPos = new(0, dis * GameConsts.Y_AXIS_MULTIPLIER);

        Vector2 rightOfEnemy = (Vector2)enemyInf.transform.position + horizontalPos;
        if (Kh.SqrDistanceIsLessThan(transform.position, rightOfEnemy, closestDisToEnemy))
        {
            closestDisToEnemy = Kh.SqrDistance(transform.position, rightOfEnemy);
            SetTargetPos(rightOfEnemy);
        }

        Vector2 leftOfEnemy = (Vector2)enemyInf.transform.position + -horizontalPos;
        if (Kh.SqrDistanceIsLessThan(transform.position, leftOfEnemy, closestDisToEnemy))
        {
            closestDisToEnemy = Kh.SqrDistance(transform.position, leftOfEnemy);
            SetTargetPos(leftOfEnemy);
        }

        Vector2 upOfEnemy = (Vector2)enemyInf.transform.position + verticalPos;
        if (Kh.SqrDistanceIsLessThan(transform.position, upOfEnemy, closestDisToEnemy))
        {
            closestDisToEnemy = Kh.SqrDistance(transform.position, upOfEnemy);
            SetTargetPos(upOfEnemy);
        }

        Vector2 downOfEnemy = (Vector2)enemyInf.transform.position + -verticalPos;
        if (Kh.SqrDistanceIsLessThan(transform.position, downOfEnemy, closestDisToEnemy))
        {
            closestDisToEnemy = Kh.SqrDistance(transform.position, downOfEnemy);
            SetTargetPos(downOfEnemy);
        }
    }

    #endregion
}
