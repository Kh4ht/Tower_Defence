using KH;
using UnityEngine;

public class Hero : FriendlyInfantry
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████
    private HeroLevelController _heroLevelCtrl;

    public HeroData HeroD => _data;
    public HeroLevelController HeroLevelCtrl => _heroLevelCtrl;

    public override float BaseDamage => HeroD.BaseDamage[HeroLevelCtrl.Lvl];
    public override FriendlyInfData FriendlyInfD => _data;
    public override InfantryData InfD => _data;

    #region SERIALIZABLE FIELDS █ █ █

    [SerializeField] private HeroData _data;

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    protected override void Awake()
    {
        base.Awake();

        _heroLevelCtrl = new();
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public Hero Init()
    {
        BaseInit();

        transform.position = PathManager.Ins.paths.KHFindElement(p => !p.IsEmpty).MiddleSide[^1];

        return this;
    }

    #endregion
}