using System;
using System.Collections.Generic;
using KH;
using UnityEngine;

public class HeroLevelController
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private int _lvl = 1;

    private readonly List<Action> OnLvlChangedListeners = new();

    public int Lvl => _lvl;

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    private void LvlUp()
    {
        _lvl++;

        // Make a copy to safely iterate
        var listenersCopy = OnLvlChangedListeners.ToArray();

        listenersCopy.KHForEachElement(listener =>
        {
            try { listener?.Invoke(); }
            catch (Exception e) { Debug.LogError($"Listener threw exception: {e}"); }
        });
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public void AddOnLvlChangedListener(Action listener)
    {
        if (listener == null || OnLvlChangedListeners.Contains(listener))
            return;

        OnLvlChangedListeners.Add(listener);
    }

    public void RemoveOnLvlChangedListener(Action listener)
    {
        if (listener == null)
            return;

        OnLvlChangedListeners.Remove(listener);
    }

    #endregion
}

