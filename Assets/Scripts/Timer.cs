using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class Timer : MonoBehaviour, IRoundListener
{
    [SerializeField, FormerlySerializedAs("time")] private float roundDuration = 99f;
    [SerializeField, FormerlySerializedAs("timer")] private TextMeshProUGUI timerText;

    private float remaining;
    private int displayedSeconds = -1;
    private bool isRunning;

    /// <summary>Raised once when the countdown reaches zero.</summary>
    public event Action TimeUp;

    public float Remaining => remaining;

    private void Awake()
    {
        remaining = roundDuration;
    }

    private void Start()
    {
        // Standalone scenes without a RoundManager (e.g. Timer.unity) keep the old behaviour: count down at once.
        if (FindFirstObjectByType<RoundManager>() == null)
        {
            OnRoundStarted();
        }
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            isRunning = false;
            Refresh();
            TimeUp?.Invoke();
            return;
        }

        Refresh();
    }

    public void OnRoundStarted()
    {
        remaining = roundDuration;
        isRunning = true;
        Refresh();
    }

    public void OnRoundEnded(RoundResult result)
    {
        isRunning = false;
    }

    private void Refresh()
    {
        if (timerText == null)
        {
            return;
        }

        int seconds = Mathf.CeilToInt(remaining);
        if (seconds == displayedSeconds)
        {
            return;
        }

        displayedSeconds = seconds;
        timerText.text = seconds.ToString();
    }
}
