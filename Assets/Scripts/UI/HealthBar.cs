using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private Image healthBarImage;
    private EnemyUnit enemyUnit;
    private PlayerController playerController;



    private void Awake()
    {
        healthBarImage = GetComponent<Image>();
        enemyUnit = GetComponentInParent<EnemyUnit>();
        playerController = GetComponentInParent<PlayerController>();
    }

    private void OnEnable()
    {
        if (enemyUnit != null) enemyUnit.OnHealthChanged += EnemyUnit_OnHealthChanged;
        if (playerController != null) playerController.OnHealthChanged += PlayerController_OnHealthChanged;
    }

    private void OnDisable()
    {
        if (enemyUnit != null) enemyUnit.OnHealthChanged -= EnemyUnit_OnHealthChanged;
        if (playerController != null) playerController.OnHealthChanged -= PlayerController_OnHealthChanged;
    }

    private void EnemyUnit_OnHealthChanged()
    {
        healthBarImage.fillAmount = (enemyUnit.GetCurrentHealth() / enemyUnit.GetFullHealth());
    }

    private void PlayerController_OnHealthChanged()
    {
        healthBarImage.fillAmount = (playerController.CurrentHealth / playerController.GetFullHealth());
    }
}
