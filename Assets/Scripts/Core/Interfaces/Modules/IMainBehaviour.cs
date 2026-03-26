public interface IMainBehaviour
{
    /// <summary>Called when tower is created</summary>
    void OnInit();

    /// <summary>Reset cooldown and other runtime data.</summary>
    void OnReset();

    /// <summary>Called Inside Start()</summary>
    void OnStart();

    /// <summary>Called Inside Update().</summary>
    void TickUpdate();

    /// <summary>Called Inside Update().</summary>
    void TickFixedUpdate();

    /// <summary>Called Inside OnDrawGizmos()/OnDrawGizmosSelected()</summary>
    void OnDraw() { }
}