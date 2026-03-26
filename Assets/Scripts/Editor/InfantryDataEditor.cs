using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(InfantryData))]
public class InfantryDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var id = (InfantryData)target;

        id.Modules.PreventListDuplications();
    }
}