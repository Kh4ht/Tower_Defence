using System;
using System.Collections.Generic;
using KH;
using UnityEngine;

public static class BehaviourQueries
{
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region /////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////


    /// <param name="action">Optional callback executed after a behaviour is created.</param>
    public static void CreateBehaviours(this List<ITowerBehaviour> behaviours, Tower owner,  Action<TowerM, ITowerBehaviour> action = null)
    {
        behaviours.Clear();

        var data = owner.TowerD;

        if (data != null && data.Modules != null)
        {
            foreach (var module in data.Modules)
            {
                var behavior = module.CreateBehaviour(owner);

                action?.Invoke(module, behavior);

                behaviours.Add(behavior);

                behavior.OnInit();
            }
        }
        else
        {
            KHDebug.LogError($"Error Creating Behaviours For {owner.name}, Data or Data.Modules is null");
        }
    }

    /// <param name="action">Optional callback executed after a behaviour is created.</param>
    public static void CreateBehaviours(this List<IInfantryBehaviour> behaviours, Infantry owner,  Action<InfantryM, IInfantryBehaviour> action = null)
    {
        behaviours.Clear();

        var data = owner.InfD;

        if (data != null && data.Modules != null)
        {
            foreach (var module in data.Modules)
            {
                var behavior = module.CreateBehaviour(owner);

                action?.Invoke(module, behavior);

                behaviours.Add(behavior);

                behavior.OnInit();
            }
        }
        else
        {
            KHDebug.LogError($"Error Creating Behaviours For {owner.name}, Data or Data.Modules is null");
        }
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #endregion///////////////////////////////////////////////////////////////////////////////////////////////////
    
}
