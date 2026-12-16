using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    public bool isGameOver = false;
    void Start()
    {

    }


    void Update()
    {

    }

    public void EndRound(Health loser)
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
