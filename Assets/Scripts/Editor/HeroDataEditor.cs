using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(HeroData))]
public class HeroDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var hd = (HeroData)target;

        hd.MaxHealth.MatchCount(GameConsts.HERO_MAX_LEVEL);
        hd.BaseDamage.MatchCount(GameConsts.HERO_MAX_LEVEL);
    }
}