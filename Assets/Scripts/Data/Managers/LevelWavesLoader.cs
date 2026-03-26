using System;
using System.Collections;
using KH;
using UnityEngine;

public static class LevelWavesLoader
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    public static void LoopThroughSelectedSides(EnemyPathData enemyPathData, Action<GameEnums.PathSides> onSideSelected)
    {
        foreach (GameEnums.PathSides side in Enum.GetValues(typeof(GameEnums.PathSides)))
        {
            if (side != 0 && (enemyPathData.pathSelectedSides & side) != 0)
            {
                onSideSelected?.Invoke(side);
            }
        }
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public static IEnumerator StartLevelWaves(this LevelData levelData) // TEMP
    {
        if (levelData == null)
        {
            KHDebug.LogError("LevelData is null!");   
            yield break;
        }
        if (levelData.LvlDesignData == null)
        {
            KHDebug.LogError("LevelDesignData is null!");
            yield break;
        }
        if (levelData.LvlDesignData.waves == null || levelData.LvlDesignData.waves.Count == 0)
        {
            KHDebug.LogError("Waves list is null or empty!");
            yield break;
        }


        for (int i = 0; i < levelData.LvlDesignData.waves.Count; i++) // For Each Wave
        {
            WaveData currentWave = levelData.LvlDesignData.waves[i];

            for (int i2 = 0; i2 < currentWave.entries.Count; i2++) // For Each Entry
            {
                EntryData currentEntry = currentWave.entries[i2];

                for (int i3 = 0; i3 < currentEntry.repeatEntryAmount; i3++)
                {
                    for (int i4 = 0; i4 < currentEntry.enemyPaths.Count; i4++) // For Each Path in Entry
                    {
                        EnemyPathData currentPath = currentEntry.enemyPaths[i4];

                        if (currentPath == null) // Safety Check
                        {
                            KHDebug.LogError($"Enemy Path Data at Index {i4} in Entry {i2 + 1} of Wave {i + 1} is null. Skipping this path."); 
                            continue;
                        }
                        if (currentPath.pathSelectedSides == GameEnums.PathSides.None) // No Sides Selected
                        {
                            continue;
                        }

                        EnemyData CurrentPathEnemyData = currentPath.enemyData;

                        if (CurrentPathEnemyData == null) // Safety Check
                        {
                            KHDebug.LogError($"Enemy Data in Path {i4 + 1} of Entry {i2 + 1} in Wave {i + 1} is null. Skipping this path.");
                            continue;
                        }

                        LoopThroughSelectedSides(currentPath, 
                                                side =>
                                                {
                                                    // Spawn Enemy On This Side
                                                    ObjectPoolingSys.Ins.GetOrCreateEnemy(CurrentPathEnemyData, 
                                                                                        PathManager.Ins.paths[i4].GetPathBySide(side));
                                                });
                    }
                    
                    yield return new WaitForSeconds(currentEntry.delayAfterEntryEnds);
                }
            }

            yield return new WaitForSeconds(currentWave.delayAfterWaveEnds);
        }

        KHDebug.Log("All Waves Completed!");
    }

    #endregion
}
