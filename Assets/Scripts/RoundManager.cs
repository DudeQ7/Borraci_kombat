using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Owns the round lifecycle: decides who won, ends the round exactly once and notifies
/// every IRoundListener found in the scene. It only knows the two fighters' Health and the Timer.
/// </summary>
public class RoundManager : MonoBehaviour
{
    [SerializeField] private Health player1Health;
    [SerializeField] private Health player2Health;
    [SerializeField] private Timer timer;

    private readonly List<IRoundListener> listeners = new List<IRoundListener>();
    private int player1Wins;
    private int player2Wins;

    public RoundState State { get; private set; } = RoundState.Ended;

    private void Awake()
    {
        if (player1Health == null || player2Health == null || timer == null)
        {
            Debug.LogError("RoundManager: assign both Health components and the Timer.", this);
            enabled = false;
            return;
        }

        CollectListeners();
    }

    private void OnEnable()
    {
        player1Health.Died += HandleDied;
        player2Health.Died += HandleDied;
        timer.TimeUp += HandleTimeUp;
    }

    private void OnDisable()
    {
        player1Health.Died -= HandleDied;
        player2Health.Died -= HandleDied;
        timer.TimeUp -= HandleTimeUp;
    }

    private void Start()
    {
        StartRound();
    }

    /// <summary>Starts a fresh round (also used as "restart").</summary>
    public void StartRound()
    {
        State = RoundState.Running;
        foreach (IRoundListener listener in listeners)
        {
            listener.OnRoundStarted();
        }
    }

    private void HandleDied(Health loser)
    {
        EndRound(loser == player1Health ? RoundOutcome.Player2Wins : RoundOutcome.Player1Wins);
    }

    private void HandleTimeUp()
    {
        int p1 = player1Health.CurrentHealth;
        int p2 = player2Health.CurrentHealth;

        if (p1 == p2)
        {
            EndRound(RoundOutcome.Draw);
        }
        else
        {
            EndRound(p1 > p2 ? RoundOutcome.Player1Wins : RoundOutcome.Player2Wins);
        }
    }

    private void EndRound(RoundOutcome outcome)
    {
        if (State != RoundState.Running)
        {
            return;
        }

        State = RoundState.Ended;

        if (outcome == RoundOutcome.Player1Wins)
        {
            player1Wins++;
        }
        else if (outcome == RoundOutcome.Player2Wins)
        {
            player2Wins++;
        }

        var result = new RoundResult(outcome, player1Wins, player2Wins);
        foreach (IRoundListener listener in listeners)
        {
            listener.OnRoundEnded(result);
        }
    }

    // Done once, so listeners never have to reference the manager. Inactive objects are included on purpose.
    private void CollectListeners()
    {
        listeners.Clear();
        MonoBehaviour[] behaviours = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (MonoBehaviour behaviour in behaviours)
        {
            if (behaviour is IRoundListener listener)
            {
                listeners.Add(listener);
            }
        }
    }
}
