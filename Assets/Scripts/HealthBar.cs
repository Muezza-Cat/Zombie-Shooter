using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private Image healthBarImage;
    private EnemyUnit enemyUnit;

    private void Awake()
    {
        healthBarImage = GetComponent<Image>();
        enemyUnit = GetComponentInParent<EnemyUnit>();
    }

    private void OnEnable()
    {
        enemyUnit.OnHealthChanged += EnemyUnit_OnHealthChanged;
    }

    private void OnDisable()
    {
        enemyUnit.OnHealthChanged -= EnemyUnit_OnHealthChanged;
    }

    private void EnemyUnit_OnHealthChanged(float healthAmount)
    {
        healthBarImage.fillAmount = (healthAmount / enemyUnit.GetCurrentHealth());
    }
}
