using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    // Save file version. Increment when you change the schema.
    public int version = SaveManager.CURRENT_SAVE_VERSION;

    public string selectedHeroID;
    public List<string> selectedTowersIDs;

    public int vCoin; // Villiger Coin
    public int vGems; // Villiger Gems
    public List<string> unlockedTowers = new();
    public Dictionary<string, int> towerLevels = new();

    public bool hasCompletedTutorial1 = false;

    // Set Default Values When Playing The Game For The First Time.
    public SaveData()
    {
        selectedHeroID = "Hamzah__5b1eeed3";
        selectedTowersIDs = new() {"t1"};

        vCoin = 500;
        vGems = 10;

        unlockedTowers = new() {"t1"};
        towerLevels = new() 
        {
            {"t1", 1},
        };
    }
}
