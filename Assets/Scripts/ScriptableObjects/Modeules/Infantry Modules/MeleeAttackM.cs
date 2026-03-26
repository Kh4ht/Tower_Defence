using System.Collections.Generic;
using System.Linq;
using KH;
using UnityEngine;

[CreateAssetMenu(fileName = "InfantryName MeleeAttackM", menuName = "Game Data/Modules/Infantry Modules/MeleeAttackM")]
public class MeleeAttackM : InfantryAttackM
{
    [Header("Melee Attack" + Kh.LINE)]

    [SerializeField]
    private Group4Dir<List<AttackAnimationFrames>> attackAnimations = new();
    public Group4Dir<List<AttackAnimationFrames>> AttackAnimations => attackAnimations;



    public override IInfantryBehaviour CreateBehaviour(Infantry owner)
        => new MeleeAttackMB(owner, this);

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████



    #endregion
    #region CLASS ██████████████████████████████████████████████████████████████████████████████████████████████

    // nested runtime behaviour (keeps file count small, safe per-instance state)
    private class MeleeAttackMB : IInfantryAttackBehaviour
    {
        private readonly Infantry owner;
        private readonly MeleeAttackM cfg;
        private readonly KHTimer cdTimer = new();


        public MeleeAttackMB(Infantry owner, MeleeAttackM cfg)
        {
            this.owner = owner;
            this.cfg = cfg;
        }

        private List<EnemyInfantry> _detectedEnemiesInRange = new();

        public List<Infantry> TargetFriendlyInfantries { get; } = new();
        public Infantry Target { get; set; } = null;
        public bool HasTarget => Target != null;
        public float AttackRange => cfg.AttackRange;

        public void OnInit() { }

        public void OnStart() { }

        public void TickUpdate()
        {
            DetectEnemiesInRange();

            SetAndNotifyTargetEnemy();

            RemoveDeadOrOutOfRangeTargets();

            if (HasTarget)
            {
                owner.UpdateFightPosition();

                if (IsReadyToAttack())
                {
                    cdTimer.Update();

                    if (cdTimer.DidExceed(cfg.Cooldown))
                    {
                        // if (owner is FriendlyInfantry)
                        //     DamageTarget();

                        // if (owner is EnemyInfantry)
                            StartAttackAnimation();

                        cdTimer.ResetTimer();
                    }
                }
            }
        }

        public void TickFixedUpdate()
        {
            
        }

        public void DamageTarget()
        {
            if (Target == null)
                return;

            Target.HealthCtrl.RemoveHealth(GetFinalDamage());
        }

        public bool CanWalk()
        {
            return !HasTarget;
        }

        public void OnRangeEnter() { /* optional */ }

        public bool IsReadyToAttack()
        {
            return owner.IsReadyToAttack();
        }

        public void OnReset() { }

        public void SetTarget(Infantry newTarget)
        {
            owner.SetTarget(newTarget); // delegate the add target logic to the infantry, so that it can decide what to do based on its type (friendly or enemy)

            cdTimer.ResetTimer(); // Reset Timer When Changing Targets.
        }

        public void RemoveAllTargets()
        {
            owner.RemoveAllTargets();
        }

        /// <summary>
        /// Removes A Target Infantry From This Infantry's Target List, And Informs The Target Infantry That It Is No Longer Being Targeted By This Infantry.
        /// </summary>
        /// <param name="oldTarget"></param>
        public void RemoveTarget(Infantry oldTarget)
        {
            owner.RemoveTarget(oldTarget);
        }

        public void OnDraw()
        {
            // Draw the Search Range
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(owner.GetSearchOrigin(), cfg.SearchRange);
            
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(owner.transform.position, cfg.AttackRange);
        }

        #region NEW METHODS ████████████████████████████████████████████████████████████████████████████████████████

        private void RemoveDeadOrOutOfRangeTargets()
        {
            if (!HasTarget)
                return;

            if (Target.HealthCtrl.IsDead
                || (owner.ShouldSearchForTargets && !_detectedEnemiesInRange.Contains(Target)))
            {
                RemoveTarget(Target);
            }
        }

        private void DetectEnemiesInRange()
        {
            if (!owner.ShouldSearchForTargets || owner.HealthCtrl.IsDead)
            {
                _detectedEnemiesInRange.Clear();
                return;
            }

            _detectedEnemiesInRange = EnemyInfQuery.GetAllEnemiesInRange(range: cfg.SearchRange,
                                                                         searchPoint: owner.GetSearchOrigin(),
                                                                         includeInvisible: false).ToList();
        }

        /// <summary>
        /// <para><see cref="FriendlyInfantry"/> Search for <see cref="EnemyInfantry"/>/s in melee attack range and set the one with the least targeted allies as the target infantry.</para>
        /// <para>This method is called every tick, but the search is optimized by only allowing friendly infantries to do the search job, since they are usually fewer than enemies.</para>
        /// </summary>
        private void SetAndNotifyTargetEnemy()
        {
            if (!owner.ShouldSearchForTargets || HasTarget || owner.HealthCtrl.IsDead)
                return;

            // TODO: let friendly infantry search for enemies even if it already has a target, to update its target if a better one shows up. (currently it will just stick to the first target it gets until that target dies or goes out of range, which can lead to suboptimal targeting decisions)

            if (_detectedEnemiesInRange.Count > 0)
                SetTarget(_detectedEnemiesInRange.GetLeastTargetedEnemyForMeleeAttackModule());
        }

        private void StartAttackAnimation()
        {
            owner.InfAnimationCtrl.RequestAttackAnimation(
                descriptor: GameStructs.AttackAnimDescriptor.From(
                    attackAnimationGroup: cfg.AttackAnimations
                    ),
                onHit: () =>
                {
                    // Damage is applied exactly on the hit frame
                    DamageTarget();
                }
            );
        }

        private float GetFinalDamage()
        {
            return owner.BaseDamage * cfg.DamageMultiplier;
        }

        #endregion

    }

    #endregion
}
