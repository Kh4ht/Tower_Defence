using System.Collections.Generic;
using DG.Tweening;
using KH;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(PolygonCollider2D))]
[DisallowMultipleComponent]
public class LevelManager : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public static LevelManager Ins { get; private set; }

    private LevelData _currentLevelData;
    private Hero _choosenHero;
    private bool _isLevelPaused = false;
    private bool _isX2SpeedActive = false;

    public bool IsX2SpeedActive => Ins._isX2SpeedActive;
    public LevelData CurrentLevelData => Ins._currentLevelData;
    public bool IsLevelPaused => Ins._isLevelPaused;
    public bool IsInfantrySelected => Ins._selectedInfantry != null;
    public Hero ChoosenHero => Ins._choosenHero;
    
    #region SERIALIZABLE FIELDS █ █ █

    [SerializeField] private Infantry _selectedInfantry;

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    void Awake()
    {
        if (Ins == null) Ins = this;
        else Destroy(gameObject);

        Ins._currentLevelData = DB.LvlsDB.KHFindElement(l => l.sceneName == SceneManager.GetActiveScene().name);
    }

    private void Start()
    {
        Ins.SpawnSelectedHero();
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    private void SpawnSelectedHero()
    {
        Ins._choosenHero = Instantiate(SaveManager.GetSelectedHeroData().Prefab).GetComponent<Hero>().Init(); // 87

        Ins._choosenHero.HealthCtrl.AddOnHealthIncreaseListener(LevelUIManager.Ins.UpdateGreenHealthFillImg);
        Ins._choosenHero.HealthCtrl.AddOnHealthDecreaseListener(LevelUIManager.Ins.UpdateGreenHealthFillImg);
        Ins._choosenHero.HeroLevelCtrl.AddOnLvlChangedListener(LevelUIManager.Ins.UpdateHeroLevelTxt);
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    [Button("Start Level Waves (Debug)", EButtonEnableMode.Playmode)]
    public void StartLevelWaves()
    {
        StartCoroutine(CurrentLevelData.StartLevelWaves());
    }

    public void TogglePauseLevel()
    {
        Ins._isLevelPaused = !Ins._isLevelPaused;

        if (Ins._isLevelPaused)
            TimeManager.SetTimeScale(0f);
        else
            TimeManager.SetTimeScale(1f);
    }

    public void ToggleX2Speed()
    {
        if (Ins.IsLevelPaused)
            return;

        Ins._isX2SpeedActive = !Ins._isX2SpeedActive;

        if (Ins._isX2SpeedActive)
            TimeManager.SetTimeScale(2f);
        else
            TimeManager.SetTimeScale(1f);
    }

    public void SelectInfantry(Infantry newSelectedInfantrty)
    {
        if (Ins._selectedInfantry != null)
            Ins._selectedInfantry.MasterMCtrl.SetOutline(Color.white, 0f);

        Ins._selectedInfantry = newSelectedInfantrty;
        Ins._selectedInfantry.MasterMCtrl.SetOutline(Color.white, 0.005f);
    }

    #endregion
}