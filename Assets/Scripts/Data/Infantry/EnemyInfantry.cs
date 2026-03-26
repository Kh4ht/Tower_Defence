using System.Collections.Generic;
using KH;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class EnemyInfantry : Infantry
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public abstract EnemyInfData EnemyInfD { get; }
    public override InfantryData InfD => EnemyInfD;
    public override bool ShouldSearchForTargets => false;

    private bool _isInvisible;
    public bool IsInvisible => _isInvisible;

    #region SERIALIZABLE FIELDS █ █ █



    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    protected override void Start()
    {
        base.Start();

        _isInvisible = EnemyInfD.DefaultIsInvisible;
    }

    protected override void Reset()
    {
        base.Reset();

        gameObject.layer = GameLayers.EnemyInfantry;
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public override void SetTarget(Infantry targetFriendlytInf)
    {
        if (targetFriendlytInf == null)
        {
            KHDebug.LogWarning("Trying To Set A Null Target Infantry To This Infantry's Melee Attack Behaviour, Ignoring.");
            return;
        }

        // add the friendly infantry to the target list of this enemy infantry
        if (!MeleeAttackBehaviour.TargetFriendlyInfantries.Contains((FriendlyInfantry)targetFriendlytInf))
            MeleeAttackBehaviour.TargetFriendlyInfantries.Add((FriendlyInfantry)targetFriendlytInf);

        if (MeleeAttackBehaviour.Target != targetFriendlytInf)
            MeleeAttackBehaviour.Target = MeleeAttackBehaviour.TargetFriendlyInfantries.GetClosestInfantryTo(this);
    }

    public override void UpdateFightPosition() { }

    public override bool IsReadyToAttack()
    {
        return Kh.SqrDistanceIsLessThan(MeleeAttackBehaviour.Target.transform, transform, MeleeAttackBehaviour.AttackRange);
    }

    public override void RemoveAllTargets()
    {
        List<Infantry> copy = new(MeleeAttackBehaviour.TargetFriendlyInfantries);

        copy.KHForEachElement((inf) =>
        {
            inf.MeleeAttackBehaviour.RemoveTarget(this);
        });
    }

    public override void RemoveTarget(Infantry friendlyInfTarget)
    {
        if (friendlyInfTarget == null)
        {
            KHDebug.LogWarning("Trying To Remove A Null Target Infantry From This Infantry's Melee Attack Behaviour, Ignoring.");   
            return;
        }

        friendlyInfTarget.MeleeAttackBehaviour.Target = null;

        if (MeleeAttackBehaviour.Target == friendlyInfTarget)
            MeleeAttackBehaviour.Target = null;

        MeleeAttackBehaviour.TargetFriendlyInfantries.Remove((FriendlyInfantry)friendlyInfTarget);
    }

    #endregion
}

