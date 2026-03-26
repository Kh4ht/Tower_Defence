using System.Collections.Generic;
using UnityEngine;

public class UpdateManager : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private static readonly List<IUpdateObserver> _observers = new();
    private static readonly List<IUpdateObserver> _pendingObservers = new();
    private static int _currentIndex;


    #region SERIALIZABLE FIELDS █ █ █



    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    private void Update()
    {
        for (_currentIndex = _observers.Count - 1; _currentIndex >= 0; _currentIndex--)
        {
            _observers[_currentIndex].ObservedUpdate();
        }

        _observers.AddRange(_pendingObservers);
        _pendingObservers.Clear();
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public static void RegisterObserver(IUpdateObserver observer)
    {
        _pendingObservers.Add(observer);
    }
    public static void UnregisterdObserver(IUpdateObserver observer)
    {
        _observers.Remove(observer);
        _currentIndex--;
    }

    #endregion
}


    #region INTERFACE ████████████████████████████████████████████████████████████████████████████████████

public interface IUpdateObserver
{
    void ObservedUpdate();
}

    #endregion
