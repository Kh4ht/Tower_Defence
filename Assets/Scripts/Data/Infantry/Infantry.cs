using System;
using System.Collections.Generic;
using KH;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(AudioSource))]
public abstract class Infantry : MonoBehaviour, IUpdateObserver
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public Transform Transform => transform;

    public abstract float BaseDamage { get; }
    public abstract InfantryData InfD { get; }

    /// <summary>For <see cref="MeleeAttackM"/>, only the friendly infantry will search for targets.</summary>
    public abstract bool ShouldSearchForTargets { get; }
    private readonly List<IInfantryBehaviour> _moduleBehaviours = new();

    protected AudioSource _audioS;
    protected BoxCollider2D _coll2D;
    public SpriteRenderer SRenderer { get; private set; }

    /// <summary>This Is For Aiming At The Middle Of the Infantry (Because "<see cref="transform.position"/>" Aims At The Ground/Feet Under The Infantry).</summary>
    public IInfantryAttackBehaviour MeleeAttackBehaviour { get; private set; }
    public Vector2 PositionOffset { get; private set; }

    public InfantryAnimationController InfAnimationCtrl { get; private set; }
    public SpriteAnimator SAnimator { get; private set; }
    public MoveController MoveCtrl { get; private set; }
    public InfantryHealthController HealthCtrl { get; private set; }
    public InfantryStateController StateCtrl { get; private set; }
    public MasterMaterialController MasterMCtrl { get; private set; }
    private readonly List<IController> _controllers = new();

    #region SERIALIZABLE FIELDS █ █ █

    [SerializeField] private Image healthBar;
    [SerializeField] private Image greenFill;

    [SerializeField] private Material masterMaterial;


    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    protected virtual void Reset()
    {
        _coll2D = GetComponent<BoxCollider2D>();
        _coll2D.isTrigger = true;

        SAnimator.SetSortingLayerName("Objects");
    }

    protected virtual void Awake()
    {
        _audioS = GetComponent<AudioSource>();
        _coll2D = GetComponent<BoxCollider2D>();
        SRenderer = GetComponent<SpriteRenderer>();

        _controllers.Add(StateCtrl = new(this));
        _controllers.Add(SAnimator = new(this, transform, SRenderer));
        _controllers.Add(InfAnimationCtrl = new(this));
        _controllers.Add(MoveCtrl = new(transform)); // make sure StateCtrl is initialized first.
        _controllers.Add(HealthCtrl = new());
        _controllers.Add(MasterMCtrl = new(SRenderer, masterMaterial));

        PositionOffset = _coll2D.offset;

        _moduleBehaviours.CreateBehaviours(this, (module, behaviour) =>
        {
            if (module is MeleeAttackM)
                MeleeAttackBehaviour = (IInfantryAttackBehaviour)behaviour;
        });
    }

    protected virtual void Start()
    {
        _moduleBehaviours.KHForEachElement(e => e.OnStart());
        _controllers.KHForEachElement((e) => e.OnStart());
    }

    void IUpdateObserver.ObservedUpdate()
    {
        _moduleBehaviours.KHForEachElement(e => e.TickUpdate());
        _controllers.KHForEachElement((e) => e.TickUpdate());
    }

    protected virtual void OnEnable()
    {
        UpdateManager.RegisterObserver(this);

        // Subscribe to listeners from HealthController
        HealthCtrl.AddOnDeathListener(OnDeath);
        HealthCtrl.AddOnReviveListener(OnRevive);
        HealthCtrl.AddOnHealthDecreaseListener(OnHealthDecrease);
        HealthCtrl.AddOnHealthIncreaseListener(OnHealthIncrease);
        HealthCtrl.AddOnMaxHealthListener(OnMaxHealth);

        _controllers.KHForEachElement((e) => e.OnEnable());
    }

    protected virtual void OnDisable()
    {
        UpdateManager.UnregisterdObserver(this);

        // Unsubscribe from listeners
        HealthCtrl.RemoveOnDeathListener(OnDeath);
        HealthCtrl.RemoveOnReviveListener(OnRevive);
        HealthCtrl.RemoveOnHealthDecreaseListener(OnHealthDecrease);
        HealthCtrl.RemoveOnHealthIncreaseListener(OnHealthIncrease);
        HealthCtrl.RemoveOnMaxHealthListener(OnMaxHealth);

        _controllers.KHForEachElement((e) => e.OnDisable());
    }

    void OnMouseDown()
    {
        LevelManager.Ins.SelectInfantry(this);
    }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
        {
            _moduleBehaviours.CreateBehaviours(this, (module, behaviour) =>
            {
                if (module is MeleeAttackM)
                    MeleeAttackBehaviour = (IInfantryAttackBehaviour)behaviour;
            });
        }

        _moduleBehaviours.KHForEachElement((m) => m.OnDraw());
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    protected virtual void OnDeath()
    {
        healthBar.gameObject.SetActive(false);

        PlayDeathSFX();

        MeleeAttackBehaviour.RemoveAllTargets();

        _coll2D.enabled = false;
    }

    protected virtual void OnRevive()
    {
        SAnimator.KillAllTweens(); // stop any tweens
        SAnimator.FadeColor(1, 0);

        _coll2D.enabled = true;
    }

    protected virtual void OnHealthIncrease()
    {
        healthBar.gameObject.SetActive(true);
        greenFill.fillAmount = (float)HealthCtrl.Health / HealthCtrl.GetMaxHealth();
    }

    protected virtual void OnHealthDecrease()
    {
        healthBar.gameObject.SetActive(true);
        greenFill.fillAmount = (float)HealthCtrl.Health / HealthCtrl.GetMaxHealth();
    }

    protected virtual void OnMaxHealth()
    {
        healthBar.gameObject.SetActive(false);
    }

    private void PlayDeathSFX()
    {
        if (InfD.InfSFX == null || InfD.InfSFX.death.KHIsNullOrEmpty())
            return;

        _audioS.PlayOneShot(InfD.InfSFX.death.KHPickRandom());
    }

    protected void BaseInit()
    {
        _moduleBehaviours.KHForEachElement((e) => e.OnReset());
        _controllers.KHForEachElement((e) => e.OnReset());
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    /// <summary>
    /// <para>For <see cref="MeleeAttackM"/>.</para>
    /// <para>Adds a target enemy infantry to this friendly infantry's <see cref="MeleeAttackM"/>, and informs the target enemy infantry that it is being targeted by this friendly infantry.</para>
    /// </summary>
    /// <param name="targetInfantry"></param>
    public abstract void SetTarget(Infantry targetInfantry);

    /// <summary>
    /// <para>For <see cref="MeleeAttackM"/>.</para>
    /// </summary>
    /// <returns></returns>
    public abstract void UpdateFightPosition();

    /// <summary>
    /// <para>For <see cref="MeleeAttackM"/>.</para>
    /// </summary>
    /// <returns></returns>
    public abstract bool IsReadyToAttack();

    /// <summary>
    /// <para>For <see cref="MeleeAttackM"/>.</para>
    /// </summary>
    public abstract void RemoveAllTargets();

    /// <summary>
    /// <para>For <see cref="MeleeAttackM"/>.</para>
    /// </summary>
    public abstract void RemoveTarget(Infantry oldTarget);

    /// <summary>
    /// For <see cref="MeleeAttackM"/>.
    /// </summary>
    /// <returns>The Position From Which The Infantry Will Search For Targets.</returns>
    public virtual Vector3 GetSearchOrigin()
    {
        return transform.position;
    }

    public bool CanWalk()
    {
        for (int i = 0; i < _moduleBehaviours.Count; i++)
        {
            if (!_moduleBehaviours[i].CanWalk())
                return false;
        }

        return true;

        // return MeleeAttackBehaviour.CanWalk();
    }

    public void Move(Action OnTargetPosReached = null)
    {
        MoveCtrl.MoveLinear(StateCtrl.MoveSpeed.ToSpeedValue(),
                            onTargetPosReached: () => OnTargetPosReached.Invoke());
    }

    public void SetTargetPos(Vector2 newTargetPos)
    {
        MoveCtrl.SetTargetPos(newTargetPos);
    }

    #endregion
}
