/// <summary>
/// Implemented by everything that has to react to the round lifecycle (reset, freeze, show UI).
/// RoundManager discovers listeners itself, so they never need a reference to it.
/// </summary>
public interface IRoundListener
{
    /// <summary>A new round begins: bring the object back to its initial state.</summary>
    void OnRoundStarted();

    /// <summary>The round is over: stop reacting to gameplay.</summary>
    void OnRoundEnded(RoundResult result);
}
