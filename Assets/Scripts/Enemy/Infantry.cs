using UnityEngine;

public class Infantry : EnemyUnit
{
    protected override void Update()
    {
        if (GameManager.Instance.gameState != GameManager.GameState.GamePlaying) return;

        base.Update();

        IndependentMovementHandler(false, ApplyKnockbackForce);
        MeleeCombat();

    }


    #region CombatSystem
    [Header("Combat Settings")]
    [SerializeField] private float hitRate = 1f;
    private float timeSinceLastHit = 0f;
    //Need to use Physics.OverlapSphereNonAlloc for optimization;
    private void MeleeCombat()
    {
        timeSinceLastHit += Time.deltaTime;
        if (timeSinceLastHit < 1f / hitRate) return;
        timeSinceLastHit = 0f;

        Collider[] colliders = Physics.OverlapSphere(transform.position, attackRange, HordeManager.Instance.enemyLayer);
        if (colliders.Length == 0) return;

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<IDamageable>(out IDamageable iDamageable)) iDamageable.TakeDamage(damageAmount);
        }
    }
    #endregion
}
