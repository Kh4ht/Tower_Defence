using UnityEngine;

public static class GameLayers
{
    public static readonly int EnemyInfantry = LayerMask.NameToLayer("EnemyInfantry");
    public static readonly int FriendlyInfantry = LayerMask.NameToLayer("FriendlyInfantry");
    public static readonly int TowerBullet = LayerMask.NameToLayer("TowerBullet");
}