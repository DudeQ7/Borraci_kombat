using UnityEngine;
public class Health : MonoBehaviour
{
    [SerializeField] private int MaxHealth = 100;
    private int CurrentHealth; 
    private void Start()
    {
        CurrentHealth = MaxHealth;
    }
    private void Die()
    {
        Debug.Log("Player has died.");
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