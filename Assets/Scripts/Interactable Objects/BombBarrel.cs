using UnityEngine;


public class BombBarrel : MonoBehaviour, IDamageable
{
    private float fullHealth = 5f;
    [SerializeField] private float currentHealth;
    [SerializeField] private float damageAmount = 3f;
    [SerializeField] private float explosionRadius = 7.5f;
    [SerializeField] private float enemyStunTime = 1f;

    private bool isDead = false;
    private void OnEnable()
    {
        isDead = false;
        currentHealth = fullHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        if (currentHealth > 0f) return;

        isDead = true;
        Death();
    }
    private void Death() 
    {
        Explode();
        this.gameObject.SetActive(false);
    }


    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public bool IsActive()
    {
        return this.gameObject.activeSelf;
    }


    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, WaveManager.Instance.explosionVulnerableLayers);

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<IDamageable>(out IDamageable damageableUnit))
            {
                if (damageableUnit.IsActive()) damageableUnit.TakeDamage(damageAmount); //Everyone is damaged but not knocked back;
                else continue;

                if (damageableUnit is EnemyUnit || damageableUnit is PlayerController)
                {
                    Vector3 knockbackDirection = (damageableUnit.GetPosition() - new Vector3(transform.position.x, damageableUnit.GetPosition().y, transform.position.z)).normalized;
                    knockbackDirection.y = 0f;

                    if (collider.TryGetComponent<EnemyUnit>(out EnemyUnit enemyUnit))
                    {
                        enemyUnit.FreezeUnitMovement(enemyStunTime, knockbackDirection, transform.position, explosionRadius);
                        //Set knockbackDirection to Vector3.zero if you don't want knockback;
                    }
                }
            }
        }
    }
}
