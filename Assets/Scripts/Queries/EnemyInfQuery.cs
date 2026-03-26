using System.Collections.Generic;
using KH;
using UnityEngine;

public static class EnemyInfQuery
{
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region /////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////

    /// <returns>List of all alive enemies in the scene</returns>
    public static List<Enemy> GetAllEnemies()
        => ObjectPoolingSys.Ins.allAliveEnemies;

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #endregion///////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region /////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////

    /// <summary>
    /// Get all enemies in range.
    /// </summary>
    public static IEnumerable<EnemyInfantry> GetAllEnemiesInRange(float range, Vector2 searchPoint, bool includeInvisible = true)
    {
        foreach (Enemy enemy in GetAllEnemies())
        {
            if (Kh.SqrDistanceIsLessThan(enemy.GetAimAtPos(), searchPoint, range) && (includeInvisible || !enemy.IsInvisible()))
                yield return enemy;
        }
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #endregion///////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region /////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////

    /// <summary>Search for enemies with max path point, inside <paramref name="enemiesL"/>.</summary>
    /// <param name="enemiesL">The list of enemies that will search inside it.</param>
    /// <returns>List of enemies with the maximum path point reached.</returns>
    public static List<Enemy> GetEnemiesWithMaxPP(this List<Enemy> enemiesL)
    {
        float maxPathPoint = float.NegativeInfinity;

        List<Enemy> leadingEnemies = new();

        foreach (Enemy enemy in enemiesL)
        {
            if (enemy.targetPathPoint > maxPathPoint)
            {
                maxPathPoint = enemy.targetPathPoint;
                leadingEnemies.Clear();
                leadingEnemies.Add(enemy);
            }
            else if (enemy.targetPathPoint == maxPathPoint)
            {
                leadingEnemies.Add(enemy);
            }
        }

        return leadingEnemies;
    }

    /// <summary>Search for enemies with max path point, inside all alive enemies.</summary>
    /// <returns>List of enemies with the maximum path point reached.</returns>
    public static List<Enemy> GetEnemiesWithMaxPP()
        => GetEnemiesWithMaxPP(GetAllEnemies());

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #endregion///////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region /////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////

    /// <summary>Search for enemies with max path point in <paramref name="range"/>, inside all alive enemies.</summary>
    /// <returns>list of enemies with the maximum path point reached.</returns>
    public static List<Enemy> GetEnemiesWithMaxPPInRange(float range, Vector2 searchPoint)
        => GetEnemiesWithMaxPPInRange(GetAllEnemies(), range, searchPoint);

    /// <summary>Search for enemies with max path point in <paramref name="range"/>, inside <paramref name="enemiesL"/>.</summary>
    /// <returns>list of enemies with the maximum path point reached.</returns>
    public static List<Enemy> GetEnemiesWithMaxPPInRange(this List<Enemy> enemiesL, float range, Vector2 searchPoint)
    {
        float leadingPathPoint = float.NegativeInfinity;

        List<Enemy> leadingEnemies = new();

        foreach (Enemy enemy in enemiesL)
        {
            if (!Kh.SqrDistanceIsLessThan(enemy.GetAimAtPos(), searchPoint, range))
                continue;

            if (enemy.targetPathPoint > leadingPathPoint)
            {
                leadingPathPoint = enemy.targetPathPoint;
                leadingEnemies.Clear();
                leadingEnemies.Add(enemy);
            }
            else if (enemy.targetPathPoint == leadingPathPoint)
            {
                leadingEnemies.Add(enemy);
            }
        }

        return leadingEnemies;
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #endregion///////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region /////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////

    /// <summary>Search for the most advanced enemy in <paramref name="range"/>, inside <paramref name="enemiesL"/>.</summary>
    /// <returns>The most advanced enemy, or null if no enemies are found</returns>
    public static Enemy GetLeadingEnemyInRange(this List<Enemy> enemiesL, float range, Vector2 searchPoint)
    {
        if (enemiesL.Count == 0)
            return null;

        List<Enemy> newEnemiesL = GetEnemiesWithMaxPPInRange(enemiesL, range, searchPoint);

        if (newEnemiesL.Count == 1)
            return newEnemiesL[0];

        float closestEnemyDis = float.MaxValue; // more accurate for comparisons

        Enemy leadingEnemy = null;

        foreach (Enemy enemy in newEnemiesL)
        {
            if (!Kh.SqrDistanceIsLessThan(enemy.GetAimAtPos(), searchPoint, range))
                continue;

            float sqrDistToNextPoint = Kh.SqrDistance(enemy.transform.position,
                                                      enemy.path[enemy.targetPathPoint]);

            // we want the closest ( smallest ) enemy to the biggest point
            if (sqrDistToNextPoint < closestEnemyDis)
            {
                closestEnemyDis = sqrDistToNextPoint;
                leadingEnemy = enemy;
            }
        }

        return leadingEnemy;
    }

    /// <summary>Search for the most advanced enemy in <paramref name="range"/>, inside all alive enemies.</summary>
    /// <returns>The most advanced enemy, or null if no enemies are found</returns>
    public static Enemy GetLeadingEnemyInRange(float range, Vector2 searchPoint)
        => GetLeadingEnemyInRange(GetAllEnemies(), range, searchPoint);

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #endregion///////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region /////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////

    /// <summary>Search for the most advanced enemy, inside all alive enemies.</summary>
    /// <returns>The most advanced enemy, or null if no enemies are found</returns>
    public static Enemy GetLeadingEnemy()
    {
        return GetLeadingEnemy(GetAllEnemies());
    }

    /// <summary>Search for the most advanced enemy, inside <paramref name="enemiesL"/>.</summary>
    /// <returns>The most advanced enemy, or null if no enemies are found</returns>
    public static Enemy GetLeadingEnemy(this List<Enemy> enemiesL)
    {
        if (enemiesL.Count == 0)
            return null;

        if (enemiesL.Count == 1)
            return enemiesL[0];

        List<Enemy> newEnemiesL = GetEnemiesWithMaxPP(enemiesL);

        float closestEnemyDis = float.MaxValue; // more accurate for comparisons

        Enemy leadingEnemy = null;

        foreach (Enemy enemy in newEnemiesL)
        {
            float sqrDistToNextPoint = Kh.SqrDistance(enemy.transform.position,
                                                      enemy.path[enemy.targetPathPoint]);

            // we want the closest ( smallest ) enemy to the biggest point
            if (sqrDistToNextPoint < closestEnemyDis)
            {
                closestEnemyDis = sqrDistToNextPoint;
                leadingEnemy = enemy;
            }
        }

        return leadingEnemy;
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #endregion///////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region /////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////

    /// <summary>
    /// Get the enemy that has the least number of friendly infantries targeting it, inside <paramref name="enemiesL"/>.
    /// </summary>
    /// <param name="enemiesL"></param>
    /// <returns></returns>
    public static EnemyInfantry GetLeastTargetedEnemyForMeleeAttackModule(this List<EnemyInfantry> enemiesL)
    {
        EnemyInfantry leastTargetedEnemy = null;
        int minNumOfTargets = int.MaxValue;

        enemiesL.KHForEachElement(enemy =>
        {
            if (enemy.MeleeAttackBehaviour.TargetFriendlyInfantries.Count < minNumOfTargets)
            {
                minNumOfTargets = enemy.MeleeAttackBehaviour.TargetFriendlyInfantries.Count;
                leastTargetedEnemy = enemy;
            }
        });

        return leastTargetedEnemy;
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #endregion///////////////////////////////////////////////////////////////////////////////////////////////////
    
}
