using UnityEngine;


public class BombBarrel : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 5f;
    [SerializeField] private float damageAmount = 3f;
    [SerializeField] private float explosionRadius = 7.5f;
    [SerializeField] private float enemyStunTime = 1f;


    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;
        if (health > 0f) return;

        Death();
    }
    public void Death() 
    {
        this.gameObject.SetActive(false);
    }


    public Vector3 GetPosition()
    {
        return transform.position;
    }

    
    private void OnDisable()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, WaveManager.Instance.explosionVulnerableLayers);

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<IDamageable>(out IDamageable damageableUnit))
            {
                damageableUnit.TakeDamage(damageAmount); //Everyone is damaged but not knocked back;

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
