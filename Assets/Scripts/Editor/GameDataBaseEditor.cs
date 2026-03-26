using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GameDataBase))]
public class GameDataBaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var db = (GameDataBase)target;

        if (!EditorApplication.isPlayingOrWillChangePlaymode)
        {
            db.enemiesDB.AutoFillDataBase();
            db.heroesDB.AutoFillDataBase();
            db.alliesDB.AutoFillDataBase();
            db.towersDB.AutoFillDataBase();
            db.lvlsDB.AutoFillDataBase();

            EditorUtility.SetDirty(db);
        }
    }
}