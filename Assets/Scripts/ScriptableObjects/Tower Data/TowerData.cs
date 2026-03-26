using System.Collections.Generic;
using NaughtyAttributes;
using Unity.Tutorials.Core.Editor;
using UnityEngine;

[CreateAssetMenu(fileName = "TowerName", menuName = "Game Data/New Data/New Tower")]
public class TowerData : ScriptableObject
{
    [SerializeField]
    private Identity identity = new();

    [Space, Space]

    [SerializeField, ShowAssetPreview]
    private GameObject prefab;

    [Space, Space]

    [SerializeField, Min(0)]
    private List<int> purchasePrice = new(6);

    [SerializeField, Min(0), Tooltip("Radius")]
    private List<float> range = new(6);

    [Space, Space]

    [SerializeField]
    private List<TowerM> modules = new();



    public Identity Identity => identity;
    public GameObject Prefab => prefab;
    public List<int> PurchasePrice => purchasePrice;
    public List<float> Range => range;
    public List<TowerM> Modules => modules;

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

#if UNITY_EDITOR
    void OnValidate()
    {
        identity.SetDisplayNameAs(name);
        identity.OnValidate();
    }
#endif

    #endregion

    #region METHODS ████████████████████████████████████████████████████████████████████████████████████████████



    #endregion
}