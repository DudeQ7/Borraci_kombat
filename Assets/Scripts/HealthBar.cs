using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image healthBarFill;

    private void OnEnable()
    {
        health.Changed += Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDisable()
    {
        health.Changed -= Refresh;
    }

    private void Refresh()
    {
        healthBarFill.fillAmount = health.HealthStatus;
    }
}
