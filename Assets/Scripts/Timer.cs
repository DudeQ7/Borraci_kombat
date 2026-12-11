using TMPro;
using UnityEngine;
using System;

public class Timer : MonoBehaviour
{
    [SerializeField] private float time = 99f;
    [SerializeField] private TextMeshProUGUI timer;
    private bool isTimeRunning = true;
    void Start()
    {
        timer = gameObject.GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if((isTimeRunning)&&(time <= 0))
        {
            time -= Time.deltaTime;
            time = 0;
            isTimeRunning = false;
            timeUp();
        }
        timer.text = Math.Ceiling(time).ToString();
    }

    public void timeUp()
    {
        if (isTimeRunning)
        {
            isTimeRunning = true;
        }
        else
        {
            isTimeRunning = false;
        }
    }

    public void resetTime(float f = 99)
    {
        time = f;
        isTimeRunning = true;
    }
}
