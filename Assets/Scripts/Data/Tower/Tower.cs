using System.Collections.Generic;
using KH;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Tower : MonoBehaviour, IUpdateObserver
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private int _lvl = 0;
    private bool _canShoot = true;
    private Enemy _towerTarget; // The enemy that the tower is currently attacking.
    private AudioSource _audioS;
    private readonly List<ITowerBehaviour> _moduleBehaviours = new();

    [HideInInspector] public LineRenderer lineR;

    public TowerData TowerD => _towerD;
    public bool HaveAllies => AllyModuleBehaviour != null;
    public IAllyModuleBehaviour AllyModuleBehaviour { get; private set; }
    public int Lvl => _lvl;
    public Enemy TowerTarget => _towerTarget;

    /// <returns>True: if tower is allowed to shoot targets</returns>
    public bool CanShoot => _canShoot;

    #region SERIALIZABLE FIELDS █ █ █

    [SerializeField] private TowerData _towerD;

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    void Awake()
    {
        _audioS = GetComponent<AudioSource>();

        _moduleBehaviours.CreateBehaviours(this, (module, behaviour) =>
        {
            if (module is TowerAllyM)
            {
                AllyModuleBehaviour = (IAllyModuleBehaviour)behaviour;
            }
        });
    }

    void Update()
    {
        _moduleBehaviours.KHForEachElement((m) => m.OnStart());
    }

    void OnEnable()
    {
        UpdateManager.RegisterObserver(this);
    }
    void OnDisable()
    {
        UpdateManager.UnregisterdObserver(this);
    }

    void IUpdateObserver.ObservedUpdate()
    {
        if (!_canShoot)
            return;

        _moduleBehaviours.KHForEachElement(m => m.TickUpdate());
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (_towerD != null)
        {
            Gizmos.color = Color.white;
            // draw a circle for the range
            Gizmos.DrawWireSphere(transform.position, _towerD.Range[_lvl]);
        }

        if (_towerTarget != null)
        {
            Gizmos.color = Color.red;
            // draw a line at the target
            Gizmos.DrawLine(transform.position, _towerTarget.transform.position);
        }

        _moduleBehaviours.KHForEachElement((m) => m.OnDraw());
    }
#endif

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    /// <summary>Increases tower level by 1</summary>
    public void LvlUp()
    {
        if (_lvl + 1 >= GameConsts.TOWER_MAX_LEVEL)
        {
            Debug.Log("Max level reached");
            return;
        }

        _lvl++;

        // On LvlUp

        _moduleBehaviours.KHForEachElement((m) => m.OnLvlUp());
    }

    public void PlaySFX(AudioClip audioClip)
    {
        if (_audioS == null || audioClip == null)
            return;

        _audioS.PlayOneShot(audioClip);
    }

    /// <summary>Reminder: Tower cooldown timer should freeze if tower can't shoot</summary>
    public void SetCanShoot(bool shootState)
    {
        _canShoot = shootState;
    }

    public Vector2 GetTowerTargetPos()
    {
        return _towerTarget.GetAimAtPos();
    }

    public Enemy SetTowerTarget(Enemy newTowerTarget)
    {
        return _towerTarget = newTowerTarget;
    }

    #endregion
}