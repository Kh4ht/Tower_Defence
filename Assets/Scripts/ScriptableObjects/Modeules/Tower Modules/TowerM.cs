using System.Collections.Generic;
using KH;
using UnityEngine;

public abstract class TowerM : ScriptableObject
{
    public abstract ITowerBehaviour CreateBehaviour(Tower owner);
}




public abstract class TowerAttackM : TowerM
{
    [Header("Common stats" + Kh.LINE)]
    [Min(0)] public List<float> baseDamage = new(6);
    [Min(0.1f)] public List<float> shootCooldown = new(6);
    public Vector2 spawnOffset = new(0, 0.4f);


    [Header("SFX Settings")]
    public List<AudioClip> onShootSFX;
}