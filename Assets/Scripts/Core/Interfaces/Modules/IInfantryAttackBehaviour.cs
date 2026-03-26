using System.Collections.Generic;

public interface IInfantryAttackBehaviour : IInfantryBehaviour
{
    List<Infantry> TargetFriendlyInfantries { get; }

    /// <summary>the currently targeted infantry that the melee attack will be applied to.</summary>
    Infantry Target { get; set; }

    bool HasTarget  { get; }

    /// <summary>Tell The Infantry If He Can Start Attack Animation And Deal Damage</summary>
    // bool CanAttack { get; set; }
    float AttackRange { get; }

    /// <summary>Called when a new target enters range.</summary>
    void OnRangeEnter();

    bool IsReadyToAttack();

    /// <summary>Perform the actual attack.</summary>
    void DamageTarget();

    /// <summary>Add a new target infantry to attack.</summary>
    void SetTarget(Infantry newTargetInfantry);

    /// <summary>Remove a target infantry.</summary>
    void RemoveTarget(Infantry oldTargetInfantry);

    /// <summary>Remove all target infantries.</summary>
    void RemoveAllTargets();
}
