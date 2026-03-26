using KH;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

[CustomEditor(typeof(MeleeAttackM))]
public class MeleeAttackModuleEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        MeleeAttackM mam = (MeleeAttackM)target;

        SetDir(mam.AttackAnimations.up);
        SetDir(mam.AttackAnimations.down);
        SetDir(mam.AttackAnimations.left);
        SetDir(mam.AttackAnimations.right);
    }

    /// <summary>
    /// Helper Method
    /// </summary>
    /// <param name="aaf"></param>
    private void SetDir(List<AttackAnimationFrames> aaf)
    {
        aaf.KHForEachElement((a) =>
        {
            a.attackHitFrameIndex = a.frames.KHIsNullOrEmpty() ? 0 : Mathf.Clamp(a.attackHitFrameIndex, 0, a.frames.Count - 1);
        });
    }
}
