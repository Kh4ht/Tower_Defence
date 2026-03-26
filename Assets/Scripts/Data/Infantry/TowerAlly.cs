using NaughtyAttributes;
using UnityEngine;

public class TowerAlly : FriendlyInfantry
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private Tower _baseTower;

    public TowerAllyData AllyD => _data;
    public Tower BaseTower => _baseTower;
    public Vector2 TowerStandPos => BaseTower.AllyModuleBehaviour.AlliesStandPos;


    public override float BaseDamage => AllyD.BaseDamage[BaseTower.Lvl];
    public override FriendlyInfData FriendlyInfD => _data;
    public override InfantryData InfD => _data;

    #region SERIALIZABLE FIELDS █ █ █

    [HorizontalLine()]
    [SerializeField] private TowerAllyData _data;

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    void FixedUpdate()
    {
        if (HealthCtrl.IsDead)
            return;

        MoveCtrl.MoveLinear(StateCtrl.MoveSpeed.ToSpeedValue());
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        ObjectPoolingSys.Ins.AddAliveAlly(this);
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    protected override void OnDeath()
    {
        base.OnDeath();

        ObjectPoolingSys.Ins.RemoveAliveAlly(this);

        _baseTower.AllyModuleBehaviour.RemoveAlly();

        InfAnimationCtrl.PlayDeathAnimation(onAnimationComplete: () =>
        {
            SAnimator.FadeColor(endValue: 0f,
                                  duration: 1f,
                                  onComplete: () =>
            {
                gameObject.SetActive(false);
            });
        });
    }

    protected override void OnRevive()
    {
        base.OnRevive();

        _baseTower.AllyModuleBehaviour.AddAlly();

        transform.position = _baseTower.transform.position;
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    /// <summary>
    /// Initializes this <see cref="TowerAlly"/> instance with the specified tower and ally data.  
    /// <para>Acts as a constructor by setting up references, parenting, position, and common stats.</para>
    /// </summary>
    /// <param name="newBaseTower">The tower that owns or spawned this ally.</param>
    /// <param name="newAllyData">The data defining this ally's attributes and behavior.</param>
    /// <returns>Returns the initialized <see cref="TowerAlly"/> instance for method chaining.</returns>
    public TowerAlly Init(Tower newBaseTower)
    {
        _baseTower = newBaseTower;

        BaseInit();

        transform.SetParent(_baseTower.transform);
        transform.position = _baseTower.transform.position;

        // set health
        HealthCtrl.SetMaxHealth(_data.MaxHealth[_baseTower.Lvl]);
        HealthCtrl.RestoreFullHealth();

        _baseTower.AllyModuleBehaviour.AddAlly();

        return this;
    }

    /// <summary>
    /// Revives the ally if it is dead, restoring it to active status and adding health.
    /// </summary>
    public void Revive()
    {
        if (!HealthCtrl.IsDead)
            return;

        gameObject.SetActive(true);

        HealthCtrl.Revive();
    }

    public override Vector3 GetSearchOrigin()
    {
        return BaseTower != null ? TowerStandPos : transform.position;
    }

    #endregion
}