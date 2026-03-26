using System.Collections.Generic;
using UnityEngine;
using KH;

[CreateAssetMenu(fileName = "TowerName LineBulletM", menuName = "Game Data/Modules/Tower Modules/LineBulletM")]
public class LineBulletM : TowerAttackM
{
    [Header("Line Bullet Module Stats" + Kh.LINE)]

    public List<Material> LineRendererAnim = new();
    
    [Min(0)]
    public List<float> shootDuration = new(6);


    public override ITowerBehaviour CreateBehaviour(Tower owner)
        => new LineBulletMB(owner, this);

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████



    #endregion
    #region CLASS ██████████████████████████████████████████████████████████████████████████████████████████████

    private class LineBulletMB : ITowerAttackBehaviour
    {
        private readonly Tower owner;
        private readonly LineBulletM cfg;
        private readonly KHTimer cdTimer = new();
        private readonly KHTimer shootDurationTimer = new();
        private readonly KHTimer damageTickTimer = new();

        public LineBulletMB(Tower owner, LineBulletM cfg)
        {
            this.owner = owner;
            this.cfg = cfg;
        }

        public void OnInit()
        {
            owner.lineR = owner.gameObject.AddComponent<LineRenderer>();
            owner.lineR.materials = cfg.LineRendererAnim.ToArray();
            owner.lineR.textureMode = LineTextureMode.Tile;
            owner.lineR.widthCurve = AnimationCurve.Linear(0, 1, 1, 1);
            owner.lineR.widthMultiplier = 0.4f;
        }

        public void OnStart() { }

        public void TickUpdate()
        {
            if (!owner.CanShoot)
                return;

            cdTimer.Update();

            if (cdTimer.DidExceed(cfg.shootCooldown[owner.Lvl]))
            {
                if (owner.SetTowerTarget(EnemyInfQuery.GetLeadingEnemyInRange(owner.TowerD.Range[owner.Lvl],
                                                                              owner.transform.position)) != null)
                {
                    OnShoot();
                }
                else
                {
                    ResetLineRenderer();
                    shootDurationTimer.ResetTimer();
                    damageTickTimer.ResetTimer(cfg.shootCooldown[owner.Lvl]);
                }
            }
        }

        public void TickFixedUpdate()
        {
            
        }

        public void OnReset() { }

        public void OnShoot()
        {
            owner.lineR.material = cfg.LineRendererAnim[Random.Range(0, cfg.LineRendererAnim.Count)];
            owner.lineR.positionCount = 2;
            owner.lineR.SetPosition(0, owner.transform.position);
            owner.lineR.SetPosition(1, owner.GetTowerTargetPos());
            owner.lineR.textureScale = new Vector2(Random.Range(0.5f, 2f), 1);

            shootDurationTimer.Update();

            if (!shootDurationTimer.DidExceed(cfg.shootDuration[owner.Lvl]))
            {
                damageTickTimer.Update();

                if (damageTickTimer.DidExceed(0.05f))
                {
                    owner.TowerTarget.HealthCtrl.RemoveHealth(cfg.baseDamage[owner.Lvl]);
                    damageTickTimer.ResetTimer();
                }
            }
            else
            {
                ResetLineRenderer();
                cdTimer.ResetTimer();
                shootDurationTimer.ResetTimer();
                damageTickTimer.ResetTimer(cfg.shootCooldown[owner.Lvl]);
            }
        }

        public void OnHitTarget(TowerBullet bullet, EnemyInfantry target) { }

        public void OnLvlUp()
        {
            ResetLineRenderer();
            shootDurationTimer.ResetTimer();
            damageTickTimer.ResetTimer(cfg.shootCooldown[owner.Lvl]);
            cdTimer.ResetTimer();

            owner.lineR.widthMultiplier *= 1.15f;
        }

        public void OnDraw() { }

        #region NEW METHODS ████████████████████████████████████████████████████████████████████████████████████████

        private void ResetLineRenderer()
        {
            owner.lineR.positionCount = 0;
        }

        #endregion

    }

    #endregion
}
