using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool isGameOver = false;
    void Start()
    {

    }


    void Update()
    {

    }

    public void EndRound()
    {
        if(isGameOver)
        {
            Debug.Log("Game is already over.");
            return ;
        }
        isGameOver = true;
        Debug.Log("Game Over!");
    }
}    
