using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public abstract class InfantryData : ScriptableObject
{
    [SerializeField]
    private Identity identity = new();

    [Space, Space]

    [SerializeField, ShowAssetPreview]
    private GameObject prefab;

    [Space, Space]

    [SerializeField, Header("Movement")]
    private bool defaultIsFlying = false;

    [SerializeField]
    private GameEnums.InfMoveSpeed defaultMoveSpeed = GameEnums.InfMoveSpeed.NORMAL;

    [Space, Space]

    [SerializeField]
    private List<InfantryM> modules = new();

    [Space, Space]

    [SerializeField]
    private InfSFXData infSFX = new();

    [Space, Space]

    [SerializeField, Tooltip("If A State Have More Than One Animation, They Must Have The Same Length (Frames/Sprite Count)")]
    private InfantryAnimationData infAnimD = new();

    // [Space, Space]

    // [Header("Resistances")]
    // [Range(0f, 2f)] public float physical = 1f;
    // [Range(0f, 2f)] public float fire = 1f;
    // [Range(0f, 2f)] public float ice = 1f;



    public Identity Identity => identity;
    public GameObject Prefab => prefab;
    public bool DefaultIsFlying => defaultIsFlying;
    public GameEnums.InfMoveSpeed DefaultMoveSpeed => defaultMoveSpeed;
    public InfSFXData InfSFX => infSFX;
    public InfantryAnimationData InfAnimD => infAnimD;
    public List<InfantryM> Modules => modules;

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

#if UNITY_EDITOR
    protected virtual void OnValidate()
    {
        identity.OnValidate();
        identity.SetDisplayNameAs(name);
    }
#endif

    #endregion
    #region METHODS ████████████████████████████████████████████████████████████████████████████████████████████



    #endregion
}