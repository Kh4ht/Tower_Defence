using System.Collections.Generic;
using UnityEngine;
using KH;
using NaughtyAttributes;


#if UNITY_EDITOR
using UnityEditor;
#endif

#region HELPER CLASS ████████████████████████████████████████████████████████████████████████████████████████████
public static class DB
{
    private static GameDataBase _db;

    public static GameDataBase Db
    {
        get
        {
            if (_db != null)
                return _db;

            // Load from Resources folder (recommended)
            _db = Resources.Load<GameDataBase>("Game Data Base");

            if (_db == null)
                Debug.LogError("❌ DB: Could not load GameDataBase from Resources!");

            return _db;
        }
    }

    public static List<HeroData> HeroesDB => Db.heroesDB;
    public static List<EnemyData> EnemiesDB => Db.enemiesDB;
    public static List<TowerAllyData> AlliesDB => Db.alliesDB;
    public static List<TowerData> TowersDB => Db.towersDB;
    public static List<LevelData> LvlsDB => Db.lvlsDB;
}
#endregion

#region DATA BASE ████████████████████████████████████████████████████████████████████████████████████████████
// [CreateAssetMenu(menuName = "Data/DataBase/Enemies DataBase")]
public class GameDataBase : ScriptableObject
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    [Header("« Sprites »"), Space]
    public Sprite confirmImg;
    public Sprite upgradeImg,
                  sellImg,
                  InfSetPointImg;

    [Space, Header("« Cursors »"), Space]
    public Texture2D defaultCursor;
    public Texture2D setInfStandPosCursor;

    [Space, Header("« GameObjects »"), Space]
    public GameObject PathLabelPrefab;

    [Space, Space]

    // [HorizontalLine(color : EColor.Blue), HorizontalLine(color : EColor.Blue)]
    [Header(Kh.DOTTED_LINE)]

    [Space, Space]

    public List<EnemyData> enemiesDB;
    public List<HeroData> heroesDB;
    public List<TowerAllyData> alliesDB;
    public List<TowerData> towersDB;
    public List<LevelData> lvlsDB;

    // Option 2: populate dictionary on load for faster lookups
    private Dictionary<string, HeroData> _map;

    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

#if UNITY_EDITOR
    private void OnValidate()
    {
        enemiesDB.KHForEachElement(e => e.Identity.GenerateIDIfEmpty(e));
        heroesDB.KHForEachElement(e => e.Identity.GenerateIDIfEmpty(e));
        alliesDB.KHForEachElement(e => e.Identity.GenerateIDIfEmpty(e));
        towersDB.KHForEachElement(e => e.Identity.GenerateIDIfEmpty(e));
    }
#endif

    private void OnEnable()
    {
        _map = new();

        heroesDB.KHForEachElement(h =>
        {
            if (h != null && !string.IsNullOrEmpty(h.Identity.ID))
                _map[h.Identity.ID] = h;
        });
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    // Option 1: simple lookup by ID
    public HeroData GetHeroByID(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;

        return heroesDB.KHFindElement(heroData => heroData != null && heroData.Identity.ID == id);
    }

    public HeroData GetHeroDataByIDFast(string id)
    {
        if (_map == null) 
            OnEnable();

        if (id == null)
            return null;
            
        if (_map.TryGetValue(id, out var hd))
            return hd;

        return null;
    }

    #endregion
}
#endregion
