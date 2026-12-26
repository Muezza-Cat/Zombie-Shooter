using UnityEngine;

public class SuicideBomber : EnemyUnit
{
    private void Update()
    {
        IndependentMovementHandler(false, ApplyKnockbackForce);
        IndependentRotationHandler();

        Explode();
    }


    #region CombatSystem
    [Header("Combat Settings")]
    private float blastRadius = 2f;
    private float bombTickTime = 0.5f;
    private float playerSearchRatePerSec = 3f; //Search for player thrice per sec;
    private float timeSinceLastSearch = 0f;
    //Bomb timer setting required;
    private void Explode()
    {
        timeSinceLastSearch += Time.deltaTime;
        if (timeSinceLastSearch < 1f / playerSearchRatePerSec) return;
        timeSinceLastSearch = 0f;


        Collider[] colliders = Physics.OverlapSphere(transform.position, attackRange, HordeManager.Instance.enemyLayer);

        if (colliders.Length == 0) return;

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<IDamageable>(out IDamageable damageablePlayerController))
            {
                Vector3 knockbackDirection = (collider.transform.position - transform.position).normalized;

                damageablePlayerController.FreezeUnitMovement(0f, knockbackDirection, transform.position, blastRadius);
                damageablePlayerController.ApplyKnockbackForce();
            }
        }
    }
    #endregion
}
