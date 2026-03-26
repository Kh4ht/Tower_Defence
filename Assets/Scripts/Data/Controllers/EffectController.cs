using System;
using System.Collections.Generic;
using KH;
using UnityEngine;

public class EffectController : IController
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private readonly List<IInfantryEffectBehaviour> activeEffects = new();

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public void TickUpdate()
    {
        activeEffects.KHForEachElement((e) => e.TickUpdate());
    }

    #endregion
}
