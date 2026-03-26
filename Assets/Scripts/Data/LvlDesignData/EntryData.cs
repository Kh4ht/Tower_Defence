using System;
using System.Collections.Generic;
using KH;
using UnityEngine;

[Serializable]
public class EntryData
{
#if UNITY_EDITOR
    [SerializeField, TextArea(2, 10)]
    private string _description;
#endif

    [Space, Header(Kh.DOTTED_LINE), Space]

    [Min(1), Tooltip("Repeats The Same Entry, Instead Of Duplicates")]
    public int repeatEntryAmount = 1;

    [Min(0.5f), Tooltip("(Seconds) To Wait After Entry Has Ended")]
    public float delayAfterEntryEnds = 1;

    [Tooltip("Paths Configuration (At Least 1, Max 3)")]
    public List<EnemyPathData> enemyPaths = new();


#if UNITY_EDITOR
    public void SetDescription(string description)
    {
        _description = description;
    }
#endif
}
