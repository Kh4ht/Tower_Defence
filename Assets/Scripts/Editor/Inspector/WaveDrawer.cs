// #if UNITY_EDITOR

// using UnityEditor;
// using UnityEngine;

// [CustomPropertyDrawer(typeof(Wave))]
// public class WaveDrawer : PropertyDrawer
// {
//     public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//     {
//         if (!property.isExpanded)
//             return EditorGUIUtility.singleLineHeight;

//         var descProp = property.FindPropertyRelative("description");

//         GUIStyle style = new GUIStyle(EditorStyles.label)
//         {
//             richText = true,
//             wordWrap = true,
//             fontSize = 14 // slightly bigger than entries
//         };

//         float descHeight = style.CalcHeight(new GUIContent(descProp.stringValue), EditorGUIUtility.currentViewWidth - 40);

//         float totalHeight = EditorGUIUtility.singleLineHeight // foldout
//                           + descHeight + 14;                  // description box

//         // Add rest of props (entries, delayAfterWave, etc.)
//         SerializedProperty iterator = property.Copy();
//         SerializedProperty end = iterator.GetEndProperty();
//         bool enterChildren = true;
//         while (iterator.NextVisible(enterChildren) && !SerializedProperty.EqualContents(iterator, end))
//         {
//             if (iterator.name != "description")
//                 totalHeight += EditorGUI.GetPropertyHeight(iterator, true) + 2;
//             enterChildren = false;
//         }

//         return totalHeight;
//     }

//     public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//     {
//         // Foldout
//         property.isExpanded = EditorGUI.Foldout(
//             new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight),
//             property.isExpanded,
//             label,
//             true
//         );

//         if (!property.isExpanded)
//             return;

//         EditorGUI.indentLevel++;

//         var descProp = property.FindPropertyRelative("description");

//         GUIStyle richLabel = new GUIStyle(EditorStyles.label)
//         {
//             richText = true,
//             wordWrap = true,
//             fontSize = 14
//         };

//         float descHeight = richLabel.CalcHeight(new GUIContent(descProp.stringValue), position.width - 10);

//         // Background box
//         Rect boxRect = new Rect(
//             position.x,
//             position.y + EditorGUIUtility.singleLineHeight + 4,
//             position.width,
//             descHeight + 8
//         );
//         EditorGUI.DrawRect(boxRect, new Color(0.15f, 0.25f, 0.35f, 0.25f)); // bluish background

//         // Border
//         Handles.color = Color.cyan;
//         Handles.DrawLine(new Vector3(boxRect.x, boxRect.y), new Vector3(boxRect.xMax, boxRect.y));
//         Handles.DrawLine(new Vector3(boxRect.x, boxRect.yMax), new Vector3(boxRect.xMax, boxRect.yMax));
//         Handles.DrawLine(new Vector3(boxRect.x, boxRect.y), new Vector3(boxRect.x, boxRect.yMax));
//         Handles.DrawLine(new Vector3(boxRect.xMax, boxRect.y), new Vector3(boxRect.xMax, boxRect.yMax));

//         // Description text
//         Rect descRect = new Rect(
//             boxRect.x + 4,
//             boxRect.y + 4,
//             boxRect.width - 8,
//             descHeight
//         );
//         EditorGUI.LabelField(descRect, descProp.stringValue, richLabel);

//         float y = boxRect.yMax + 6;

//         // Draw rest of properties except description
//         SerializedProperty iterator = property.Copy();
//         SerializedProperty end = iterator.GetEndProperty();
//         bool enterChildren = true;
//         while (iterator.NextVisible(enterChildren) && !SerializedProperty.EqualContents(iterator, end))
//         {
//             if (iterator.name != "description")
//             {
//                 float h = EditorGUI.GetPropertyHeight(iterator, true);
//                 EditorGUI.PropertyField(new Rect(position.x, y, position.width, h), iterator, true);
//                 y += h + 2;
//             }
//             enterChildren = false;
//         }

//         EditorGUI.indentLevel--;
//     }
// }
// #endif