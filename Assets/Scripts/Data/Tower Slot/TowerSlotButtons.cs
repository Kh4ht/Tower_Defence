using KH;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(KHUIAnimator))]
public class TowerSlotButton : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private Image _image;
    private KHUIAnimator _kHUIAnimator;

    public TowerData TowerData => _towerData;
    public Image Image => _image;

    #region SERIALIZABLE FIELDS █ █ █

    [SerializeField] private TowerData _towerData;

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    void Reset()
    {
        _image = GetComponent<Image>();
        _kHUIAnimator = GetComponent<KHUIAnimator>();
    }

    void Awake()
    {
        _image = GetComponent<Image>();
        _kHUIAnimator = GetComponent<KHUIAnimator>();

        _image.sprite = _towerData.Identity.DisplayIcon;
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (_image == null || _towerData == null)
            return;

        _image.sprite = _towerData.Identity.DisplayIcon;
    }
#endif

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public void ResetSprite()
    {
        if (_image == null || _kHUIAnimator == null)
            return;

        _image.sprite = _kHUIAnimator.OriginalSprite;
    }

    #endregion
}