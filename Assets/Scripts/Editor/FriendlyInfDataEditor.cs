using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(FriendlyInfData))]
public class FriendlyInfDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var fid = (FriendlyInfData)target;

        fid.MaxHealth.MatchCount(GameConsts.TOWER_MAX_LEVEL);
        fid.BaseDamage.MatchCount(GameConsts.TOWER_MAX_LEVEL);
    }
}