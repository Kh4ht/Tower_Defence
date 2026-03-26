using System.Collections.Generic;
using UnityEngine;
using KH;

public class ObjectPoolingSys : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████
    [HideInInspector] public List<Enemy> allAliveEnemies = new();
    private readonly List<TowerAlly> _allAliveAllies = new();
    private readonly Dictionary<TowerData, List<TowerBullet>> _despawnedBullets = new();
    [HideInInspector] public Dictionary<InfantryData, List<Enemy>> despawnedEnemies = new();

    public List<TowerAlly> AllAliveAllies => _allAliveAllies;
    public static ObjectPoolingSys Ins;

    #region SERIALIZABLE FIELDS █ █ █



    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        // Ensure dictionary contains a list for each TowerData
        foreach (TowerData towerD in DB.TowersDB)
        {
            // Check if the tower has a BulletModule
            if (!towerD.Modules.KHHasType<BulletM>())
                continue; // skip towers without bullet modules 

            if (!Ins._despawnedBullets.ContainsKey(towerD))
                Ins._despawnedBullets[towerD] = new List<TowerBullet>();
        }

        // Ensure dictionary contains a list for each EnemyData
        DB.EnemiesDB.KHForEachElement(enemyD =>
        {
            if (!Ins.despawnedEnemies.ContainsKey(enemyD))
                Ins.despawnedEnemies[enemyD] = new List<Enemy>();
        });
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    #region Ally

    public void AddAliveAlly(TowerAlly ally)
    {
        if (!Ins._allAliveAllies.Contains(ally))
            Ins._allAliveAllies.Add(ally);
    }
    public void RemoveAliveAlly(TowerAlly ally)
    {
        if (Ins._allAliveAllies.Contains(ally))
            Ins._allAliveAllies.Remove(ally);
    }

    #endregion

    /// <summary>
    /// Gets an existing despawned enemy or creates a new one if none are available.
    /// </summary>
    /// <param name="enemyD"></param>
    /// <param name="newPath"></param>
    public void GetOrCreateEnemy(EnemyData enemyD, List<Vector2> newPath)
    {
        if (Ins.despawnedEnemies[enemyD].Count != 0)
        {
            Enemy spawnedEnemy = Ins.despawnedEnemies[enemyD][0];

            spawnedEnemy.Revive(newPath);

            Ins.allAliveEnemies.Add(spawnedEnemy);
            Ins.despawnedEnemies[enemyD].Remove(spawnedEnemy);

            return;
        }

        Ins.allAliveEnemies.Add(Instantiate(enemyD.Prefab).GetComponent<Enemy>().Init(newPath));
    }

    /// <returns>True: if there are no reusable bullets for <paramref name="towerD"/></returns>
    public bool IsDespawnedBulletsEmpty(TowerData towerD)
        => Ins._despawnedBullets[towerD].KHIsNullOrEmpty();

    /// <returns>A <see cref="TowerBullet"/> for <paramref name="towerD"/></returns>
    public TowerBullet GetDespawnedBullet(TowerData towerD)
        => Ins._despawnedBullets[towerD][0];

    public void AddDespawnedBullet(TowerData towerData, TowerBullet despawnedBullet)
        => Ins._despawnedBullets[towerData].Add(despawnedBullet);

    public void RemoveDespawnedBullet(TowerData towerData, TowerBullet despawnedBullet)
        => Ins._despawnedBullets[towerData].Remove(despawnedBullet);

    #endregion
}