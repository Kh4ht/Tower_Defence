using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using KH;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer))]
public class TowerSlot : MonoBehaviour, IUpdateObserver
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private AudioSource _audioS;
    private Tower _purchasedT;
    private bool _isInstanceClickable = true;
    private static bool isGlobalClickable = true;
    private bool _isSettingInfStandPoint;

    private static Transform selectedSlot = null;

    public SpriteAnimator SAnimator { get; private set; }
    public MasterMaterialController MasterMCtrl { get; private set; }

    #region SERIALIZABLE FIELDS █ █ █

    [SerializeField] private Transform towerButtonsUI;

    [SerializeField] private List<Sprite> PURCHASING_TOWER, SELLING_TOWER, UPGRADING_TOWER, EMPTY_SLOT;
    private readonly List<TowerSlotButton> _towerSlotButtons = new();

    [Header("––––––––––––––––« Towers Buttons »–––––––––––––––––––––––––––––––––")]
    [SerializeField] private Transform towerSlotButtons;
    [SerializeField] private Image towerUpgradeUI;
    [SerializeField] private Image towerSellUI;
    [SerializeField] private Image towerInfStandPoint;

    [SerializeField] private AudioClip upgradeTower;

    [SerializeField] private Material masterMaterial;

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    private void Awake()
    {
        _audioS = GetComponent<AudioSource>();
        SAnimator = new(this, transform, GetComponent<SpriteRenderer>(), true, false);
        MasterMCtrl = new(GetComponent<SpriteRenderer>(), masterMaterial);

        towerButtonsUI.gameObject.SetActive(false);
        
        _towerSlotButtons.Clear();

        towerSlotButtons.KHForEachChild(c =>
        {
            if (c.TryGetComponent<TowerSlotButton>(out var btn))
                _towerSlotButtons.Add(btn);
        });
    }

    private void Start()
    {
        ResetTower();
    }

    void OnEnable()
    {
        UpdateManager.RegisterObserver(this);
    }
    void OnDisable()
    {
        UpdateManager.UnregisterdObserver(this);
    }

    void IUpdateObserver.ObservedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && !KH.Kh.IsMouseOverUI())
        {
            DeselectTowerSlot();

            SetInfStandPoint();
        }
    }

    private void OnMouseDown()
    {
        // prevent opening another tower slot if the buttons of the selected slot are over a tower slot.
        if (KH.Kh.IsMouseOverUI()) 
            return;

        SelectTowerSlot();
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    private void ResetTower()
    {
        SAnimator.PlaySpriteAnimation(EMPTY_SLOT, 1);

        _towerSlotButtons.KHForEachElement(i => i.gameObject.SetActive(true));

        towerUpgradeUI.gameObject.SetActive(false);
        towerSellUI.gameObject.SetActive(false);
        towerInfStandPoint.gameObject.SetActive(false);

        if (_purchasedT != null)
        {
            Destroy(_purchasedT.gameObject);

            _purchasedT = null;
        }
        else
            _purchasedT = null;
    }

    // Sell The Tower
    private void SellTower() 
    {
        SAnimator.PlaySpriteAnimation(SELLING_TOWER, 1);

        int sum = 0;
        float refundRatio = 0.60f;

        for (int i = 0; i <= _purchasedT.Lvl; i++)
            sum += _purchasedT.TowerD.PurchasePrice[i];

        LevelScrapManager.Ins.AddScrap((int)(sum * refundRatio));

        Debug.Log($"Tower Sold... \n$refund : {(int)(sum * refundRatio)}");

        // close buttons before reseting.
        DeselectTowerSlot();

        ResetTower();
    }

    // Open the selected tower slot buttons
    private void SelectTowerSlot()
    {
        ResetButtonImages();

        // ensure to not reopen selected slot again if already opened.
        if (selectedSlot == towerButtonsUI || !_isInstanceClickable || !isGlobalClickable)
            return;

        // close opened tower slot to open new one.
        if (selectedSlot != null)
            DeselectTowerSlot();

        // when opening new tower slot, before old the tower slot animation finishes : close old one immediatly
        if (selectedSlot != null && DOTween.IsTweening(selectedSlot))
        {
            selectedSlot.DOKill();

            selectedSlot.gameObject.SetActive(false);
            selectedSlot.localScale = Vector3.zero;
        }

        selectedSlot = towerButtonsUI;

        selectedSlot.gameObject.SetActive(true);
        selectedSlot.localScale = Vector3.zero;

        // Wait for Opening animation to finish
        selectedSlot.DOScale(1, 0.15f).SetEase(Ease.OutBack);
    }

    // to purchase/upgrade a tower double click is required ( first click changes the image )
    private void ResetButtonImages()
    {
        _towerSlotButtons.KHForEachElement(i => i.ResetSprite());

        towerSellUI.sprite = DB.Db.sellImg;
        towerUpgradeUI.sprite = DB.Db.upgradeImg;
    }

    // Check if the new InfStandPoint is inside the allowed area
    private void SetInfStandPoint()
    {
        if (!_isSettingInfStandPoint)
            return;

        KH.Kh.ChangeCursor(DB.Db.defaultCursor, CursorHotspot.TopLeft);

        _purchasedT.AllyModuleBehaviour.SetAlliesStandPos(KH.Kh.GetMousePos());

        _isSettingInfStandPoint = false;

        // After changing infantry position make towers slots clickable again
        isGlobalClickable = true;
    }

    private void UpgradingTowerAnimation(Action onComplete)
    {
        _audioS.PlayOneShot(upgradeTower);
        /* 
         * Add upgrading tower animation
         */

        if (_purchasedT != null)
            _purchasedT.SetCanShoot(false);

        ResetButtonImages();
        DeselectTowerSlot();

        _isInstanceClickable = false;

        // 1 second delay
        _ = DOVirtual.DelayedCall(delay: 1f,
                                  callback: () =>
                                  {
                                      if (_purchasedT != null)
                                          _purchasedT.SetCanShoot(true);

                                      _isInstanceClickable = true;
                                      onComplete?.Invoke();
                                  },
                                  ignoreTimeScale: false);
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    // close the selected tower slot buttons
    public void DeselectTowerSlot()
    {
        // no currently opened tower slot to be closed.
        if (selectedSlot == null || DOTween.IsTweening(selectedSlot))
            return;
            
        ResetButtonImages();

        // Wait for Closing animation to finish
        selectedSlot.DOScale(0, 0.15f).SetEase(Ease.InBack).OnComplete(() =>
        {
            selectedSlot.gameObject.SetActive(false);
            selectedSlot.localScale = Vector3.zero;

            selectedSlot = null;
        });
    }

    public void SetInfStandPointButton()
    {
        Kh.ChangeCursor(DB.Db.setInfStandPosCursor, CursorHotspot.BottomCenter);

        DeselectTowerSlot();

        _isSettingInfStandPoint = true;

        // When changing infantry position make tower slots unclickable
        isGlobalClickable = false;
    }

    public void PurchaseTower(TowerSlotButton towerSlotBtn)
    {
        if (towerSlotBtn.Image.sprite != DB.Db.confirmImg)
        {
            ResetButtonImages();
            towerSlotBtn.Image.sprite = DB.Db.confirmImg;
        }
        else
        {
            if (towerSlotBtn.TowerData == null)
            {
                KHDebug.LogError("Tower Data is null.");
                return;
            }

            if (!LevelScrapManager.Ins.CanSpendScrap(towerSlotBtn.TowerData.PurchasePrice[0]))
            {
                /* 
                 * Add no enough money animation
                 */

                return;
            }

            LevelScrapManager.Ins.SpendScrap(towerSlotBtn.TowerData.PurchasePrice[0]);

            SAnimator.PlaySpriteAnimation(PURCHASING_TOWER, 1);

            UpgradingTowerAnimation(onComplete: () =>
            {
                // Instantiate the purchased tower prefab
                _purchasedT = Instantiate(towerSlotBtn.TowerData.Prefab,
                                          transform.position,
                                          transform.rotation).GetComponent<Tower>();

                _towerSlotButtons.KHForEachElement(i => i.gameObject.SetActive(false));

                towerUpgradeUI.gameObject.SetActive(true);
                towerSellUI.gameObject.SetActive(true);

                if (_purchasedT.HaveAllies)
                {
                    towerInfStandPoint.gameObject.SetActive(true);
                }
            });
        }
    }
    
    public void UpgradeTowerButton(Image buttonImage)
    {
        if (buttonImage.sprite != DB.Db.confirmImg)
        {
            ResetButtonImages();
            buttonImage.sprite = DB.Db.confirmImg;
        }
        else
        {
            if (!LevelScrapManager.Ins.CanSpendScrap(_purchasedT.TowerD.PurchasePrice[_purchasedT.Lvl + 1]))
            {
                /* 
                 * Add no enough money animation
                 */

                return;
            }

            LevelScrapManager.Ins.SpendScrap(_purchasedT.TowerD.PurchasePrice[_purchasedT.Lvl + 1]);

            _purchasedT.LvlUp();

            SAnimator.PlaySpriteAnimation(frames: SELLING_TOWER,
                                      loopCount: 1);

            UpgradingTowerAnimation(onComplete: () =>
                                    {
                                        SAnimator.PlaySpriteAnimation(frames: PURCHASING_TOWER,
                                                                loopCount: 1);
                                    });

            Debug.Log($"Tower Upgraded To Level {_purchasedT.Lvl + 1}, " +
                      $"purchasedTower.lvl = {_purchasedT.Lvl}");

            if (_purchasedT.Lvl >= GameConsts.TOWER_MAX_LEVEL - 1) 
                towerUpgradeUI.gameObject.SetActive(false);
        }
    }

    public void SellTowerButton(Image buttonImage)
    {
        if (buttonImage.sprite != DB.Db.confirmImg)
        {
            ResetButtonImages();
            buttonImage.sprite = DB.Db.confirmImg;
        }
        else
            SellTower();
    }

    #endregion
}
