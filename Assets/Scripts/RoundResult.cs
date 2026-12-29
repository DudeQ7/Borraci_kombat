/// <summary>Immutable summary of a finished round, handed to every IRoundListener.</summary>
public readonly struct RoundResult
{
    public RoundOutcome Outcome { get; }
    public int Player1Score { get; }
    public int Player2Score { get; }

    public RoundResult(RoundOutcome outcome, int player1Score, int player2Score)
    {
        Outcome = outcome;
        Player1Score = player1Score;
        Player2Score = player2Score;
    }
}
