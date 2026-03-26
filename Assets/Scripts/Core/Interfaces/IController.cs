public interface IController
{
    /// <summary>Called To Reset Values To Default.</summary>
    void OnReset() { }

    /// <summary>Called Inside Start().</summary>
    void OnStart() { }

    /// <summary>Called Inside Update().</summary>
    void TickUpdate() { }

    /// <summary>Called Inside OnEnable().</summary>
    void OnEnable() { }

    /// <summary>Called Inside OnDisable().</summary>
    void OnDisable() { }

    // /// <summary>Called Inside OnDrawGizmos()/OnDrawGizmosSelected().</summary>
    // void OnDraw() { }
}