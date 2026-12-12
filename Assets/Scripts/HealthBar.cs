using UnityEngine;
using UnityEngine.UI;
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image healthBarFill;
    private void Update()
    {
        healthBarFill.fillAmount = health.HealthStatus;
    }
}