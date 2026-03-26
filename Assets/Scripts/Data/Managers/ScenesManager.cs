using UnityEngine;

[DisallowMultipleComponent]
public class ScenesManager : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public static ScenesManager Ins { get; private set; }

    #region SERIALIZABLE FIELDS █ █ █



    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    void Awake()
    {
        if (Ins == null) Ins = this;
        else Destroy(gameObject);
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████



    #endregion
}
