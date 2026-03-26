using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TowerData))]
public class TowerDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var td = (TowerData)target;

        td.Modules.PreventListDuplications();

        td.PurchasePrice.MatchCount(GameConsts.TOWER_MAX_LEVEL);
        td.Range.MatchCount(GameConsts.TOWER_MAX_LEVEL);
    }
}