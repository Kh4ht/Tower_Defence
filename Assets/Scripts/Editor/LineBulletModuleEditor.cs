using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LineBulletM))]
public class LineBulletModuleEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var lbm = (LineBulletM)target;

        lbm.baseDamage.MatchCount(GameConsts.TOWER_MAX_LEVEL);
        lbm.shootCooldown.MatchCount(GameConsts.TOWER_MAX_LEVEL);
        lbm.shootDuration.MatchCount(GameConsts.TOWER_MAX_LEVEL);
    }
}