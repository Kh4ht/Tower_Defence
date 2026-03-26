using KH;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class LevelUIManager : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public static LevelUIManager Ins { get; private set; }

    #region SERIALIZABLE FIELDS █ █ █

    [HorizontalLine]
    [SerializeField] private TextMeshProUGUI _scrapTxt;

    [HorizontalLine]
    [SerializeField] private Image _heroIconImg;
    [SerializeField] private Image _heroGreenHealthFillImg;
    [SerializeField] private Image _heroBlueEnergyFillImg;
    [SerializeField] private TextMeshProUGUI _heroLvlTxt;
    [SerializeField] private KHUIAnimator _heroBtn;

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    void Awake()
    {
        if (Ins == null) Ins = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Ins.UpdateScrapTxt();
    }

    private void OnEnable()
    {
        LevelScrapManager.Ins.OnScrapChanged += Ins.UpdateScrapTxt;
    }

    private void OnDisable()
    {
        LevelScrapManager.Ins.OnScrapChanged -= Ins.UpdateScrapTxt;
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public void UpdateScrapTxt()
    {
        Ins._scrapTxt.text = LevelScrapManager.Ins.Scrap.ToString().KHToSeparatedStringNumber(" ");
    }

    public void UpdateHeroLevelTxt()
    {
        Ins._heroLvlTxt.text = LevelManager.Ins.ChoosenHero.HeroLevelCtrl.ToString();
    }

    public void UpdateBlueEnergyFillImg()
    {
        Ins._heroBlueEnergyFillImg.fillAmount = LevelManager.Ins.ChoosenHero.HeroLevelCtrl.Lvl / GameConsts.HERO_MAX_LEVEL;
    }

    public void UpdateGreenHealthFillImg()
    {
        Ins._heroGreenHealthFillImg.fillAmount = LevelManager.Ins.ChoosenHero.HealthCtrl.Health / LevelManager.Ins.ChoosenHero.HealthCtrl.GetMaxHealth();
    }

    public void OnClick_X2SpeedBtn()
    {
        LevelManager.Ins.ToggleX2Speed();
    }

    public void OnClick_SelectHeroBtn()
    {
        LevelManager.Ins.SelectInfantry(LevelManager.Ins.ChoosenHero);
    }

    public void OnClick_TogglePauseLevelBtn(Image bg)
    {
        LevelManager.Ins.TogglePauseLevel();

        if (LevelManager.Ins.IsLevelPaused)
            bg.gameObject.SetActive(true);
        else
            bg.gameObject.SetActive(false);
    }

    #endregion
}
