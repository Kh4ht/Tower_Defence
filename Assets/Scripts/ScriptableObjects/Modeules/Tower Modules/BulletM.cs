using System.Collections.Generic;
using UnityEngine;
using System;
using KH;
using System.Linq;

[CreateAssetMenu(fileName = "TowerName BulletM", menuName = "Game Data/Modules/Tower Modules/BulletM")]
public class BulletM : TowerAttackM
{
    [Header("Bullet Module Stats" + Kh.LINE)]

    public TowerBullet prefab;

    [Header("Movement Settings")]
    public GameEnums.BulletMovementType movementType = GameEnums.BulletMovementType.Straight;
    [Range(1f, 6f)] public List<float> moveSpeed = new(6);
    public float parabolicHeight = 2f; // used for parabolic
    public bool rotateTowardTarget = true;


    [Header("Explosion (optional)")]
    public bool hasExplosion = false;
    [Range(0, 1)] public List<float> explosionRadius = new(6);
    public bool damageFalloff = true;


    public override ITowerBehaviour CreateBehaviour(Tower owner)
        => new BulletMB(owner, this);

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████



    #endregion
    #region CLASS ██████████████████████████████████████████████████████████████████████████████████████████████

    private class BulletMB : ITowerAttackBehaviour
    {
        private readonly Tower owner;
        private readonly BulletM cfg;
        private readonly KHTimer cdTimer = new();

        public BulletMB(Tower owner, BulletM cfg)
        {
            this.owner = owner;
            this.cfg = cfg;
        }

        public void OnInit() { }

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

                    cdTimer.ResetTimer();
                }
            }
        }

        public void TickFixedUpdate()
        {
            
        }

        public void OnReset() { }

        public void OnShoot()
        {
            if (cfg.prefab == null)
            {
                Debug.LogWarning($"[{owner.name}] BulletModule missing prefab.");
                return;
            }

            owner.PlaySFX(cfg.onShootSFX.KHPickRandom());

            GetOrCreateBullet();
        }

        public void OnHitTarget(TowerBullet bullet, EnemyInfantry target)
        {
            if (bullet.isBulletDestroyed || target == null)
                return;

            int lvl = bullet.baseTowerLvl;
            BulletM bulletM = bullet.bulletM;
            Vector3 bulletPos = bullet.transform.position;

            float baseDamage = bulletM.baseDamage[lvl];
            float explosionRadius = bulletM.hasExplosion ? bulletM.explosionRadius[lvl] : 0f;

            if (target != null && !target.HealthCtrl.IsDead)
                target.HealthCtrl.RemoveHealth(baseDamage);

            if (explosionRadius > 0)
            {
                List<EnemyInfantry> enemiesInExplosionRange = EnemyInfQuery.GetAllEnemiesInRange(explosionRadius, bulletPos).ToList();

                // Collider2D[] hits = Physics2D.OverlapCircleAll(bulletPos, explosionRadius, 1 << 10);

                foreach (Enemy enemy in enemiesInExplosionRange)
                {
                    if (enemy == target)
                        continue;

                    float dist = Vector2.Distance(bulletPos, enemy.GetAimAtPos());

                    float dmg = bulletM.damageFalloff
                                ? Mathf.Lerp(baseDamage, 0, dist / explosionRadius)
                                : baseDamage;

                    enemy.HealthCtrl.RemoveHealth(dmg);
                }
            }

            bullet.DespawnBullet();
        }

        public void OnLvlUp() { }

        public void OnDraw() { }

        #region NEW METHODS ████████████████████████████████████████████████████████████████████████████████████████

        private void GetOrCreateBullet()
        {
            TowerData towerD = owner.TowerD;

            if (!ObjectPoolingSys.Ins.IsDespawnedBulletsEmpty(towerD))
            {
                TowerBullet b = ObjectPoolingSys.Ins.GetDespawnedBullet(towerD);
                b.Init(owner, cfg);

                return;
            }

            Instantiate(cfg.prefab, (Vector2)owner.transform.position + cfg.spawnOffset, owner.transform.rotation).GetComponent<TowerBullet>().Init(owner, cfg);
        }

        #endregion

    }

    #endregion
}
