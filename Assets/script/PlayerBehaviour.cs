using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System;
public class PlayerBehaviour : MonoBehaviour
{
    public PlayerBehaviour p1;
    public PlayerBehaviour p2;
    public TextMeshProUGUI HPtext;
    public event Action punchedEvent;
    [SerializeField]
    public Punch punch;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Awake()
    {
       // health = 100;
       // dmg = 0;
    }
    // Update is called once per framenb 
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("pressed g");
            // fix bo jakis bs sie tutaj dzieje punchedEvent();
        }
       // HPtext.text = health.ToString();
    }
    public void OnTriggerEnter(Collider other)
    {
        //health -= p1.dmg;
    }
}
