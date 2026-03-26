using UnityEditor;

[CustomEditor(typeof(BulletM))]
public class BulletModuleEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var bm = (BulletM)target;

        bm.baseDamage.MatchCount(GameConsts.TOWER_MAX_LEVEL);
        bm.shootCooldown.MatchCount(GameConsts.TOWER_MAX_LEVEL);
        bm.moveSpeed.MatchCount(GameConsts.TOWER_MAX_LEVEL);
        bm.explosionRadius.MatchCount(GameConsts.TOWER_MAX_LEVEL);
    }
}