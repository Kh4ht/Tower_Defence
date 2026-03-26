// using UnityEngine;
// using KH;

// [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
// public class TowerBulletOLD : MonoBehaviour, IUpdateObserver
// {
//     private Tower _baseTower;
//     private EnemyInfantry _bulletTarget;
//     private Collider2D _targetColl2D;
//     private Vector3 _startPos;
//     private Vector3 _targetPos;
//     private float _flightTime;
//     private float _currentDist;
//     private float _journeyLength;
//     private SpriteRenderer _Srenderer;
//     private Collider2D _coll2D;
//     public MoveController MoveCtrl { get; private set; }

//     private ITowerAttackBehaviour _attackModuleBehaviour;

//     [HideInInspector] public BulletM bulletM;
//     [HideInInspector] public int baseTowerLvl;
//     [HideInInspector] public bool isBulletDestroyed = false;

//     public void Init(Tower newTower, BulletM newBulletModule)
//     {
//         gameObject.SetActive(true);
        
//         _baseTower = newTower;
//         bulletM = newBulletModule;

//         _attackModuleBehaviour = (ITowerAttackBehaviour)bulletM.CreateBehaviour(_baseTower);
//         baseTowerLvl = _baseTower.Lvl;
//         _bulletTarget = _baseTower.TowerTarget;
//         _targetColl2D = _baseTower.TowerTarget.GetComponent<Collider2D>();
//         _startPos = (Vector2)newTower.transform.position + bulletM.spawnOffset;
//         _targetPos = _bulletTarget.GetAimAtPos();
//         _flightTime = 0f;
//         _journeyLength = Vector3.Distance(_startPos, _targetPos);
//         _currentDist = 0f;

//         transform.position = _startPos;
//         _coll2D.enabled = true;
//         isBulletDestroyed = false;

//         // Remove from reusable list
//         ObjectPoolingSys.Ins.RemoveDespawnedBullet(newTower.TowerD, this);
//     }

//     #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

//     private void Reset()
//     {
//         _coll2D = GetComponent<BoxCollider2D>();
//         _coll2D.isTrigger = true;

//         _Srenderer = GetComponent<SpriteRenderer>();
//         _Srenderer.sortingLayerName = "Bullet";

//         gameObject.layer = GameLayers.TowerBullet;
//     }

//     private void Awake()
//     {
//         _coll2D = GetComponent<BoxCollider2D>();
//         _Srenderer = GetComponent<SpriteRenderer>();
//         MoveCtrl = new(transform, true);
//     }

//     void OnEnable()
//     {
//         UpdateManager.RegisterObserver(this);
//     }
//     void OnDisable()
//     {
//         UpdateManager.UnregisterdObserver(this);
//     }

//     void IUpdateObserver.ObservedUpdate()
//     {
//         MoveCtrl.TickUpdate();

//         HandleTargetPos();
//     }

//     private void FixedUpdate()
//     {
//         if (isBulletDestroyed)
//             return;

//         switch (bulletM.movementType)
//         {
//             case GameEnums.BulletMovementType.Straight:
//                 MoveStraight();
//                 break;
//             case GameEnums.BulletMovementType.Parabolic:
//                 MoveParabolic();
//                 break;
//         }
//     }

//     private void OnTriggerEnter2D(Collider2D col)
//     {
//         // Skip anything that isn't on the "Enemy" layer (layer 10)
//         if (col.gameObject.layer != GameLayers.EnemyInfantry)
//             return;

//         if (col.gameObject == null)
//         {
//             KHDebug.LogError("col.gameObject == null");
//             return;
//         }
//         if (isBulletDestroyed)
//         {
//             KHDebug.LogError("isBulletDestroyed");
//             return;
//         }

//         if (_bulletTarget == null)
//         {
//             return;
//         }
        
//         if (col != _targetColl2D)
//             return;

//         // OnHitTarget();

//         _attackModuleBehaviour.OnHitTarget(this, _bulletTarget);
//     }
    
//     private void OnDrawGizmosSelected()
//     {
//         if (bulletM != null 
//             && bulletM.hasExplosion 
//             && bulletM.explosionRadius[baseTowerLvl] > 0)
//         {
//             Gizmos.color = Color.red;
//             Gizmos.DrawWireSphere(transform.position, bulletM.explosionRadius[baseTowerLvl]);
//         }
//     }

//     #endregion
//     #region METHODS ████████████████████████████████████████████████████████████████████████████████████████████

//     public void DespawnBullet()
//     {
//         _coll2D.enabled = false;
//         isBulletDestroyed = true;
//         gameObject.SetActive(false);

//         ObjectPoolingSys.Ins.AddDespawnedBullet(_baseTower.TowerD, this);
//     }

//     private void HandleTargetPos()
//     {
//         if (_bulletTarget != null)
//         {
//             _targetPos = _bulletTarget.GetAimAtPos();

//             if (_bulletTarget.HealthCtrl.IsDead)
//                 _bulletTarget = null;
//         }
//         else
//         {
//             if (Kh.SqrDistanceIsLessThan(transform.position, _targetPos, 0.2f))
//                 _attackModuleBehaviour.OnHitTarget(this, _bulletTarget);
//         }
//     }

//     #endregion
//     #region MOVEMENT TYPES █████████████████████████████████████████████████████████████████████████████████████

//     private void MoveStraight()
//     {
//         transform.KHMoveTowards(_targetPos, bulletM.moveSpeed[baseTowerLvl] * Time.deltaTime);
//     }

//     private void MoveParabolic()
//     {
//         // Step 1: advance horizontally at constant speed
//         float speed = bulletM.moveSpeed[baseTowerLvl];
//         _currentDist += speed * Time.deltaTime;

//         float xT = _currentDist / _journeyLength;
//         xT = Mathf.Clamp01(xT);

//         // Horizontal movement
//         Vector3 linearPos = Vector3.Lerp(_startPos, _targetPos, xT);

//         // Step 2: vertical “gravity-like” arc is based on time, not distance
//         _flightTime += Time.deltaTime;

//         // A full up→down arc should fill the flight duration
//         float totalTime = _journeyLength / speed;   // how long flight lasts at constant speed
//         float yT = Mathf.Clamp01(_flightTime / totalTime);

//         // Parabolic gravity arc: goes up then down
//         float height = bulletM.parabolicHeight * (4 * yT * (1 - yT));

//         // Final position (world Y)
//         transform.position = new Vector3(linearPos.x, linearPos.y + height);

//         // // Reached target
//         // if (xT >= 1f)
//         //     OnHitTarget();
//     }

//     #endregion

// }
