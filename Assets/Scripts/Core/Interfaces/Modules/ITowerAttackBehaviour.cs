public interface ITowerAttackBehaviour : ITowerBehaviour
{
    // bool HasTarget();

    /// <summary>Called when the tower shoots</summary>
    void OnShoot();

    /// <summary>Called on hit</summary>
    void OnHitTarget(TowerBullet bullet, EnemyInfantry target);
}
