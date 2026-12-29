using System;
using UnityEngine;
using UnityEngine.Serialization;

public class Health : MonoBehaviour, IRoundListener
{
    [SerializeField, FormerlySerializedAs("MaxHealth")] private int maxHealth = 100;

    private int currentHealth;
    private bool canTakeDamage = true;

    /// <summary>Raised once, at the moment health reaches zero.</summary>
    public event Action<Health> Died;

    /// <summary>Raised whenever the health value changes (damage or reset).</summary>
    public event Action Changed;

    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;
    public float HealthStatus => maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (!canTakeDamage || IsDead || amount <= 0)
        {
            return;
        }

        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        Changed?.Invoke();

        if (IsDead)
        {
            Died?.Invoke(this);
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        Changed?.Invoke();
    }

    public void OnRoundStarted()
    {
        canTakeDamage = true;
        ResetHealth();
    }

    public void OnRoundEnded(RoundResult result)
    {
        canTakeDamage = false;
    }

    // Temporary test hooks (right click the component header -> menu entry). Remove once combat exists.
    [ContextMenu("Test/Take 25 damage")]
    private void TestTakeDamage() => TakeDamage(25);

    [ContextMenu("Test/Kill")]
    private void TestKill() => TakeDamage(maxHealth);
}
