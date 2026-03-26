using System;
using UnityEngine;
using KH;

[DisallowMultipleComponent]
public class LevelScrapManager : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

#if UNITY_EDITOR
    // Editor-only instance (used outside play mode)
    private static LevelScrapManager _editorInstance;
    public static LevelScrapManager EditorIns
    {
        get
        {
            if (_editorInstance == null)
                _editorInstance = FindFirstObjectByType<LevelScrapManager>();
                
            return _editorInstance;
        }
    }
#endif

    public static LevelScrapManager Ins { get; private set; }

    public event Action OnScrapChanged;

    private int _scrap; // Level Currency.

    public int Scrap => _scrap;

    #region SERIALIZABLE FIELDS █ █ █



    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    private void Awake()
    {
        if (Ins == null) Ins = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        LoadStartLevelScrapAmount();
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    private void LoadStartLevelScrapAmount()
    {
        _scrap = LevelManager.Ins.CurrentLevelData.LvlDesignData.startLevelScrapAmount;
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public void AddScrap(int amount)
    {
        if (amount <= 0)
        {
            KHDebug.LogWarning(nameof(AddScrap) + ", Cannot Take 0, Or Negative Amount");
            return;
        }

        _scrap += amount;
        OnScrapChanged?.Invoke();
    }

    public bool CanSpendScrap(int amount)
    {
        return _scrap >= amount;
    }

    public void SpendScrap(int amount)
    {
        // check if player have enough money
        if (_scrap < amount)
        {
            Debug.LogWarning("No Enough Scrap To Spend!");
            return;
        }

        _scrap -= amount;
        OnScrapChanged?.Invoke();
    }

    #endregion
}
