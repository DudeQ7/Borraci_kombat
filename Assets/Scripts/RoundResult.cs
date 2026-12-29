/// <summary>Immutable summary of a finished round, handed to every IRoundListener.</summary>
public readonly struct RoundResult
{
    public RoundOutcome Outcome { get; }
    public int Player1Wins { get; }
    public int Player2Wins { get; }

    public RoundResult(RoundOutcome outcome, int player1Wins, int player2Wins)
    {
        Outcome = outcome;
        Player1Wins = player1Wins;
        Player2Wins = player2Wins;
    }
}
