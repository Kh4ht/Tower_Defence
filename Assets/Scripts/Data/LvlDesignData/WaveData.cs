using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WaveData
{
#if UNITY_EDITOR
    [SerializeField, TextArea(2, 10)]
     private string _description;
#endif

    [Tooltip("Seconds To Wait After Wave Has Ended")]
    [Min(0)] public float delayAfterWaveEnds;

    public List<EntryData> entries = new();


#if UNITY_EDITOR
    public void SetDescription(string description)
    {
        _description = description;
    }
#endif
}
