// using UnityEngine;
// using UnityEditor;
// using HelperKH;
// using System.Collections.Generic;

// public class LvlEditorWindow : EditorWindow
// {
//     private LvlData currentLevel;
//     private List<TransformData> middleP = new();
//     private List<TransformData> leftP = new();
//     private List<TransformData> rightP = new();
//     private float offsetDistance = 0.2f;

//     [MenuItem("Tools/Level Editor")]
//     public static void OpenWindow()
//     {
//         GetWindow<LvlEditorWindow>("Level Editor");
//     }

//     private void OnGUI()
//     {
//         if (DB.Db == null)
//         {
//             EditorGUILayout.HelpBox("Database not found!", MessageType.Warning);
//             return;
//         }

//         currentLevel = DB.Db.GetCurrentLvlData();

//         if (currentLevel == null)
//         {
//             EditorGUILayout.HelpBox("Current Level Data is null!", MessageType.Warning);
//             return;
//         }

//         offsetDistance = EditorGUILayout.Slider("Offset Distance", offsetDistance, 0.1f, 0.5f);

//         GUILayout.Space(10);

//         if (GUILayout.Button("Edit Path 1")) EditPath(currentLevel.Path1);
//         if (GUILayout.Button("Edit Path 2")) EditPath(currentLevel.Path2);
//         if (GUILayout.Button("Edit Path 3")) EditPath(currentLevel.Path3);

//         GUILayout.Space(5);

//         if (GUILayout.Button("Save Current Paths")) SavePaths();

//         GUILayout.Space(5);

//         if (GUILayout.Button("Save Collider")) SaveCollider();
//     }

//     private void EditPath(PathData pathD)
//     {
//         middleP.Clear();
//         leftP.Clear();
//         rightP.Clear();

//         foreach (var p in pathD.manuallyEditedMiddleP)
//             middleP.Add(new TransformData(p.position, p.rotation));

//         GenerateSidePaths();

//         SceneView.RepaintAll();
//     }

//     private void SavePaths()
//     {
//         if (currentLevel == null)
//             return;

//         currentLevel.Path1.middleP = ConvertToVector2(middleP);
//         currentLevel.Path1.leftP = ConvertToVector2(leftP);
//         currentLevel.Path1.rightP = ConvertToVector2(rightP);

//         EditorUtility.SetDirty(DB.Db);
//         AssetDatabase.SaveAssets();
//         Debug.Log("Paths saved!");
//     }

//     private void SaveCollider()
//     {
//         if (currentLevel == null)
//             return;

//         PolygonCollider2D coll = GameManager.Ins.pathColl;
//         if (coll != null)
//         {
//             currentLevel.lvlColl2DPoints = new List<Vector2>(coll.points);
//             EditorUtility.SetDirty(DB.Db);
//             AssetDatabase.SaveAssets();
//             Debug.Log("Collider saved!");
//         }
//         else
//         {
//             Debug.LogWarning("No PolygonCollider2D found in scene!");
//         }
//     }

//     private List<Vector2> ConvertToVector2(List<TransformData> list)
//     {
//         List<Vector2> result = new();

//         foreach (var t in list)
//             result.Add(t.position);

//         return result;
//     }

//     private void GenerateSidePaths()
//     {
//         leftP.Clear();
//         rightP.Clear();

//         foreach (TransformData mid in middleP)
//         {
//             Vector3 forward = mid.rotation * Vector3.right;
//             Vector3 leftDir = Quaternion.Euler(0, 0, 90f) * forward;
//             Vector3 rightDir = Quaternion.Euler(0, 0, -90f) * forward;

//             leftP.Add(new TransformData(mid.position + leftDir * offsetDistance, mid.rotation));
//             rightP.Add(new TransformData(mid.position + rightDir * offsetDistance, mid.rotation));
//         }
//     }
// }
