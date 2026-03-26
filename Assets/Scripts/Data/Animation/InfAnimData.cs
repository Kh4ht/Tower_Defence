using System;
using System.Collections.Generic;
using KH;
using UnityEngine;

[Serializable]
public class InfantryAnimationData
{
    [Space]
    [Header(Kh.LINE)]
    public Group4Dir<List<AnimationFrames>> idle = new();

    [Space]
    [Header(Kh.LINE)]
    public List<AnimationFrames> spawn = new();

    [Space]
    [Header(Kh.LINE)]
    public List<AnimationFrames> death = new();

    [Space]
    [Header(Kh.LINE)]
    public Group8Dir<AnimationFrames> walk = new();
}

[Serializable]
public class Group8Dir<T>
{
    public T right, left, up, down, upRight, upLeft, downRight, downLeft;
}

[Serializable]
public class Group4Dir<T>
{
    public T right, left, up, down;
}

[Serializable]
public class AnimationFrames
{
    public List<Sprite> frames = new();
}

[Serializable]
public class AttackAnimationFrames
{
    public int attackHitFrameIndex = 0;
    public List<Sprite> frames = new();
}
