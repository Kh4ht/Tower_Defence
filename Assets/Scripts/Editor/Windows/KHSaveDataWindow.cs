using UnityEditor;
using UnityEngine;

public class KhSaveDataWindow : EditorWindow
{
    [MenuItem("Tools/KH/KH Save Data Window")]
    public static void ShowWindow()
    {
        GetWindow<KhSaveDataWindow>("KH Save Data");
    }
    
    private void OnGUI()
    {
        GUIStyle style = new()
        {
            fontSize = 24,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        // Set text color separately
        style.normal.textColor = new Color(0.1f, 0.9f, 0.1f); // Orange

        GUILayout.Space(20);

        GUILayout.Label("KH Save Data Debugger", style);

        GUILayout.Space(20);


        if (GUILayout.Button("Clear Save Data", GUILayout.Height(40)))
        {
            // Implement save data clearing logic here
            Debug.Log("Save data cleared.");
        }
    }
}
