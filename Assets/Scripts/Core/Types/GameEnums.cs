using System;

public static class GameEnums
{
    public enum InfMoveSpeed
    {
        SLOWEST,
        SLOW,
        NORMAL,
        FAST,
        FASTEST,
    }
    public enum BulletMovementType
    {
        Straight,
        Parabolic,
    }

    [Flags]
    public enum PathSides
    {
        /*
        1 << 0  → 0001 → 1
        1 << 1  → 0010 → 2
        1 << 2  → 0100 → 4

        Middle | Right
        = 0001 | 0010
        = 0011
        = 3

        Middle | Right | Left
        = 0001 | 0010 | 0100
        = 0111
        = 7
        */

        None = 0,   // 0000
        Middle         = 1 << 0, // 0001 = 1
        Right          = 1 << 1, // 0010 = 2
        Left           = 1 << 2,  // 0100 = 4

        // All = Middle | Right | Left, // 0111 = 7
    }
 
     public enum AnimationState 
     { 
        Idle, 
        Moving, 
        Attacking, 
        Death 
    }

}
