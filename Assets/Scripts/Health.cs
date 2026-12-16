using UnityEngine;
public class Health : MonoBehaviour
{
    [SerializeField] private int MaxHealth = 100;
    [SerializeField] private GameManager gameManager;
    private int CurrentHealth; 
    private void Start()
    {
        CurrentHealth = MaxHealth;
    }
    [ContextMenu("Take Damage")]
    private void Die()
    {
        gameManager.EndRound(this);
    }
    public float HealthStatus => (float)CurrentHealth / MaxHealth;
    public void TakeDamage( int ammount)
    {
        CurrentHealth -= ammount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
        if(CurrentHealth <= 0)
        {
            Die();
        }
    }
    
}