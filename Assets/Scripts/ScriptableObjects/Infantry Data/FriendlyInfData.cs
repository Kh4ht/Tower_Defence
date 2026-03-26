using System.Collections.Generic;
using KH;
using NaughtyAttributes;
using UnityEngine;

public abstract class FriendlyInfData : InfantryData
{
    [HorizontalLine(color: EColor.Blue), Header("Friendly infantry specific stats")]

    [SerializeField, Min(1)]
    private List<int> maxHealth;

    [SerializeField, Min(0f)]
    private List<float> baseDamage;


    public List<int> MaxHealth => maxHealth;
    public List<float> BaseDamage => baseDamage;

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████



    #endregion
    #region METHODS ████████████████████████████████████████████████████████████████████████████████████████████



    #endregion
}
