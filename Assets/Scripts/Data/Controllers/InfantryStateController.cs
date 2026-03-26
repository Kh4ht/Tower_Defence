using UnityEngine;

public class InfantryStateController : IController
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private readonly Infantry _infantry;

    private bool _isFlying;
    public bool IsFlying => _isFlying;

    private GameEnums.InfMoveSpeed _moveSpeed;
    public GameEnums.InfMoveSpeed MoveSpeed => _moveSpeed;

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    protected virtual void OnFlyingStateChanged()
    {
        // Example logic:
        // - Change layer
        // - Change movement collision
        // - Notify modules
    }

    protected virtual void OnMoveSpeedChanged()
    {
        // Example logic:
        // - Notify modules that might need to react to move speed changes
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public InfantryStateController(Infantry infantry)
    {
        _infantry = infantry;

        OnReset();
    }

    public void OnReset()
    {
        // Initialize state based on infantry data
        _isFlying = _infantry.InfD.DefaultIsFlying;
        _moveSpeed = _infantry.InfD.DefaultMoveSpeed;
    }

    public void SetFlying(bool value)
    {
        if (_isFlying == value)
            return;

        _isFlying = value;
        OnFlyingStateChanged();
    }

    public void SetMoveSpeed(GameEnums.InfMoveSpeed value)
    {
        if (_moveSpeed == value)
            return;

        _moveSpeed = value;
        OnMoveSpeedChanged();
    }

    #endregion

}