using System.Collections.Generic;
using UnityEngine;
using KH;

[CreateAssetMenu(fileName = "TowerName TowerAllyM", menuName = "Game Data/Modules/Tower Modules/TowerAllyM")]
public class TowerAllyM : TowerM
{
    public FriendlyInfData allyData;

    [Range(1, 50)]
    public int maxAlliesPerTower = 3;

    [Min(2)]
    public float respawnCooldown = 10f;


    public override ITowerBehaviour CreateBehaviour(Tower owner)
        => new TowerAllyMB(owner, this);

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████



    #endregion
    #region CLASS ██████████████████████████████████████████████████████████████████████████████████████████████

    private class TowerAllyMB : IAllyModuleBehaviour
    {
        private readonly Tower owner;
        private readonly TowerAllyM cfg;
        private readonly KHTimer respawnTimer = new();

        public Vector2 _alliesStandPos;
        private readonly List<TowerAlly> _towerAllies = new();
        private int _aliveAllyCount;

        public Vector2 AlliesStandPos => _alliesStandPos;
        public List<TowerAlly> TowerAllies => _towerAllies;

        public TowerAllyMB(Tower owner, TowerAllyM cfg)
        {
            this.owner = owner;
            this.cfg = cfg;
        }

        public void OnInit()
        {
            InstantiateNewTowerAlliesAndSetInitialPos();
        }

        public void OnStart()
        {
        }

        public void TickUpdate()
        {
            CheckForDeadAllies();
        }

        public void TickFixedUpdate()
        {
            
        }

        public void OnReset() { }

        public void OnLvlUp()
        {
            _towerAllies.KHForEachElement(ally =>
            {
                ally.HealthCtrl.SetMaxHealth(cfg.allyData.MaxHealth[owner.Lvl]);

                if (!ally.gameObject.activeInHierarchy && ally.HealthCtrl.IsDead)
                    ReviveDeadAlly(ally);

                else if (!ally.HealthCtrl.IsDead)
                    ally.HealthCtrl.RestoreFullHealth();
            });
        }

        public void SetAlliesStandPos(Vector2 newAlliesStandPos)
        {
            PathManager.Ins.PathColl.enabled = true;

            Vector2 dir = owner.transform.position.KHDirTo(newAlliesStandPos, false);

            if (dir.magnitude > owner.TowerD.Range[owner.Lvl])
            {
                Vector2 newValue = (Vector2)owner.transform.position + (dir.normalized * owner.TowerD.Range[owner.Lvl]);

                if (!PathManager.Ins.PathColl.OverlapPoint(newValue))
                {
                    Debug.LogWarning("Outside Bounds");
                    PathManager.Ins.PathColl.enabled = false;
                    return;
                }

                _alliesStandPos = newValue;
            }
            else
            {
                if (!PathManager.Ins.PathColl.OverlapPoint(newAlliesStandPos))
                {
                    Debug.LogWarning("Outside Bounds");
                    PathManager.Ins.PathColl.enabled = false;
                    return;
                }

                _alliesStandPos = newAlliesStandPos;
            }

            PathManager.Ins.PathColl.enabled = false;

            ResetTowerAlliesPos(_towerAllies.KHFindAllElements(ally => !ally.HealthCtrl.IsDead), _alliesStandPos);
        }

        public void AddAlly()
        {
            _aliveAllyCount++;
            ResetTowerAlliesPos(_towerAllies.KHFindAllElements(ally => !ally.HealthCtrl.IsDead), _alliesStandPos);
        }

        public void RemoveAlly()
        {
            _aliveAllyCount--;
            ResetTowerAlliesPos(_towerAllies.KHFindAllElements(ally => !ally.HealthCtrl.IsDead), _alliesStandPos);
        }

        public void InstantiateNewTowerAlliesAndSetInitialPos()
        {
            for (int i = 0; i < cfg.maxAlliesPerTower; i++)
            {
                _towerAllies.Add(Instantiate(cfg.allyData.Prefab).GetComponent<TowerAlly>().Init(owner));
            }

            if (PathManager.Ins.paths.KHIsNullOrEmpty())
            {
                Debug.LogError("Paths data is null or empty.");
                return;
            }

            /// Set the allies' stand position to the closest point on the level paths.
            Vector2 closestPoint = new(0, 0);
            float closestDisOfClosestPoint = float.PositiveInfinity;

            PathManager.Ins.paths.KHForEachElement(path =>
            {
                for (int i = 0; i < path.MiddleSide.Count; i++)
                {
                    Vector2 currentPoint = path.MiddleSide[i];

                    float disFromPoint = Kh.SqrDistance(owner.transform.position, currentPoint);
                    
                    if (disFromPoint < closestDisOfClosestPoint)
                    {
                        closestPoint = currentPoint;
                        closestDisOfClosestPoint = disFromPoint;
                    }
                }
            });

            if (!Kh.SqrDistanceIsLessThan(owner.transform.position, closestPoint, owner.TowerD.Range[owner.Lvl]))
                KHDebug.LogError("[AllyModule] Allies Stand Position Is Outside Tower Range.");

            SetAlliesStandPos(closestPoint);
            ResetTowerAlliesPos(_towerAllies.KHFindAllElements(ally => !ally.HealthCtrl.IsDead), _alliesStandPos);
        }

        public void OnDraw()
        {
            
        }

        #region NEW METHODS ████████████████████████████████████████████████████████████████████████████████████████

        /// <summary>Called to revive dead allies.</summary>
        private void CheckForDeadAllies()
        {
            if (_aliveAllyCount >= cfg.maxAlliesPerTower)
                return;

            respawnTimer.Update();

            if (respawnTimer.DidExceed(cfg.respawnCooldown))
            {
                foreach (TowerAlly ally in _towerAllies)
                {
                    if (!ally.gameObject.activeInHierarchy && ally.HealthCtrl.IsDead)
                    {
                        ReviveDeadAlly(ally);
                        return;
                    }
                }
            }
        }

        private void ReviveDeadAlly(TowerAlly ally)
        {
            ally.Revive();
            respawnTimer.ResetTimer();
        }

        #endregion

        /// <summary>Called to reposition all allies to their stand point.</summary>
        public void ResetTowerAlliesPos(List<TowerAlly> towerAllies, Vector2 alliesStandPos)
        {
            if (towerAllies.Count == 0)
                return;

            if (towerAllies.Count == 1)
            {
                towerAllies[0].SetTargetPos(alliesStandPos);
                return;
            }

            for (int i = 0; i < towerAllies.Count; i++)
            {
                float angle = i * Mathf.PI * 2 / towerAllies.Count;
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.25f; // Adjust as needed for spacing
                towerAllies[i].SetTargetPos(alliesStandPos + offset);
            }
        }

    }

    #endregion
}

#region INTERFACE ████████████████████████████████████████████████████████████████████████████████████████

public  interface IAllyModuleBehaviour : ITowerBehaviour
{
    Vector2 AlliesStandPos { get; }

    void SetAlliesStandPos(Vector2 newAlliesStandPos);

    void AddAlly();

    void RemoveAlly();

    void InstantiateNewTowerAlliesAndSetInitialPos();
}

#endregion