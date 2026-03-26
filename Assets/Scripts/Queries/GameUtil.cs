using System.Collections.Generic;
using UnityEngine;
using KH;
using System;



#if UNITY_EDITOR
using UnityEditor;
#endif

public static class GameUtil
{
    #region CONSTANTS ███████████████████████████████████████████████████████████████████████████████████████████

    public static List<Color> RANDOM_GIZMOS_COLOR = new()
    {
        Color.cyan,
        Color.green,
        Color.magenta,
        Color.yellow,
        Color.blue,
        Color.red,
        Color.gray,
        Color.bisque,
        Color.aquamarine,
        Color.yellowGreen,
        Color.orange,
        Color.purple,
        Color.white,
        new Color(1f, 0.5f, 1f), // Light Pink
        new Color(0.5f, 1f, 1f), // Light Blue
        new Color(1f, 1f, 0.5f), // Light Yellow
        new Color(0.5f, 1f, 0.5f), // Light Green
        new Color(0.5f, 0.5f, 1f), // Light Purple
        new Color(1f, 1f, 0f), // Gold
        new Color(1f, 0.5f, 0f), // Light Orange
        new Color(0.5f, 0f, 1f), // Violet
        new Color(0f, 1f, 1f), // Aqua
        new Color(1f, 0.5f, 0.5f),
        new Color(1f, 0f, 0.5f), // Pink
        new Color(1f, 0.5f, 0f), // Orange
        new Color(0.5f, 0f, 1f), // Purple
        new Color(0f, 1f, 0.5f)  // Teal
    };

    #endregion
    #region STATIC FUNCTIONS ███████████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region STATIC EXTENSION FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    public static List<Vector2> ToVector2List(this List<GameStructs.NewTransformData> tDataList)
    {
        List<Vector2> vec2List = new();

        tDataList.KHForEachElement(tData => vec2List.Add(tData.position));

        return vec2List;
    }

    public static List<Vector2> KHInsertIntermediatePointsForPath(this List<Vector2> side, float maxDist)
    {
        List<Vector2> result = new();

        for (int i = 0; i < side.Count; i++)
        {
            Vector2 point = side[i];

            result.Add(point);

            if (i < side.Count - 1)
            {
                Vector2 nextPoint = side[i + 1];

                float dist = Vector2.Distance(point, nextPoint);

                if (dist > maxDist)
                {
                    int segmentCount = Mathf.CeilToInt(dist / maxDist); // number of segments to divide into
                    Vector2 direction = (nextPoint - point).normalized;
                    float segmentLength = dist / segmentCount;

                    // Add points between current and next point, excluding current and next (already added)
                    for (int j = 1; j < segmentCount; j++)
                    {
                        Vector2 newPoint = point + direction * (segmentLength * j);
                        result.Add(newPoint);
                    }
                }
            }
        }

        return result;
    }
    
    public static string KHToSeparatedStringNumber(this string numbers, string separator = ",")
    {
        for (int i = numbers.Length - 3; i > 0; i -= 3)
        {
            numbers = numbers.Insert(i, separator); // 2000 -> 2,000 
        }
        
        return numbers;
    }



    #endregion
}
