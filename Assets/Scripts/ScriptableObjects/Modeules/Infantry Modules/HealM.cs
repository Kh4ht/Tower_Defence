using KH;
using UnityEngine;

[CreateAssetMenu(fileName = "InfantryName HealM", menuName = "Game Data/Modules/Infantry Modules/HealM")]
public class HealM : InfantryM
{
    [Tooltip("If this is an ally, and you want it to start healing after the same respawn time.")]
    public bool syncWithAllyRespawnCD;
    [Tooltip("The time needed for the infantry to start healing after taking no damage.")]
    [Min(2)] public float healCooldown = 10f;

    public override IInfantryBehaviour CreateBehaviour(Infantry owner)
        => new HealMB(owner, this);

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████



    #endregion
    #region CLASS ██████████████████████████████████████████████████████████████████████████████████████████████
    private class HealMB : IInfantryBehaviour
    {
        private readonly Infantry owner;
        private readonly HealM cfg;
        private readonly KHTimer healCDTimer = new();
        private float _allyRespawnCD;
        private float _healCD;

        public HealMB(Infantry owner, HealM cfg)
        {
            this.owner = owner;
            this.cfg = cfg;
        }


        public void OnInit()
        {
            if (owner is TowerAlly ally)
            {
                // _allyRespawnCD = ally.BaseTower.TowerD.Modules.KHFindType<AllyModule>().respawnCooldown;

                // _healCD = cfg.syncWithAllyRespawnCD ? _allyRespawnCD : cfg.healCooldown;
                _healCD = cfg.healCooldown;
            }
            else
            {
                _healCD = cfg.healCooldown;
            }
        }

        public void OnStart() { }

        public void TickUpdate()
        {
            SyncWithAllyRespawnCD();
        }

        public void TickFixedUpdate()
        {

        }
        
        public void OnReset()
        {

        }

        public void OnDraw() { }

        #region NEW METHODS ████████████████████████████████████████████████████████████████████████████████████████

        private void SyncWithAllyRespawnCD()
        {
            if (owner is TowerAlly ally)
            {
                if (ally.HealthCtrl.GetTimeSinceLastDamage() <= _healCD)
                    return;

                healCDTimer.Update();

                if (healCDTimer.DidExceed(0.1f))
                {
                    ally.HealthCtrl.AddHealthPercentage(0.05f);

                    healCDTimer.ResetTimer();
                }
            }
            else
            {
                if (owner.HealthCtrl.GetTimeSinceLastDamage() <= cfg.healCooldown)
                    return;

                healCDTimer.Update();

                if (healCDTimer.DidExceed(0.1f))
                {
                    owner.HealthCtrl.AddHealthPercentage(0.05f);

                    healCDTimer.ResetTimer();
                }
            }
        }

        #endregion
    }

    #endregion
}