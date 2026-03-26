using System.Collections.Generic;
using UnityEngine;
using System;
using KH;

[CreateAssetMenu(fileName = "10.3", menuName = "Data/New Level")]
public class LevelData : ScriptableObject
{
    [SerializeField]
    private Identity identity = new();

#if UNITY_EDITOR
    [Space, Space]

    [Tooltip("use sceneName to access scene name, NOT this")]
    public UnityEditor.SceneAsset sceneAsset;
#endif

    [Space, Space, HideInInspector]
    public string sceneName;

    [Header(Kh.LINE)]

    [Space, Space]

    [SerializeField]
    private LevelDesignData lvlDesignData = new();



    public Identity Identity => identity;
    public LevelDesignData LvlDesignData => lvlDesignData;

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (lvlDesignData.waves == null)
            return;

        identity.OnValidate();

        System.Text.StringBuilder levelDescriptionStr = new();
        Dictionary<EnemyData, int> enemyCountDict = new();

        for (int i = 0; i < lvlDesignData.waves.Count; i++) // For Each Wave
        {
            WaveData currentWave = lvlDesignData.waves[i];

            UpdateWaveDescription(currentWave, i + 1);

            if (currentWave.entries == null)
                continue;

            for (int j = 0; j < currentWave.entries.Count; j++) // For Each Entry
            {
                EntryData currentEntry = currentWave.entries[j];

                SyncPathsCount(currentEntry);

                UpdateEntryDescription(currentEntry, j + 1);

                currentEntry?.enemyPaths?.KHForEachElement((currentPath, i) =>
                {
                    if (currentPath?.enemyData != null)
                    {
                        int enemyCountPerPath = currentPath.pathSelectedSides.SelectedSidesCount() * currentEntry.repeatEntryAmount;

                        enemyCountDict[currentPath.enemyData] = enemyCountDict.ContainsKey(currentPath.enemyData) ? enemyCountDict[currentPath.enemyData] + enemyCountPerPath : enemyCountPerPath;
                    }

                    currentPath.SetPathName($"Path {i + 1}");

                    currentPath.OnValidate();
                });
            }
        }

        levelDescriptionStr.AppendLine($"Start Level Scrap Amount: \" {lvlDesignData.startLevelScrapAmount} \"\n");
        levelDescriptionStr.AppendLine($"Waves Count: \" {lvlDesignData.waves.Count} \"\n");
        levelDescriptionStr.AppendLine("Enemies Summary:\n");
        foreach (var kvp in enemyCountDict)
        {
            levelDescriptionStr.AppendLine($"{kvp.Key.Identity.DisplayName}: \" {kvp.Value} \"");
        }

        levelDescriptionStr.AppendLine("\nTotal Power Level: ##");

        lvlDesignData.SetLevelDescription(levelDescriptionStr.ToString());
    }
#endif

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

#if UNITY_EDITOR
    /// <summary>
    /// Syncs the number of paths in LevelDesignData with the PathManager's paths.
    /// </summary>
    private void SyncPathsCount(EntryData entry)
    {
        int availablePathsCount = PathManager.EditorIns.paths.Count;

        if (entry?.enemyPaths?.Count != availablePathsCount)
        {
            var paths = entry.enemyPaths;

            // Add missing paths
            while (paths.Count < availablePathsCount)
                paths.Add(new EnemyPathData()); 

            // Remove extra path
            while (paths.Count > availablePathsCount)
                paths.RemoveAt(paths.Count - 1);
        }
    }
#endif
#if UNITY_EDITOR
    private void UpdateWaveDescription(WaveData currentWave, int waveOrder)
    {
        if (currentWave == null)
            return;

        System.Text.StringBuilder sb = new();

        sb.AppendLine($"Wave {waveOrder}\n");

        for (int i = 0; i < currentWave.entries.Count; i++)
        {
            // TODO: finish later
            // wave duration
        }

        sb.AppendLine($"\nWave End Delay: {currentWave.delayAfterWaveEnds}s");

        currentWave.SetDescription(sb.ToString());
    }
#endif
#if UNITY_EDITOR
    private void UpdateEntryDescription(EntryData currentEntry, int entryOrder)
    {
        if (currentEntry == null)
            return;

        string selectedPathsInfo = "";

        for (int i = 0; i < currentEntry.enemyPaths.Count; i++)
        {
            EnemyPathData path = currentEntry.enemyPaths[i];

            // Collect selected sides
            List<string> sides = new List<string>();
            foreach (GameEnums.PathSides side in Enum.GetValues(typeof(GameEnums.PathSides)))
            {
                if (side != 0 && (path.pathSelectedSides & side) != 0)
                    sides.Add(side.ToString());
            }

            string sidesStr = string.Join(", ", sides);

            selectedPathsInfo += $"\nPath ???: {sidesStr}"; // TODO: Fix path number
        }

        currentEntry?.SetDescription($"Entry {entryOrder}\n\n" +
                                    // $"Enemy Name : <b><color=white>{currentEntry.enemyData.identity.DisplayName}</color></b>\n\n" +
                                    $"Selected Paths : <b><color=white>{selectedPathsInfo}</color></b>\n\n" +
                                    $"Repetition : <b><color=white>{currentEntry.repeatEntryAmount}</color></b> Times.\n\n" +
                                    $"Delay After Entry : <b><color=white>{currentEntry.delayAfterEntryEnds} s</color></b>");
    }
#endif

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████



    #endregion
}
