using UnityEngine;

/// <summary>
/// Implement migrations here. When SaveData.version < current, Migrate will be called.
/// You should transform old structure to new and return a valid SaveData.
/// </summary>
public static class SaveMigration
{
    public static SaveData Migrate(SaveData oldData, int oldVersion, int targetVersion)
    {
        Debug.Log($"Migrating save from version {oldVersion} -> {targetVersion}");

        SaveData migrated = oldData;

        // Example migration chain:
        for (int v = oldVersion; v < targetVersion; v++)
        {
            switch (v)
            {
                case 0:
                    // migration from v0 -> v1 example:
                    // ensure new fields are set
                    migrated.towerLevels ??= new(); // (compound assignment) same as if (migrated.towerLevels == null) migrated.towerLevels = new();

                    break;

                // add future migrations here
            }
        }

        migrated.version = targetVersion;
        return migrated;
    }
}
