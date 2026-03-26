// #if UNITY_EDITOR // This whole script only compiles in the Unity Editor
// using UnityEditor;
// using UnityEngine;

// // Makes this static class automatically run its static constructor when Unity loads or recompiles scripts
// [InitializeOnLoad]
// public static class PathSysWatcher
// {
//     // Holds all found LvlEditor objects in the current scene(s)
//     private static LevelDesigner[] levelDesigners;

//     // Static constructor runs once when Unity loads scripts or enters the editor
//     static PathSysWatcher()
//     {
//         // Subscribe OnEditorUpdate() to Unity's editor update loop (runs every editor frame)
//         EditorApplication.update += OnEditorUpdate;
//     }

//     // Called every frame in the Unity Editor (even when not in Play Mode)
//     private static void OnEditorUpdate()
//     {
//         // Find all active instances of LvlEditor in the open scenes
//         levelDesigners = Object.FindObjectsByType<LevelDesigner>(FindObjectsSortMode.None);

//         // Loop through each LvlEditor object found
//         foreach (LevelDesigner levelDesigner in levelDesigners)
//         {
//             // If any edit-path mode is active for this object
//             if (levelDesigner.isEditPath1ON || levelDesigner.isEditPath2ON || levelDesigner.isEditPath3ON)
//             {
//                 // Force a refresh of its editor logic (simulating a manual inspector change)
//                 levelDesigner.OnValidate();
//             }
//         }
//     }
// }
// #endif
