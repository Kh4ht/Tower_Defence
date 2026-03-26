using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public static class GameStructs
{
    [Serializable]
    public struct TransformData
    {
        public Vector3 position;
        public Quaternion rotation;
        public TransformData(Vector3 pos, Quaternion rot)
        {
            position = pos;
            rotation = rot;
        }
    }

    [Serializable]
    public struct NewTransformData
    {
        public NewTransformData(Vector3 pos, Quaternion rot)
        {
            position = pos;
            rotation = rot;
        }
        
        public Vector3 position;
        public Quaternion rotation;
    }

    [Serializable]
    public struct AttackAnimDescriptor
    {
        public Group4Dir<List<AttackAnimationFrames>> attackAnimationGroup;
        public int loopCount;
        public int? frameRate;

        public static AttackAnimDescriptor From(Group4Dir<List<AttackAnimationFrames>> attackAnimationGroup,
                                                int loopCount = 1,
                                                int? frameRate = null)
        {
            return new AttackAnimDescriptor
            {
                attackAnimationGroup = attackAnimationGroup,
                loopCount = loopCount,
                frameRate = frameRate
            };
        }
    }
}
