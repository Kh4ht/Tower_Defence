using System;
using System.Collections.Generic;
using KH;
using UnityEngine;

[Serializable]
public class LevelDesignData
{
#if UNITY_EDITOR
    [SerializeField, TextArea(2, 50)]
    private string _levelDescription;
#endif

    [Header(Kh.DOTTED_LINE), Space, Space, Min(0), Tooltip("How Much Scrap To Start The Level With")]
    public int startLevelScrapAmount = 100;

    [Space]
    public List<WaveData> waves = new();


#if UNITY_EDITOR
    public void SetLevelDescription(string description)
    {
        _levelDescription = description;
    }
#endif
}
