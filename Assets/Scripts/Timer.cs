using TMPro;
using UnityEngine;
using System;

public class Timer : MonoBehaviour
{
    public float time = 99f;
    public TextMeshProUGUI timer;
    void Start()
    {
        timer = gameObject.GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        time -= Time.deltaTime;
        timer.text = Math.Ceiling(time).ToString();
    }

    public void timeUp()
    {

    }
    
    public void resetTime(float f = 99)
    {
        time = f;
    }
}
