using System;
using UnityEngine;

[Serializable]
public class EnemyPathData
{
#if UNITY_EDITOR
    [HideInInspector] public string _pathName = "Path ###";
#endif

    [Tooltip("The Enemy That Will Be Spawned In This Path")]
    public EnemyData enemyData;

    [Space, Tooltip("Select Which Side/s Of The Paths To Spawn On.")]
    public GameEnums.PathSides pathSelectedSides = GameEnums.PathSides.None;

#if UNITY_EDITOR
    public void OnValidate()
    {

    }
#endif
#if UNITY_EDITOR
    public void SetPathName(string name)
    {
        _pathName = name;
    }
#endif
}
