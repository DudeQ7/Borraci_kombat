using System.Collections;
using Unity.VisualScripting;
using UnityEditor.EditorTools;
using UnityEngine;

public class attackmanager : MonoBehaviour
{
    public int dmg;
    public int startup;
    public int duration;
    public int recovery;
    public int hitstop;
    public bool attackstop = false;
    public attacks punch;
    [SerializeField]
    private PlayerBehaviour p1attacks;
    [SerializeField]
    Punch p1punch;
    [SerializeField]
    Punch p2punch;
    [SerializeField]
    GameObject owner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       // p1attacks.punchedEvent += SetP1AttackPunch;
    }

    private void Awake()
    {
        punch.gameObject.SetActive(false);
    }
    // Update is called once per frame
    public void Update()
    {
        
    }

    private void SetP1AttackPunch()
    {
        dmg = 5;
        startup = 5;
        duration = 7;
        recovery = 5;
        hitstop = 13;
        owner = p1attacks.punch.gameObject;
        StartCoroutine(P1attack(owner));
        Debug.Log("didnt attacked");
    }
    IEnumerator P1attack(GameObject theattack)
    {
        Debug.Log("attacked");
        attackstop = true;
        for (int i = 0; i < startup; i++)
        {
            yield return null;
        }
        theattack.gameObject.SetActive(true);
        for (int i = 0; i < duration; i++)
        {
            yield return null;
        }
        theattack.gameObject.SetActive(false);
        for (int i = 0; i < recovery; i++)
        {
            yield return null;
        }
        attackstop = false;

    }

}
