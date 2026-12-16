using TMPro;
using UnityEngine;
using System;

public class Timer : MonoBehaviour
{
    [SerializeField] private float time = 99f;
    [SerializeField] private TextMeshProUGUI timer;
    [SerializeField] private GameManager gameManager;
    private bool isTimeRunning = true;

    void Update()
    {
        if(isTimeRunning)
        {
            time -= Time.deltaTime;
            if (time <= 0)
            {
                time = 0;
                isTimeRunning = false;
                timeUp();
            }

        }
    timer.text = Math.Ceiling(time).ToString();
    }

    public void timeUp()
    {
        gameManager.EndRound(null);
    }

    public void resetTime(float f = 99)
    {
        time = f;
        isTimeRunning = true;
    }
}
