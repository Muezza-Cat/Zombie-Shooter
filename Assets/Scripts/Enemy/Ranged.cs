using UnityEngine;

public class Ranged : EnemyUnit
{
    private LayerMask damageableLayers;

    protected override void Start()
    {
        base.Start();

        damageableLayers = WaveManager.Instance.explosionVulnerableLayers;

        int layerToRemove = LayerMask.NameToLayer("Soldier");
        damageableLayers &= ~(1 << layerToRemove);
    }

    protected override void Update()
    {
        if (GameManager.Instance.gameState != GameManager.GameState.GamePlaying) return;

        base.Update();

        IndependentMovementHandler(true, ApplyKnockbackForce);
        Fire();
    }


    #region CombatSystem
    [Header("Combat Settings")]
    [SerializeField] private float fireRate = 2f;
    private float timeSinceLastFire = 0f;
    private void Fire()
    {
        timeSinceLastFire += Time.deltaTime;
        if (timeSinceLastFire < 1f / fireRate) return;
        timeSinceLastFire = 0f;

        Vector3 dirToPlayer = HordeManager.Instance.GetPreviousPlayerPosition() - transform.position;
        float sqrDstToPlayer = dirToPlayer.sqrMagnitude;

        if (sqrDstToPlayer > attackRange * attackRange) return;

        if (bulletParticleSystem != null) bulletParticleSystem.Emit(1);
        //Improvement Proposal : use coroutines for delayed damage or checking to ensure precise sync between the particle hit and damage;
        //Randomize hit time for all units, player gets one shotted if is in the range and doesn't move;
        if (Physics.Raycast(transform.position, dirToPlayer, out RaycastHit hit, attackRange, damageableLayers))
        {
            if (hit.collider.TryGetComponent<IDamageable>(out IDamageable iDamageable))
            {
                iDamageable.TakeDamage(damageAmount);
            }
        }
    }
    #endregion
}
